// Copyright (C) 2019 Yasuhiro Matsumoto <mattn.jp@gmail.com>.
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file.

namespace go.github.com.mattn.go_sqlite3;

// import _ "unsafe" (nothing to initialize)
using errors = errors_package;
using @unsafe = unsafe_package;
using C = sqlite3ꓸC_package;

partial class sqlite3_package {

internal static error loadExtensions⁔(/*this*/ ж<SQLiteConn> Ꮡc, slice<@string> extensions) {
    ref var c = ref Ꮡc.DerefOrNull();

    var rv = C.sqlite3_enable_load_extension(c.db, (C.@int)(1), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_OK) {
        return errors.New(C.GoString(C.sqlite3_errmsg(c.db, ᴍwindow0: global::go.golib.GoCgoWindow.Variable)));
    }

    foreach (var (_, extension) in range(extensions)) {
        {
            var err = Ꮡc.loadExtension(extension, nil); if (err != nil) {
                C.sqlite3_enable_load_extension(c.db, (C.@int)(0), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
                return err;
            }
        }
    }

    rv = C.sqlite3_enable_load_extension(c.db, (C.@int)(0), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_OK) {
        return errors.New(C.GoString(C.sqlite3_errmsg(c.db, ᴍwindow0: global::go.golib.GoCgoWindow.Variable)));
    }

    return default;
}

internal static error LoadExtension⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string lib, @string entryʗp) {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var entry = ref heap(entryʗp, out var Ꮡentry);

    var rv = C.sqlite3_enable_load_extension(c.db, (C.@int)(1), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_OK) {
        return errors.New(C.GoString(C.sqlite3_errmsg(c.db, ᴍwindow0: global::go.golib.GoCgoWindow.Variable)));
    }

    {
        var err = Ꮡc.loadExtension(lib, Ꮡentry); if (err != nil) {
            C.sqlite3_enable_load_extension(c.db, (C.@int)(0), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
            return err;
        }
    }

    rv = C.sqlite3_enable_load_extension(c.db, (C.@int)(0), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_OK) {
        return errors.New(C.GoString(C.sqlite3_errmsg(c.db, ᴍwindow0: global::go.golib.GoCgoWindow.Variable)));
    }

    return default;
}

internal static error loadExtension⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string lib, ж<@string> Ꮡentry) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var entry = ref Ꮡentry.DerefOrNull();

    var clib = C.CString(lib);
    defer(C.free, @unsafe.Pointer.FromPinnedBox(clib), ref ᒐ);

    ж<C.@char> centry = default;
    if (Ꮡentry != nil) {
        centry = C.CString(entry);
        defer(C.free, @unsafe.Pointer.FromPinnedBox(centry), ref ᒐ);
    }

    ref var errMsg = ref heap<ж<C.@char>>(out var ᏑerrMsg);
    var rv = C.sqlite3_load_extension(c.db, clib, centry, ᏑerrMsg, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_OK) {
        var err = errors.New(C.GoString(errMsg));
        C.sqlite3_free(@unsafe.Pointer.FromPinnedBox(errMsg));
        return err;
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end sqlite3_package
