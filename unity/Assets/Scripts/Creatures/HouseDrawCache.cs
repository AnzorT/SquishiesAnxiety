// The house's drawings made by the rig's realm (House/HouseDraw: a piece's variant, a room's shell, a surface's textures,
// a piece's 3D render, the vacuum), kept on the device between sessions (2026-11-28). Each is a function of its call and
// of the room set before it (__house.geo), as HouseDraw's callers already assume within a session (RoomModel keeps them
// in D.Shells, D.Tex, D.Variants). The Dance Room's first opening in a session spent ~0.7 s of the A15 drawing its
// walls in JS; now only the first after the app is installed or updated does (the file is per build: buildGUID).
// __house.init / geo calls aren't kept (they set the realm's state); a call that gave null isn't either.
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;

namespace SquishSquad.Creatures
{
    public static class HouseDrawCache
    {
        static Dictionary<string, string> _kept;
        static string _room = "", _file;
        static int _dirty, _saving;
        const long MaxBytes = 48L << 20;   // (chars kept in all: past it, nothing more is added)
        static long _chars;

        static bool Kept(string js) => js.StartsWith("__house.variant(", StringComparison.Ordinal) || js.StartsWith("__house.shell(", StringComparison.Ordinal)
            || js.StartsWith("__house.tex(", StringComparison.Ordinal) || js.StartsWith("__house.render(", StringComparison.Ordinal) || js.StartsWith("__house.vac(", StringComparison.Ordinal);

        static string _dir, _build;
        /// <summary>(The main thread, once) where the file is: the calls may come from another thread (a room drawn off the
        /// main thread, House/View/HouseRoomView).</summary>
        public static void Init() { _dir = Application.persistentDataPath; _build = Application.buildGUID; }

        static readonly object Gate = new object();
        static void Load()
        {
            lock (Gate) LoadHere();
        }
        static void LoadHere()
        {
            if (_kept != null) return;
            var kept = new Dictionary<string, string>();
            try
            {
                if (_dir == null) Init();
                _file = Path.Combine(_dir, "house-draw-" + _build + ".cache");
                foreach (var old in Directory.GetFiles(_dir, "house-draw-*.cache")) if (old != _file) File.Delete(old);
                if (!File.Exists(_file)) { _kept = kept; return; }
                using var r = new BinaryReader(File.OpenRead(_file));
                int n = r.ReadInt32();
                for (int i = 0; i < n; i++) { string k = r.ReadString(), v = r.ReadString(); kept[k] = v; _chars += k.Length + v.Length; }
            }
            catch (Exception e) { Debug.LogWarning("[HouseDrawCache] " + e.Message); kept.Clear(); _chars = 0; }
            _kept = kept;
        }

        /// <summary>The kept result of `js` (null when it isn't one kept); a geo call is noted (the room the next are in).</summary>
        public static bool TryGet(string js, out string result)
        {
            result = null;
            if (js == null) return false;
            if (js.StartsWith("String(__house.geo(", StringComparison.Ordinal)) { _room = js; return false; }
            if (!Kept(js)) return false;
            Load();
            lock (_kept) return _kept.TryGetValue(_room + "\n" + js, out result);
        }

        public static void Put(string js, string result)
        {
            if (js == null || result == null || !Kept(js) || _kept == null || _chars > MaxBytes) return;
            lock (_kept) _kept[_room + "\n" + js] = result;
            _chars += _room.Length + js.Length + result.Length;
            Save();
        }

        // written off the main thread, a copy of the table at the time; a save asked for while one runs runs again after it
        static void Save()
        {
            Interlocked.Exchange(ref _dirty, 1);
            if (Interlocked.CompareExchange(ref _saving, 1, 0) != 0) return;
            var file = _file;
            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    while (Interlocked.Exchange(ref _dirty, 0) == 1)
                    {
                        KeyValuePair<string, string>[] all;
                        lock (_kept) { all = new KeyValuePair<string, string>[_kept.Count]; ((ICollection<KeyValuePair<string, string>>)_kept).CopyTo(all, 0); }
                        var tmp = file + ".tmp";
                        using (var w = new BinaryWriter(File.Create(tmp))) { w.Write(all.Length); foreach (var kv in all) { w.Write(kv.Key); w.Write(kv.Value); } }
                        if (File.Exists(file)) File.Delete(file);
                        File.Move(tmp, file);
                    }
                }
                catch (Exception) { /* kept for this session anyway */ }
                finally { Interlocked.Exchange(ref _saving, 0); if (Volatile.Read(ref _dirty) == 1) Save(); }
            });
        }
    }
}
