// Typing into a field drawn by the Unity code (no uGUI). On Android the phone's own keyboard in its fullscreen landscape
// mode (2026-12-10, the user: "I want typing to use Android's fullscreen landscape keyboard (extract mode) - do NOT add
// portrait rotation"): Plugins/Android/KeyboardInput.androidlib's FullscreenKeyboard, a native single-line editor with
// a Done key that covers the screen while it's open. Meanwhile the field on screen isn't drawn again or updated
// (Covered: no caret, no text); the text comes back once, on Done (or Back), into the field. On other phones the system
// keyboard (TouchScreenKeyboard, its own input line hidden so the field on screen shows the text); in the editor and on
// desktop the keyboard (Input.inputString; Backspace, Enter / Escape to leave the field, Tab to the next one, Ctrl / Cmd+V
// to paste). The field draws its text and caret itself (AuthArt.Input).
//
// Limits: the caret is always at the end (no moving it, no selection, no copy); on desktop an IME's composition isn't
// shown until it's committed; Android's suggestions bar follows the keyboard type (email / number pad / text), with
// autocorrect off as the app's fields have it.
using System;
using UnityEngine;

namespace SquishSquad.App
{
    public sealed class TextEntry
    {
        public enum Kind { Text, Email, Number, Password }

        public string Field { get; private set; }
        public float LastChange { get; private set; }   // Time.unscaledTime of the last edit or focus (the caret's blink restarts)
        /// <summary>Set when the player pressed Tab: the screen moves on to its next field.</summary>
        public bool TabPressed { get; private set; }
        TouchScreenKeyboard _kb;
        int _max;
        // the phone's fullscreen editor's session (0: none open)
        int _native;
        /// <summary>The phone's own editor covers the screen (Android): the field isn't drawn again or updated until it closes.</summary>
        public bool Covered => _native != 0;

        static bool UseSystemKeyboard => TouchScreenKeyboard.isSupported && Application.isMobilePlatform;

        public void Focus(string field, string text, Kind kind, int maxLength, string placeholder)
        {
            if (Field == field && (_native != 0 || _kb == null || _kb.active)) return;
            if (_native != 0) Blur();
            Field = field;
            _max = maxLength;
            LastChange = Time.unscaledTime;
            if (Application.platform == RuntimePlatform.Android && (_native = Fullscreen.Open(text ?? "", kind, maxLength, placeholder)) != 0) return;
            if (UseSystemKeyboard)
            {
                TouchScreenKeyboard.hideInput = true;
                var type = kind == Kind.Email ? TouchScreenKeyboardType.EmailAddress : kind == Kind.Number ? TouchScreenKeyboardType.NumberPad : TouchScreenKeyboardType.Default;
                _kb = TouchScreenKeyboard.Open(text ?? "", type, false, false, kind == Kind.Password, false, placeholder, maxLength > 0 ? maxLength : 0);
            }
        }

        public void Blur()
        {
            Field = null;
            if (_native != 0) { Fullscreen.Close(_native); _native = 0; }
            if (_kb != null) { _kb.active = false; _kb = null; }
        }

        /// <summary>The field's text after this frame's typing (the same string when nothing was typed).</summary>
        public string Poll(string text)
        {
            TabPressed = false;
            if (Field == null) return text;
            text ??= "";
            string was = text;
            if (_native != 0)
            {
                // (nothing until it closes: then its text, once, and the field is left)
                var done = Fullscreen.Poll(_native, was);
                if (done == null) return was;
                _native = 0; Blur();
                text = Clip(done);
                if (text != was) LastChange = Time.unscaledTime;
                return text;
            }
            if (_kb != null)
            {
                if (_kb.status != TouchScreenKeyboard.Status.Visible) { var t = _kb.text; Blur(); return Clip(t ?? text); }
                text = _kb.text ?? text;
            }
            else
            {
                foreach (char c in Input.inputString)
                {
                    if (c == '\b') { if (text.Length > 0) text = text.Substring(0, text.Length - 1); }
                    else if (c == '\n' || c == '\r') { Blur(); break; }
                    else if (c == '\t') { TabPressed = true; }
                    else if (!char.IsControl(c)) text += c;
                }
                if (Input.GetKeyDown(KeyCode.Escape)) Blur();
                if (Input.GetKeyDown(KeyCode.Tab)) TabPressed = true;
                bool cmd = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl) || Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.RightCommand);
                if (cmd && Input.GetKeyDown(KeyCode.V)) text += (GUIUtility.systemCopyBuffer ?? "").Replace("\n", " ").Replace("\r", "");
            }
            text = Clip(text);
            if (text != was) LastChange = Time.unscaledTime;
            return text;
        }

        string Clip(string t) => _max > 0 && t.Length > _max ? t.Substring(0, _max) : t;

        /// <summary>The caret's blink: on for 500 ms, off for 500 ms, from the last edit.</summary>
        public bool CaretOn => Field != null && _native == 0 && (Time.unscaledTime - LastChange) % 1f < 0.5f;

        // Plugins/Android/KeyboardInput.androidlib: com.plushcrush.unity.keyboard.FullscreenKeyboard
        static class Fullscreen
        {
            static AndroidJavaClass _cls;
            static AndroidJavaObject _activity;

            static AndroidJavaClass Cls()
            {
                if (_cls != null) return _cls;
                _cls = new AndroidJavaClass("com.plushcrush.unity.keyboard.FullscreenKeyboard");
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                _activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                return _cls;
            }

            /// <summary>The editor opened: its session (0: it couldn't, the system keyboard instead).</summary>
            public static int Open(string text, Kind kind, int max, string hint)
            {
                try
                {
                    int k = kind == Kind.Email ? 1 : kind == Kind.Number ? 2 : kind == Kind.Password ? 3 : 0;
                    var c = Cls();
                    return _activity == null ? 0 : c.CallStatic<int>("open", _activity, text, k, max > 0 ? max : 0, hint ?? "");
                }
                catch (Exception e) { Debug.LogWarning("[TextEntry] fullscreen keyboard: " + e.Message); return 0; }
            }

            /// <summary>The text it closed with (null: still open; `failed` if it can't be asked).</summary>
            public static string Poll(int session, string failed)
            {
                try { return Cls().CallStatic<string>("poll", session); }
                catch (Exception e) { Debug.LogWarning("[TextEntry] poll: " + e.Message); return failed; }
            }

            public static void Close(int session)
            {
                try { if (_activity != null) Cls().CallStatic("close", _activity, session); }
                catch (Exception e) { Debug.LogWarning("[TextEntry] close: " + e.Message); }
            }
        }
    }
}
