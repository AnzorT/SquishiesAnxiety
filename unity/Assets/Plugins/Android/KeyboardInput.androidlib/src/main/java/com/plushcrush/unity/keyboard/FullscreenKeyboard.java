// Typing with the phone's own keyboard in its fullscreen landscape mode (2026-12-10, the user: "I want typing to use
// Android's fullscreen landscape keyboard (extract mode) - do NOT add portrait rotation"). App/TextEntry.cs opens it for
// the sign-in fields and Settings' (the name, the feedback box).
//
// A native single-line EditText over the game (IME action Done; no IME_FLAG_NO_EXTRACT_UI, no IME_FLAG_NO_FULLSCREEN):
// in landscape the keyboard puts it in its own fullscreen editor (extract mode) with a Done key. If the keyboard keeps
// to the bottom instead (some keyboards, a floating one), the field shows at the top of a dimmed screen. Either way the
// game underneath gets no touches and doesn't redraw its field. Done, the Enter key, a tap on the dimmed screen, Back
// (the editor's own back callback over the game's, so Back doesn't also close what's under it, the feedback box), or the
// keyboard closing any other way (its hide button) ends it with the text as typed; the game reads it once (poll).
// The window doesn't resize for the keyboard while it's open (adjustNothing: the game's screen keeps its size).
package com.plushcrush.unity.keyboard;

import android.app.Activity;
import android.graphics.Color;
import android.graphics.drawable.GradientDrawable;
import android.os.Build;
import android.os.Handler;
import android.os.Looper;
import android.text.InputFilter;
import android.text.InputType;
import android.util.TypedValue;
import android.view.Gravity;
import android.view.KeyEvent;
import android.view.View;
import android.view.ViewGroup;
import android.view.WindowInsets;
import android.view.WindowManager;
import android.view.inputmethod.EditorInfo;
import android.view.inputmethod.InputMethodManager;
import android.widget.EditText;
import android.widget.FrameLayout;

public final class FullscreenKeyboard {
    public static final int TEXT = 0, EMAIL = 1, NUMBER = 2, PASSWORD = 3;

    // (UI thread only, but for the result, which the game's thread reads)
    private static FrameLayout overlay;
    private static EditText edit;
    private static View focusWas;
    private static int softWas, session, open;
    private static boolean seenIme;
    private static final Handler ui = new Handler(Looper.getMainLooper());
    private static final Object lock = new Object();
    private static int doneSession;
    private static String doneText;

    private FullscreenKeyboard() {}

    /** Opens the editor with `text` (on the UI thread): its session's number, for poll and close. */
    public static int open(final Activity a, final String text, final int kind, final int maxLength, final String hint) {
        final int s;
        synchronized (lock) { s = ++session; }
        a.runOnUiThread(new Runnable() { @Override public void run() { show(a, s, text, kind, maxLength, hint); } });
        return s;
    }

    /** The text the player finished with, once (null while they're typing, or for an older session). */
    public static String poll(int s) {
        synchronized (lock) {
            if (doneSession != s || doneText == null) return null;
            String t = doneText;
            doneText = null;
            return t;
        }
    }

    /** Closes the editor without a result (the game left the field). */
    public static void close(final Activity a, final int s) {
        a.runOnUiThread(new Runnable() { @Override public void run() { if (open == s) finish(a, false); } });
    }

