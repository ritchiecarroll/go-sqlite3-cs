namespace go.github.com.mattn.go_sqlite3;

// import _ "unsafe" (nothing to initialize)
using fmt = fmt_package;
using math = math_package;
using @unsafe = unsafe_package;
using C = sqlite3ꓸC_package;

partial class sqlite3_package {

internal static (slice<byte>, error) Serialize⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string schema) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    if (schema == ""u8) {
        schema = "main";
    }
    ж<C.@char> zSchema = default;
    zSchema = C.CString(schema);
    defer(C.free, @unsafe.Pointer.FromPinnedBox(zSchema), ref ᒐ);

    ref var sz = ref heap(new Cꓸsqlite3_int64(), out var Ꮡsz);
    var ptr = C.sqlite3_serialize(c.db, zSchema, Ꮡsz, (C.@uint)(0), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (ptr == nil) {
        return (default, fmt.Errorf("serialize failed"u8));
    }
    defer(C.sqlite3_free, @unsafe.Pointer.FromPinnedBox(ptr), ref ᒐ);

    if (sz > ((C.longlong)math.MaxInt)) {
        return (default, fmt.Errorf("serialized database is too large (%d bytes)"u8, sz));
    }

    var res = new slice<byte>((nint)sz);
    copy(res, @unsafe.Slice(ptr.Reinterpret<C.uchar, byte>(), (nint)sz));
    return (res, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error Deserialize⁔(/*this*/ ж<SQLiteConn> Ꮡc, slice<byte> b, @string schema) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    if (schema == ""u8) {
        schema = "main";
    }
    ж<C.@char> zSchema = default;
    zSchema = C.CString(schema);
    defer(C.free, @unsafe.Pointer.FromPinnedBox(zSchema), ref ᒐ);

    var tmpBuf = @unsafe.Pointer.To<C.uchar>(C.sqlite3_malloc64((Cꓸsqlite3_uint64)(uint64)len(b)));
    if (tmpBuf == nil && len(b) > 0) {
        return fmt.Errorf("deserialize failed: out of memory"u8);
    }
    copy(@unsafe.Slice(tmpBuf.Reinterpret<C.uchar, byte>(), len(b)), b);

    var rc = C.sqlite3_deserialize(c.db, zSchema, tmpBuf, (Cꓸsqlite3_int64)(((Cꓸsqlite3_int64)(int64)len(b))), (Cꓸsqlite3_int64)(((Cꓸsqlite3_int64)(int64)len(b))), (C.@uint)(C.SQLITE_DESERIALIZE_FREEONCLOSE), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rc != (int32)C.SQLITE_OK) {
        return fmt.Errorf("deserialize failed with return %v"u8, rc);
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end sqlite3_package
