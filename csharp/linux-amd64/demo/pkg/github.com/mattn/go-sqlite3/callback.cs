// Copyright (C) 2019 Yasuhiro Matsumoto <mattn.jp@gmail.com>.
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file.

namespace go.github.com.mattn.go_sqlite3;

// import _ "unsafe" (nothing to initialize)
using errors = errors_package;
using fmt = fmt_package;
using math = math_package;
using reflect = reflect_package;
using sync = sync_package;
using @unsafe = unsafe_package;
using C = sqlite3ꓸC_package;

partial class sqlite3_package {

internal static void callbackTrampoline(ж<Cꓸsqlite3_context> ctx, C.@int argc, ж<ж<Cꓸsqlite3_value>> argv) {
    var args = array<ж<Cꓸsqlite3_value>>.AliasPointer(argv, 268435455).slice(0, (nint)argc, (nint)argc);
    var fi = lookupHandle(C.sqlite3_user_data(ctx, ᴍwindow0: global::go.golib.GoCgoWindow.Variable))._<ж<functionInfo>>();
    fi.Call(ctx, args);
}

internal static void stepTrampoline(ж<Cꓸsqlite3_context> ctx, C.@int argc, ж<ж<Cꓸsqlite3_value>> argv) {
    var args = array<ж<Cꓸsqlite3_value>>.AliasPointer(argv, 268435455).slice(0, (nint)argc, (nint)argc);
    var ai = lookupHandle(C.sqlite3_user_data(ctx, ᴍwindow0: global::go.golib.GoCgoWindow.Variable))._<ж<aggInfo>>();
    ai.Step(ctx, args);
}

internal static void doneTrampoline(ж<Cꓸsqlite3_context> ctx) {
    var ai = lookupHandle(C.sqlite3_user_data(ctx, ᴍwindow0: global::go.golib.GoCgoWindow.Variable))._<ж<aggInfo>>();
    ai.Done(ctx);
}

internal static partial C.@int compareTrampoline(@unsafe.Pointer handlePtr, C.@int la, ж<C.@char> a, C.@int lb, ж<C.@char> b) {
    var cmp = lookupHandle(handlePtr)._ᶠ<Func<@string, @string, nint>>();
    return (C.@int)(int32)cmp(C.GoStringN(a, la), C.GoStringN(b, lb));
}

internal static partial C.@int commitHookTrampoline(@unsafe.Pointer handle) {
    var callback = lookupHandle(handle)._ᶠ<Func<nint>>();
    return (C.@int)(int32)callback();
}

internal static partial void rollbackHookTrampoline(@unsafe.Pointer handle) {
    var callback = lookupHandle(handle)._ᶠ<Action>();
    callback();
}

internal static partial void updateHookTrampoline(@unsafe.Pointer handle, C.@int op, ж<C.@char> db, ж<C.@char> table, int64 rowid) {
    var callback = lookupHandle(handle)._ᶠ<Action<nint, @string, @string, int64>>();
    callback((nint)op, C.GoString(db), C.GoString(table), rowid);
}

internal static partial C.@int authorizerTrampoline(@unsafe.Pointer handle, C.@int op, ж<C.@char> arg1, ж<C.@char> arg2, ж<C.@char> arg3) {
    var callback = lookupHandle(handle)._ᶠ<Func<nint, @string, @string, @string, nint>>();
    return (C.@int)(int32)callback((nint)op, C.GoString(arg1), C.GoString(arg2), C.GoString(arg3));
}

internal static partial void preUpdateHookTrampoline(@unsafe.Pointer handle, uintptr dbHandle, C.@int op, ж<C.@char> Ꮡdb, ж<C.@char> table, int64 oldrowid, int64 newrowid) {
    ref var db = ref Ꮡdb.DerefOrNull();

    var hval = lookupHandleVal(handle);
    var data = new SQLitePreUpdateData(
        Conn: hval.db,
        Op: (nint)op,
        DatabaseName: C.GoString(Ꮡdb),
        TableName: C.GoString(table),
        OldRowID: oldrowid,
        NewRowID: newrowid
    );
    var callback = hval.val._ᶠ<Action<SQLitePreUpdateData>>();
    callback(data);
}

partial struct handleVal {
    internal ж<SQLiteConn> db;
    internal any val;
}

internal static readonly ж<sync.Map> ᏑhandleVals = new StaticBox<sync.Map>(default(sync.Map));
internal static ref sync.Map handleVals => ref ((StaticBox<sync.Map>)ᏑhandleVals).ValueSlot;

internal static @unsafe.Pointer newHandle(ж<SQLiteConn> db, any v) {
    @unsafe.Pointer p = C.malloc((C.@ulong)1);
    if (p == nil) {
        throw panic("can't allocate 'cgo-pointer hack index pointer': ptr == nil");
    }
    ᏑhandleVals.Store(@unsafe.Pointer.OrTypedNil(p), new handleVal(db: db, val: v));
    return p;
}

internal static handleVal lookupHandleVal(@unsafe.Pointer handle) {
    var (v, ok) = ᏑhandleVals.Load(@unsafe.Pointer.OrTypedNil(handle));
    if (!ok) {
        return new handleVal();
    }
    return v._<handleVal>();
}

internal static any lookupHandle(@unsafe.Pointer handle) {
    return lookupHandleVal(handle).val;
}

internal static void deleteHandle(@unsafe.Pointer handle) {
    {
        var (_, ok) = ᏑhandleVals.LoadAndDelete(@unsafe.Pointer.OrTypedNil(handle)); if (ok) {
            C.free(handle);
        }
    }
}

internal static void deleteHandles(ж<SQLiteConn> Ꮡdb) {
    ref var db = ref Ꮡdb.DerefOrNull();

    ᏑhandleVals.Range([GoFunc("deleteHandles.func1")] (any handle, any val) => {
        if (val._<handleVal>().db == Ꮡdb) {
            {
                var (_, ok) = ᏑhandleVals.LoadAndDelete(handle); if (ok) {
                    C.free(handle._<@unsafe.Pointer>());
                }
            }
        }
        return true;
    });
}

partial struct callbackArgRaw /*global::go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.struct_sqlite3_value*/;

internal delegate (reflect.Value, error) callbackArgConverter(ж<Cꓸsqlite3_value> _);

partial struct callbackArgCast {
    internal callbackArgConverter f;
    internal reflect.Type typ;
}

internal static partial (reflect.Value, error) Run⁔(/*this*/ callbackArgCast c, ж<Cꓸsqlite3_value> v) {
    var (val, err) = c.f(v);
    if (err != nil) {
        return (new reflect.Value(), err);
    }
    if (!val.Type().ConvertibleTo(c.typ)) {
        return (new reflect.Value(), fmt.Errorf("cannot convert %s to %s"u8, val.Type(), c.typ));
    }
    return (val.Convert(c.typ), default);
}

internal static (reflect.Value, error) callbackArgInt64(ж<Cꓸsqlite3_value> v) {
    if (C.sqlite3_value_type(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable) != (int32)C.SQLITE_INTEGER) {
        return (new reflect.Value(), fmt.Errorf("argument must be an INTEGER"u8));
    }
    return (reflect.ValueOf((int64)C.sqlite3_value_int64(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable)), default);
}

internal static (reflect.Value, error) callbackArgBool(ж<Cꓸsqlite3_value> v) {
    if (C.sqlite3_value_type(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable) != (int32)C.SQLITE_INTEGER) {
        return (new reflect.Value(), fmt.Errorf("argument must be an INTEGER"u8));
    }
    var i = (int64)C.sqlite3_value_int64(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    var val = false;
    if (i != 0) {
        val = true;
    }
    return (reflect.ValueOf(val), default);
}

internal static (reflect.Value, error) callbackArgFloat64(ж<Cꓸsqlite3_value> v) {
    if (C.sqlite3_value_type(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable) != (int32)C.SQLITE_FLOAT) {
        return (new reflect.Value(), fmt.Errorf("argument must be a FLOAT"u8));
    }
    return (reflect.ValueOf((float64)C.sqlite3_value_double(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable)), default);
}

internal static (reflect.Value, error) callbackArgBytes(ж<Cꓸsqlite3_value> v) {
    switch (C.sqlite3_value_type(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable)) {
    case var ᴛ when ᴛ == (C.@int)(C.SQLITE_BLOB): {
        var l = C.sqlite3_value_bytes(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        @unsafe.Pointer p = C.sqlite3_value_blob(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        return (reflect.ValueOf(C.GoBytes(p, (C.@int)(l))), default);
    }
    case var ᴛ when ᴛ == (C.@int)(C.SQLITE_TEXT): {
        var l = C.sqlite3_value_bytes(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        @unsafe.Pointer c = @unsafe.Pointer.FromPinnedBox(C.sqlite3_value_text(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable));
        return (reflect.ValueOf(C.GoBytes(c, (C.@int)(l))), default);
    }
    default: {
        return (new reflect.Value(), fmt.Errorf("argument must be BLOB or TEXT"u8));
    }}

}

internal static (reflect.Value, error) callbackArgString(ж<Cꓸsqlite3_value> v) {
    switch (C.sqlite3_value_type(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable)) {
    case var ᴛ when ᴛ == (C.@int)(C.SQLITE_BLOB): {
        var p = @unsafe.Pointer.To<C.@char>(C.sqlite3_value_blob(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable));
        var l = C.sqlite3_value_bytes(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        return (reflect.ValueOf(C.GoStringN(p, l)), default);
    }
    case var ᴛ when ᴛ == (C.@int)(C.SQLITE_TEXT): {
        var c = C.sqlite3_value_text(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable).Reinterpret<C.uchar, C.@char>();
        var l = C.sqlite3_value_bytes(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        return (reflect.ValueOf(C.GoStringN(c, l)), default);
    }
    default: {
        return (new reflect.Value(), fmt.Errorf("argument must be BLOB or TEXT"u8));
    }}

}

internal static (reflect.Value, error) callbackArgGeneric(ж<Cꓸsqlite3_value> v) {
    switch (C.sqlite3_value_type(v, ᴍwindow0: global::go.golib.GoCgoWindow.Variable)) {
    case var ᴛ when ᴛ == (C.@int)(C.SQLITE_INTEGER): {
        return callbackArgInt64(v);
    }
    case var ᴛ when ᴛ == (C.@int)(C.SQLITE_FLOAT): {
        return callbackArgFloat64(v);
    }
    case var ᴛ when ᴛ == (C.@int)(C.SQLITE_TEXT): {
        return callbackArgString(v);
    }
    case var ᴛ when ᴛ == (C.@int)(C.SQLITE_BLOB): {
        return callbackArgBytes(v);
    }
    case var ᴛ when ᴛ == (C.@int)(C.SQLITE_NULL): {
        slice<byte> ret = default;
        return (reflect.ValueOf(ret), default);
    }
    default: {
        throw panic("unreachable");
        break;
    }}

}

internal static callbackArgConverter callbackArgConvert(callbackArgConverter conv, reflect.Type typ, reflect.Type canonical) {
    if (AreEqual(typ, canonical)) {
        return conv;
    }
    var recvʗ1 = new callbackArgCast(conv, typ);
    return [GoWrapper("callbackArgCast.Run-fm")] (ж<Cꓸsqlite3_value> p1) => recvʗ1.Run(p1);
}

internal static (callbackArgConverter, error) callbackArg(reflect.Type typ) {
    switch (typ.Kind()) {
    case var ᴛ when ᴛ == reflect.Interface: {
        if (typ.NumMethod() != 0) {
            return (default, errors.New("the only supported interface type is any"));
        }
        return (callbackArgGeneric, default);
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (typ.Elem().Kind() != reflect.Uint8) {
            return (default, errors.New("the only supported slice type is []byte"));
        }
        return (callbackArgConvert(new callbackArgConverter(callbackArgBytes), typ, reflect.TypeOf(slice<byte>(default))), default);
    }
    case var ᴛ when ᴛ == reflect.String: {
        return (callbackArgConvert(new callbackArgConverter(callbackArgString), typ, reflect.TypeOf("")), default);
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        return (callbackArgConvert(new callbackArgConverter(callbackArgBool), typ, reflect.TypeOf(false)), default);
    }
    case var ᴛ when ᴛ == reflect.Int64: {
        return (callbackArgConvert(new callbackArgConverter(callbackArgInt64), typ, reflect.TypeOf((int64)0)), default);
    }
    case var ᴛ when ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Int || ᴛ == reflect.Uint: {
        var c = new callbackArgCast(new callbackArgConverter(callbackArgInt64), typ);
        var cʗ1 = c;
        return ([GoWrapper("callbackArgCast.Run-fm")] (ж<Cꓸsqlite3_value> p1) => cʗ1.Run(p1), default);
    }
    case var ᴛ when ᴛ == reflect.Float64: {
        return (callbackArgConvert(new callbackArgConverter(callbackArgFloat64), typ, reflect.TypeOf((float64)0D)), default);
    }
    case var ᴛ when ᴛ == reflect.Float32: {
        var c = new callbackArgCast(new callbackArgConverter(callbackArgFloat64), typ);
        var cʗ2 = c;
        return ([GoWrapper("callbackArgCast.Run-fm")] (ж<Cꓸsqlite3_value> p1) => cʗ2.Run(p1), default);
    }
    default: {
        return (default, fmt.Errorf("don't know how to convert to %s"u8, typ));
    }}

}

internal static (slice<reflect.Value>, error) callbackConvertArgs(slice<ж<Cꓸsqlite3_value>> argv, slice<callbackArgConverter> converters, callbackArgConverter variadic) {
    slice<reflect.Value> args = default;

    if (len(argv) < len(converters)) {
        return (default, fmt.Errorf("function requires at least %d arguments"u8, len(converters)));
    }

    foreach (var (i, arg) in range(argv.slice(0, len(converters)))) {
        var (v, err) = converters[i](arg);
        if (err != nil) {
            return (default, err);
        }
        args = append(args, v);
    }

    if (variadic != nil) {
        foreach (var (_, arg) in range(argv.slice(len(converters)))) {
            var (v, err) = variadic(arg);
            if (err != nil) {
                return (default, err);
            }
            args = append(args, v);
        }
    }
    return (args, default);
}

internal delegate error callbackRetConverter(ж<Cꓸsqlite3_context> _Δp0, reflect.Value _Δp1);

internal static error callbackRetInteger(ж<Cꓸsqlite3_context> ctx, reflect.Value v) {
    switch (v.Type().Kind()) {
    case var ᴛ when ᴛ == reflect.Int64: {
        break;
    }
    case var ᴛ when ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Int || ᴛ == reflect.Uint: {
        var evalᴛ1 = reflect.TypeOf((int64)0);
        v = v.Convert(evalᴛ1);
        break;
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        if (v.Bool()) {
            v = reflect.ValueOf((int64)1);
        } else {
            v = reflect.ValueOf((int64)0);
        }
        break;
    }
    default: {
        return fmt.Errorf("cannot convert %s to INTEGER"u8, v.Type());
    }}

    C.sqlite3_result_int64(ctx, (Cꓸsqlite3_int64)(((Cꓸsqlite3_int64)v.Int())), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    return default;
}

internal static error callbackRetFloat(ж<Cꓸsqlite3_context> ctx, reflect.Value v) {
    switch (v.Type().Kind()) {
    case var ᴛ when ᴛ == reflect.Float64: {
        break;
    }
    case var ᴛ when ᴛ == reflect.Float32: {
        var evalᴛ1 = reflect.TypeOf((float64)0D);
        v = v.Convert(evalᴛ1);
        break;
    }
    default: {
        return fmt.Errorf("cannot convert %s to FLOAT"u8, v.Type());
    }}

    C.sqlite3_result_double(ctx, (C.@double)(((C.@double)v.Float())), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    return default;
}

internal static error callbackRetBlob(ж<Cꓸsqlite3_context> ctx, reflect.Value v) {
    if (v.Type().Kind() != reflect.Slice || v.Type().Elem().Kind() != reflect.Uint8) {
        return fmt.Errorf("cannot convert %s to BLOB"u8, v.Type());
    }
    ref var bs = ref heap<slice<byte>>(v.Bytes(), out var Ꮡbs);
    if (len(bs) == 0) {
        C.sqlite3_result_null(ctx, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    } else {
        if (i64 && len(bs) > math.MaxInt32) {
            C.sqlite3_result_error_toobig(ctx, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
            return default;
        }
        C._sqlite3_result_blob(ctx, @unsafe.Pointer.FromPinnedBox(Ꮡ((Ꮡbs.ValueSlot), 0)), (C.@int)(((C.@int)(int32)len(bs))), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
    return default;
}

internal static error callbackRetText(ж<Cꓸsqlite3_context> ctx, reflect.Value v) {
    if (v.Type().Kind() != reflect.String) {
        return fmt.Errorf("cannot convert %s to TEXT"u8, v.Type());
    }
    @string s = v.String();
    if (i64 && len(s) > math.MaxInt32) {
        C.sqlite3_result_error_toobig(ctx, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        return default;
    }
    var cstr = C.CString(s);
    C._sqlite3_result_text(ctx, cstr, (C.@int)(((C.@int)(int32)len(s))), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    return default;
}

internal static error callbackRetNil(ж<Cꓸsqlite3_context> ctx, reflect.Value v) {
    return default;
}

internal static error callbackRetGeneric(ж<Cꓸsqlite3_context> ctx, reflect.Value v) {
    if (v.IsNil()) {
        C.sqlite3_result_null(ctx, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        return default;
    }

    var (cb, err) = callbackRet(v.Elem().Type());
    if (err != nil) {
        return err;
    }

    return cb(ctx, v.Elem());
}

internal static (callbackRetConverter, error) callbackRet(reflect.Type typ) {
    var exprᴛ1 = typ.Kind();
    var matchᴛ1 = false;
    if (exprᴛ1 == reflect.Interface) { matchᴛ1 = true;
        var errorInterface = reflect.TypeOf((ж<error>)nil).Elem();
        if (typ.Implements(errorInterface)) {
            return (callbackRetNil, default);
        }

        if (typ.NumMethod() == 0) {
            return (callbackRetGeneric, default);
        }
        fallthrough = true;
    }
    if (fallthrough || !matchᴛ1 && exprᴛ1 == reflect.Slice) { matchᴛ1 = true;
        if (typ.Elem().Kind() != reflect.Uint8) {
            return (default, errors.New("the only supported slice type is []byte"));
        }
        return (callbackRetBlob, default);
    }
    if (exprᴛ1 == reflect.String) { matchᴛ1 = true;
        return (callbackRetText, default);
    }
    if (exprᴛ1 == reflect.Bool || exprᴛ1 == reflect.Int8 || exprᴛ1 == reflect.Int16 || exprᴛ1 == reflect.Int32 || exprᴛ1 == reflect.Int64 || exprᴛ1 == reflect.Uint8 || exprᴛ1 == reflect.Uint16 || exprᴛ1 == reflect.Uint32 || exprᴛ1 == reflect.Uint64 || exprᴛ1 == reflect.Int || exprᴛ1 == reflect.Uint) { matchᴛ1 = true;
        return (callbackRetInteger, default);
    }
    if (exprᴛ1 == reflect.Float32 || exprᴛ1 == reflect.Float64) {
        return (callbackRetFloat, default);
    }
    if (!matchᴛ1) { /* default: */
        return (default, fmt.Errorf("don't know how to convert to %s"u8, typ));
    }
    return default;

}

internal static void callbackError(ж<Cꓸsqlite3_context> ctx, error err) { GoFrame ᒐ = default; try {
    var cstr = C.CString(err.Error());
    defer(C.free, @unsafe.Pointer.FromPinnedBox(cstr), ref ᒐ);
    C.sqlite3_result_error(ctx, cstr, (C.@int)(((C.@int)(-1))), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static callbackArgConverter callbackSyntheticForTests(reflect.Value v, error err) {
    var vʗ1 = v;
    return [GoFunc("callbackSyntheticForTests.func1")] (ж<Cꓸsqlite3_value> _) => (vʗ1, err);
}

} // end sqlite3_package
