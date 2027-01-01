// The live users/{uid} profile, standing in for subscribeToUserProfile (onSnapshot) in src/firebase/firestore.js.
//
// The REST API has no listener: a real one needs Firestore's gRPC Listen stream (or the WebChannel the JS SDK
// uses), which plain HttpClient can't speak. So the feed applies each write this client makes to its copy at once (as
// the SDK's latency compensation does) and READS the document (a billed read, and the whole profile sent: ~17 KB) only
// when the server may know something it doesn't (2027-01-01; before, every 15 s and after every write):
//   - after a Cloud Function call: at once by CallAndRefresh, else SoonMs later (Soon, by FirebaseFunctions.After);
//   - back from the background (Paused);
//   - after a write that failed, or whose answer isn't what this copy holds (the server answers each write with what the
//     increments came to and the document's new time: Written), e.g. another device played meanwhile;
//   - every Interval, for what changes elsewhere (another device, the console).
// It sits behind IProfileFeed so a real listener can replace it without touching the app code.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SquishSquad.Backend
{
    public interface IProfileFeed : IDisposable
    {
        // True while the app is in the background: no polls (App/AppFlow sets it); back in front, it re-reads at once.
        bool Paused { get; set; }

        string Uid { get; }

        // The profile as last seen (null: not read yet, or there's no profile doc). Treat it as read-only: every
        // change arrives as a new map.
        IDictionary<string, object> Current { get; }

        // True once the first read finished (Current is then the answer, null meaning "no profile").
        bool Loaded { get; }

        // onSnapshot's callback: the new profile, or null when there's none (or it can't be read any more).
        event Action<IDictionary<string, object>> Changed;

        // A read that failed (network…); Current stays as it was.
        event Action<Exception> Failed;

        // Re-read now.
        Task Refresh();

        // Re-read a little later: the server may have changed it (a Refresh meanwhile does instead).
        void Soon();

        // A write this client is making to the profile: applied to Current at once (reads meanwhile are ignored, so they
        // can't show the old value). `write` a Task<Written>: its answer confirms the copy, and the document is re-read
        // only if it doesn't; any other task: re-read once it finishes.
        Task Track(IDictionary<string, object> update, Task write);

        // A change applied to Current at once and written later (UserData.Later, which holds a Track open till then).
        void Show(IDictionary<string, object> update);
    }

    public sealed class PollingProfileFeed : IProfileFeed
    {
        readonly Firestore fs;
        readonly string path;
        readonly Dispatcher dispatcher = new Dispatcher();
        readonly CancellationTokenSource stop = new CancellationTokenSource();
        readonly object gate = new object();
        IDictionary<string, object> current;
        DateTime? seenUpdate;
        bool seenExists;
        bool loaded;
        int pendingWrites;
        int localVersion; // bumped by every local apply, so a read that started before it doesn't overwrite it
        bool doubt;        // the server's copy may not be this one: read it once nothing is being written
        DateTime? wroteAt; // the document's time after the last of this client's writes
        int soon;
        TimeSpan interval;

        /// <summary>How long after a Cloud Function call the profile is read, if nobody has by then.</summary>
        public int SoonMs = 15000;

        public PollingProfileFeed(Firestore firestore, string uid, TimeSpan? interval = null, bool start = true)
        {
            fs = firestore;
            Uid = uid;
            path = "users/" + uid;
            this.interval = interval ?? TimeSpan.FromMinutes(5);
            if (start) _ = Loop();
        }

        public string Uid { get; }
        public IDictionary<string, object> Current => current;
        public bool Loaded => loaded;
        public event Action<IDictionary<string, object>> Changed;
        public event Action<Exception> Failed;

        // How often it polls (it takes effect after the current wait).
        public TimeSpan Interval
        {
            get => interval;
            set => interval = value < TimeSpan.FromSeconds(1) ? TimeSpan.FromSeconds(1) : value;
        }

        // While paused (app in the background) it doesn't poll; Refresh and writes still work. Unpausing refreshes.
        public bool Paused
        {
            get => paused;
            set
            {
                bool was = paused;
                paused = value;
                if (was && !value) _ = Refresh();
            }
        }

        volatile bool paused;

        static readonly TimeSpan MissingEvery = TimeSpan.FromSeconds(15);

        async Task Loop()
        {
            try
            {
                await Refresh().ConfigureAwait(false);
                while (!stop.IsCancellationRequested)
                {
                    // (no profile yet, or the first read failed: looked for sooner)
                    var wait = current == null && interval > MissingEvery ? MissingEvery : interval;
                    await Task.Delay(wait, stop.Token).ConfigureAwait(false);
                    if (!paused && Volatile.Read(ref pendingWrites) == 0) await Refresh().ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException)
            {
                // disposed
            }
        }

        public void Soon()
        {
            int n = Interlocked.Increment(ref soon);
            _ = Later();
            async Task Later()
            {
                try { await Task.Delay(SoonMs, stop.Token).ConfigureAwait(false); }
                catch (OperationCanceledException) { return; }
                if (n == Volatile.Read(ref soon) && !paused) await Refresh().ConfigureAwait(false);
            }
        }

        public async Task Refresh()
        {
            int version;
            Interlocked.Increment(ref soon);
            lock (gate)
            {
                if (pendingWrites > 0) { doubt = true; return; }   // (read when the writes are done: Track)
                version = localVersion;
            }
            FirestoreDocument doc;
            try
            {
                doc = await fs.Get(path, stop.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (FirestoreException e) when (e.Code == "permission-denied" || e.Code == "unauthenticated")
            {
                // signed out, or not this user's: as onSnapshot's error path does, no profile
                Publish(null, null, false, version, force: true);
                RaiseFailed(e);
                return;
            }
            catch (Exception e)
            {
                RaiseFailed(e);
                return;
            }
            Publish(doc?.Data, doc?.UpdateTime, doc != null, version, force: false);
        }

        void Publish(IDictionary<string, object> data, DateTime? updated, bool exists, int version, bool force)
        {
            IDictionary<string, object> emit;
            lock (gate)
            {
                if (stop.IsCancellationRequested) return;
                // a write of ours is in flight, or landed locally after this read began: its own refresh will tell
                if (!force && (pendingWrites > 0 || version != localVersion)) { doubt = true; return; }
                bool same = loaded && exists == seenExists && updated == seenUpdate && !force;
                loaded = true;
                seenExists = exists;
                seenUpdate = updated;
                if (same) return;
                current = data;
                emit = data;
            }
            var h = Changed;
            if (h != null) dispatcher.Post(() => h(emit));
        }

        void RaiseFailed(Exception e)
        {
            var h = Failed;
            if (h != null) dispatcher.Post(() => h(e));
        }

        public void Show(IDictionary<string, object> update) => Apply(update, false);

        void Apply(IDictionary<string, object> update, bool writing)
        {
            IDictionary<string, object> emit = null;
            lock (gate)
            {
                if (writing) pendingWrites++;
                localVersion++;
                if (current != null && update != null)
                {
                    var copy = LocalWrites.DeepCopy(current);
                    LocalWrites.ApplyUpdate(copy, update);
                    current = copy;
                    emit = copy;
                }
            }
            if (emit != null)
            {
                var h = Changed;
                if (h != null) dispatcher.Post(() => h(emit));
            }
        }

        public async Task Track(IDictionary<string, object> update, Task write)
        {
            Apply(update, true);
            Written made = null;
            try
            {
                await write.ConfigureAwait(false);
                made = (write as Task<Written>)?.Result;
            }
            finally
            {
                bool read = false;
                lock (gate)
                {
                    pendingWrites--;
                    if (made?.At == null) doubt = true;
                    else if (wroteAt == null || made.At > wroteAt) wroteAt = made.At;
                    if (pendingWrites == 0)
                    {
                        read = doubt || current == null || !Agrees(made);
                        doubt = false;
                        // (read: whatever the server says next is news. Else this copy is the document as of that write)
                        seenUpdate = read ? null : wroteAt;
                        wroteAt = null;
                    }
                }
                // the server's copy (after a failed write: puts the old value back)
                if (read) await Refresh().ConfigureAwait(false);
            }
        }

        // the server's increments came to what this copy holds
        bool Agrees(Written made)
        {
            foreach (var kv in made.Values)
            {
                if (!(kv.Value is double v)) continue;
                object o = current;
                foreach (var k in FirestoreValues.SplitPath(kv.Key)) o = o is IDictionary<string, object> m && m.TryGetValue(k, out var x) ? x : null;
                // (`earn`, the coins' daily count: UserDataLater adds it to the write, this copy doesn't have it)
                if (kv.Key.StartsWith("earn", StringComparison.Ordinal)) continue;
                if (!(o is double d) || Math.Abs(d - v) > 1e-6 * Math.Max(1, Math.Abs(v))) return false;
            }
            return true;
        }

        public void Dispose()
        {
            stop.Cancel();
        }
    }

    // A Firestore update applied to a local copy, the way the server will apply it (latency compensation).
    public static class LocalWrites
    {
        public static Dictionary<string, object> DeepCopy(IDictionary<string, object> m)
        {
            var o = new Dictionary<string, object>();
            foreach (var kv in m) o[kv.Key] = CopyValue(kv.Value);
            return o;
        }

        static object CopyValue(object v)
        {
            if (v is IDictionary<string, object> m) return DeepCopy(m);
            if (v is IList l && !(v is byte[]))
            {
                var o = new List<object>();
                foreach (var x in l) o.Add(CopyValue(x));
                return o;
            }
            return v;
        }

        // `update`: dotted field paths → values or FieldValues (Update's input).
        public static void ApplyUpdate(IDictionary<string, object> doc, IDictionary<string, object> update)
        {
            foreach (var kv in update)
            {
                var segs = FirestoreValues.SplitPath(kv.Key);
                var m = doc;
                for (int i = 0; i < segs.Count - 1; i++)
                {
                    if (!(m.TryGetValue(segs[i], out var next) && next is IDictionary<string, object> nm))
                    {
                        nm = new Dictionary<string, object>();
                        m[segs[i]] = nm;
                    }
                    m = nm;
                }
                string leaf = segs[segs.Count - 1];
                m.TryGetValue(leaf, out var old);
                if (kv.Value is FieldValue fv)
                {
                    if (fv.Kind == FieldValue.Op.Delete) m.Remove(leaf);
                    else m[leaf] = Transform(old, fv);
                }
                else m[leaf] = Resolve(kv.Value);
            }
        }

        // nested sentinels inside a written map (rare): a transform on nothing
        static object Resolve(object v)
        {
            if (v is FieldValue fv) return Transform(null, fv);
            if (v is IDictionary<string, object> m)
            {
                var o = new Dictionary<string, object>();
                foreach (var kv in m)
                    if (!(kv.Value is FieldValue d && d.Kind == FieldValue.Op.Delete))
                        o[kv.Key] = Resolve(kv.Value);
                return o;
            }
            return CopyValue(Normalize(v));
        }

        static object Transform(object old, FieldValue fv)
        {
            switch (fv.Kind)
            {
                case FieldValue.Op.Increment:
                    return (IsNumber(old) ? Convert.ToDouble(old) : 0) + fv.Amount;
                case FieldValue.Op.Maximum:
                    return IsNumber(old) ? Math.Max(Convert.ToDouble(old), fv.Amount) : fv.Amount;
                case FieldValue.Op.ArrayUnion:
                {
                    var list = old is IList l ? new List<object>((IEnumerable<object>)CopyValue(l)) : new List<object>();
                    foreach (var x in fv.Elements)
                    {
                        var nx = Normalize(x);
                        if (!list.Exists(y => Same(y, nx))) list.Add(nx);
                    }
                    return list;
                }
                case FieldValue.Op.ArrayRemove:
                {
                    var list = old is IList l ? new List<object>((IEnumerable<object>)CopyValue(l)) : new List<object>();
                    foreach (var x in fv.Elements)
                    {
                        var nx = Normalize(x);
                        list.RemoveAll(y => Same(y, nx));
                    }
                    return list;
                }
                case FieldValue.Op.ServerTimestamp:
                    return null; // the SDK's default estimate ("none") until the server's arrives
            }
            return old;
        }

        // what the value reads back as: numbers as double
        static object Normalize(object v) => IsNumber(v) && !(v is double) ? Convert.ToDouble(v) : v;

        static bool IsNumber(object v) =>
            v is double || v is int || v is long || v is float || v is short || v is byte || v is uint || v is decimal;

        static bool Same(object a, object b)
        {
            if (a == null || b == null) return a == b;
            if (IsNumber(a) && IsNumber(b)) return Convert.ToDouble(a) == Convert.ToDouble(b);
            return a.Equals(b);
        }
    }
}
