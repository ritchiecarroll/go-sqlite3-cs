// Copyright (C) 2019 Yasuhiro Matsumoto <mattn.jp@gmail.com>.
// Copyright (C) 2018 G.J.R. Timmer <gjr.timmer@gmail.com>.
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file.

namespace go.github.com.mattn.go_sqlite3;

// import _ "unsafe" (nothing to initialize)
using context = context_package;
using sql = database.sql_package;
using driver = database.sql.driver_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using math = math_package;
using url = net.url_package;
using reflect = reflect_package;
using runtime = runtime_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;
using syscall = syscall_package;
using time = time_package;
using @unsafe = unsafe_package;
using C = sqlite3ꓸC_package;
using database;
using database.sql;
using net;

partial class sqlite3_package {

public static readonly ж<slice<@string>> ᏑSQLiteTimestampFormats = new StaticBox<slice<@string>>([
    "2006-01-02 15:04:05.999999999-07:00",
    "2006-01-02T15:04:05.999999999-07:00",
    "2006-01-02 15:04:05.999999999",
    "2006-01-02T15:04:05.999999999",
    "2006-01-02 15:04:05",
    "2006-01-02T15:04:05",
    "2006-01-02 15:04",
    "2006-01-02T15:04",
    "2006-01-02"
]);
public static ref slice<@string> SQLiteTimestampFormats => ref ((StaticBox<slice<@string>>)ᏑSQLiteTimestampFormats).ValueSlot;

internal static readonly @string columnDate = "date"u8;
internal static readonly @string columnDatetime = "datetime"u8;
internal static readonly @string columnTimestamp = "timestamp"u8;

internal static @string driverName = "sqlite3";

internal static void init() {
    if (driverName != ""u8) {
        sql.Register(driverName, new SQLiteDriverжDriver(Ꮡ(new SQLiteDriver())));
    }
}

public static (@string libVersion, nint libVersionNumber, @string sourceID) Version() {
    @string libVersion = default;
    nint libVersionNumber = default;
    @string sourceID = default;

    libVersion = C.GoString(C.sqlite3_libversion());
    libVersionNumber = (nint)C.sqlite3_libversion_number();
    sourceID = C.GoString(C.sqlite3_sourceid());
    return (libVersion, libVersionNumber, sourceID);
}

public static UntypedInt SQLITE_DELETE => /* (_Ciconst_SQLITE_DELETE) */ 9;
public static UntypedInt SQLITE_INSERT => /* (_Ciconst_SQLITE_INSERT) */ 18;
public static UntypedInt SQLITE_UPDATE => /* (_Ciconst_SQLITE_UPDATE) */ 23;
public static UntypedInt SQLITE_OK => /* (_Ciconst_SQLITE_OK) */ 0;
public static UntypedInt SQLITE_IGNORE => /* (_Ciconst_SQLITE_IGNORE) */ 2;
public static UntypedInt SQLITE_DENY => /* (_Ciconst_SQLITE_DENY) */ 1;
public static UntypedInt SQLITE_CREATE_INDEX => /* (_Ciconst_SQLITE_CREATE_INDEX) */ 1;
public static UntypedInt SQLITE_CREATE_TABLE => /* (_Ciconst_SQLITE_CREATE_TABLE) */ 2;
public static UntypedInt SQLITE_CREATE_TEMP_INDEX => /* (_Ciconst_SQLITE_CREATE_TEMP_INDEX) */ 3;
public static UntypedInt SQLITE_CREATE_TEMP_TABLE => /* (_Ciconst_SQLITE_CREATE_TEMP_TABLE) */ 4;
public static UntypedInt SQLITE_CREATE_TEMP_TRIGGER => /* (_Ciconst_SQLITE_CREATE_TEMP_TRIGGER) */ 5;
public static UntypedInt SQLITE_CREATE_TEMP_VIEW => /* (_Ciconst_SQLITE_CREATE_TEMP_VIEW) */ 6;
public static UntypedInt SQLITE_CREATE_TRIGGER => /* (_Ciconst_SQLITE_CREATE_TRIGGER) */ 7;
public static UntypedInt SQLITE_CREATE_VIEW => /* (_Ciconst_SQLITE_CREATE_VIEW) */ 8;
public static UntypedInt SQLITE_CREATE_VTABLE => /* (_Ciconst_SQLITE_CREATE_VTABLE) */ 29;
public static UntypedInt SQLITE_DROP_INDEX => /* (_Ciconst_SQLITE_DROP_INDEX) */ 10;
public static UntypedInt SQLITE_DROP_TABLE => /* (_Ciconst_SQLITE_DROP_TABLE) */ 11;
public static UntypedInt SQLITE_DROP_TEMP_INDEX => /* (_Ciconst_SQLITE_DROP_TEMP_INDEX) */ 12;
public static UntypedInt SQLITE_DROP_TEMP_TABLE => /* (_Ciconst_SQLITE_DROP_TEMP_TABLE) */ 13;
public static UntypedInt SQLITE_DROP_TEMP_TRIGGER => /* (_Ciconst_SQLITE_DROP_TEMP_TRIGGER) */ 14;
public static UntypedInt SQLITE_DROP_TEMP_VIEW => /* (_Ciconst_SQLITE_DROP_TEMP_VIEW) */ 15;
public static UntypedInt SQLITE_DROP_TRIGGER => /* (_Ciconst_SQLITE_DROP_TRIGGER) */ 16;
public static UntypedInt SQLITE_DROP_VIEW => /* (_Ciconst_SQLITE_DROP_VIEW) */ 17;
public static UntypedInt SQLITE_DROP_VTABLE => /* (_Ciconst_SQLITE_DROP_VTABLE) */ 30;
public static UntypedInt SQLITE_PRAGMA => /* (_Ciconst_SQLITE_PRAGMA) */ 19;
public static UntypedInt SQLITE_READ => /* (_Ciconst_SQLITE_READ) */ 20;
public static UntypedInt SQLITE_SELECT => /* (_Ciconst_SQLITE_SELECT) */ 21;
public static UntypedInt SQLITE_TRANSACTION => /* (_Ciconst_SQLITE_TRANSACTION) */ 22;
public static UntypedInt SQLITE_ATTACH => /* (_Ciconst_SQLITE_ATTACH) */ 24;
public static UntypedInt SQLITE_DETACH => /* (_Ciconst_SQLITE_DETACH) */ 25;
public static UntypedInt SQLITE_ALTER_TABLE => /* (_Ciconst_SQLITE_ALTER_TABLE) */ 26;
public static UntypedInt SQLITE_REINDEX => /* (_Ciconst_SQLITE_REINDEX) */ 27;
public static UntypedInt SQLITE_ANALYZE => /* (_Ciconst_SQLITE_ANALYZE) */ 28;
public static UntypedInt SQLITE_FUNCTION => /* (_Ciconst_SQLITE_FUNCTION) */ 31;
public static UntypedInt SQLITE_SAVEPOINT => /* (_Ciconst_SQLITE_SAVEPOINT) */ 32;
public static UntypedInt SQLITE_COPY => /* (_Ciconst_SQLITE_COPY) */ 0;

public const nint SQLITE_FCNTL_LOCKSTATE = /* int(1) */ 1;
public const nint SQLITE_FCNTL_GET_LOCKPROXYFILE = /* int(2) */ 2;
public const nint SQLITE_FCNTL_SET_LOCKPROXYFILE = /* int(3) */ 3;
public const nint SQLITE_FCNTL_LAST_ERRNO = /* int(4) */ 4;
public const nint SQLITE_FCNTL_SIZE_HINT = /* int(5) */ 5;
public const nint SQLITE_FCNTL_CHUNK_SIZE = /* int(6) */ 6;
public const nint SQLITE_FCNTL_FILE_POINTER = /* int(7) */ 7;
public const nint SQLITE_FCNTL_SYNC_OMITTED = /* int(8) */ 8;
public const nint SQLITE_FCNTL_WIN32_AV_RETRY = /* int(9) */ 9;
public const nint SQLITE_FCNTL_PERSIST_WAL = /* int(10) */ 10;
public const nint SQLITE_FCNTL_OVERWRITE = /* int(11) */ 11;
public const nint SQLITE_FCNTL_VFSNAME = /* int(12) */ 12;
public const nint SQLITE_FCNTL_POWERSAFE_OVERWRITE = /* int(13) */ 13;
public const nint SQLITE_FCNTL_PRAGMA = /* int(14) */ 14;
public const nint SQLITE_FCNTL_BUSYHANDLER = /* int(15) */ 15;
public const nint SQLITE_FCNTL_TEMPFILENAME = /* int(16) */ 16;
public const nint SQLITE_FCNTL_MMAP_SIZE = /* int(18) */ 18;
public const nint SQLITE_FCNTL_TRACE = /* int(19) */ 19;
public const nint SQLITE_FCNTL_HAS_MOVED = /* int(20) */ 20;
public const nint SQLITE_FCNTL_SYNC = /* int(21) */ 21;
public const nint SQLITE_FCNTL_COMMIT_PHASETWO = /* int(22) */ 22;
public const nint SQLITE_FCNTL_WIN32_SET_HANDLE = /* int(23) */ 23;
public const nint SQLITE_FCNTL_WAL_BLOCK = /* int(24) */ 24;
public const nint SQLITE_FCNTL_ZIPVFS = /* int(25) */ 25;
public const nint SQLITE_FCNTL_RBU = /* int(26) */ 26;
public const nint SQLITE_FCNTL_VFS_POINTER = /* int(27) */ 27;
public const nint SQLITE_FCNTL_JOURNAL_POINTER = /* int(28) */ 28;
public const nint SQLITE_FCNTL_WIN32_GET_HANDLE = /* int(29) */ 29;
public const nint SQLITE_FCNTL_PDB = /* int(30) */ 30;
public const nint SQLITE_FCNTL_BEGIN_ATOMIC_WRITE = /* int(31) */ 31;
public const nint SQLITE_FCNTL_COMMIT_ATOMIC_WRITE = /* int(32) */ 32;
public const nint SQLITE_FCNTL_ROLLBACK_ATOMIC_WRITE = /* int(33) */ 33;
public const nint SQLITE_FCNTL_LOCK_TIMEOUT = /* int(34) */ 34;
public const nint SQLITE_FCNTL_DATA_VERSION = /* int(35) */ 35;
public const nint SQLITE_FCNTL_SIZE_LIMIT = /* int(36) */ 36;
public const nint SQLITE_FCNTL_CKPT_DONE = /* int(37) */ 37;
public const nint SQLITE_FCNTL_RESERVE_BYTES = /* int(38) */ 38;
public const nint SQLITE_FCNTL_CKPT_START = /* int(39) */ 39;
public const nint SQLITE_FCNTL_EXTERNAL_READER = /* int(40) */ 40;
public const nint SQLITE_FCNTL_CKSM_FILE = /* int(41) */ 41;

partial struct SQLiteDriver {
    public slice<@string> Extensions;
    public Func<ж<SQLiteConn>, error> ConnectHook;
}

partial struct SQLiteConn {
    internal sync.Mutex mu;
    internal ж<Cꓸsqlite3> db;
    internal ж<SQLiteRows> activeRows;
    internal ж<time.Location> loc;
    internal @string txlock;
    internal slice<ж<functionInfo>> funcs;
    internal slice<ж<aggInfo>> aggregators;
    internal sync.Mutex authorizerMu;
    internal @unsafe.Pointer authorizerHandle;
    internal slice<ж<SQLiteStmt>> stmtCache;
    internal bool stmtCacheEnabled;
}

partial struct SQLiteTx {
    internal ж<SQLiteConn> c;
}

partial struct SQLiteStmt_stepResult /*dyn*/ {
    internal C.@int ncol, repreps, filled;
}

partial struct SQLiteStmt {
    internal sync.Mutex mu;
    internal ж<SQLiteConn> c;
    internal ж<Cꓸsqlite3_stmt> s;
    internal @string t;
    internal bool closed;
    internal bool cls;
    internal int32 numInput;
    internal /*[3]*/ map<@string, array<nint>> namedParams;
    internal @string cacheKey;
    internal ж<sqliteStmtMetadata> metadata;
    internal C.@int repreps;
    internal @unsafe.Pointer argBuf;
    internal nint argBufCap;
    internal ж<Cꓸsqlite3_go_col> colvals;
    internal int32 colvalsCap;
    internal slice<Cꓸsqlite3_go_col> cargs;
    internal SQLiteStmt_stepResult stepResult;
}

partial struct sqliteStmtMetadata {
    internal slice<@string> cols;
    internal slice<@string> decltype;
}

partial struct SQLiteResult {
    internal int64 id;
    internal int64 changes;
}

partial struct SQLiteRows {
    internal ж<SQLiteStmt> s;
    internal int32 nc;
    internal bool cls;
    internal slice<@string> cols;
    internal slice<@string> decltype;
    internal ж<Cꓸsqlite3_go_col> colvals;
    internal context.Context ctx;
    internal Func<bool> stopCancellation;
    internal C.@int pendingStep;
    internal bool pendingFilled;
    internal sync.Mutex closemu;
}

partial struct functionInfo {
    internal reflect.Value f;
    internal slice<callbackArgConverter> argConverters;
    internal callbackArgConverter variadicConverter;
    internal callbackRetConverter retConverter;
}

internal static partial void Call⁔(/*this*/ ref functionInfo fi, ж<Cꓸsqlite3_context> ctx, slice<ж<Cꓸsqlite3_value>> argv) {
    var (args, err) = callbackConvertArgs(argv, fi.argConverters, fi.variadicConverter);
    if (err != nil) {
        callbackError(ctx, err);
        return;
    }

    var ret = fi.f.Call(args);

    if (len(ret) == 2 && ret[1].Interface() != nil) {
        callbackError(ctx, ret[1].Interface()._<error>());
        return;
    }

    err = fi.retConverter(ctx, ret[0]);
    if (err != nil) {
        callbackError(ctx, err);
        return;
    }
}

partial struct aggInfo {
    internal reflect.Value constructor;
    internal map<int64, reflect.Value> active;
    internal int64 next;
    internal slice<callbackArgConverter> stepArgConverters;
    internal callbackArgConverter stepVariadicConverter;
    internal callbackRetConverter doneRetConverter;
}

internal static (int64, reflect.Value, error) agg⁔(/*this*/ ref aggInfo ai, ж<Cꓸsqlite3_context> ctx) {
    var aggIdx = @unsafe.Pointer.To<int64>(C.sqlite3_aggregate_context(ctx, (C.@int)(((C.@int)8)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable));
    if (aggIdx.Value == 0) {
        aggIdx.Value = ai.next;
        var ret = ai.constructor.Call(default);
        if (len(ret) == 2 && ret[1].Interface() != nil) {
            return (0, new reflect.Value(), ret[1].Interface()._<error>());
        }
        if (ret[0].IsNil()) {
            return (0, new reflect.Value(), errors.New("aggregator constructor returned nil state"));
        }
        ai.next++;
        ai.active[aggIdx.Value] = ret[0];
    }
    return (aggIdx.Value, ai.active[aggIdx.Value], default);
}

internal static void Step⁔(/*this*/ ref aggInfo ai, ж<Cꓸsqlite3_context> ctx, slice<ж<Cꓸsqlite3_value>> argv) {
    var (_, agg, err) = ai.agg(ctx);
    if (err != nil) {
        callbackError(ctx, err);
        return;
    }

    (var args, err) = callbackConvertArgs(argv, ai.stepArgConverters, ai.stepVariadicConverter);
    if (err != nil) {
        callbackError(ctx, err);
        return;
    }

    var ret = agg.MethodByName("Step").Call(args);
    if (len(ret) == 1 && ret[0].Interface() != nil) {
        callbackError(ctx, ret[0].Interface()._<error>());
        return;
    }
}

internal static void Done⁔(/*this*/ ж<aggInfo> Ꮡai, ж<Cꓸsqlite3_context> ctx) { GoFrame ᒐ = default; try {
    ref var ai = ref Ꮡai.DerefOrNull();

    var (idx, agg, err) = ai.agg(ctx);
    if (err != nil) {
        callbackError(ctx, err);
        return;
    }
    defer([GoFunc("(*aggInfo).Done.func1")] () => {
        delete(Ꮡai.Value.active, idx);
    }, ref ᒐ);

    var ret = agg.MethodByName("Done").Call(default);
    if (len(ret) == 2 && ret[1].Interface() != nil) {
        callbackError(ctx, ret[1].Interface()._<error>());
        return;
    }

    err = ai.doneRetConverter(ctx, ret[0]);
    if (err != nil) {
        callbackError(ctx, err);
        return;
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static error Commit⁔(/*this*/ ref SQLiteTx tx) {
    var evalᴛ1 = context.Background();
    var (_, err) = tx.c.exec(evalᴛ1, "COMMIT", default);
    if (err != nil) {
        var evalᴛ2 = context.Background();
        tx.c.exec(evalᴛ2, "ROLLBACK", default);
    }
    return err;
}

internal static error Rollback⁔(/*this*/ ref SQLiteTx tx) {
    var evalᴛ1 = context.Background();
    var (_, err) = tx.c.exec(evalᴛ1, "ROLLBACK", default);
    return err;
}

internal static error errConnClosed = errors.New("sqlite connection is already closed");

internal static error RegisterCollation⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string name, Func<@string, @string, nint> cmp) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!Ꮡc.dbConnOpen()) {
        return errConnClosed;
    }
    @unsafe.Pointer handle = newHandle(Ꮡc, (cmp).OrTypedNilFunc());
    var cname = C.CString(name);
    defer(C.free, @unsafe.Pointer.FromPinnedBox(cname), ref ᒐ);
    var rv = C.sqlite3_create_collation(c.db, cname, (C.@int)(C.SQLITE_UTF8), handle, @unsafe.Pointer.ToArray<byte>((@unsafe.Pointer)C._Cgo_ptr(C.compareTrampolineᴍfunc), 0), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_OK) {
        return c.lastError();
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void RegisterCommitHook⁔(/*this*/ ж<SQLiteConn> Ꮡc, Func<nint> callback) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!Ꮡc.dbConnOpen()) {
        return;
    }
    if (callback == nil) {
        C.sqlite3_commit_hook(c.db, default, (@unsafe.Pointer)(default), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    } else {
        C.sqlite3_commit_hook(c.db, @unsafe.Pointer.ToArray<byte>(C._Cgo_ptr(C.commitHookTrampolineᴍfunc), 0), newHandle(Ꮡc, (callback).OrTypedNilFunc()), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
}

internal static void RegisterRollbackHook⁔(/*this*/ ж<SQLiteConn> Ꮡc, Action callback) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!Ꮡc.dbConnOpen()) {
        return;
    }
    if (callback == nil) {
        C.sqlite3_rollback_hook(c.db, default, (@unsafe.Pointer)(default), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    } else {
        C.sqlite3_rollback_hook(c.db, @unsafe.Pointer.ToArray<byte>(C._Cgo_ptr(C.rollbackHookTrampolineᴍfunc), 0), newHandle(Ꮡc, (callback).OrTypedNilFunc()), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
}

internal static void RegisterUpdateHook⁔(/*this*/ ж<SQLiteConn> Ꮡc, Action<nint, @string, @string, int64> callback) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!Ꮡc.dbConnOpen()) {
        return;
    }
    if (callback == nil) {
        C.sqlite3_update_hook(c.db, default, (@unsafe.Pointer)(default), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    } else {
        C.sqlite3_update_hook(c.db, @unsafe.Pointer.ToArray<byte>(C._Cgo_ptr(C.updateHookTrampolineᴍfunc), 0), newHandle(Ꮡc, (callback).OrTypedNilFunc()), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
}

internal static void RegisterAuthorizer⁔(/*this*/ ж<SQLiteConn> Ꮡc, Func<nint, @string, @string, @string, nint> callback) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!Ꮡc.dbConnOpen()) {
        return;
    }
    c.authorizerMu.Lock();
    /* defer c.authorizerMu.Unlock() */ ᒐd1 = true;

    @unsafe.Pointer handle = default;
    ж<array<byte>> trampoline = ж<array<byte>>.NilBoxOfDims(0L);
    if (callback != nil) {
        handle = newHandle(Ꮡc, (callback).OrTypedNilFunc());
        trampoline = @unsafe.Pointer.ToArray<byte>((C._Cgo_ptr(C.authorizerTrampolineᴍfunc)), 0);
    }
    if (C.sqlite3_set_authorizer(c.db, trampoline, handle, ᴍwindow0: global::go.golib.GoCgoWindow.Variable) != (int32)C.SQLITE_OK) {
        deleteHandle(handle);
        return;
    }
    deleteHandle(c.authorizerHandle);
    c.authorizerHandle = handle;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.DerefOrNull().authorizerMu.Unlock(); ᒐ.Run(); } }

internal static error RegisterFunc⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string name, any impl, bool pure) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!Ꮡc.dbConnOpen()) {
        return errConnClosed;
    }
    ref var fi = ref heap(new functionInfo(), out var Ꮡfi);
    fi.f = reflect.ValueOf(impl);
    var t = fi.f.Type();
    if (t.Kind() != reflect.Func) {
        return errors.New("Non-function passed to RegisterFunc");
    }
    if (t.NumOut() != 1 && t.NumOut() != 2) {
        return errors.New("SQLite functions must return 1 or 2 values");
    }
    if (t.NumOut() == 2 && !t.Out(1).Implements(reflect.TypeOf((ж<error>)nil).Elem())) {
        return errors.New("Second return value of SQLite function must be error");
    }

    nint numArgs = t.NumIn();
    if (t.IsVariadic()) {
        numArgs--;
    }

    for (nint i = 0; i < numArgs; i++) {
        var (convΔ1, errΔ1) = callbackArg(t.In(i));
        if (errΔ1 != nil) {
            return errΔ1;
        }
        fi.argConverters = append(fi.argConverters, convΔ1);
    }

    if (t.IsVariadic()) {
        var (convΔ2, errΔ2) = callbackArg(t.In(numArgs).Elem());
        if (errΔ2 != nil) {
            return errΔ2;
        }
        fi.variadicConverter = convΔ2;
        numArgs = -1;
    }

    var (conv, err) = callbackRet(t.Out(0));
    if (err != nil) {
        return err;
    }
    fi.retConverter = conv;

    c.funcs = append(c.funcs, Ꮡfi);

    var cname = C.CString(name);
    defer(C.free, @unsafe.Pointer.FromPinnedBox(cname), ref ᒐ);
    nint opts = C.SQLITE_UTF8;
    if (pure) {
        opts |= (nint)(C.SQLITE_DETERMINISTIC);
    }
    var evalᴛ1 = newHandle(Ꮡc, Ꮡfi);
    var evalᴛ2 = C._Cgo_ptr(C.callbackTrampolineᴍfunc);
    var rv = sqlite3CreateFunction(c.db, cname, (C.@int)(int32)numArgs, (C.@int)(int32)opts, evalᴛ1, (evalᴛ2), nil, nil);
    if (rv != (int32)C.SQLITE_OK) {
        return c.lastError();
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static C.@int sqlite3CreateFunction(ж<Cꓸsqlite3> db, ж<C.@char> zFunctionName, C.@int nArg, C.@int eTextRep, @unsafe.Pointer pApp, @unsafe.Pointer xFunc, @unsafe.Pointer xStep, @unsafe.Pointer xFinal) {
    return C._sqlite3_create_function(db, zFunctionName, (C.@int)(nArg), (C.@int)(eTextRep), (Cꓸuintptr_t)(((Cꓸuintptr_t)(uint64)(uintptr)pApp)), @unsafe.Pointer.ToArray<byte>(xFunc, 0), @unsafe.Pointer.ToArray<byte>(xStep, 0), @unsafe.Pointer.ToArray<byte>(xFinal, 0), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
}

internal static error RegisterAggregator⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string name, any impl, bool pure) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!Ꮡc.dbConnOpen()) {
        return errConnClosed;
    }
    ref var ai = ref heap(new aggInfo(), out var Ꮡai);
    ai.constructor = reflect.ValueOf(impl);
    var t = ai.constructor.Type();
    if (t.Kind() != reflect.Func) {
        return errors.New("non-function passed to RegisterAggregator");
    }
    if (t.NumOut() != 1 && t.NumOut() != 2) {
        return errors.New("SQLite aggregator constructors must return 1 or 2 values");
    }
    if (t.NumOut() == 2 && !t.Out(1).Implements(reflect.TypeOf((ж<error>)nil).Elem())) {
        return errors.New("Second return value of SQLite function must be error");
    }
    if (t.NumIn() != 0) {
        return errors.New("SQLite aggregator constructors must not have arguments");
    }

    var agg = t.Out(0);
    switch (agg.Kind()) {
    case var ᴛ when ᴛ == reflect.Ptr || ᴛ == reflect.Interface: {
        break;
    }
    default: {
        return errors.New("SQlite aggregator constructor must return a pointer object");
    }}

    var (stepFn, found) = agg.MethodByName("Step");
    if (!found) {
        return errors.New("SQlite aggregator doesn't have a Step() function");
    }
    var step = stepFn.Type;
    if (step.NumOut() != 0 && step.NumOut() != 1) {
        return errors.New("SQlite aggregator Step() function must return 0 or 1 values");
    }
    if (step.NumOut() == 1 && !step.Out(0).Implements(reflect.TypeOf((ж<error>)nil).Elem())) {
        return errors.New("type of SQlite aggregator Step() return value must be error");
    }

    nint stepNArgs = step.NumIn();
    nint start = 0;
    if (agg.Kind() == reflect.Ptr) {
        stepNArgs--;
        start++;
    }
    if (step.IsVariadic()) {
        stepNArgs--;
    }
    for (nint i = start; i < start + stepNArgs; i++) {
        var (convΔ1, errΔ1) = callbackArg(step.In(i));
        if (errΔ1 != nil) {
            return errΔ1;
        }
        ai.stepArgConverters = append(ai.stepArgConverters, convΔ1);
    }
    if (step.IsVariadic()) {
        var (convΔ2, errΔ2) = callbackArg(step.In(start + stepNArgs).Elem());
        if (errΔ2 != nil) {
            return errΔ2;
        }
        ai.stepVariadicConverter = convΔ2;
        stepNArgs = -1;
    }

    (var doneFn, found) = agg.MethodByName("Done");
    if (!found) {
        return errors.New("SQlite aggregator doesn't have a Done() function");
    }
    var done = doneFn.Type;
    nint doneNArgs = done.NumIn();
    if (agg.Kind() == reflect.Ptr) {
        doneNArgs--;
    }
    if (doneNArgs != 0) {
        return errors.New("SQlite aggregator Done() function must have no arguments");
    }
    if (done.NumOut() != 1 && done.NumOut() != 2) {
        return errors.New("SQLite aggregator Done() function must return 1 or 2 values");
    }
    if (done.NumOut() == 2 && !done.Out(1).Implements(reflect.TypeOf((ж<error>)nil).Elem())) {
        return errors.New("second return value of SQLite aggregator Done() function must be error");
    }

    var (conv, err) = callbackRet(done.Out(0));
    if (err != nil) {
        return err;
    }
    ai.doneRetConverter = conv;
    ai.active = new map<int64, reflect.Value>();
    ai.next = 1;

    c.aggregators = append(c.aggregators, Ꮡai);

    var cname = C.CString(name);
    defer(C.free, @unsafe.Pointer.FromPinnedBox(cname), ref ᒐ);
    nint opts = C.SQLITE_UTF8;
    if (pure) {
        opts |= (nint)(C.SQLITE_DETERMINISTIC);
    }
    var evalᴛ1 = newHandle(Ꮡc, Ꮡai);
    var evalᴛ2 = C._Cgo_ptr(C.stepTrampolineᴍfunc);
    var evalᴛ3 = C._Cgo_ptr(C.doneTrampolineᴍfunc);
    var rv = sqlite3CreateFunction(c.db, cname, (C.@int)(int32)stepNArgs, (C.@int)(int32)opts, evalᴛ1, nil, (evalᴛ2), (evalᴛ3));
    if (rv != (int32)C.SQLITE_OK) {
        return c.lastError();
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static bool AutoCommit⁔(/*this*/ ж<SQLiteConn> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.mu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;
    if (c.db == nil) {
        return false;
    }
    return (nint)C.sqlite3_get_autocommit(c.db, ᴍwindow0: global::go.golib.GoCgoWindow.Variable) != 0;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static error lastError⁔(/*this*/ ref SQLiteConn c) {
    return lastError(c.db);
}

internal static error lastError(ж<Cꓸsqlite3> db) {
    var rv = C.sqlite3_errcode(db, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv == (int32)C.SQLITE_OK) {
        return default;
    }
    var extrv = C.sqlite3_extended_errcode(db, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    @string errStr = C.GoString(C.sqlite3_errmsg(db, ᴍwindow0: global::go.golib.GoCgoWindow.Variable));

    syscall.Errno systemErrno = default;
    if (rv == (int32)C.SQLITE_CANTOPEN || (rv == (int32)C.SQLITE_IOERR && extrv != (int32)C.SQLITE_IOERR_NOMEM)) {
        systemErrno = (syscall.Errno)(uintptr)C.sqlite3_system_errno(db, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }

    return new Error(
        Code: ((ErrNo)(nint)rv),
        ExtendedCode: ((ErrNoExtended)(nint)extrv),
        SystemErrno: systemErrno,
        err: errStr
    );
}

internal static (driver.Result, error) Exec⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string query, slice<driverꓸValue> args) {
    return Ꮡc.exec(context.Background(), query, valueToNamedValue(args));
}

internal static (driver.Result, error) exec⁔(/*this*/ ж<SQLiteConn> Ꮡc, context.Context ctx, @string query, slice<driver.NamedValue> args) {
    if (len(args) == 0 && ctx.Done() == nil) {
        return Ꮡc.execNoArgs(query);
    }

    nint start = 0;
    for (;;) {
        var (s, err) = Ꮡc.prepareWithCache(ctx, query);
        if (err != nil) {
            return (default, err);
        }
        driver.Result res = default;
        if (s._<ж<SQLiteStmt>>().s != nil) {
            nint na = s.NumInput();
            if (len(args) - start < na) {
                s.Close();
                return (default, fmt.Errorf("not enough args to execute query: want %d got %d"u8, na, len(args) - start));
            }
            var stmtArgsΔ1 = stmtArgs(args, start, na);
            (res, err) = s._<ж<SQLiteStmt>>().exec(ctx, stmtArgsΔ1);
            if (err != nil && !AreEqual(err, driver.ErrSkip)) {
                s.Close();
                return (default, err);
            }
            start += na;
        }
        @string tail = s._<ж<SQLiteStmt>>().t;
        s.Close();
        if (tail == ""u8) {
            if (res == nil) {
                res = new SQLiteResultжResult(Ꮡ(new SQLiteResult(0, 0)));
            }
            return (res, default);
        }
        query = tail;
    }
}

internal static (driver.Result, error) execNoArgs⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string query) {
    ref var c = ref Ꮡc.DerefOrNull();

    ж<SQLiteResult> res = default;
    while (len(query) > 0) {
        ref var rowid = ref heap(new C.longlong(), out var Ꮡrowid);
        ref var changes = ref heap(new C.longlong(), out var Ꮡchanges);
        ref var tail = ref heap<ж<C.@char>>(out var Ꮡtail);
        ref var nParams = ref heap(new C.@int(), out var ᏑnParams);
        var pquery = C.CString(query);
        var rv = C._sqlite3_exec_no_args(c.db, pquery, (C.@int)(((C.@int)(int32)len(query))), Ꮡrowid, Ꮡchanges, Ꮡtail, ᏑnParams, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        if (nParams > 0) {
            C.free(@unsafe.Pointer.FromPinnedBox(pquery));
            return (default, fmt.Errorf("not enough args to execute query: want %d got 0"u8, nParams));
        }
        if (tail != nil && tail.Value != (rune)'\u0000') {
            query = strings.TrimSpace(C.GoString(tail));
        } else {
            query = "";
        }
        C.free(@unsafe.Pointer.FromPinnedBox(pquery));
        if (rv != (int32)C.SQLITE_ROW && rv != (int32)C.SQLITE_OK && rv != (int32)C.SQLITE_DONE) {
            return (default, c.lastError());
        }
        res = Ꮡ(new SQLiteResult(id: (int64)rowid, changes: (int64)changes));
    }
    if (res == nil) {
        res = Ꮡ(new SQLiteResult(0, 0));
    }
    return (new SQLiteResultжResult(res), default);
}

internal static (driver.Rows, error) Query⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string query, slice<driverꓸValue> args) {
    return Ꮡc.query(context.Background(), query, valueToNamedValue(args));
}

internal static (driver.Rows, error) query⁔(/*this*/ ж<SQLiteConn> Ꮡc, context.Context ctx, @string query, slice<driver.NamedValue> args) {
    nint start = 0;
    for (;;) {
        var (s, err) = Ꮡc.prepareWithCache(ctx, query);
        if (err != nil) {
            return (default, err);
        }
        var ss = s._<ж<SQLiteStmt>>();
        ss.cls = true;
        if (ss.s == nil) {
            @string tailΔ1 = ss.t;
            ss.Close();
            if (tailΔ1 == ""u8) {
                return (new SQLiteRowsжRows(Ꮡ(new SQLiteRows(cls: true, ctx: ctx))), default);
            }
            query = tailΔ1;
            continue;
        }
        nint na = s.NumInput();
        if (len(args) - start < na) {
            ss.Close();
            return (default, fmt.Errorf("not enough args to execute query: want %d got %d"u8, na, len(args) - start));
        }
        var stmtArgsΔ1 = stmtArgs(args, start, na);
        (var rows, err) = ss.query(ctx, stmtArgsΔ1);
        if (err != nil && !AreEqual(err, driver.ErrSkip)) {
            ss.Close();
            return (rows, err);
        }
        start += na;
        @string tail = ss.t;
        if (tail == ""u8) {
            return (rows, default);
        }
        rows.Close();
        ss.Close();
        query = tail;
    }
}

internal static (driver.Tx, error) Begin⁔(/*this*/ ж<SQLiteConn> Ꮡc) {
    return Ꮡc.begin(context.Background());
}

internal static (driver.Tx, error) begin⁔(/*this*/ ж<SQLiteConn> Ꮡc, context.Context ctx) {
    ref var c = ref Ꮡc.DerefOrNull();

    var (_, err) = Ꮡc.exec(ctx, c.txlock, default); if (err != nil) {
        return (default, err);
    }
    return (new SQLiteTxжTx(Ꮡ(new SQLiteTx(Ꮡc))), default);
}

internal static (driver.Conn, error) Open⁔(/*this*/ ж<SQLiteDriver> Ꮡd, @string dsn) { GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    if (C.sqlite3_threadsafe() == 0) {
        return (default, errors.New("sqlite library was not compiled for thread-safe operation"));
    }

    @string pkey = default;

    ж<time.Location> loc = default;
    var authCreate = false;
    @string authUser = "";
    @string authPass = "";
    @string authCrypt = "";
    @string authSalt = "";
    var mutex = (C.@int)C.SQLITE_OPEN_FULLMUTEX;
    ref var txlock = ref heap<@string>("BEGIN", out var Ꮡtxlock);

    nint autoVacuum = -1;
    nint busyTimeout = 5000;
    nint caseSensitiveLike = -1;
    nint deferForeignKeys = -1;
    nint foreignKeys = -1;
    nint ignoreCheckConstraints = -1;
    @string journalMode = default;
    @string lockingMode = "NORMAL";
    nint queryOnly = -1;
    nint recursiveTriggers = -1;
    @string secureDelete = "DEFAULT";
    @string synchronousMode = "NORMAL";
    nint writableSchema = -1;
    @string vfsName = "";
    ж<int64> cacheSize = default;
    nint stmtCacheSize = 0;

    nint pos = strings.IndexRune(dsn, '?');
    if (pos >= 1) {
        var (@params, err) = url.ParseQuery(dsn.slice(pos + 1));
        if (err != nil) {
            return (default, err);
        }

        if (@params["_auth", ꟷ] is (_, true)) {
            authCreate = true;
        }
        {
            @string val = @params.Get("_auth_user"); if (val != ""u8) {
                authUser = val;
            }
        }
        {
            @string val = @params.Get("_auth_pass"); if (val != ""u8) {
                authPass = val;
            }
        }
        {
            @string val = @params.Get("_auth_crypt"); if (val != ""u8) {
                authCrypt = val;
            }
        }
        {
            @string val = @params.Get("_auth_salt"); if (val != ""u8) {
                authSalt = val;
            }
        }

        {
            @string val = @params.Get("_loc"); if (val != ""u8) {
                var exprᴛ1 = strings.ToLower(val);
                switch (ᐧ) {
                case {} when exprᴛ1 == "auto"u8: {
                    loc = time.Local;
                    break;
                }
                default: {
                    (loc, err) = time.LoadLocation(val);
                    if (err != nil) {
                        return (default, fmt.Errorf("Invalid _loc: %v: %v"u8, val, err));
                    }
                    break;
                }}

            }
        }

        {
            @string val = @params.Get("_mutex"); if (val != ""u8) {
                var exprᴛ2 = strings.ToLower(val);
                switch (ᐧ) {
                case {} when exprᴛ2 == "no"u8: {
                    mutex = C.SQLITE_OPEN_NOMUTEX;
                    break;
                }
                case {} when exprᴛ2 == "full"u8: {
                    mutex = C.SQLITE_OPEN_FULLMUTEX;
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _mutex: %v"u8, val));
                }}

            }
        }

        {
            @string val = @params.Get("_txlock"); if (val != ""u8) {
                var exprᴛ3 = strings.ToLower(val);
                switch (ᐧ) {
                case {} when exprᴛ3 == "immediate"u8: {
                    txlock = "BEGIN IMMEDIATE";
                    break;
                }
                case {} when exprᴛ3 == "exclusive"u8: {
                    txlock = "BEGIN EXCLUSIVE";
                    break;
                }
                case {} when exprᴛ3 == "deferred"u8: {
                    txlock = "BEGIN";
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _txlock: %v"u8, val));
                }}

            }
        }

        pkey = "";
        if (@params["_auto_vacuum", ꟷ] is (_, true)) {
            pkey = "_auto_vacuum";
        }
        if (@params["_vacuum", ꟷ] is (_, true)) {
            pkey = "_vacuum";
        }
        {
            @string val = @params.Get(pkey); if (val != ""u8) {
                var exprᴛ4 = strings.ToLower(val);
                switch (ᐧ) {
                case {} when exprᴛ4 == "0"u8 || exprᴛ4 == "none"u8: {
                    autoVacuum = 0;
                    break;
                }
                case {} when exprᴛ4 == "1"u8 || exprᴛ4 == "full"u8: {
                    autoVacuum = 1;
                    break;
                }
                case {} when exprᴛ4 == "2"u8 || exprᴛ4 == "incremental"u8: {
                    autoVacuum = 2;
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _auto_vacuum: %v, expecting value of '0 NONE 1 FULL 2 INCREMENTAL'"u8, val));
                }}

            }
        }

        pkey = "";
        if (@params["_busy_timeout", ꟷ] is (_, true)) {
            pkey = "_busy_timeout";
        }
        if (@params["_timeout", ꟷ] is (_, true)) {
            pkey = "_timeout";
        }
        {
            @string val = @params.Get(pkey); if (val != ""u8) {
                var (iv, errΔ1) = strconv.ParseInt(val, 10, 64);
                if (errΔ1 != nil) {
                    return (default, fmt.Errorf("Invalid _busy_timeout: %v: %v"u8, val, errΔ1));
                }
                busyTimeout = (nint)iv;
            }
        }

        pkey = "";
        if (@params["_case_sensitive_like", ꟷ] is (_, true)) {
            pkey = "_case_sensitive_like";
        }
        if (@params["_cslike", ꟷ] is (_, true)) {
            pkey = "_cslike";
        }
        {
            @string val = @params.Get(pkey); if (val != ""u8) {
                var exprᴛ5 = strings.ToLower(val);
                switch (ᐧ) {
                case {} when exprᴛ5 == "0"u8 || exprᴛ5 == "no"u8 || exprᴛ5 == "false"u8 || exprᴛ5 == "off"u8: {
                    caseSensitiveLike = 0;
                    break;
                }
                case {} when exprᴛ5 == "1"u8 || exprᴛ5 == "yes"u8 || exprᴛ5 == "true"u8 || exprᴛ5 == "on"u8: {
                    caseSensitiveLike = 1;
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _case_sensitive_like: %v, expecting boolean value of '0 1 false true no yes off on'"u8, val));
                }}

            }
        }

        pkey = "";
        if (@params["_defer_foreign_keys", ꟷ] is (_, true)) {
            pkey = "_defer_foreign_keys";
        }
        if (@params["_defer_fk", ꟷ] is (_, true)) {
            pkey = "_defer_fk";
        }
        {
            @string val = @params.Get(pkey); if (val != ""u8) {
                var exprᴛ6 = strings.ToLower(val);
                switch (ᐧ) {
                case {} when exprᴛ6 == "0"u8 || exprᴛ6 == "no"u8 || exprᴛ6 == "false"u8 || exprᴛ6 == "off"u8: {
                    deferForeignKeys = 0;
                    break;
                }
                case {} when exprᴛ6 == "1"u8 || exprᴛ6 == "yes"u8 || exprᴛ6 == "true"u8 || exprᴛ6 == "on"u8: {
                    deferForeignKeys = 1;
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _defer_foreign_keys: %v, expecting boolean value of '0 1 false true no yes off on'"u8, val));
                }}

            }
        }

        pkey = "";
        if (@params["_foreign_keys", ꟷ] is (_, true)) {
            pkey = "_foreign_keys";
        }
        if (@params["_fk", ꟷ] is (_, true)) {
            pkey = "_fk";
        }
        {
            @string val = @params.Get(pkey); if (val != ""u8) {
                var exprᴛ7 = strings.ToLower(val);
                switch (ᐧ) {
                case {} when exprᴛ7 == "0"u8 || exprᴛ7 == "no"u8 || exprᴛ7 == "false"u8 || exprᴛ7 == "off"u8: {
                    foreignKeys = 0;
                    break;
                }
                case {} when exprᴛ7 == "1"u8 || exprᴛ7 == "yes"u8 || exprᴛ7 == "true"u8 || exprᴛ7 == "on"u8: {
                    foreignKeys = 1;
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _foreign_keys: %v, expecting boolean value of '0 1 false true no yes off on'"u8, val));
                }}

            }
        }

        {
            @string val = @params.Get("_ignore_check_constraints"); if (val != ""u8) {
                var exprᴛ8 = strings.ToLower(val);
                switch (ᐧ) {
                case {} when exprᴛ8 == "0"u8 || exprᴛ8 == "no"u8 || exprᴛ8 == "false"u8 || exprᴛ8 == "off"u8: {
                    ignoreCheckConstraints = 0;
                    break;
                }
                case {} when exprᴛ8 == "1"u8 || exprᴛ8 == "yes"u8 || exprᴛ8 == "true"u8 || exprᴛ8 == "on"u8: {
                    ignoreCheckConstraints = 1;
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _ignore_check_constraints: %v, expecting boolean value of '0 1 false true no yes off on'"u8, val));
                }}

            }
        }

        pkey = "";
        if (@params["_journal_mode", ꟷ] is (_, true)) {
            pkey = "_journal_mode";
        }
        if (@params["_journal", ꟷ] is (_, true)) {
            pkey = "_journal";
        }
        {
            @string val = @params.Get(pkey); if (val != ""u8) {
                var exprᴛ9 = strings.ToUpper(val);
                switch (ᐧ) {
                case {} when exprᴛ9 == "DELETE"u8 || exprᴛ9 == "TRUNCATE"u8 || exprᴛ9 == "PERSIST"u8 || exprᴛ9 == "MEMORY"u8 || exprᴛ9 == "OFF"u8: {
                    journalMode = strings.ToUpper(val);
                    break;
                }
                case {} when exprᴛ9 == "WAL"u8: {
                    journalMode = strings.ToUpper(val);

                    synchronousMode = "NORMAL";
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _journal: %v, expecting value of 'DELETE TRUNCATE PERSIST MEMORY WAL OFF'"u8, val));
                }}

            }
        }

        pkey = "";
        if (@params["_locking_mode", ꟷ] is (_, true)) {
            pkey = "_locking_mode";
        }
        if (@params["_locking", ꟷ] is (_, true)) {
            pkey = "_locking";
        }
        {
            @string val = @params.Get(pkey); if (val != ""u8) {
                var exprᴛ10 = strings.ToUpper(val);
                switch (ᐧ) {
                case {} when exprᴛ10 == "NORMAL"u8 || exprᴛ10 == "EXCLUSIVE"u8: {
                    lockingMode = strings.ToUpper(val);
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _locking_mode: %v, expecting value of 'NORMAL EXCLUSIVE"u8, val));
                }}

            }
        }

        {
            @string val = @params.Get("_query_only"); if (val != ""u8) {
                var exprᴛ11 = strings.ToLower(val);
                switch (ᐧ) {
                case {} when exprᴛ11 == "0"u8 || exprᴛ11 == "no"u8 || exprᴛ11 == "false"u8 || exprᴛ11 == "off"u8: {
                    queryOnly = 0;
                    break;
                }
                case {} when exprᴛ11 == "1"u8 || exprᴛ11 == "yes"u8 || exprᴛ11 == "true"u8 || exprᴛ11 == "on"u8: {
                    queryOnly = 1;
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _query_only: %v, expecting boolean value of '0 1 false true no yes off on'"u8, val));
                }}

            }
        }

        pkey = "";
        if (@params["_recursive_triggers", ꟷ] is (_, true)) {
            pkey = "_recursive_triggers";
        }
        if (@params["_rt", ꟷ] is (_, true)) {
            pkey = "_rt";
        }
        {
            @string val = @params.Get(pkey); if (val != ""u8) {
                var exprᴛ12 = strings.ToLower(val);
                switch (ᐧ) {
                case {} when exprᴛ12 == "0"u8 || exprᴛ12 == "no"u8 || exprᴛ12 == "false"u8 || exprᴛ12 == "off"u8: {
                    recursiveTriggers = 0;
                    break;
                }
                case {} when exprᴛ12 == "1"u8 || exprᴛ12 == "yes"u8 || exprᴛ12 == "true"u8 || exprᴛ12 == "on"u8: {
                    recursiveTriggers = 1;
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _recursive_triggers: %v, expecting boolean value of '0 1 false true no yes off on'"u8, val));
                }}

            }
        }

        {
            @string val = @params.Get("_secure_delete"); if (val != ""u8) {
                var exprᴛ13 = strings.ToLower(val);
                switch (ᐧ) {
                case {} when exprᴛ13 == "0"u8 || exprᴛ13 == "no"u8 || exprᴛ13 == "false"u8 || exprᴛ13 == "off"u8: {
                    secureDelete = "OFF";
                    break;
                }
                case {} when exprᴛ13 == "1"u8 || exprᴛ13 == "yes"u8 || exprᴛ13 == "true"u8 || exprᴛ13 == "on"u8: {
                    secureDelete = "ON";
                    break;
                }
                case {} when exprᴛ13 == "fast"u8: {
                    secureDelete = "FAST";
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _secure_delete: %v, expecting boolean value of '0 1 false true no yes off on fast'"u8, val));
                }}

            }
        }

        pkey = "";
        if (@params["_synchronous", ꟷ] is (_, true)) {
            pkey = "_synchronous";
        }
        if (@params["_sync", ꟷ] is (_, true)) {
            pkey = "_sync";
        }
        {
            @string val = @params.Get(pkey); if (val != ""u8) {
                var exprᴛ14 = strings.ToUpper(val);
                switch (ᐧ) {
                case {} when exprᴛ14 == "0"u8 || exprᴛ14 == "OFF"u8 || exprᴛ14 == "1"u8 || exprᴛ14 == "NORMAL"u8 || exprᴛ14 == "2"u8 || exprᴛ14 == "FULL"u8 || exprᴛ14 == "3"u8 || exprᴛ14 == "EXTRA"u8: {
                    synchronousMode = strings.ToUpper(val);
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _synchronous: %v, expecting value of '0 OFF 1 NORMAL 2 FULL 3 EXTRA'"u8, val));
                }}

            }
        }

        {
            @string val = @params.Get("_writable_schema"); if (val != ""u8) {
                var exprᴛ15 = strings.ToLower(val);
                switch (ᐧ) {
                case {} when exprᴛ15 == "0"u8 || exprᴛ15 == "no"u8 || exprᴛ15 == "false"u8 || exprᴛ15 == "off"u8: {
                    writableSchema = 0;
                    break;
                }
                case {} when exprᴛ15 == "1"u8 || exprᴛ15 == "yes"u8 || exprᴛ15 == "true"u8 || exprᴛ15 == "on"u8: {
                    writableSchema = 1;
                    break;
                }
                default: {
                    return (default, fmt.Errorf("Invalid _writable_schema: %v, expecting boolean value of '0 1 false true no yes off on'"u8, val));
                }}

            }
        }

        {
            @string val = @params.Get("_cache_size"); if (val != ""u8) {
                ref var iv = ref heap<int64>(out var Ꮡiv);
                (iv, var errΔ2) = strconv.ParseInt(val, 10, 64);
                if (errΔ2 != nil) {
                    return (default, fmt.Errorf("Invalid _cache_size: %v: %v"u8, val, errΔ2));
                }
                cacheSize = Ꮡiv;
            }
        }

        {
            @string val = @params.Get("_stmt_cache_size"); if (val != ""u8) {
                var (iv, errΔ3) = strconv.Atoi(val);
                if (errΔ3 != nil) {
                    return (default, fmt.Errorf("Invalid _stmt_cache_size: %v: %v"u8, val, errΔ3));
                }
                if (iv < 0) {
                    return (default, fmt.Errorf("Invalid _stmt_cache_size: %v, expecting non-negative integer"u8, val));
                }
                stmtCacheSize = iv;
            }
        }

        {
            @string val = @params.Get("vfs"); if (val != ""u8) {
                vfsName = val;
            }
        }

        if (!strings.HasPrefix(dsn, "file:")) {
            dsn = dsn.slice(0, pos);
        }
    }

    ref var db = ref heap<ж<Cꓸsqlite3>>(out var Ꮡdb);
    var name = C.CString(dsn);
    defer(C.free, @unsafe.Pointer.FromPinnedBox(name), ref ᒐ);
    ж<C.@char> vfs = default;
    if (vfsName != ""u8) {
        vfs = C.CString(vfsName);
        defer(C.free, @unsafe.Pointer.FromPinnedBox(vfs), ref ᒐ);
    }
    var rv = C._sqlite3_open_v2(name, Ꮡdb, (C.@int)((C.@int)((C.@int)(mutex | (int32)C.SQLITE_OPEN_READWRITE) | (int32)C.SQLITE_OPEN_CREATE)), vfs);
    if (rv != 0) {
        var err = lastError(db);
        if (db != nil) {
            C.sqlite3_close_v2(db, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        }
        return (default, err);
    }
    if (db == nil) {
        return (default, errors.New("sqlite succeeded without returning a database"));
    }

    var conn = Ꮡ(new SQLiteConn(db: db, loc: loc, txlock: txlock));
    if (stmtCacheSize > 0) {
        conn.stmtCache = new slice<ж<SQLiteStmt>>(0, stmtCacheSize);
        conn.stmtCacheEnabled = true;
    }

    var connʗ1 = conn;
    [GoFunc("(*SQLiteDriver).Open.func3")] (driver.Conn, error) fail(error err) {
        connʗ1.Close();
        return (default, err);
    }

    if (conn.stmtCacheEnabled && (nint)C.sqlite3_libversion_number() < 3020000) {
        conn.stmtCache = default;
        conn.stmtCacheEnabled = false;
    }

    [GoFunc("(*SQLiteDriver).Open.func4")] error exec(@string s) {
        var cs = C.CString(s);
        var rvΔ1 = C.sqlite3_exec(Ꮡdb.ValueSlot, cs, default, (@unsafe.Pointer)(default), default, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        C.free(@unsafe.Pointer.FromPinnedBox(cs));
        if (rvΔ1 != (int32)C.SQLITE_OK) {
            return lastError(Ꮡdb.ValueSlot);
        }
        return default;
    }

    {
        var err = exec(fmt.Sprintf("PRAGMA busy_timeout = %d;"u8, busyTimeout)); if (err != nil) {
            return fail(err);
        }
    }

    if (len(authCrypt) > 0) {
        var exprᴛ16 = strings.ToUpper(authCrypt);
        switch (ᐧ) {
        case {} when exprᴛ16 == "SHA1"u8: {
            {
                var err = conn.RegisterFunc("sqlite_crypt", CryptEncoderSHA1, true); if (err != nil) {
                    return fail(fmt.Errorf("CryptEncoderSHA1: %s"u8, err));
                }
            }
            break;
        }
        case {} when exprᴛ16 == "SSHA1"u8: {
            if (len(authSalt) == 0) {
                return fail(fmt.Errorf("_auth_crypt=ssha1, requires _auth_salt"u8));
            }
            {
                var err = conn.RegisterFunc("sqlite_crypt", (CryptEncoderSSHA1(authSalt)).OrTypedNilFunc(), true); if (err != nil) {
                    return fail(fmt.Errorf("CryptEncoderSSHA1: %s"u8, err));
                }
            }
            break;
        }
        case {} when exprᴛ16 == "SHA256"u8: {
            {
                var err = conn.RegisterFunc("sqlite_crypt", CryptEncoderSHA256, true); if (err != nil) {
                    return fail(fmt.Errorf("CryptEncoderSHA256: %s"u8, err));
                }
            }
            break;
        }
        case {} when exprᴛ16 == "SSHA256"u8: {
            if (len(authSalt) == 0) {
                return fail(fmt.Errorf("_auth_crypt=ssha256, requires _auth_salt"u8));
            }
            {
                var err = conn.RegisterFunc("sqlite_crypt", (CryptEncoderSSHA256(authSalt)).OrTypedNilFunc(), true); if (err != nil) {
                    return fail(fmt.Errorf("CryptEncoderSSHA256: %s"u8, err));
                }
            }
            break;
        }
        case {} when exprᴛ16 == "SHA384"u8: {
            {
                var err = conn.RegisterFunc("sqlite_crypt", CryptEncoderSHA384, true); if (err != nil) {
                    return fail(fmt.Errorf("CryptEncoderSHA384: %s"u8, err));
                }
            }
            break;
        }
        case {} when exprᴛ16 == "SSHA384"u8: {
            if (len(authSalt) == 0) {
                return fail(fmt.Errorf("_auth_crypt=ssha384, requires _auth_salt"u8));
            }
            {
                var err = conn.RegisterFunc("sqlite_crypt", (CryptEncoderSSHA384(authSalt)).OrTypedNilFunc(), true); if (err != nil) {
                    return fail(fmt.Errorf("CryptEncoderSSHA384: %s"u8, err));
                }
            }
            break;
        }
        case {} when exprᴛ16 == "SHA512"u8: {
            {
                var err = conn.RegisterFunc("sqlite_crypt", CryptEncoderSHA512, true); if (err != nil) {
                    return fail(fmt.Errorf("CryptEncoderSHA512: %s"u8, err));
                }
            }
            break;
        }
        case {} when exprᴛ16 == "SSHA512"u8: {
            if (len(authSalt) == 0) {
                return fail(fmt.Errorf("_auth_crypt=ssha512, requires _auth_salt"u8));
            }
            {
                var err = conn.RegisterFunc("sqlite_crypt", (CryptEncoderSSHA512(authSalt)).OrTypedNilFunc(), true); if (err != nil) {
                    return fail(fmt.Errorf("CryptEncoderSSHA512: %s"u8, err));
                }
            }
            break;
        }}

    }

    {
        var err = conn.Authenticate(authUser, authPass); if (err != nil) {
            return fail(err);
        }
    }

    {
        var err = conn.RegisterFunc("authenticate", conn.authenticate, true); if (err != nil) {
            return fail(err);
        }
    }
    {
        var err = conn.RegisterFunc("auth_user_add", conn.authUserAdd, true); if (err != nil) {
            return fail(err);
        }
    }
    {
        var err = conn.RegisterFunc("auth_user_change", conn.authUserChange, true); if (err != nil) {
            return fail(err);
        }
    }
    {
        var err = conn.RegisterFunc("auth_user_delete", conn.authUserDelete, true); if (err != nil) {
            return fail(err);
        }
    }

    {
        var err = conn.RegisterFunc("auth_enabled", conn.authEnabled, true); if (err != nil) {
            return fail(err);
        }
    }

    if (autoVacuum > -1) {
        var err = exec(fmt.Sprintf("PRAGMA auto_vacuum = %d;"u8, autoVacuum)); if (err != nil) {
            return fail(err);
        }
    }

    if (authCreate) {
        if (len(authUser) == 0) {
            return fail(fmt.Errorf("Missing '_auth_user' while user authentication was requested with '_auth'"u8));
        }
        if (len(authPass) == 0) {
            return fail(fmt.Errorf("Missing '_auth_pass' while user authentication was requested with '_auth'"u8));
        }

        var authExists = conn.AuthEnabled();
        if (!authExists) {
            var err = conn.AuthUserAdd(authUser, authPass, true); if (err != nil) {
                return fail(err);
            }
        }
    }

    if (caseSensitiveLike > -1) {
        var err = exec(fmt.Sprintf("PRAGMA case_sensitive_like = %d;"u8, caseSensitiveLike)); if (err != nil) {
            return fail(err);
        }
    }

    if (deferForeignKeys > -1) {
        var err = exec(fmt.Sprintf("PRAGMA defer_foreign_keys = %d;"u8, deferForeignKeys)); if (err != nil) {
            return fail(err);
        }
    }

    if (foreignKeys > -1) {
        var err = exec(fmt.Sprintf("PRAGMA foreign_keys = %d;"u8, foreignKeys)); if (err != nil) {
            return fail(err);
        }
    }

    if (ignoreCheckConstraints > -1) {
        var err = exec(fmt.Sprintf("PRAGMA ignore_check_constraints = %d;"u8, ignoreCheckConstraints)); if (err != nil) {
            return fail(err);
        }
    }

    if (journalMode != ""u8) {
        var err = exec(fmt.Sprintf("PRAGMA journal_mode = %s;"u8, journalMode)); if (err != nil) {
            return fail(err);
        }
    }

    {
        var err = exec(fmt.Sprintf("PRAGMA locking_mode = %s;"u8, lockingMode)); if (err != nil) {
            return fail(err);
        }
    }

    if (queryOnly > -1) {
        var err = exec(fmt.Sprintf("PRAGMA query_only = %d;"u8, queryOnly)); if (err != nil) {
            return fail(err);
        }
    }

    if (recursiveTriggers > -1) {
        var err = exec(fmt.Sprintf("PRAGMA recursive_triggers = %d;"u8, recursiveTriggers)); if (err != nil) {
            return fail(err);
        }
    }

    if (secureDelete != "DEFAULT"u8) {
        var err = exec(fmt.Sprintf("PRAGMA secure_delete = %s;"u8, secureDelete)); if (err != nil) {
            return fail(err);
        }
    }

    {
        var err = exec(fmt.Sprintf("PRAGMA synchronous = %s;"u8, synchronousMode)); if (err != nil) {
            return fail(err);
        }
    }

    if (writableSchema > -1) {
        var err = exec(fmt.Sprintf("PRAGMA writable_schema = %d;"u8, writableSchema)); if (err != nil) {
            return fail(err);
        }
    }

    if (cacheSize != nil) {
        var err = exec(fmt.Sprintf("PRAGMA cache_size = %d;"u8, cacheSize.Value)); if (err != nil) {
            return fail(err);
        }
    }

    if (len(d.Extensions) > 0) {
        var err = conn.loadExtensions(d.Extensions); if (err != nil) {
            return fail(err);
        }
    }

    if (d.ConnectHook != nil) {
        var err = d.ConnectHook(conn); if (err != nil) {
            return fail(err);
        }
    }
    runtime.SetFinalizer(conn.OrTypedNil(), ((Func<ж<SQLiteConn>, error>)(sqlite3_package.Close⁔)));
    return (new SQLiteConnжConn(conn), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error Close⁔(/*this*/ ж<SQLiteConn> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.mu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;
    if (c.db == nil) {
        return default;
    }
    runtime.SetFinalizer(Ꮡc.OrTypedNil(), default);
    c.closeCachedStmtsLocked();
    var rv = C.sqlite3_close_v2(c.db, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_OK) {
        return lastError(c.db);
    }
    deleteHandles(Ꮡc);
    c.authorizerMu.Lock();
    c.authorizerHandle = default;
    c.authorizerMu.Unlock();
    c.db = default;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static bool dbConnOpen⁔(/*this*/ ж<SQLiteConn> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    if (Ꮡc == nil) {
        return false;
    }
    c.mu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;
    return c.db != nil;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static ж<SQLiteStmt> takeCachedStmt⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string query) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    if (Ꮡc == nil || query == ""u8 || !c.stmtCacheEnabled) {
        return default;
    }

    c.mu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;

    if (c.db == nil) {
        return default;
    }
    for (nint i = len(c.stmtCache) - 1; i >= 0; i--) {
        var s = c.stmtCache[i];
        if (s.cacheKey != query) {
            continue;
        }
        nint n = len(c.stmtCache);
        copy(c.stmtCache.slice(i, n - 1), c.stmtCache.slice(i + 1, n));
        c.stmtCache[n - 1] = default;
        c.stmtCache = c.stmtCache.slice(0, n - 1);
        s.closed = false;
        s.cls = false;
        return s;
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static bool putCachedStmt⁔(/*this*/ ж<SQLiteConn> Ꮡc, ж<SQLiteStmt> Ꮡs) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var s = ref Ꮡs.DerefOrNull();

    if (Ꮡc == nil || Ꮡs == nil || s.s == nil || s.cacheKey == ""u8) {
        return false;
    }

    c.mu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;

    return c.putCachedStmtLocked(Ꮡs);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static bool putCachedStmtLocked⁔(/*this*/ ref SQLiteConn c, ж<SQLiteStmt> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (c.db == nil) {
        return false;
    }
    var rv = C._sqlite3_reset_clear(s.s, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_ROW && rv != (int32)C.SQLITE_OK && rv != (int32)C.SQLITE_DONE) {
        return false;
    }
    if (len(c.stmtCache) == cap(c.stmtCache)) {
        finalizeCachedStmt(c.stmtCache[0]);
        copy(c.stmtCache, c.stmtCache[1..]);
        c.stmtCache = c.stmtCache.slice(0, len(c.stmtCache) - 1);
    }
    c.stmtCache = append(c.stmtCache, Ꮡs);
    return true;
}

internal static void closeCachedStmtsLocked⁔(/*this*/ ref SQLiteConn c) {
    foreach (var (i, s) in range(c.stmtCache)) {
        c.stmtCache[i] = default;
        finalizeCachedStmt(s);
    }
    c.stmtCache = c.stmtCache[..0];
}

internal static void finalizeCachedStmt(ж<SQLiteStmt> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (Ꮡs == nil) {
        return;
    }
    runtime.SetFinalizer(Ꮡs.OrTypedNil(), default);
    Ꮡs.freeScratch();
    if (s.s != nil) {
        C.sqlite3_finalize(s.s, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        s.s = default;
    }
    s.c = default;
    s.closed = true;
}

internal static (driver.Stmt, error) Prepare⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string query) {
    return Ꮡc.prepare(context.Background(), query);
}

internal static (driver.Stmt, error) prepare⁔(/*this*/ ж<SQLiteConn> Ꮡc, context.Context ctx, @string query) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    var pquery = C.CString(query);
    defer(C.free, @unsafe.Pointer.FromPinnedBox(pquery), ref ᒐ);
    ref var s = ref heap<ж<Cꓸsqlite3_stmt>>(out var Ꮡs);
    ref var tail = ref heap<ж<C.@char>>(out var Ꮡtail);
    var rv = C._sqlite3_prepare_v2_internal(c.db, pquery, (C.@int)(((C.@int)(int32)len(query))), Ꮡs, Ꮡtail, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_OK) {
        return (default, c.lastError());
    }
    ref var t = ref heap(new @string(), out var Ꮡt);
    if (tail != nil && tail.Value != (rune)'\u0000') {
        t = strings.TrimSpace(C.GoString(tail));
    }
    var ss = Ꮡ(new SQLiteStmt(c: Ꮡc, s: s, t: t));
    if (s != nil) {
        ss.numInput = (int32)C.sqlite3_bind_parameter_count(s, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
    runtime.SetFinalizer(ss.OrTypedNil(), ((Func<ж<SQLiteStmt>, error>)(sqlite3_package.Close⁔)));
    return (new SQLiteStmtжStmt(ss), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (driver.Stmt, error) prepareWithCache⁔(/*this*/ ж<SQLiteConn> Ꮡc, context.Context ctx, @string query) {
    ref var c = ref Ꮡc.DerefOrNull();

    var stmtΔ1 = Ꮡc.takeCachedStmt(query); if (stmtΔ1 != nil) {
        return (new SQLiteStmtжStmt(stmtΔ1), default);
    }
    var (stmt, err) = Ꮡc.prepare(ctx, query);
    if (err != nil) {
        return (default, err);
    }
    var ss = stmt._<ж<SQLiteStmt>>();
    if (ss.t == ""u8 && c.stmtCacheEnabled) {
        ss.cacheKey = query;
    }
    return (new SQLiteStmtжStmt(ss), default);
}

public static UntypedInt SQLITE_LIMIT_LENGTH => /* (_Ciconst_SQLITE_LIMIT_LENGTH) */ 0;
public static UntypedInt SQLITE_LIMIT_SQL_LENGTH => /* (_Ciconst_SQLITE_LIMIT_SQL_LENGTH) */ 1;
public static UntypedInt SQLITE_LIMIT_COLUMN => /* (_Ciconst_SQLITE_LIMIT_COLUMN) */ 2;
public static UntypedInt SQLITE_LIMIT_EXPR_DEPTH => /* (_Ciconst_SQLITE_LIMIT_EXPR_DEPTH) */ 3;
public static UntypedInt SQLITE_LIMIT_COMPOUND_SELECT => /* (_Ciconst_SQLITE_LIMIT_COMPOUND_SELECT) */ 4;
public static UntypedInt SQLITE_LIMIT_VDBE_OP => /* (_Ciconst_SQLITE_LIMIT_VDBE_OP) */ 5;
public static UntypedInt SQLITE_LIMIT_FUNCTION_ARG => /* (_Ciconst_SQLITE_LIMIT_FUNCTION_ARG) */ 6;
public static UntypedInt SQLITE_LIMIT_ATTACHED => /* (_Ciconst_SQLITE_LIMIT_ATTACHED) */ 7;
public static UntypedInt SQLITE_LIMIT_LIKE_PATTERN_LENGTH => /* (_Ciconst_SQLITE_LIMIT_LIKE_PATTERN_LENGTH) */ 8;
public static UntypedInt SQLITE_LIMIT_VARIABLE_NUMBER => /* (_Ciconst_SQLITE_LIMIT_VARIABLE_NUMBER) */ 9;
public static UntypedInt SQLITE_LIMIT_TRIGGER_DEPTH => /* (_Ciconst_SQLITE_LIMIT_TRIGGER_DEPTH) */ 10;
public static UntypedInt SQLITE_LIMIT_WORKER_THREADS => /* (_Ciconst_SQLITE_LIMIT_WORKER_THREADS) */ 11;

internal static @string GetFilename⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string schemaName) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!Ꮡc.dbConnOpen()) {
        return "";
    }
    if (schemaName == ""u8) {
        schemaName = "main";
    }
    var cSchema = C.CString(schemaName);
    defer(C.free, @unsafe.Pointer.FromPinnedBox(cSchema), ref ᒐ);
    return C.GoString(C.sqlite3_db_filename(c.db, cSchema, ᴍwindow0: global::go.golib.GoCgoWindow.Variable));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static nint GetLimit⁔(/*this*/ ж<SQLiteConn> Ꮡc, nint id) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!Ꮡc.dbConnOpen()) {
        return -1;
    }
    return (nint)C._sqlite3_limit(c.db, (C.@int)(((C.@int)(int32)id)), (C.@int)(((C.@int)(-1))), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
}

internal static nint SetLimit⁔(/*this*/ ж<SQLiteConn> Ꮡc, nint id, nint newVal) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!Ꮡc.dbConnOpen()) {
        return -1;
    }
    return (nint)C._sqlite3_limit(c.db, (C.@int)(((C.@int)(int32)id)), (C.@int)(((C.@int)(int32)newVal)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
}

internal static error SetFileControlInt⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string dbName, nint op, nint arg) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!Ꮡc.dbConnOpen()) {
        return errConnClosed;
    }
    if (dbName == ""u8) {
        dbName = "main";
    }

    var cDBName = C.CString(dbName);
    defer(C.free, @unsafe.Pointer.FromPinnedBox(cDBName), ref ᒐ);

    ref var cArg = ref heap<C.@int>((C.@int)(int32)arg, out var ᏑcArg);
    var rv = C.sqlite3_file_control(c.db, cDBName, (C.@int)(((C.@int)(int32)op)), @unsafe.Pointer.FromPinnedBox(ᏑcArg), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_OK) {
        return c.lastError();
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error SetFileControlInt64⁔(/*this*/ ж<SQLiteConn> Ꮡc, @string dbName, nint op, int64 arg) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!Ꮡc.dbConnOpen()) {
        return errConnClosed;
    }
    if (dbName == ""u8) {
        dbName = "main";
    }

    var cDBName = C.CString(dbName);
    defer(C.free, @unsafe.Pointer.FromPinnedBox(cDBName), ref ᒐ);

    ref var cArg = ref heap<Cꓸsqlite3_int64>((Cꓸsqlite3_int64)arg, out var ᏑcArg);
    var rv = C.sqlite3_file_control(c.db, cDBName, (C.@int)(((C.@int)(int32)op)), @unsafe.Pointer.FromPinnedBox(ᏑcArg), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_OK) {
        return c.lastError();
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void freeScratch⁔(/*this*/ ж<SQLiteStmt> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (s.argBuf != nil) {
        C.free(s.argBuf);
        s.argBuf = default;
        s.argBufCap = 0;
    }
    if (s.colvals != nil) {
        C.free(@unsafe.Pointer.FromPinnedBox(s.colvals));
        s.colvals = default;
        s.colvalsCap = 0;
    }
}

internal static error Close⁔(/*this*/ ж<SQLiteStmt> Ꮡs) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.mu.Lock();
    /* defer s.mu.Unlock() */ ᒐd1 = true;
    if (s.closed) {
        return default;
    }
    s.closed = true;
    runtime.SetFinalizer(Ꮡs.OrTypedNil(), default);
    var conn = s.c;
    var stmt = s.s;
    if (stmt == nil) {
        s.c = default;
        return default;
    }
    if (s.cacheKey != ""u8) {
        conn.Ꮡmu.Lock();
        if (conn.db == nil) {
            conn.Ꮡmu.Unlock();
            return errors.New("sqlite statement with already closed database connection");
        }
        if (conn.putCachedStmtLocked(Ꮡs)) {
            conn.Ꮡmu.Unlock();
            return default;
        }
        conn.Ꮡmu.Unlock();
    } else if (!conn.dbConnOpen()) {
        return errors.New("sqlite statement with already closed database connection");
    }
    s.s = default;
    s.c = default;
    Ꮡs.freeScratch();
    var rv = C.sqlite3_finalize(stmt, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_OK) {
        return conn.lastError();
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static nint NumInput⁔(/*this*/ ref SQLiteStmt s) {
    return (nint)s.numInput;
}

internal static readonly ж<slice<byte>> ᏑplaceHolder = new StaticBox<slice<byte>>([0]);
internal static ref slice<byte> placeHolder => ref ((StaticBox<slice<byte>>)ᏑplaceHolder).ValueSlot;

internal static C.@int bindText(ж<Cꓸsqlite3_stmt> s, C.@int n, @string v) {
    if (len(v) == 0) {
        return C._sqlite3_bind_text(s, (C.@int)(n), Ꮡ(placeHolder, 0).Reinterpret<byte, C.@char>(), (Cꓸsqlite3_uint64)(((C.ulonglong)0)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
    return C._sqlite3_bind_text(s, (C.@int)(n), @unsafe.StringData(v).Reinterpret<byte, C.@char>(), (Cꓸsqlite3_uint64)(((Cꓸsqlite3_uint64)(uint64)len(v))), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
}

internal static C.@int bindValue(ж<Cꓸsqlite3_stmt> s, C.@int n, driverꓸValue value) {
    switch (value.type()) {
    case null: {
        return C.sqlite3_bind_null(s, (C.@int)(n), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
    case @string v: {
        return bindText(s, n, v);
    }
    case int64 v: {
        return C.sqlite3_bind_int64(s, (C.@int)(n), (Cꓸsqlite3_int64)(((Cꓸsqlite3_int64)v)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
    case bool v: {
        if (v) {
            return C.sqlite3_bind_int(s, (C.@int)(n), (C.@int)(1), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        }
        return C.sqlite3_bind_int(s, (C.@int)(n), (C.@int)(0), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
    case float64 v: {
        return C.sqlite3_bind_double(s, (C.@int)(n), (C.@double)(((C.@double)v)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
    case slice<byte> vᴛ1: {
        ref var v = ref heap(vᴛ1, out var Ꮡv);
        if (v == nil) {
            return C.sqlite3_bind_null(s, (C.@int)(n), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        }
        nint ln = len(v);
        if (ln == 0) {
            v = placeHolder;
        }
        return C._sqlite3_bind_blob(s, (C.@int)(n), @unsafe.Pointer.FromPinnedBox(Ꮡ((Ꮡv.ValueSlot), 0)), (Cꓸsqlite3_uint64)(((Cꓸsqlite3_uint64)(uint64)ln)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
    case time.Time v: {
        array<byte> buf = new(64);
        var b = v.AppendFormat(buf[..0], SQLiteTimestampFormats[0]);
        if (len(b) == 0) {
            return C._sqlite3_bind_text(s, (C.@int)(n), Ꮡ(placeHolder, 0).Reinterpret<byte, C.@char>(), (Cꓸsqlite3_uint64)(((C.ulonglong)0)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        }
        return C._sqlite3_bind_text(s, (C.@int)(n), Ꮡ(b, 0).Reinterpret<byte, C.@char>(), (Cꓸsqlite3_uint64)(((Cꓸsqlite3_uint64)(uint64)len(b))), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
    default: {
        var v = value;
        return C.SQLITE_MISUSE;
    }}
}

internal static /*[3]*/ array<nint> bindNamedIndices⁔(/*this*/ ж<SQLiteStmt> Ꮡs, @string name) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (s.namedParams == nil) {
        s.namedParams = GoReflect.WithMapElemDims(new map<@string, array<nint>>(), 3);
    } else if (s.namedParams[name, () => new array<nint>(3), ꟷ].ΔCopy() is (var indicesΔ1, true)) {
        return indicesΔ1.Clone();
    }

    var buf = new slice<byte>(1 + len(name) + 1);
    copy(buf[1..], name);
    buf[len(buf) - 1] = 0;
    var cname = Ꮡ(buf, 0).Reinterpret<byte, C.@char>();

    array<nint> indices = new(3);
    var prefixes = array<byte>([(byte)':', (byte)'@', (byte)'$']);
    foreach (var (i, p) in range(prefixes.ΔRangeSnapshot())) {
        buf[0] = p;
        indices[i] = (nint)C.sqlite3_bind_parameter_index(s.s, cname, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
    s.namedParams[name] = indices.Clone();
    return indices.Clone();
}

internal static slice<driver.NamedValue> stmtArgs(slice<driver.NamedValue> args, nint start, nint na) {
    if (na == 0) {
        return default;
    }

    nint end = start + na;
    var hasNamedOutside = false;
    foreach (var i in range(len(args))) {
        if (args[i].Name != ""u8 && (i < start || i >= end)) {
            hasNamedOutside = true;
            break;
        }
    }
    if (start == 0 && !hasNamedOutside) {
        return args.slice(start, end);
    }

    var stmtArgs = new slice<driver.NamedValue>(0, len(args));
    stmtArgs = appendꓸꓸꓸ(stmtArgs, args.slice(start, end));
    foreach (var i in range(len(args))) {
        if (args[i].Name != ""u8 && (i < start || i >= end)) {
            stmtArgs = append(stmtArgs, args[i]);
        }
    }
    foreach (var i in range(len(stmtArgs))) {
        stmtArgs[i].Ordinal = i + 1;
    }
    return stmtArgs;
}

internal static error bindError⁔(/*this*/ ref SQLiteStmt s, driverꓸValue v) {
    var err = s.c.lastError(); if (err != nil) {
        return err;
    }
    return fmt.Errorf("sqlite3: unsupported bind type %T"u8, v);
}

internal static error bind⁔(/*this*/ ж<SQLiteStmt> Ꮡs, slice<driver.NamedValue> args) {
    ref var s = ref Ꮡs.DerefOrNull();

    var rv = C._sqlite3_reset_clear(s.s, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_ROW && rv != (int32)C.SQLITE_OK && rv != (int32)C.SQLITE_DONE) {
        return s.c.lastError();
    }

    var hasNamed = false;
    foreach (var i in range(len(args))) {
        if (args[i].Name != ""u8) {
            hasNamed = true;
            break;
        }
    }

    if (!hasNamed) {
        foreach (var (_, arg) in range(args)) {
            var n = (C.@int)(int32)arg.Ordinal;
            rv = bindValue(s.s, n, arg.Value);
            if (rv != (int32)C.SQLITE_OK) {
                return s.bindError(arg.Value);
            }
        }
        return default;
    }

    foreach (var (_, arg) in range(args)) {
        if (arg.Name == ""u8) {
            rv = bindValue(s.s, (C.@int)(int32)arg.Ordinal, arg.Value);
            if (rv != (int32)C.SQLITE_OK) {
                return s.bindError(arg.Value);
            }
            continue;
        }
        var indices = Ꮡs.bindNamedIndices(arg.Name);
        foreach (var (_, idx) in range(indices.ΔRangeSnapshot())) {
            if (idx == 0) {
                continue;
            }
            rv = bindValue(s.s, (C.@int)(int32)idx, arg.Value);
            if (rv != (int32)C.SQLITE_OK) {
                return s.bindError(arg.Value);
            }
        }
    }
    return default;
}

internal static (driver.Rows, error) Query⁔(/*this*/ ж<SQLiteStmt> Ꮡs, slice<driverꓸValue> args) {
    return Ꮡs.query(context.Background(), valueToNamedValue(args));
}

internal static (driver.Rows, error) query⁔(/*this*/ ж<SQLiteStmt> Ꮡs, context.Context ctx, slice<driver.NamedValue> args) {
    ref var s = ref Ꮡs.DerefOrNull();

    var rows = Ꮡ(new SQLiteRows(
        s: Ꮡs,
        cls: s.cls,
        ctx: ctx,
        pendingStep: -1
    ));
    var (rv, err) = rows.bindAndFirstStepLocked(args);
    if (err != nil) {
        return (default, err);
    }
    rows.pendingStep = rv;

    return (new SQLiteRowsжRows(rows), default);
}

internal static bool marshalFusedArgs⁔(/*this*/ ж<SQLiteStmt> Ꮡs, slice<driver.NamedValue> args, slice<Cꓸsqlite3_go_col> cargs) {
    ref var s = ref Ꮡs.DerefOrNull();

    nint need = 0;
    foreach (var i in range(len(args))) {
        if (args[i].Name != ""u8 || args[i].Ordinal != i + 1) {
            return false;
        }
        switch (args[i].Value.type()) {
        case @string v: {
            need += len(v);
            break;
        }
        case slice<byte> v: {
            need += len(v);
            break;
        }
        case time.Time v: {
            need += len(SQLiteTimestampFormats[0]) + 16;
            break;
        }}
    }
    if (need > s.argBufCap) {
        if (s.argBuf != nil) {
            C.free(s.argBuf);
        }
        s.argBuf = C.malloc((Cꓸsize_t)(uint64)need);
        if (s.argBuf == nil) {
            s.argBufCap = 0;
            throw panic("sqlite3: failed to allocate argument buffer");
        }
        s.argBufCap = need;
    }
    slice<byte> buf = default;
    if (s.argBufCap > 0) {
        buf = @unsafe.Slice(@unsafe.Pointer.To<byte>(s.argBuf), s.argBufCap);
    }
    nint off = 0;
    var bufʗ1 = buf;
    [GoFunc("(*SQLiteStmt).marshalFusedArgs.func2")] void putBytes(ж<Cꓸsqlite3_go_col> a, slice<byte> b) {
        a.ptr = Ꮡs.Value.argBuf;
        if (len(b) > 0) {
            a.ptr = @unsafe.Add(Ꮡs.Value.argBuf, off);
            off += copy(bufʗ1.slice(off), b);
        }
        a.n = (C.@int)(int32)len(b);
    }
    foreach (var i in range(len(args))) {
        var a = Ꮡ(cargs, i);
        switch (args[i].Value.type()) {
        case null: {
            a.typ = C.SQLITE_NULL;
            break;
        }
        case int64 v: {
            a.typ = C.SQLITE_INTEGER;
            a.i64 = (Cꓸsqlite3_int64)v;
            break;
        }
        case bool v: {
            a.typ = C.SQLITE_INTEGER;
            if (v) {
                a.i64 = 1;
            } else {
                a.i64 = 0;
            }
            break;
        }
        case float64 v: {
            a.typ = C.SQLITE_FLOAT;
            a.f64 = (C.@double)v;
            break;
        }
        case @string v: {
            if (s.argBuf == nil) {
                return false;
            }
            a.typ = C.SQLITE_TEXT;
            putBytes(a, @unsafe.Slice(@unsafe.StringData(v), len(v)));
            break;
        }
        case slice<byte> v: {
            if (v == nil) {
                a.typ = C.SQLITE_NULL;
                break;
            }
            if (s.argBuf == nil) {
                return false;
            }
            a.typ = C.SQLITE_BLOB;
            putBytes(a, v);
            break;
        }
        case time.Time v: {
            array<byte> tmp = new(64);
            a.typ = C.SQLITE_TEXT;
            putBytes(a, v.AppendFormat(tmp[..0], SQLiteTimestampFormats[0]));
            break;
        }
        default: {
            var v = args[i].Value;
            return false;
        }}
    }
    return true;
}

internal static (int64, error) LastInsertId⁔(/*this*/ ref SQLiteResult r) {
    return (r.id, default);
}

internal static (int64, error) RowsAffected⁔(/*this*/ ref SQLiteResult r) {
    return (r.changes, default);
}

internal static (driver.Result, error) Exec⁔(/*this*/ ж<SQLiteStmt> Ꮡs, slice<driverꓸValue> args) {
    return Ꮡs.exec(context.Background(), valueToNamedValue(args));
}

internal static slice<driver.NamedValue> valueToNamedValue(slice<driverꓸValue> args) {
    var list = new slice<driver.NamedValue>(len(args));
    foreach (var (i, v) in range(args)) {
        list[i] = new driver.NamedValue(
            Ordinal: i + 1,
            Value: v
        );
    }
    return list;
}

internal static bool isInterruptErr(error err) {
    var (sqliteErr, ok) = err._<Error>(ᐧ);
    if (ok) {
        return sqliteErr.Code == ErrInterrupt;
    }
    return false;
}

internal static partial (driver.Result, error) exec⁔(/*this*/ ж<SQLiteStmt> Ꮡs, context.Context ctx, slice<driver.NamedValue> args) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (ctx.Done() == nil) {
        return Ꮡs.execSync(args);
    }

    var sema = new channel<EmptyStruct>(0);
    ref var r = ref heap<driver.Result>(out var Ꮡr);
    ref var err = ref heap<error>(out var Ꮡerr);
    var argsʗ1 = args;
    var semaʗ1 = sema;
    goǃ([GoFunc("(*SQLiteStmt).exec.func1")] () => {
        (Ꮡr.ValueSlot, Ꮡerr.ValueSlot) = Ꮡs.execSync(argsʗ1);
        close(semaʗ1);
    });
    var semaᴛ1 = sema;
    var selᴛ2 = ctx.Done();
    switch (select(ᐸꟷ(semaᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ2, ꓸꓸꓸ))) {
    case 0 when semaᴛ1.ꟷᐳ(out _): {
        return (r, err);
    }
    case 1 when selᴛ2.ꟷᐳ(out _): {
        var semaᴛ2 = sema;
        switch (builtin.trySelect(ᐸꟷ(semaᴛ2, ꓸꓸꓸ))) {
        case 0 when semaᴛ2.ꟷᐳ(out _): {
            return (r, err);
        }
        default: {
            C.sqlite3_interrupt(s.c.db, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
            ᐸꟷ(sema);
            if (isInterruptErr(err)) {
                return (default, ctx.Err());
            }
            return (r, err);
        }}
        break;
    }}
    return default;
}

internal static (driver.Result, error) execSync⁔(/*this*/ ж<SQLiteStmt> Ꮡs, slice<driver.NamedValue> args) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var err = Ꮡs.bind(args); if (err != nil) {
            C._sqlite3_reset_clear(s.s, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
            return (default, err);
        }
    }

    ref var rowid = ref heap(new C.longlong(), out var Ꮡrowid);
    ref var changes = ref heap(new C.longlong(), out var Ꮡchanges);
    var rv = C._sqlite3_step_row_internal(s.s, Ꮡrowid, Ꮡchanges, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_ROW && rv != (int32)C.SQLITE_OK && rv != (int32)C.SQLITE_DONE) {
        var err = s.c.lastError();
        C._sqlite3_reset_clear(s.s, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        return (default, err);
    }

    return (new SQLiteResultжResult(Ꮡ(new SQLiteResult(id: (int64)rowid, changes: (int64)changes))), default);
}

internal static bool Readonly⁔(/*this*/ ж<SQLiteStmt> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    return C.sqlite3_stmt_readonly(s.s, ᴍwindow0: global::go.golib.GoCgoWindow.Variable) == 1;
}

internal static error Close⁔(/*this*/ ж<SQLiteRows> Ꮡrc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var rc = ref Ꮡrc.DerefOrNull();

    rc.closemu.Lock();
    /* defer rc.closemu.Unlock() */ ᒐd1 = true;
    rc.stopWatchingCancellation();
    var s = rc.s;
    if (s == nil) {
        return default;
    }
    rc.s = default;
    rc.colvals = default;
    s.Ꮡmu.Lock();
    if (s.closed) {
        s.Ꮡmu.Unlock();
        return default;
    }
    if (rc.cls) {
        s.Ꮡmu.Unlock();
        return s.Close();
    }
    var rv = C.sqlite3_reset(s.s, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    if (rv != (int32)C.SQLITE_OK) {
        s.Ꮡmu.Unlock();
        return s.c.lastError();
    }
    s.Ꮡmu.Unlock();
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡrc.DerefOrNull().closemu.Unlock(); ᒐ.Run(); } }

internal static void interruptActiveRows⁔(/*this*/ ж<SQLiteConn> Ꮡc, ж<SQLiteRows> rows) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.mu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;
    if (c.activeRows == rows && c.db != nil) {
        C.sqlite3_interrupt(c.db, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static partial void stopWatchingCancellation⁔(/*this*/ ref SQLiteRows rc) {
    if (rc.stopCancellation == nil) {
        return;
    }
    rc.stopCancellation();
    rc.stopCancellation = default;
}

internal static void startStepping⁔(/*this*/ ж<SQLiteRows> Ꮡrc) {
    ref var rc = ref Ꮡrc.DerefOrNull();

    var conn = rc.s.c;
    conn.Ꮡmu.Lock();
    conn.activeRows = Ꮡrc;
    conn.Ꮡmu.Unlock();
}

internal static void finishStepping⁔(/*this*/ ж<SQLiteRows> Ꮡrc) {
    ref var rc = ref Ꮡrc.DerefOrNull();

    var conn = rc.s.c;
    conn.Ꮡmu.Lock();
    if (conn.activeRows == Ꮡrc) {
        conn.activeRows = default;
    }
    conn.Ꮡmu.Unlock();
}

internal static bool cacheMetadata⁔(/*this*/ ref SQLiteStmt s) {
    return !s.cls || s.cacheKey != ""u8;
}

internal static slice<@string> columnNamesLocked⁔(/*this*/ ж<SQLiteStmt> Ꮡs, nint n) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (s.metadata == nil) {
        s.metadata = Ꮡ(new sqliteStmtMetadata());
    }
    if (len(s.metadata.cols) != n) {
        s.metadata.cols = new slice<@string>(n);
        {
            nint i = default;
            foreach (var iᴛ1 in range(len(s.metadata.cols))) {
                i = iᴛ1;
                var evalᴛ1 = C.sqlite3_column_name(s.s, (C.@int)(((C.@int)(int32)i)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
                var evalᴛ2 = C.GoString(evalᴛ1);
                s.metadata.cols[i] = evalᴛ2;
            }
        }
    }
    return s.metadata.cols;
}

internal static slice<@string> declTypesLocked⁔(/*this*/ ж<SQLiteStmt> Ꮡs, nint n) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (s.metadata == nil) {
        s.metadata = Ꮡ(new sqliteStmtMetadata());
    }
    if (len(s.metadata.decltype) != n) {
        s.metadata.decltype = new slice<@string>(n);
        {
            nint i = default;
            foreach (var iᴛ1 in range(len(s.metadata.decltype))) {
                i = iᴛ1;
                var evalᴛ1 = C.sqlite3_column_decltype(s.s, (C.@int)(((C.@int)(int32)i)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
                var evalᴛ2 = C.GoString(evalᴛ1);
                var evalᴛ3 = strings.ToLower(evalᴛ2);
                s.metadata.decltype[i] = evalᴛ3;
            }
        }
    }
    return s.metadata.decltype;
}

internal static slice<@string> Columns⁔(/*this*/ ж<SQLiteRows> Ꮡrc) { GoFrame ᒐ = default; try {
    ref var rc = ref Ꮡrc.DerefOrNull();

    if (rc.s == nil) {
        return rc.cols;
    }
    rc.s.Ꮡmu.Lock();
    defer(Ꮡrc.Value.s.Ꮡmu.Unlock, ref ᒐ);
    if (rc.s.s != nil && (nint)rc.nc != len(rc.cols)) {
        if (rc.s.cacheMetadata()) {
            rc.cols = rc.s.columnNamesLocked((nint)rc.nc);
        } else {
            rc.cols = new slice<@string>(rc.nc);
            {
                nint i = default;
                foreach (var iᴛ1 in range(len(rc.cols))) {
                    i = iᴛ1;
                    var evalᴛ1 = C.sqlite3_column_name(rc.s.s, (C.@int)(((C.@int)(int32)i)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
                    var evalᴛ2 = C.GoString(evalᴛ1);
                    rc.cols[i] = evalᴛ2;
                }
            }
        }
    }
    return rc.cols;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static slice<@string> declTypes⁔(/*this*/ ж<SQLiteRows> Ꮡrc) {
    ref var rc = ref Ꮡrc.DerefOrNull();

    if (rc.s.s != nil && rc.decltype == nil) {
        if (rc.s.cacheMetadata()) {
            rc.decltype = rc.s.declTypesLocked((nint)rc.nc);
        } else {
            rc.decltype = new slice<@string>(rc.nc);
            {
                nint i = default;
                foreach (var iᴛ1 in range(len(rc.decltype))) {
                    i = iᴛ1;
                    var evalᴛ1 = C.sqlite3_column_decltype(rc.s.s, (C.@int)(((C.@int)(int32)i)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
                    var evalᴛ2 = C.GoString(evalᴛ1);
                    var evalᴛ3 = strings.ToLower(evalᴛ2);
                    rc.decltype[i] = evalᴛ3;
                }
            }
        }
    }
    return rc.decltype;
}

internal static slice<@string> DeclTypes⁔(/*this*/ ж<SQLiteRows> Ꮡrc) { GoFrame ᒐ = default; try {
    ref var rc = ref Ꮡrc.DerefOrNull();

    if (rc.s == nil) {
        return rc.decltype;
    }
    rc.s.Ꮡmu.Lock();
    defer(Ꮡrc.Value.s.Ꮡmu.Unlock, ref ᒐ);
    return Ꮡrc.declTypes();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error Next⁔(/*this*/ ж<SQLiteRows> Ꮡrc, slice<driverꓸValue> dest) { GoFrame ᒐ = default; try {
    ref var rc = ref Ꮡrc.DerefOrNull();

    if (rc.s == nil) {
        return io.EOF;
    }
    rc.s.Ꮡmu.Lock();
    defer(Ꮡrc.Value.s.Ꮡmu.Unlock, ref ᒐ);

    if (rc.s.closed) {
        return io.EOF;
    }

    var rvΔ1 = rc.pendingStep; if (rvΔ1 >= 0) {
        rc.pendingStep = -1;
        var filled = rc.pendingFilled;
        rc.pendingFilled = false;
        return Ꮡrc.readStepResult(dest, rvΔ1, filled);
    }

    if (rc.stopCancellation == nil) {
        if (rc.ctx.Done() == nil) {
            var rvΔ2 = C._sqlite3_step_values(rc.s.s, (C.@int)(((C.@int)(int32)len(dest))), rc.colvals, ᴍwindow0: global::go.golib.GoCgoWindow.Variable, ᴍwindow2: global::go.golib.GoCgoWindow.Variable);
            return Ꮡrc.readStepResult(dest, rvΔ2, true);
        }
        var conn = rc.s.c;
        var connʗ1 = conn;
        rc.stopCancellation = context.AfterFunc(rc.ctx, [GoFunc("(*SQLiteRows).Next.func2")] () => {
            connʗ1.interruptActiveRows(Ꮡrc);
        });
    }
    var errΔ1 = rc.ctx.Err(); if (errΔ1 != nil) {
        return errΔ1;
    }
    var rv = Ꮡrc.stepCancellableLocked(len(dest));
    var err = Ꮡrc.readStepResult(dest, rv, true);
    var ctxErr = rc.ctx.Err(); if (ctxErr != nil) {
        return ctxErr;
    }
    return err;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (C.@int, error) bindAndFirstStepLocked⁔(/*this*/ ж<SQLiteRows> Ꮡrc, slice<driver.NamedValue> args) { GoFrame ᒐ = default; try {
    ref var rc = ref Ꮡrc.DerefOrNull();

    var s = rc.s;
    s.Ꮡmu.Lock();
    var sʗ1 = s;
    defer(sʗ1.Ꮡmu.Unlock, ref ᒐ);

    slice<Cꓸsqlite3_go_col> cargs = default;
    var fused = true;
    if (len(args) > 0) {
        if (cap(s.cargs) < len(args)) {
            s.cargs = new slice<Cꓸsqlite3_go_col>(len(args));
        }
        cargs = s.cargs.slice(0, len(args));
        fused = s.marshalFusedArgs(args, cargs);
    }
    if (!fused) {
        var err = s.bind(args); if (err != nil) {
            return (0, err);
        }
    }

    if (rc.ctx.Done() != nil && rc.stopCancellation == nil) {
        var conn = s.c;
        var connʗ1 = conn;
        rc.stopCancellation = context.AfterFunc(rc.ctx, [GoFunc("(*SQLiteRows).bindAndFirstStepLocked.func1")] () => {
            connʗ1.interruptActiveRows(Ꮡrc);
        });
    }
    {
        var err = rc.ctx.Err(); if (err != nil) {
            rc.stopWatchingCancellation();
            return (0, err);
        }
    }
    var result = s.ᏑstepResult;
    result.Value.filled = 0;
    var cargsʗ1 = cargs;
    var resultʗ1 = result;
    var sʗ2 = s;
    [GoFunc("(*SQLiteRows).bindAndFirstStepLocked.func2")] C.@int step() {
        if (fused) {
            ж<Cꓸsqlite3_go_col> argp = default;
            if (len(cargsʗ1) > 0) {
                argp = Ꮡ(cargsʗ1, 0);
            }
            return C._sqlite3_bind_step_columns(sʗ2.s, argp, (C.@int)(((C.@int)(int32)len(cargsʗ1))), resultʗ1.of(SQLiteStmt_stepResult.Ꮡncol), resultʗ1.of(SQLiteStmt_stepResult.Ꮡrepreps), sʗ2.colvals, (C.@int)(((C.@int)sʗ2.colvalsCap)), resultʗ1.of(SQLiteStmt_stepResult.Ꮡfilled), ᴍwindow0: global::go.golib.GoCgoWindow.Variable, ᴍwindow1: global::go.golib.GoCgoWindow.Variable, ᴍwindow5: global::go.golib.GoCgoWindow.Variable);
        }
        return C._sqlite3_step_columns(sʗ2.s, resultʗ1.of(SQLiteStmt_stepResult.Ꮡncol), resultʗ1.of(SQLiteStmt_stepResult.Ꮡrepreps), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
    C.@int rv = default;
    if (rc.ctx.Done() == nil) {
        rv = step();
    } else {
        var stepʗ1 = step;
        rv = func([GoFunc("(*SQLiteRows).bindAndFirstStepLocked.func3")] C.@int () => { GoFrame ᒐ = default; try {
            Ꮡrc.startStepping();
            defer(Ꮡrc.finishStepping, ref ᒐ);
            return stepʗ1();
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } })();
    }
    {
        var err = rc.ctx.Err(); if (err != nil) {
            rc.stopWatchingCancellation();
            C._sqlite3_reset_clear(s.s, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
            return (0, err);
        }
    }
    if (rv != (int32)C.SQLITE_ROW && rv != (int32)C.SQLITE_DONE) {
        rc.stopWatchingCancellation();
        var err = s.c.lastError();
        C._sqlite3_reset_clear(s.s, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        return (0, err);
    }
    rc.nc = (int32)(~result).ncol;
    rc.pendingFilled = (~result).filled != 0;
    if ((~result).repreps != s.repreps) {
        s.repreps = result.Value.repreps;
        s.metadata = default;
    }
    if (rc.nc > 0) {
        if (rc.nc > s.colvalsCap) {
            if (s.colvals != nil) {
                C.free(@unsafe.Pointer.FromPinnedBox(s.colvals));
            }
            s.colvals = @unsafe.Pointer.To<Cꓸsqlite3_go_col>(C.malloc(((Cꓸsize_t)(uint64)rc.nc) * ((Cꓸsize_t)(uint64)/* unsafe.Sizeof(_Ctype_sqlite3_go_col{}) */ (uintptr)40)));
            if (s.colvals == nil) {
                s.colvalsCap = 0;
                C._sqlite3_reset_clear(s.s, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
                return (0, errors.New("sqlite3: failed to allocate row buffer"));
            }
            s.colvalsCap = rc.nc;
        }
        rc.colvals = s.colvals;
    }
    return (rv, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static C.@int stepCancellableLocked⁔(/*this*/ ж<SQLiteRows> Ꮡrc, nint ncol) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var rc = ref Ꮡrc.DerefOrNull();

    Ꮡrc.startStepping();
    /* defer rc.finishStepping() */ ᒐd1 = true;
    return C._sqlite3_step_values(rc.s.s, (C.@int)(((C.@int)(int32)ncol)), rc.colvals, ᴍwindow0: global::go.golib.GoCgoWindow.Variable, ᴍwindow2: global::go.golib.GoCgoWindow.Variable);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡrc.finishStepping(); ᒐ.Run(); } }

internal static error readStepResult⁔(/*this*/ ж<SQLiteRows> Ꮡrc, slice<driverꓸValue> dest, C.@int rv, bool filled) {
    ref var rc = ref Ꮡrc.DerefOrNull();

    if (rv == (int32)C.SQLITE_DONE) {
        return io.EOF;
    }
    if (rv != (int32)C.SQLITE_ROW) {
        rv = C.sqlite3_reset(rc.s.s, ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        if (rv != (int32)C.SQLITE_OK) {
            return rc.s.c.lastError();
        }
        return default;
    }

    Ꮡrc.declTypes();
    if (len(dest) == 0) {
        return default;
    }
    if (!filled) {
        C._sqlite3_column_values(rc.s.s, (C.@int)(((C.@int)(int32)len(dest))), rc.colvals, ᴍwindow0: global::go.golib.GoCgoWindow.Variable, ᴍwindow2: global::go.golib.GoCgoWindow.Variable);
    }
    var colvals = array<Cꓸsqlite3_go_col>.AliasPointer(rc.colvals, 53687091).slice(0, len(dest), len(dest));

    var decltype = rc.decltype;
    _ = decltype[len(dest) - 1];
    foreach (var i in range(len(dest))) {
        var col = Ꮡ(colvals, i);
        switch (col.typ) {
        case var ᴛ when ᴛ == (C.@int)(C.SQLITE_INTEGER): {
            var val = (int64)col.i64;
            var exprᴛ2 = decltype[i];
            switch (ᐧ) {
            case {} when exprᴛ2 == columnTimestamp || exprᴛ2 == columnDatetime || exprᴛ2 == columnDate: {
                time.Time t = default;
                if (val > 1000000000000 || val < -1000000000000) {
                    val *= (int64)time.Millisecond;
                    t = time.Unix(0, val);
                } else {
                    t = time.Unix(val, 0);
                }
                t = t.UTC();
                if (rc.s.c.loc != nil) {
                    t = t.In(rc.s.c.loc);
                }
                dest[i] = t;
                break;
            }
            case {} when exprᴛ2 == "boolean"u8: {
                dest[i] = val > 0;
                break;
            }
            default: {
                dest[i] = val;
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == (C.@int)(C.SQLITE_FLOAT): {
            dest[i] = (float64)col.f64;
            break;
        }
        case var ᴛ when ᴛ == (C.@int)(C.SQLITE_BLOB): {
            @unsafe.Pointer p = col.ptr;
            if (p == nil) {
                dest[i] = slice<byte>([]);
                continue;
            }
            var n = col.n;
            dest[i] = C.GoBytes(p, (C.@int)(n));
            break;
        }
        case var ᴛ when ᴛ == (C.@int)(C.SQLITE_NULL): {
            dest[i] = default;
            break;
        }
        case var ᴛ when ᴛ == (C.@int)(C.SQLITE_TEXT): {
            error errΔ1 = default;
            time.Time timeValΔ1 = default;

            nint n = (nint)col.n;
            @string s = C.GoStringN(@unsafe.Pointer.To<C.@char>((@unsafe.Pointer)col.ptr), (C.@int)(int32)n);

            var exprᴛ3 = decltype[i];
            switch (ᐧ) {
            case {} when exprᴛ3 == columnTimestamp || exprᴛ3 == columnDatetime || exprᴛ3 == columnDate: {
                time.Time t = default;
                s = strings.TrimSuffix(s, "Z");
                foreach (var (_, format) in range(SQLiteTimestampFormats)) {
                    (timeValΔ1, errΔ1) = time.ParseInLocation(format, s, time.UTC); if (errΔ1 == nil) {
                        t = timeValΔ1;
                        break;
                    }
                }
                if (errΔ1 != nil) {
                    t = new time.Time();
                }
                if (rc.s.c.loc != nil) {
                    t = t.In(rc.s.c.loc);
                }
                dest[i] = t;
                break;
            }
            default: {
                dest[i] = s;
                break;
            }}

            break;
        }}

    }
    return default;
}

} // end sqlite3_package
