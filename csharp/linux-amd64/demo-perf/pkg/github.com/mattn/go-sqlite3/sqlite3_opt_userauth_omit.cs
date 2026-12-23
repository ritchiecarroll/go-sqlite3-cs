// Copyright (C) 2018 G.J.R. Timmer <gjr.timmer@gmail.com>.
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file.

namespace go.github.com.mattn.go_sqlite3;

// import _ "unsafe" (nothing to initialize)

partial class sqlite3_package {

internal static error Authenticate⁔(/*this*/ ref SQLiteConn c, @string username, @string password) {
    return default;
}

internal static nint authenticate⁔(/*this*/ ref SQLiteConn c, @string username, @string password) {
    return 0;
}

internal static error AuthUserAdd⁔(/*this*/ ref SQLiteConn c, @string username, @string password, bool admin) {
    return default;
}

internal static nint authUserAdd⁔(/*this*/ ref SQLiteConn c, @string username, @string password, nint admin) {
    return 0;
}

internal static error AuthUserChange⁔(/*this*/ ref SQLiteConn c, @string username, @string password, bool admin) {
    return default;
}

internal static nint authUserChange⁔(/*this*/ ref SQLiteConn c, @string username, @string password, nint admin) {
    return 0;
}

internal static error AuthUserDelete⁔(/*this*/ ref SQLiteConn c, @string username) {
    return default;
}

internal static nint authUserDelete⁔(/*this*/ ref SQLiteConn c, @string username) {
    return 0;
}

internal static bool /*exists*/ AuthEnabled⁔(/*this*/ ref SQLiteConn c) {
    return false;
}

internal static nint authEnabled⁔(/*this*/ ref SQLiteConn c) {
    return 0;
}

} // end sqlite3_package