    private static void show(final Activity a, final int s, String text, int kind, int maxLength, String hint) {
        if (overlay != null) finish(a, false);
        synchronized (lock) { if (s != session) return; }
        float dp = a.getResources().getDisplayMetrics().density;

        final FrameLayout root = new FrameLayout(a);
        root.setBackgroundColor(Color.argb(200, 26, 14, 5));
        root.setClickable(true);
        root.setFocusable(false);
        root.setOnClickListener(new View.OnClickListener() { @Override public void onClick(View v) { finish(a, true); } });

        final EditText e = new EditText(a) {
            @Override public boolean onKeyPreIme(int keyCode, KeyEvent ev) {
                // Back's both halves are the editor's: the game takes Back as it goes down (Input.GetKeyDown(Escape)),
                // so a Back that only closed the keyboard closed the feedback box under it too
                if (keyCode == KeyEvent.KEYCODE_BACK) { if (ev.getAction() == KeyEvent.ACTION_UP) finish(a, true); return true; }
                return super.onKeyPreIme(keyCode, ev);
            }
        };
        int type;
        switch (kind) {
            case EMAIL: type = InputType.TYPE_CLASS_TEXT | InputType.TYPE_TEXT_VARIATION_EMAIL_ADDRESS; break;
            case NUMBER: type = InputType.TYPE_CLASS_NUMBER; break;
            case PASSWORD: type = InputType.TYPE_CLASS_TEXT | InputType.TYPE_TEXT_VARIATION_PASSWORD; break;
            // (autocorrect off, as the app's fields have it)
            default: type = InputType.TYPE_CLASS_TEXT | InputType.TYPE_TEXT_FLAG_NO_SUGGESTIONS; break;
        }
        e.setSingleLine(true);
        e.setInputType(type);   // (no TYPE_TEXT_FLAG_MULTI_LINE: one line)
        e.setImeOptions(EditorInfo.IME_ACTION_DONE);   // (no flag that turns the fullscreen editor off)
        if (maxLength > 0) e.setFilters(new InputFilter[] { new InputFilter.LengthFilter(maxLength) });
        e.setHint(hint == null ? "" : hint);
        String t = text == null ? "" : text;
        if (maxLength > 0 && t.length() > maxLength) t = t.substring(0, maxLength);
        e.setText(t);
        e.setSelection(t.length());
        e.setTextSize(TypedValue.COMPLEX_UNIT_SP, 20);
        e.setTextColor(Color.rgb(74, 31, 4));
        e.setHintTextColor(Color.rgb(170, 130, 95));
        int p = (int) (14 * dp);
        e.setPadding(p, (int) (10 * dp), p, (int) (10 * dp));
        GradientDrawable bg = new GradientDrawable();
        bg.setColor(Color.rgb(255, 248, 232));
        bg.setCornerRadius(14 * dp);
        bg.setStroke((int) (2.5f * dp), Color.rgb(91, 52, 24));
        e.setBackground(bg);
        e.setOnEditorActionListener((v, actionId, ev) -> {
            boolean enter = ev != null && ev.getKeyCode() == KeyEvent.KEYCODE_ENTER && ev.getAction() == KeyEvent.ACTION_DOWN;
            if (actionId == EditorInfo.IME_ACTION_DONE || enter) { finish(a, true); return true; }
            return false;
        });
        FrameLayout.LayoutParams lp = new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.WRAP_CONTENT, Gravity.TOP | Gravity.CENTER_HORIZONTAL);
        int m = (int) (16 * dp);
        lp.setMargins(m * 4, m, m * 4, m);
        root.addView(e, lp);

        focusWas = a.getCurrentFocus();
        softWas = a.getWindow().getAttributes().softInputMode;
        a.getWindow().setSoftInputMode((softWas & ~WindowManager.LayoutParams.SOFT_INPUT_MASK_ADJUST) | WindowManager.LayoutParams.SOFT_INPUT_ADJUST_NOTHING);
        a.addContentView(root, new ViewGroup.LayoutParams(ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.MATCH_PARENT));
        overlay = root; edit = e; open = s; seenIme = false;
        // Back (the app takes it through OnBackInvokedCallback, enableOnBackInvokedCallback: it never comes to the
        // field as a key on Android 13+): the editor's, over the game's, while it's open
        if (Build.VERSION.SDK_INT >= 33) Back33.on(a);
        e.requestFocus();
        // (once it's attached: before that the keyboard has no window to show for)
        e.post(new Runnable() { @Override public void run() { if (edit == e) Imm(a).showSoftInput(e, InputMethodManager.SHOW_IMPLICIT); } });
        watch(a, e);
    }

    // The keyboard closed without Done (the back gesture, Android 13+, doesn't come to onKeyPreIme): ends it as Done.
    private static void watch(final Activity a, final EditText e) {
        if (Build.VERSION.SDK_INT < 30) return;
        ui.postDelayed(new Runnable() {
            @Override public void run() {
                if (edit != e) return;
                WindowInsets wi = e.getRootWindowInsets();
                boolean vis = wi != null && wi.isVisible(WindowInsets.Type.ime());
                if (vis) seenIme = true;
                else if (seenIme) { finish(a, true); return; }
                ui.postDelayed(this, 250);
            }
        }, 250);
    }

    // (its own class: OnBackInvokedCallback is Android 13's)
    private static final class Back33 {
        private static android.window.OnBackInvokedCallback cb;
        static void on(final Activity a) {
            off(a);
            cb = new android.window.OnBackInvokedCallback() { @Override public void onBackInvoked() { finish(a, true); } };
            a.getOnBackInvokedDispatcher().registerOnBackInvokedCallback(android.window.OnBackInvokedDispatcher.PRIORITY_OVERLAY, cb);
        }
        static void off(Activity a) {
            if (cb == null) return;
            a.getOnBackInvokedDispatcher().unregisterOnBackInvokedCallback(cb);
            cb = null;
        }
    }

    private static InputMethodManager Imm(Activity a) { return (InputMethodManager) a.getSystemService(Activity.INPUT_METHOD_SERVICE); }

    private static void finish(Activity a, boolean report) {
        if (overlay == null) return;
        FrameLayout root = overlay; EditText e = edit; int s = open;
        overlay = null; edit = null; open = 0;
        String t = e.getText().toString();
        Imm(a).hideSoftInputFromWindow(e.getWindowToken(), 0);
        e.clearFocus();
        ViewGroup parent = (ViewGroup) root.getParent();
        if (parent != null) parent.removeView(root);
        a.getWindow().setSoftInputMode(softWas);
        if (Build.VERSION.SDK_INT >= 33) Back33.off(a);
        if (focusWas != null) focusWas.requestFocus();
        focusWas = null;
        if (report) synchronized (lock) { doneSession = s; doneText = t; }
    }
}
