// Copyright (C) 2019 Yasuhiro Matsumoto <mattn.jp@gmail.com>.
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file.

namespace go.github.com.mattn.go_sqlite3;

// import _ "unsafe" (nothing to initialize)
using math = math_package;
using @unsafe = unsafe_package;
using C = sqlite3ꓸC_package;

partial class sqlite3_package {

internal const bool i64 = /* unsafe.Sizeof(int(0)) > 4 */ true;

partial struct SQLiteContext /*global::go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.struct_sqlite3_context*/;

internal static void ResultBool⁔(/*this*/ ж<SQLiteContext> Ꮡc, bool b) {
    if (b) {
        Ꮡc.ResultInt(1);
    } else {
        Ꮡc.ResultInt(0);
    }
}

internal static void ResultBlob⁔(/*this*/ ж<SQLiteContext> Ꮡc, slice<byte> b) {
    if (i64 && len(b) > math.MaxInt32) {
        C.sqlite3_result_error_toobig(Ꮡc.Reinterpret<SQLiteContext, Cꓸsqlite3_context>(), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        return;
    }
    ж<byte> p = default;
    if (len(b) > 0) {
        p = Ꮡ(b, 0);
    }
    C.my_result_blob(Ꮡc.Reinterpret<SQLiteContext, Cꓸsqlite3_context>(), @unsafe.Pointer.FromPinnedBox(p), (C.@int)(((C.@int)(int32)len(b))), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
}

internal static void ResultDouble⁔(/*this*/ ж<SQLiteContext> Ꮡc, float64 d) {
    C.sqlite3_result_double(Ꮡc.Reinterpret<SQLiteContext, Cꓸsqlite3_context>(), (C.@double)(((C.@double)d)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
}

internal static void ResultInt⁔(/*this*/ ж<SQLiteContext> Ꮡc, nint i) {
    if (i64 && (i > math.MaxInt32 || i < math.MinInt32)) {
        C.sqlite3_result_int64(Ꮡc.Reinterpret<SQLiteContext, Cꓸsqlite3_context>(), (Cꓸsqlite3_int64)(((Cꓸsqlite3_int64)(int64)i)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    } else {
        C.sqlite3_result_int(Ꮡc.Reinterpret<SQLiteContext, Cꓸsqlite3_context>(), (C.@int)(((C.@int)(int32)i)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
    }
}

internal static void ResultInt64⁔(/*this*/ ж<SQLiteContext> Ꮡc, int64 i) {
    C.sqlite3_result_int64(Ꮡc.Reinterpret<SQLiteContext, Cꓸsqlite3_context>(), (Cꓸsqlite3_int64)(((Cꓸsqlite3_int64)i)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
}

internal static void ResultNull⁔(/*this*/ ж<SQLiteContext> Ꮡc) {
    C.sqlite3_result_null(Ꮡc.Reinterpret<SQLiteContext, Cꓸsqlite3_context>(), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
}

internal static void ResultText⁔(/*this*/ ж<SQLiteContext> Ꮡc, @string s) {
    if (i64 && len(s) > math.MaxInt32) {
        C.sqlite3_result_error_toobig(Ꮡc.Reinterpret<SQLiteContext, Cꓸsqlite3_context>(), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        return;
    }
    if (len(s) == 0) {
        C.my_result_text(Ꮡc.Reinterpret<SQLiteContext, Cꓸsqlite3_context>(), Ꮡ(placeHolder, 0).Reinterpret<byte, C.@char>(), (C.@int)(0), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
        return;
    }
    C.my_result_text(Ꮡc.Reinterpret<SQLiteContext, Cꓸsqlite3_context>(), @unsafe.StringData(s).Reinterpret<byte, C.@char>(), (C.@int)(((C.@int)(int32)len(s))), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
}

internal static void ResultZeroblob⁔(/*this*/ ж<SQLiteContext> Ꮡc, nint n) {
    C.sqlite3_result_zeroblob(Ꮡc.Reinterpret<SQLiteContext, Cꓸsqlite3_context>(), (C.@int)(((C.@int)(int32)n)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable);
}

} // end sqlite3_package
