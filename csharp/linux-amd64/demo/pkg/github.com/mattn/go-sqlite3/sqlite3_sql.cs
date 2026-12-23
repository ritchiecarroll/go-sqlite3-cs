// Copyright (C) 2019 Yasuhiro Matsumoto <mattn.jp@gmail.com>.
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file.

namespace go.github.com.mattn.go_sqlite3;

using context = context_package;
using driver = database.sql.driver_package;
using C = sqlite3ꓸC_package;
using database.sql;

partial class sqlite3_package {

internal static error Ping⁔(/*this*/ ref SQLiteConn c, context.Context ctx) {
    if (c.db == nil) {
        return driver.ErrBadConn;
    }
    return default;
}

internal static (driver.Rows, error) QueryContext⁔(/*this*/ ж<SQLiteConn> Ꮡc, context.Context ctx, @string query, slice<driver.NamedValue> args) {
    return Ꮡc.query(ctx, query, args);
}

internal static (driver.Result, error) ExecContext⁔(/*this*/ ж<SQLiteConn> Ꮡc, context.Context ctx, @string query, slice<driver.NamedValue> args) {
    return Ꮡc.exec(ctx, query, args);
}

internal static (driver.Stmt, error) PrepareContext⁔(/*this*/ ж<SQLiteConn> Ꮡc, context.Context ctx, @string query) {
    return Ꮡc.prepare(ctx, query);
}

internal static (driver.Tx, error) BeginTx⁔(/*this*/ ж<SQLiteConn> Ꮡc, context.Context ctx, driver.TxOptions opts) {
    return Ꮡc.begin(ctx);
}

internal static (driver.Rows, error) QueryContext⁔(/*this*/ ж<SQLiteStmt> Ꮡs, context.Context ctx, slice<driver.NamedValue> args) {
    return Ꮡs.query(ctx, args);
}

internal static (driver.Result, error) ExecContext⁔(/*this*/ ж<SQLiteStmt> Ꮡs, context.Context ctx, slice<driver.NamedValue> args) {
    return Ꮡs.exec(ctx, args);
}

} // end sqlite3_package
