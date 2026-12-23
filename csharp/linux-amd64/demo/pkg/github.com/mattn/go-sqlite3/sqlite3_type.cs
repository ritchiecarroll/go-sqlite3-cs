// Copyright (C) 2019 Yasuhiro Matsumoto <mattn.jp@gmail.com>.
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file.

namespace go.github.com.mattn.go_sqlite3;

// import _ "unsafe" (nothing to initialize)
using sql = database.sql_package;
using reflect = reflect_package;
using strings = strings_package;
using C = sqlite3ꓸC_package;
using database;

partial class sqlite3_package {

internal static @string ColumnTypeDatabaseTypeName⁔(/*this*/ ж<SQLiteRows> Ꮡrc, nint i) {
    ref var rc = ref Ꮡrc.DerefOrNull();

    return C.GoString(C.sqlite3_column_decltype(rc.s.s, (C.@int)(((C.@int)(int32)i)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable));
}

internal static (bool nullable, bool ok) ColumnTypeNullable⁔(/*this*/ ref SQLiteRows rc, nint i) {
    return (true, true);
}

internal static reflect.Type ColumnTypeScanType⁔(/*this*/ ж<SQLiteRows> Ꮡrc, nint i) {
    ref var rc = ref Ꮡrc.DerefOrNull();

    return scanType(C.GoString(C.sqlite3_column_decltype(rc.s.s, (C.@int)(((C.@int)(int32)i)), ᴍwindow0: global::go.golib.GoCgoWindow.Variable)));
}

public static UntypedInt SQLITE_INTEGER => iota;
public static UntypedInt SQLITE_TEXT => 1;
public static UntypedInt SQLITE_BLOB => 2;
public static UntypedInt SQLITE_REAL => 3;
public static UntypedInt SQLITE_NUMERIC => 4;
public static UntypedInt SQLITE_TIME => 5;
public static UntypedInt SQLITE_BOOL => 6;
public static UntypedInt SQLITE_NULL => 7;

internal static reflect.Type scanType(@string cdt) {
    @string t = strings.ToUpper(cdt);
    nint i = databaseTypeConvSqlite(t);
    switch (i) {
    case var ᴛ when ᴛ == SQLITE_INTEGER: {
        return reflect.TypeOf(new sql.NullInt64());
    }
    case var ᴛ when ᴛ == SQLITE_TEXT: {
        return reflect.TypeOf(new sql.NullString());
    }
    case var ᴛ when ᴛ == SQLITE_BLOB: {
        return reflect.TypeOf(new sql.RawBytes(new byte[]{}.slice()));
    }
    case var ᴛ when ᴛ == SQLITE_REAL: {
        return reflect.TypeOf(new sql.NullFloat64());
    }
    case var ᴛ when ᴛ == SQLITE_NUMERIC: {
        return reflect.TypeOf(new sql.NullFloat64());
    }
    case var ᴛ when ᴛ == SQLITE_BOOL: {
        return reflect.TypeOf(new sql.NullBool());
    }
    case var ᴛ when ᴛ == SQLITE_TIME: {
        return reflect.TypeOf(new sql.NullTime());
    }}

    return reflect.TypeOf(@new<any>());
}

internal static nint databaseTypeConvSqlite(@string t) {
    if (strings.Contains(t, "INT")) {
        return SQLITE_INTEGER;
    }
    if (t == "CLOB"u8 || t == "TEXT"u8 || strings.Contains(t, "CHAR")) {
        return SQLITE_TEXT;
    }
    if (t == "BLOB"u8) {
        return SQLITE_BLOB;
    }
    if (t == "REAL"u8 || t == "FLOAT"u8 || strings.Contains(t, "DOUBLE")) {
        return SQLITE_REAL;
    }
    if (t == "DATE"u8 || t == "DATETIME"u8 || t == "TIMESTAMP"u8) {
        return SQLITE_TIME;
    }
    if (t == "NUMERIC"u8 || strings.Contains(t, "DECIMAL")) {
        return SQLITE_NUMERIC;
    }
    if (t == "BOOLEAN"u8) {
        return SQLITE_BOOL;
    }

    return SQLITE_NULL;
}

} // end sqlite3_package
