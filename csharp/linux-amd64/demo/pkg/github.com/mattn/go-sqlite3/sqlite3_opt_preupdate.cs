// Copyright (C) 2019 G.J.R. Timmer <gjr.timmer@gmail.com>.
// Copyright (C) 2018 segment.com <friends@segment.com>
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file.

namespace go.github.com.mattn.go_sqlite3;

partial class sqlite3_package {

partial struct SQLitePreUpdateData {
    public ж<SQLiteConn> Conn;
    public nint Op;
    public @string DatabaseName;
    public @string TableName;
    public int64 OldRowID;
    public int64 NewRowID;
}

} // end sqlite3_package
