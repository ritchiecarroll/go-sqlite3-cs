// go2cs code converter defines `global using` statements here for imported type
// aliases as package references are encountered via `import' statements. Exported
// type aliases that need a `global using` declaration will be loaded from the
// referenced package by parsing its 'package_info.cs' source file and reading its
// defined `GoTypeAlias` attributes.

// Package name separator "dot" used in imported type aliases is extended Unicode
// character '\uA4F8' which is a valid character in a C# identifier name. This is
// used to simulate Go's package level type aliases since C# does not yet support
// importing type aliases at a namespace level.

// <ImportedTypeAliases>
global using driverꓸValue = object;
using context = go.context_package;
using driver = go.database.sql.driver_package;
using reflect = go.reflect_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.mattn.go_sqlite3.sqlite3_package;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using C = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package;

// For encountered type alias declarations, e.g., `type Table = map[string]int`,
// go2cs code converter will generate a `global using` statement for the alias in
// the converted source, e.g.: `global using Table = go.map<go.@string, nint>;`.
// Although scope of `global using` is available to all files in the project, all
// converted Go code for the project targets the same package, so `global using`
// statements will effectively have package level scope.

// Additionally, `GoTypeAlias` attributes will be generated here for exported type
// aliases. This allows the type alias to be imported and used from other packages
// when referenced.

