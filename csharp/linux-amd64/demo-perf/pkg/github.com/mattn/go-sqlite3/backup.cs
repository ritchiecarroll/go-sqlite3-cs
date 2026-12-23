// Copyright (C) 2019 Yasuhiro Matsumoto <mattn.jp@gmail.com>.
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file.

namespace go.github.com.mattn.go_sqlite3;

// import _ "unsafe" (nothing to initialize)
using runtime = runtime_package;
using @unsafe = unsafe_package;
using C = sqlite3ꓸC_package;

partial class sqlite3_package {

partial struct SQLiteBackup {
    internal ж<Cꓸsqlite3_backup> b;
}

internal static (ж<SQLiteBackup>, error) Backup⁔(/*this*/ ж<SQLiteConn> ᏑdestConn, @string dest, ж<SQLiteConn> ᏑsrcConn, @string src) { GoFrame ᒐ = default; try {
    ref var destConn = ref ᏑdestConn.DerefOrNull();
    ref var srcConn = ref ᏑsrcConn.DerefOrNull();

    var destptr = C.CString(dest);
    defer(C.free, @unsafe.Pointer.FromPinnedBox(destptr), ref ᒐ);
    var srcptr = C.CString(src);
    defer(C.free, @unsafe.Pointer.FromPinnedBox(srcptr), ref ᒐ);

    {
        var b = C.sqlite3_backup_init(destConn.db, destptr, srcConn.db, srcptr, ᴍwindow0: global::go.golib.GoCgoWindow.Variable, ᴍwindow2: global::go.golib.GoCgoWindow.Variable); if (b != nil) {
            var bb = Ꮡ(new SQLiteBackup(b: b));
            runtime.SetFinalizer(bb.OrTypedNil(), ((Func<ж<SQLiteBackup>, error>)(sqlite3_package.Finish⁔)));
            return (bb, default);
        }
    }
    return (default, destConn.lastError());
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (bool, error) Step⁔(/*this*/ ж<SQLiteBackup> Ꮡb, nint p) {
    ref var b = ref Ꮡb.DerefOrNull();

    var ret = C.sqlite3_backup_step(b.b, (C.@int)(((C.@int)(int32)p)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (ret == (int32)C.SQLITE_DONE) {
        return (true, default);
    } else if (ret != 0 && ret != (int32)C.SQLITE_LOCKED && ret != (int32)C.SQLITE_BUSY) {
        return (false, new Error(Code: ((ErrNo)(nint)ret)));
    }
    return (false, default);
}

internal static nint Remaining⁔(/*this*/ ж<SQLiteBackup> Ꮡb) {
    ref var b = ref Ꮡb.DerefOrNull();

    return (nint)C.sqlite3_backup_remaining(b.b, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
}

internal static nint PageCount⁔(/*this*/ ж<SQLiteBackup> Ꮡb) {
    ref var b = ref Ꮡb.DerefOrNull();

    return (nint)C.sqlite3_backup_pagecount(b.b, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
}

internal static error Finish⁔(/*this*/ ж<SQLiteBackup> Ꮡb) {
    return Ꮡb.Close();
}

internal static error Close⁔(/*this*/ ж<SQLiteBackup> Ꮡb) {
    ref var b = ref Ꮡb.DerefOrNull();

    var ret = C.sqlite3_backup_finish(b.b, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);

    b.b = default;
    runtime.SetFinalizer(Ꮡb.OrTypedNil(), default);

    if (ret != 0) {
        return new Error(Code: ((ErrNo)(nint)ret));
    }
    return default;
}

} // end sqlite3_package