// <ExportedTypeAliases>
[assembly: GoDynamicTypeLift("7374727563747b6e636f6c206769746875622e636f6d2f6d6174746e2f676f2d73716c697465332e5f43747970655f696e743b2072657072657073206769746875622e636f6d2f6d6174746e2f676f2d73716c697465332e5f43747970655f696e743b2066696c6c6564206769746875622e636f6d2f6d6174746e2f676f2d73716c697465332e5f43747970655f696e747d", "SQLiteStmt_stepResult")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<Error, error>]
[assembly: GoImplement<SQLiteConn, go.database.sql.driver_package.Conn>(Pointer = true)]
[assembly: GoImplement<SQLiteDriver, go.database.sql.driver_package.Driver>(Pointer = true)]
[assembly: GoImplement<SQLiteResult, go.database.sql.driver_package.Result>(Pointer = true)]
[assembly: GoImplement<SQLiteRows, go.database.sql.driver_package.Rows>(Pointer = true)]
[assembly: GoImplement<SQLiteStmt, go.database.sql.driver_package.Stmt>(Pointer = true)]
[assembly: GoImplement<SQLiteTx, go.database.sql.driver_package.Tx>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
[assembly: GoImplicitConv<ErrNo, C.@int>(Inverted = false, ValueType = "int32")]
[assembly: GoImplicitConv<ErrNoExtended, C.@int>(Inverted = false, ValueType = "int32")]
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Cꓸsqlite3_go_col))]
[assembly: GoFieldAccess(typeof(SQLiteConn))]
[assembly: GoFieldAccess(typeof(SQLiteRows))]
[assembly: GoFieldAccess(typeof(SQLiteStmt))]
[assembly: GoFieldAccess(typeof(sqliteStmtMetadata))]
[assembly: GoFieldAccess(typeof(strconv_package.NumError))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/mattn/go-sqlite3@v1.14.53/backup.go", "backup.cs", "ABI4soKCgpSAgoKCpK6igoKCgpSooqiiqIKoopqClIKU", "34-34:1;47-47:1;58-58:1;63-63:1;73-73:1")]
[assembly: GoPositionMap("github.com/mattn/go-sqlite3@v1.14.53/callback.go", "callback.cs", "ABJIgoKCqIKCgqiCgqiCgqiCgqiCgqiCgqiCgqiiggAHEIIACiCCgoKUgqaCgoKUpoKqgoCCyKKCgoCCtgAMHIKCgpSClKaCgpSmgoKUgoKClKaCgpSmgpSCgqSCgqTIgpSCgqSCgqTIgpSkpKSmgqTegoKUtoKUgpSkgpSkpKSkgrSkgrTIgpSCpoKCgpSmgoKCgpSmyoLGxIKUxqaCpoLGxKaCpoKClIKClIKClJSmgoKUgoKClIKCpoKmgoKCpoKCpqaCpIKCpoKWpIKUpKSkpNiCgoKCmII=", "38-38:1;45-45:1;51-51:1;138-138:1;143-150:1;146-146:1.1;175-175:1;178-178:2;182-182:1;185-185:2;194-194:1;197-197:2;201-201:1;203-203:2;204-204:3;205-205:4;207-207:5;208-208:6;209-209:7;216-216:1;218-218:2;219-219:3;222-222:4;223-223:5;231-231:1;334-334:1;347-347:1;357-357:1;360-360:2;363-363:3;374-374:1;378-378:2;388-388:1;432-432:1;438-440:1", "256=github.com/mattn/go-sqlite3.callbackArgCast.Run;279=github.com/mattn/go-sqlite3.callbackArgCast.Run;284=github.com/mattn/go-sqlite3.callbackArgCast.Run", "65=_Cfunc_GoString/1/2/3,_Cfunc_GoString/2/2/4")]
[assembly: GoPositionMap("github.com/mattn/go-sqlite3@v1.14.53/convert.go", "convert.cs", "ABMqmoSUlIKUgqSClIKkgpSCxpSClIKkgpSCpIKUgqSClILGlIKkgqSClIKkgpSCxpSClIKkgpSCpIKUgsiUlIKagtaCgIKC1oKAgoLWgoKUpIKmgqaCgpSCpoKmgoKUxKSmgoIAAhCUgoKUgqSCgoKClIKkgoKCgpSCpIKCgoKUgqSUgqSCyKaCgpSmgoKUgoKmgpSklIKUpKSkpKSmspSkpKSkpIKk")]
[assembly: GoPositionMap("github.com/mattn/go-sqlite3@v1.14.53/error.go", "error.cs", "AFOKAYKogqiCpoKCgpSUgpTKoqKioqKioqKioqKioqKioqKioqKioqKioqKioqKioqKioqKioqKioqKioqKioqKioqKi")]
[assembly: GoPositionMap("github.com/mattn/go-sqlite3@v1.14.53/sqlite3.go", "sqlite3.cs", "ACC6BgASMIKCusKCgoIAngGUA4KCgoKmlIKCpoKCggAMJoKCgoKCgpSClIKUpoKCgoKmgoKCpoKCgriigoKClICkgoKCpoKCgpSWgpKMpKiCkq4AARyigpSCgoKCgpQAAhiigpSClAADFqKClIKUAAMeooKUgpQAAxiigpSClIKCgoKUgoKWgoIAASKigpSCgoKClIKUgqaCgqaCgoKUpoKCgpSIpoKClJaUgoKCgpSigpSmggACKKKClIKCgoKUgpSClIKmgsakgoKUgoKUgqaCgoSClIKUgoKClJSCgoKUiKaCgpSCgoSUgpSClIKmgoKUgoKWlIKCgoKUsoKUqqKCgoKUpoKogoKClIKagoKmAAcSgqaEgqaCgoKClIKCgoKClIKCgoKUlIKCgoSUlLqigoKSgoKCgoKClIKUlIKClJSClKiCpoKCgoKClIKGgoKCgpSClIKCgpSCgoKClIKCgpSCgrqCpqKClAAC1gGigqaWgoKCgoKCgpaCgoKCgoKCgoKCgoKCgoKUgoKCgqiClICCpICCpICCpICCuICCpLSCgvyAgqS0tNqAgqS0tLQABRCCgpSClICCpLS0tAAFEIKClIKUgIKCgpS+goKUgpSAgqS0tAAFEIKClIKUgIKktLQABRCCgpSClICCpLS0AAUQgIKktLQABRCCgpSClICCpLSYtAAFEIKClIKUgIKktAAFEICCpLS0AAUQgoKUgpSAgqS0tAAFEICCpLS0tAAFEIKClIKUgIKktAAFEICCpLS0AAUQgIKSgpS8gIKCgpSClLaAgraCuIKCgoKCgpSGhoKClJSCqIKCgqqSgqYAABCCpoKCgoKClKiAggADNIKkgILWgpSAgtaAgtaClICC1oCC1oKUgILWgILWgpSAgvyAggADIoCCAAIYgIIAAhKAggACEoCCuoCCAAMSgoK6iIKUgqiCgoLMgoK6goK6goK6goK6goK+gIK4goK6goIAAxKCgr6AgriCgrqCgriCgriCgqaCqKKCgoKUgoKCgpSEgoKCgqaigpSCgqaigqaClIKYgoKClIKCgoiCgpSmsoKmgpSmooKUgoKYgoKClIKmgoKClKyigpSCgoKClIKogqaigoKCgoKClIKClIKClIKmooKUgoKUgoKUAA8yooKUgpSCgqyigpSuooKUAAIeooKUgqaClIKCgpQAAh6igpSCpoKUgoKClKiigoKClIKCgrqigoKClIKCgoKCgpSCgoKClIKClIKClIKCgoKClKiCpqSCgpSmgpSkpKSClKS0gpSCgpSkgoKClLS4ooKCgqiCgoKUgoKCgpSCpoKCpoKCgoKCpoKmgoKCgqaClK6CgpSmooKCpoKCgoK4goKCgoKmpoKCgoKUlIKCgpSCgriogqaiAAUagoKUlAACEKKCgoKUlLS0toKClIKCgpSUgoKUgpaCgoKUlIKClLSCtIKClMaCtIKUgrSCgpSClIK0goLEpqiCqIKogqaCgoLKpoKCgpSoooKmgoKCooKUtKSkpoKCgpTqooCCgraSgoKCgqasoqiigoKCgoKUhIKCgoKUgoKUgoKClIKmooKCgpSUgoKYgqaigoKCpqKCgoKUpoKmooKUgoKy1qaigpSCgrLmqKKClIKCgoKUgrLopqKCgpSCsvioooKUgoKoooKUgpSCpoKCgoKmgoKClIKSpoKUgoKClAACHqKCgqSCgoKClIKUgoK4goKSpoCCgqSCgrKCgoKUlJSCgpSSgoKmgIKCgqSCgoKClIKCgoKUhoKClIKCgoKUlJSmooKCpqKClIKCgpSmgoKUgpSUgoKCgpSCpIaCgpSUgoKUtLTmtIKCgpSCtLSClIKUpIKCgoKCpoSUgpS0+A==", "687-687:1;729-729:1;789-789:1;810-810:1;812-812:2;828-828:1;830-830:2;850-850:1;852-852:2;877-877:1;966-966:1;1105-1105:1;1114-1114:1;1118-1118:2;1119-1119:3;1126-1126:4;1190-1190:1;1192-1192:2;1200-1200:3;1775-1777:1;1783-1783:2;1800-1803:3;1817-1825:4;1819-1819:4.1;1820-1820:4.2;2111-2111:1;2180-2180:1;2213-2213:1;2230-2230:1;2240-2240:2;2292-2292:1;2302-2302:1;2313-2313:1;2340-2340:1;2371-2371:1;2381-2381:1;2386-2386:2;2424-2424:1;2440-2440:1;2442-2442:2;2448-2448:1;2452-2452:2;2455-2455:3;2457-2457:4;2459-2459:5;2462-2462:6;2468-2468:7;2473-2473:8;2475-2475:9;2498-2498:1;2546-2546:1;2642-2642:1;2656-2665:2;2754-2757:1;2767-2767:2;2779-2779:1;2784-2784:2;2787-2787:3;2798-2798:1;2822-2822:1;2835-2835:1;2876-2876:1;2889-2889:1;2908-2908:1;2922-2922:1;2960-2960:1;2964-2966:2;3013-3015:1;3023-3032:2;3029-3029:2.1;3031-3031:2.2;3037-3041:3;3045-3045:4;3051-3051:5;3065-3065:6;3070-3070:7;3083-3083:1;3091-3091:1;3103-3103:2;3144-3144:3", "", "1234=Invoke/1/1/2;2479=Invoke/1/1/4", "", "300:51,301:9")]
[assembly: GoPositionMap("github.com/mattn/go-sqlite3@v1.14.53/sqlite3_context.go", "sqlite3_context.cs", "ABJQgoKUvIKCgpSCgpSqgqqCgpS8gqqCqoKCgpSCgpSqgg==", "52-52:1;59-59:2;65-65:1;72-72:1;74-74:2;81-81:1;87-87:1;94-94:1;98-98:2;101-101:3;107-107:1")]
[assembly: GoPositionMap("github.com/mattn/go-sqlite3@v1.14.53/sqlite3_func_crypt.go", "sqlite3_func_crypt.cs", "AA9mgoKqgoKCgoK6goKqgoKCgoK6goKqgoKCgoK6goKqgoKCgoI=", "59-64:1;76-81:1;93-98:1;110-115:1")]
[assembly: GoPositionMap("github.com/mattn/go-sqlite3@v1.14.53/sqlite3_load_extension.go", "sqlite3_load_extension.cs", "AA4yooKCpoKAgoLIgoKmqLKCgqaAgoK2goKmprKClIKCgqaCgoKCgqY=", "26-26:1;28-28:2;33-33:3;38-38:4;40-40:5;48-48:1;50-50:2;54-54:3;58-58:4;60-60:5;77-77:1;80-80:2")]
[assembly: GoPositionMap("github.com/mattn/go-sqlite3@v1.14.53/sqlite3_opt_preupdate_omit.go", "sqlite3_opt_preupdate_omit.cs", "AAom")]
[assembly: GoPositionMap("github.com/mattn/go-sqlite3@v1.14.53/sqlite3_opt_serialize.go", "sqlite3_opt_serialize.cs", "AAo0ooKUgoKUgoKClJSCpoKCrqKClIKClIKClJSEgpQ=", "35-35:1;68-69:1", "", "53=Invoke/1/1/1")]
[assembly: GoPositionMap("github.com/mattn/go-sqlite3@v1.14.53/sqlite3_opt_userauth_omit.go", "sqlite3_opt_userauth_omit.cs", "AAs4hAACGIQAAhaEAAIihAACEIQAAiiEAAIQhAACHoSohAACGIQ=")]
[assembly: GoPositionMap("github.com/mattn/go-sqlite3@v1.14.53/sqlite3_sql.go", "sqlite3_sql.cs", "AA4ggoSUqIKogqiCqIKogqiC")]
[assembly: GoPositionMap("github.com/mattn/go-sqlite3@v1.14.53/sqlite3_type.go", "sqlite3_type.cs", "AA8sogACHIKopAALHIKCgpSkpKSkpKSkpoKClISUgpSElISUhJSCpg==", "23-23:1;44-44:1", "", "74=Contains/1/1/1;80=Contains/1/1/1;86=Contains/1/1/1")]
// </GoSourcePositionMaps>

namespace go.github.com.mattn.go_sqlite3;

using static go.github.com.mattn.go_sqlite3.sqlite3_package;
using context = go.context_package;
using driver = go.database.sql.driver_package;
using reflect = go.reflect_package;
using C = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package;

[GoPackage("sqlite3", ImportPath = "github.com/mattn/go-sqlite3")]
public static partial class sqlite3_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct aggInfo {}
    internal partial struct callbackArgCast {}
    internal partial struct callbackArgRaw {}
    internal partial struct functionInfo {}
    internal partial struct handleVal {}
    internal partial struct sqliteStmtMetadata {}
    public partial struct ErrNo {}
    public partial struct ErrNoExtended {}
    public partial struct Error {}
    public partial struct SQLiteBackup {}
    [GoBoxViews] public partial struct SQLiteConn {}
    public partial struct SQLiteContext {}
    public partial struct SQLiteDriver {}
    public partial struct SQLitePreUpdateData {}
    public partial struct SQLiteResult {}
    public partial struct SQLiteRows {}
    [GoBoxViews] public partial struct SQLiteStmt {}
    [GoBoxViews] public partial struct SQLiteStmt_stepResult {}
    public partial struct SQLiteTx {}
    // </TypeAccessibility>

    // This package initializes from ᴛᴛinit (package_init.cs). A program's entry point runs
    // it before main; with no Go main to do that (a library used from C#, a test host), this runs it.

    // <PackageInitializers>
    [GoInit] internal static void initᴛᴛpackage() => builtin.initLibrary(ᴛᴛinit);
    // </PackageInitializers>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸsha1() => builtin.initPackage(typeof(crypto.sha1_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸsha256() => builtin.initPackage(typeof(crypto.sha256_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸsha512() => builtin.initPackage(typeof(crypto.sha512_package));
    [GoInit] internal static void initᴛᴛimportꓸdatabaseꓸsql() => builtin.initPackage(typeof(database.sql_package));
    [GoInit] internal static void initᴛᴛimportꓸdatabaseꓸsqlꓸdriver() => builtin.initPackage(typeof(database.sql.driver_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyscall() => builtin.initPackage(typeof(syscall_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

[GoPackage("sqlite3", ImportPath = "github.com/mattn/go-sqlite3")]
partial class sqlite3ꓸC_package
{
    [GoLocalName("_Ctype_char")] internal partial struct @char {}
    [GoLocalName("_Ctype_double")] internal partial struct @double {}
    [GoLocalName("_Ctype_long")] internal partial struct @long {}
    [GoLocalName("_Ctype_uint")] internal partial struct @uint {}
    [GoLocalName("_Ctype_ulong")] internal partial struct @ulong {}
    [GoLocalName("_Ctype_void")] internal partial struct @void {}
    [GoLocalName("_Ctype_longlong")] internal partial struct longlong {}
    [GoLocalName("_Ctype_sqlite3_filename")] internal partial struct sqlite3_filename {}
    [GoLocalName("_Ctype_struct___0")] [global::go.golib.GoCgoStruct] internal partial struct struct___0 {}
    [GoLocalName("_Ctype_struct_sqlite3")] internal partial struct struct_sqlite3 {}
    [GoLocalName("_Ctype_struct_sqlite3_backup")] internal partial struct struct_sqlite3_backup {}
    [GoLocalName("_Ctype_struct_sqlite3_stmt")] internal partial struct struct_sqlite3_stmt {}
    [GoLocalName("_Ctype_struct_sqlite3_value")] internal partial struct struct_sqlite3_value {}
    [GoLocalName("_Ctype_uchar")] internal partial struct uchar {}
    [GoLocalName("_Ctype_ulonglong")] internal partial struct ulonglong {}
    [GoLocalName("_Ctype_int")] public partial struct @int {}
    [GoLocalName("_Ctype_struct_sqlite3_context")] public partial struct struct_sqlite3_context {}
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(sqlite3_package.ErrNo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛErrNo;
[GoMethodHost(typeof(sqlite3_package.ErrNoExtended)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛErrNoExtended;
[GoMethodHost(typeof(sqlite3_package.Error)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛError;
[GoMethodHost(typeof(sqlite3_package.SQLiteBackup)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛSQLiteBackup;
[GoMethodHost(typeof(sqlite3_package.SQLiteConn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛSQLiteConn;
[GoMethodHost(typeof(sqlite3_package.SQLiteContext)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛSQLiteContext;
[GoMethodHost(typeof(sqlite3_package.SQLiteDriver)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛSQLiteDriver;
[GoMethodHost(typeof(sqlite3_package.SQLiteResult)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛSQLiteResult;
[GoMethodHost(typeof(sqlite3_package.SQLiteRows)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛSQLiteRows;
[GoMethodHost(typeof(sqlite3_package.SQLiteStmt)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛSQLiteStmt;
[GoMethodHost(typeof(sqlite3_package.SQLiteTx)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛSQLiteTx;
[GoMethodHost(typeof(sqlite3_package.aggInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛaggInfo;
[GoMethodHost(typeof(sqlite3_package.callbackArgCast)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛcallbackArgCast;
[GoMethodHost(typeof(sqlite3_package.functionInfo)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqlite3ᴛfunctionInfo;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class sqlite3ᴛErrNo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ErrNo err) => sqlite3_package.Error⁔(err);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ErrNoExtended Extend(this ErrNo err, nint by) => sqlite3_package.Extend⁔(err, by);
}
partial class sqlite3ᴛErrNoExtended {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ErrNoExtended err) => sqlite3_package.Error⁔(err);
}
partial class sqlite3ᴛError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this Error err) => sqlite3_package.Error⁔(err);
}
partial class sqlite3ᴛSQLiteBackup {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (bool, error) Step(this ж<SQLiteBackup> Ꮡb, nint p) => sqlite3_package.Step⁔(Ꮡb, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Remaining(this ж<SQLiteBackup> Ꮡb) => sqlite3_package.Remaining⁔(Ꮡb);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint PageCount(this ж<SQLiteBackup> Ꮡb) => sqlite3_package.PageCount⁔(Ꮡb);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Finish(this ж<SQLiteBackup> Ꮡb) => sqlite3_package.Finish⁔(Ꮡb);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Close(this ж<SQLiteBackup> Ꮡb) => sqlite3_package.Close⁔(Ꮡb);
}
partial class sqlite3ᴛSQLiteConn {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<SQLiteBackup>, error) Backup(this ж<SQLiteConn> ᏑdestConn, @string dest, ж<SQLiteConn> ᏑsrcConn, @string src) => sqlite3_package.Backup⁔(ᏑdestConn, dest, ᏑsrcConn, src);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error RegisterCollation(this ж<SQLiteConn> Ꮡc, @string name, Func<@string, @string, nint> cmp) => sqlite3_package.RegisterCollation⁔(Ꮡc, name, cmp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RegisterCommitHook(this ж<SQLiteConn> Ꮡc, Func<nint> callback) => sqlite3_package.RegisterCommitHook⁔(Ꮡc, callback);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RegisterRollbackHook(this ж<SQLiteConn> Ꮡc, Action callback) => sqlite3_package.RegisterRollbackHook⁔(Ꮡc, callback);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RegisterUpdateHook(this ж<SQLiteConn> Ꮡc, Action<nint, @string, @string, int64> callback) => sqlite3_package.RegisterUpdateHook⁔(Ꮡc, callback);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RegisterAuthorizer(this ж<SQLiteConn> Ꮡc, Func<nint, @string, @string, @string, nint> callback) => sqlite3_package.RegisterAuthorizer⁔(Ꮡc, callback);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error RegisterFunc(this ж<SQLiteConn> Ꮡc, @string name, any impl, bool pure) => sqlite3_package.RegisterFunc⁔(Ꮡc, name, impl, pure);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error RegisterAggregator(this ж<SQLiteConn> Ꮡc, @string name, any impl, bool pure) => sqlite3_package.RegisterAggregator⁔(Ꮡc, name, impl, pure);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool AutoCommit(this ж<SQLiteConn> Ꮡc) => sqlite3_package.AutoCommit⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error lastError(this ref SQLiteConn c) => sqlite3_package.lastError⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Result, error) Exec(this ж<SQLiteConn> Ꮡc, @string query, slice<driverꓸValue> args) => sqlite3_package.Exec⁔(Ꮡc, query, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Result, error) exec(this ж<SQLiteConn> Ꮡc, context.Context ctx, @string query, slice<driver.NamedValue> args) => sqlite3_package.exec⁔(Ꮡc, ctx, query, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Result, error) execNoArgs(this ж<SQLiteConn> Ꮡc, @string query) => sqlite3_package.execNoArgs⁔(Ꮡc, query);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Rows, error) Query(this ж<SQLiteConn> Ꮡc, @string query, slice<driverꓸValue> args) => sqlite3_package.Query⁔(Ꮡc, query, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Rows, error) query(this ж<SQLiteConn> Ꮡc, context.Context ctx, @string query, slice<driver.NamedValue> args) => sqlite3_package.query⁔(Ꮡc, ctx, query, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Tx, error) Begin(this ж<SQLiteConn> Ꮡc) => sqlite3_package.Begin⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Tx, error) begin(this ж<SQLiteConn> Ꮡc, context.Context ctx) => sqlite3_package.begin⁔(Ꮡc, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Close(this ж<SQLiteConn> Ꮡc) => sqlite3_package.Close⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool dbConnOpen(this ж<SQLiteConn> Ꮡc) => sqlite3_package.dbConnOpen⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<SQLiteStmt> takeCachedStmt(this ж<SQLiteConn> Ꮡc, @string query) => sqlite3_package.takeCachedStmt⁔(Ꮡc, query);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool putCachedStmt(this ж<SQLiteConn> Ꮡc, ж<SQLiteStmt> Ꮡs) => sqlite3_package.putCachedStmt⁔(Ꮡc, Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool putCachedStmtLocked(this ref SQLiteConn c, ж<SQLiteStmt> Ꮡs) => sqlite3_package.putCachedStmtLocked⁔(ref c, Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closeCachedStmtsLocked(this ref SQLiteConn c) => sqlite3_package.closeCachedStmtsLocked⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Stmt, error) Prepare(this ж<SQLiteConn> Ꮡc, @string query) => sqlite3_package.Prepare⁔(Ꮡc, query);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Stmt, error) prepare(this ж<SQLiteConn> Ꮡc, context.Context ctx, @string query) => sqlite3_package.prepare⁔(Ꮡc, ctx, query);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Stmt, error) prepareWithCache(this ж<SQLiteConn> Ꮡc, context.Context ctx, @string query) => sqlite3_package.prepareWithCache⁔(Ꮡc, ctx, query);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string GetFilename(this ж<SQLiteConn> Ꮡc, @string schemaName) => sqlite3_package.GetFilename⁔(Ꮡc, schemaName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint GetLimit(this ж<SQLiteConn> Ꮡc, nint id) => sqlite3_package.GetLimit⁔(Ꮡc, id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint SetLimit(this ж<SQLiteConn> Ꮡc, nint id, nint newVal) => sqlite3_package.SetLimit⁔(Ꮡc, id, newVal);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SetFileControlInt(this ж<SQLiteConn> Ꮡc, @string dbName, nint op, nint arg) => sqlite3_package.SetFileControlInt⁔(Ꮡc, dbName, op, arg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SetFileControlInt64(this ж<SQLiteConn> Ꮡc, @string dbName, nint op, int64 arg) => sqlite3_package.SetFileControlInt64⁔(Ꮡc, dbName, op, arg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void interruptActiveRows(this ж<SQLiteConn> Ꮡc, ж<SQLiteRows> Ꮡrows) => sqlite3_package.interruptActiveRows⁔(Ꮡc, Ꮡrows);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error loadExtensions(this ж<SQLiteConn> Ꮡc, slice<@string> extensions) => sqlite3_package.loadExtensions⁔(Ꮡc, extensions);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error LoadExtension(this ж<SQLiteConn> Ꮡc, @string lib, @string entryʗp) => sqlite3_package.LoadExtension⁔(Ꮡc, lib, entryʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error loadExtension(this ж<SQLiteConn> Ꮡc, @string lib, ж<@string> Ꮡentry) => sqlite3_package.loadExtension⁔(Ꮡc, lib, Ꮡentry);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RegisterPreUpdateHook(this ref SQLiteConn c, Action<SQLitePreUpdateData> callback) => sqlite3_package.RegisterPreUpdateHook⁔(ref c, callback);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) Serialize(this ж<SQLiteConn> Ꮡc, @string schema) => sqlite3_package.Serialize⁔(Ꮡc, schema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Deserialize(this ж<SQLiteConn> Ꮡc, slice<byte> b, @string schema) => sqlite3_package.Deserialize⁔(Ꮡc, b, schema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Authenticate(this ref SQLiteConn c, @string username, @string password) => sqlite3_package.Authenticate⁔(ref c, username, password);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint authenticate(this ref SQLiteConn c, @string username, @string password) => sqlite3_package.authenticate⁔(ref c, username, password);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error AuthUserAdd(this ref SQLiteConn c, @string username, @string password, bool admin) => sqlite3_package.AuthUserAdd⁔(ref c, username, password, admin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint authUserAdd(this ref SQLiteConn c, @string username, @string password, nint admin) => sqlite3_package.authUserAdd⁔(ref c, username, password, admin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error AuthUserChange(this ref SQLiteConn c, @string username, @string password, bool admin) => sqlite3_package.AuthUserChange⁔(ref c, username, password, admin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint authUserChange(this ref SQLiteConn c, @string username, @string password, nint admin) => sqlite3_package.authUserChange⁔(ref c, username, password, admin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error AuthUserDelete(this ref SQLiteConn c, @string username) => sqlite3_package.AuthUserDelete⁔(ref c, username);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint authUserDelete(this ref SQLiteConn c, @string username) => sqlite3_package.authUserDelete⁔(ref c, username);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool /*exists*/ AuthEnabled(this ref SQLiteConn c) => sqlite3_package.AuthEnabled⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint authEnabled(this ref SQLiteConn c) => sqlite3_package.authEnabled⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Ping(this ref SQLiteConn c, context.Context ctx) => sqlite3_package.Ping⁔(ref c, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Rows, error) QueryContext(this ж<SQLiteConn> Ꮡc, context.Context ctx, @string query, slice<driver.NamedValue> args) => sqlite3_package.QueryContext⁔(Ꮡc, ctx, query, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Result, error) ExecContext(this ж<SQLiteConn> Ꮡc, context.Context ctx, @string query, slice<driver.NamedValue> args) => sqlite3_package.ExecContext⁔(Ꮡc, ctx, query, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Stmt, error) PrepareContext(this ж<SQLiteConn> Ꮡc, context.Context ctx, @string query) => sqlite3_package.PrepareContext⁔(Ꮡc, ctx, query);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Tx, error) BeginTx(this ж<SQLiteConn> Ꮡc, context.Context ctx, driver.TxOptions opts) => sqlite3_package.BeginTx⁔(Ꮡc, ctx, opts);
}
partial class sqlite3ᴛSQLiteContext {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResultBool(this ж<SQLiteContext> Ꮡc, bool b) => sqlite3_package.ResultBool⁔(Ꮡc, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResultBlob(this ж<SQLiteContext> Ꮡc, slice<byte> b) => sqlite3_package.ResultBlob⁔(Ꮡc, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResultDouble(this ж<SQLiteContext> Ꮡc, float64 d) => sqlite3_package.ResultDouble⁔(Ꮡc, d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResultInt(this ж<SQLiteContext> Ꮡc, nint i) => sqlite3_package.ResultInt⁔(Ꮡc, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResultInt64(this ж<SQLiteContext> Ꮡc, int64 i) => sqlite3_package.ResultInt64⁔(Ꮡc, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResultNull(this ж<SQLiteContext> Ꮡc) => sqlite3_package.ResultNull⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResultText(this ж<SQLiteContext> Ꮡc, @string s) => sqlite3_package.ResultText⁔(Ꮡc, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void ResultZeroblob(this ж<SQLiteContext> Ꮡc, nint n) => sqlite3_package.ResultZeroblob⁔(Ꮡc, n);
}
partial class sqlite3ᴛSQLiteDriver {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Conn, error) Open(this ж<SQLiteDriver> Ꮡd, @string dsn) => sqlite3_package.Open⁔(Ꮡd, dsn);
}
partial class sqlite3ᴛSQLiteResult {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (int64, error) LastInsertId(this ref SQLiteResult r) => sqlite3_package.LastInsertId⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (int64, error) RowsAffected(this ref SQLiteResult r) => sqlite3_package.RowsAffected⁔(ref r);
}
partial class sqlite3ᴛSQLiteRows {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Close(this ж<SQLiteRows> Ꮡrc) => sqlite3_package.Close⁔(Ꮡrc);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void stopWatchingCancellation(this ref SQLiteRows rc) => sqlite3_package.stopWatchingCancellation⁔(ref rc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void startStepping(this ж<SQLiteRows> Ꮡrc) => sqlite3_package.startStepping⁔(Ꮡrc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finishStepping(this ж<SQLiteRows> Ꮡrc) => sqlite3_package.finishStepping⁔(Ꮡrc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> Columns(this ж<SQLiteRows> Ꮡrc) => sqlite3_package.Columns⁔(Ꮡrc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> declTypes(this ж<SQLiteRows> Ꮡrc) => sqlite3_package.declTypes⁔(Ꮡrc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> DeclTypes(this ж<SQLiteRows> Ꮡrc) => sqlite3_package.DeclTypes⁔(Ꮡrc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Next(this ж<SQLiteRows> Ꮡrc, slice<driverꓸValue> dest) => sqlite3_package.Next⁔(Ꮡrc, dest);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (C.@int, error) bindAndFirstStepLocked(this ж<SQLiteRows> Ꮡrc, slice<driver.NamedValue> args) => sqlite3_package.bindAndFirstStepLocked⁔(Ꮡrc, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static C.@int stepCancellableLocked(this ж<SQLiteRows> Ꮡrc, nint ncol) => sqlite3_package.stepCancellableLocked⁔(Ꮡrc, ncol);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error readStepResult(this ж<SQLiteRows> Ꮡrc, slice<driverꓸValue> dest, C.@int rv, bool filled) => sqlite3_package.readStepResult⁔(Ꮡrc, dest, rv, filled);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string ColumnTypeDatabaseTypeName(this ж<SQLiteRows> Ꮡrc, nint i) => sqlite3_package.ColumnTypeDatabaseTypeName⁔(Ꮡrc, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (bool nullable, bool ok) ColumnTypeNullable(this ref SQLiteRows rc, nint i) => sqlite3_package.ColumnTypeNullable⁔(ref rc, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static reflect.Type ColumnTypeScanType(this ж<SQLiteRows> Ꮡrc, nint i) => sqlite3_package.ColumnTypeScanType⁔(Ꮡrc, i);
}
partial class sqlite3ᴛSQLiteStmt {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void freeScratch(this ж<SQLiteStmt> Ꮡs) => sqlite3_package.freeScratch⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Close(this ж<SQLiteStmt> Ꮡs) => sqlite3_package.Close⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint NumInput(this ref SQLiteStmt s) => sqlite3_package.NumInput⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static /*[3]*/ array<nint> bindNamedIndices(this ж<SQLiteStmt> Ꮡs, @string name) => sqlite3_package.bindNamedIndices⁔(Ꮡs, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error bindError(this ref SQLiteStmt s, driverꓸValue v) => sqlite3_package.bindError⁔(ref s, v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error bind(this ж<SQLiteStmt> Ꮡs, slice<driver.NamedValue> args) => sqlite3_package.bind⁔(Ꮡs, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Rows, error) Query(this ж<SQLiteStmt> Ꮡs, slice<driverꓸValue> args) => sqlite3_package.Query⁔(Ꮡs, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Rows, error) query(this ж<SQLiteStmt> Ꮡs, context.Context ctx, slice<driver.NamedValue> args) => sqlite3_package.query⁔(Ꮡs, ctx, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool marshalFusedArgs(this ж<SQLiteStmt> Ꮡs, slice<driver.NamedValue> args, slice<Cꓸsqlite3_go_col> cargs) => sqlite3_package.marshalFusedArgs⁔(Ꮡs, args, cargs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Result, error) Exec(this ж<SQLiteStmt> Ꮡs, slice<driverꓸValue> args) => sqlite3_package.Exec⁔(Ꮡs, args);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (driver.Result, error) exec(this ж<SQLiteStmt> Ꮡs, context.Context ctx, slice<driver.NamedValue> args) => sqlite3_package.exec⁔(Ꮡs, ctx, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Result, error) execSync(this ж<SQLiteStmt> Ꮡs, slice<driver.NamedValue> args) => sqlite3_package.execSync⁔(Ꮡs, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Readonly(this ж<SQLiteStmt> Ꮡs) => sqlite3_package.Readonly⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool cacheMetadata(this ref SQLiteStmt s) => sqlite3_package.cacheMetadata⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> columnNamesLocked(this ж<SQLiteStmt> Ꮡs, nint n) => sqlite3_package.columnNamesLocked⁔(Ꮡs, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> declTypesLocked(this ж<SQLiteStmt> Ꮡs, nint n) => sqlite3_package.declTypesLocked⁔(Ꮡs, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Rows, error) QueryContext(this ж<SQLiteStmt> Ꮡs, context.Context ctx, slice<driver.NamedValue> args) => sqlite3_package.QueryContext⁔(Ꮡs, ctx, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Result, error) ExecContext(this ж<SQLiteStmt> Ꮡs, context.Context ctx, slice<driver.NamedValue> args) => sqlite3_package.ExecContext⁔(Ꮡs, ctx, args);
}
partial class sqlite3ᴛSQLiteTx {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Commit(this ref SQLiteTx tx) => sqlite3_package.Commit⁔(ref tx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Rollback(this ref SQLiteTx tx) => sqlite3_package.Rollback⁔(ref tx);
}
partial class sqlite3ᴛaggInfo {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (int64, reflect.Value, error) agg(this ref aggInfo ai, ж<Cꓸsqlite3_context> Ꮡctx) => sqlite3_package.agg⁔(ref ai, Ꮡctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Step(this ref aggInfo ai, ж<Cꓸsqlite3_context> Ꮡctx, slice<ж<Cꓸsqlite3_value>> argv) => sqlite3_package.Step⁔(ref ai, Ꮡctx, argv);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Done(this ж<aggInfo> Ꮡai, ж<Cꓸsqlite3_context> Ꮡctx) => sqlite3_package.Done⁔(Ꮡai, Ꮡctx);
}
partial class sqlite3ᴛcallbackArgCast {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (reflect.Value, error) Run(this callbackArgCast c, ж<Cꓸsqlite3_value> Ꮡv) => sqlite3_package.Run⁔(c, Ꮡv);
}
partial class sqlite3ᴛfunctionInfo {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Call(this ref functionInfo fi, ж<Cꓸsqlite3_context> Ꮡctx, slice<ж<Cꓸsqlite3_value>> argv) => sqlite3_package.Call⁔(ref fi, Ꮡctx, argv);
}
// </MethodForwarders>
