// sqlite3.cgo.cs - the C bindings of Go package github.com/mattn/go-sqlite3, made by go2cs from cmd/cgo's output for its import "C"
// sources (docs/Limitations.md#cgo). DO NOT EDIT: convert the package again with -cgo.
// target: linux/amd64
// C toolchain: gcc (Ubuntu 13.3.0-6ubuntu2~24.04.1) 13.3.0
// C target triple: x86_64-linux-gnu
// side-built (cgo Phase 4): libgo2cs-cgo-sqlite3-977cf3f4.so, from the preambles of backup.go, callback.go, error.go, sqlite3.go, sqlite3_context.go, sqlite3_load_extension.go, sqlite3_opt_serialize.go, sqlite3_opt_userauth_omit.go, sqlite3_other.go, sqlite3_type.go
// sha256: 5075c28597a107354a43ae3002647e566e7bb60666639452ff3ad7a71ddfb605 (the import "C" sources and the C declarations cmd/cgo gave them)

global using Cꓸintgo = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.@long;
global using Cꓸptrdiff_t = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.@long;
global using Cꓸsize_t = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.@ulong;
global using Cꓸsqlite3 = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.struct_sqlite3;
global using Cꓸsqlite3_backup = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.struct_sqlite3_backup;
global using Cꓸsqlite3_context = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.struct_sqlite3_context;
global using Cꓸsqlite3_go_col = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.struct___0;
global using Cꓸsqlite3_int64 = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.longlong;
global using Cꓸsqlite3_stmt = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.struct_sqlite3_stmt;
global using Cꓸsqlite3_uint64 = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.ulonglong;
global using Cꓸsqlite3_value = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.struct_sqlite3_value;
global using Cꓸsqlite_int64 = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.longlong;
global using Cꓸsqlite_uint64 = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.ulonglong;
global using Cꓸuintptr_t = go.github.com.mattn.go_sqlite3.sqlite3ꓸC_package.@ulong;

[assembly: global::System.Runtime.InteropServices.DefaultDllImportSearchPaths(global::System.Runtime.InteropServices.DllImportSearchPath.SafeDirectories | global::System.Runtime.InteropServices.DllImportSearchPath.AssemblyDirectory)]

namespace go.github.com.mattn.go_sqlite3;

using @unsafe = unsafe_package;
using syscall = syscall_package;
using C = sqlite3ꓸC_package;

partial class sqlite3_package {

} // end sqlite3_package

partial class sqlite3ꓸC_package {

partial struct @char /*num:int8*/;

partial struct @double /*num:float64*/;

public partial struct @int /*num:int32*/;

partial struct @long /*num:int64*/;

partial struct longlong /*num:int64*/;

partial struct sqlite3_filename /*ж<@char>*/;

partial struct struct___0 {
    internal @int typ;
    internal Cꓸsqlite3_int64 i64;
    internal @double f64;
    internal @unsafe.Pointer ptr;
    internal @int n;
    internal array<byte> _ = new(4);
}

partial struct struct_sqlite3 {
}

partial struct struct_sqlite3_backup {
}

public partial struct struct_sqlite3_context {
}

partial struct struct_sqlite3_stmt {
}

partial struct struct_sqlite3_value {
}

partial struct uchar /*num:uint8*/;

partial struct @uint /*num:uint32*/;

partial struct @ulong /*num:uint64*/;

partial struct ulonglong /*num:uint64*/;

partial struct @void /*[0]byte*/;

internal static UntypedInt SQLITE_ALTER_TABLE => 0x1a;
internal static UntypedInt SQLITE_ANALYZE => 0x1c;
internal static UntypedInt SQLITE_ATTACH => 0x18;
internal static UntypedInt SQLITE_BLOB => 0x4;
internal static UntypedInt SQLITE_BUSY => 0x5;
internal static UntypedInt SQLITE_CANTOPEN => 0xe;
internal static UntypedInt SQLITE_COPY => 0x0;
internal static UntypedInt SQLITE_CREATE_INDEX => 0x1;
internal static UntypedInt SQLITE_CREATE_TABLE => 0x2;
internal static UntypedInt SQLITE_CREATE_TEMP_INDEX => 0x3;
internal static UntypedInt SQLITE_CREATE_TEMP_TABLE => 0x4;
internal static UntypedInt SQLITE_CREATE_TEMP_TRIGGER => 0x5;
internal static UntypedInt SQLITE_CREATE_TEMP_VIEW => 0x6;
internal static UntypedInt SQLITE_CREATE_TRIGGER => 0x7;
internal static UntypedInt SQLITE_CREATE_VIEW => 0x8;
internal static UntypedInt SQLITE_CREATE_VTABLE => 0x1d;
internal static UntypedInt SQLITE_DELETE => 0x9;
internal static UntypedInt SQLITE_DENY => 0x1;
internal static UntypedInt SQLITE_DESERIALIZE_FREEONCLOSE => 0x1;
internal static UntypedInt SQLITE_DETACH => 0x19;
internal static UntypedInt SQLITE_DETERMINISTIC => 0x800;
internal static UntypedInt SQLITE_DONE => 0x65;
internal static UntypedInt SQLITE_DROP_INDEX => 0xa;
internal static UntypedInt SQLITE_DROP_TABLE => 0xb;
internal static UntypedInt SQLITE_DROP_TEMP_INDEX => 0xc;
internal static UntypedInt SQLITE_DROP_TEMP_TABLE => 0xd;
internal static UntypedInt SQLITE_DROP_TEMP_TRIGGER => 0xe;
internal static UntypedInt SQLITE_DROP_TEMP_VIEW => 0xf;
internal static UntypedInt SQLITE_DROP_TRIGGER => 0x10;
internal static UntypedInt SQLITE_DROP_VIEW => 0x11;
internal static UntypedInt SQLITE_DROP_VTABLE => 0x1e;
internal static UntypedInt SQLITE_FLOAT => 0x2;
internal static UntypedInt SQLITE_FUNCTION => 0x1f;
internal static UntypedInt SQLITE_IGNORE => 0x2;
internal static UntypedInt SQLITE_INSERT => 0x12;
internal static UntypedInt SQLITE_INTEGER => 0x1;
internal static UntypedInt SQLITE_IOERR => 0xa;
internal static UntypedInt SQLITE_IOERR_NOMEM => 0xc0a;
internal static UntypedInt SQLITE_LIMIT_ATTACHED => 0x7;
internal static UntypedInt SQLITE_LIMIT_COLUMN => 0x2;
internal static UntypedInt SQLITE_LIMIT_COMPOUND_SELECT => 0x4;
internal static UntypedInt SQLITE_LIMIT_EXPR_DEPTH => 0x3;
internal static UntypedInt SQLITE_LIMIT_FUNCTION_ARG => 0x6;
internal static UntypedInt SQLITE_LIMIT_LENGTH => 0x0;
internal static UntypedInt SQLITE_LIMIT_LIKE_PATTERN_LENGTH => 0x8;
internal static UntypedInt SQLITE_LIMIT_SQL_LENGTH => 0x1;
internal static UntypedInt SQLITE_LIMIT_TRIGGER_DEPTH => 0xa;
internal static UntypedInt SQLITE_LIMIT_VARIABLE_NUMBER => 0x9;
internal static UntypedInt SQLITE_LIMIT_VDBE_OP => 0x5;
internal static UntypedInt SQLITE_LIMIT_WORKER_THREADS => 0xb;
internal static UntypedInt SQLITE_LOCKED => 0x6;
internal static UntypedInt SQLITE_MISUSE => 0x15;
internal static UntypedInt SQLITE_NULL => 0x5;
internal static UntypedInt SQLITE_OK => 0x0;
internal static UntypedInt SQLITE_OPEN_CREATE => 0x4;
internal static UntypedInt SQLITE_OPEN_FULLMUTEX => 0x10000;
internal static UntypedInt SQLITE_OPEN_NOMUTEX => 0x8000;
internal static UntypedInt SQLITE_OPEN_READWRITE => 0x2;
internal static UntypedInt SQLITE_PRAGMA => 0x13;
internal static UntypedInt SQLITE_READ => 0x14;
internal static UntypedInt SQLITE_REINDEX => 0x1b;
internal static UntypedInt SQLITE_ROW => 0x64;
internal static UntypedInt SQLITE_SAVEPOINT => 0x20;
internal static UntypedInt SQLITE_SELECT => 0x15;
internal static UntypedInt SQLITE_TEXT => 0x3;
internal static UntypedInt SQLITE_TRANSACTION => 0x16;
internal static UntypedInt SQLITE_UPDATE => 0x17;
internal static UntypedInt SQLITE_UTF8 => 0x1;

} // end sqlite3ꓸC_package

// The C pseudo-package of Go package sqlite3 (docs/Limitations.md#cgo): what cmd/cgo
// declared for its C names, reached from each converted file that imports "C" through `using C = <this class>;`.
// The class name cannot collide with a real Go package's: 'ꓸ' is not a Go identifier character, and Go reserves
// `import "C"` for cgo. Every member is internal: cgo forbids a C type in an exported Go signature.
// It is unsafe because a C struct crosses by its stack mirror's address. That needs the project's
// AllowUnsafeBlocks, which [LibraryImport] already does (SYSLIB1062); the converter's value for it is computed,
// so a package with bindings has to raise it (allowUnsafeBlocks, projectFileWriter.go).
// The class carries no accessibility of its own: go2cs-gen declares every package class it generates into
// `public static partial`, and a second accessibility on another part is CS0262. The members carry it.
static unsafe partial class sqlite3ꓸC_package
{
    // C.CString, cmd/cgo's own helper: the string's bytes and a NUL, in memory the package's malloc allocated.
    // The caller frees it.
    internal static ж<@char> CString(@string p0)
    {
        nuint address = ᴍallocate(global::go.golib.GoCgoArgs.StringSize(p0));

        global::go.golib.GoCgoArgs.CopyString(p0, address);

        return global::go.golib.GoCgoArgs.PointerMemberBack<@char>(address, null, 0);
    }

    // C.GoBytes, cmd/cgo's own helper: a counted run of C memory as a new Go byte slice.
    internal static slice<byte> GoBytes(@unsafe.Pointer p0, @int p1)
    {
        return global::go.golib.GoCgoArgs.GoBytesOf(p0, (int)(int32)p1, "GoBytes");
    }

    // C.GoString, cmd/cgo's own helper: the bytes of a C string, up to its NUL, as a Go string.
    internal static @string GoString(ж<@char> p0)
    {
        return global::go.golib.GoCgoArgs.GoStringOf(p0, "GoString");
    }

    // C.GoStringN, cmd/cgo's own helper: a counted run of C memory as a Go string.
    internal static @string GoStringN(ж<@char> p0, @int p1)
    {
        return global::go.golib.GoCgoArgs.GoStringNOf(p0, (int)(int32)p1, "GoStringN");
    }

    // C._sqlite3_bind_blob, defined in sqlite3.go's preamble: side-built, slot 1 of its table (cgo Phase 4).
    private static int _sqlite3_bind_blobᴍnative(nint p0, int p1, nint p2, ulong p3) => ((delegate* unmanaged[Cdecl]<nint, int, nint, ulong, int>)ᴍside3[1])(p0, p1, p2, p3);

    internal static @int _sqlite3_bind_blob(ж<struct_sqlite3_stmt> p0, @int p1, @unsafe.Pointer p2, ulonglong p3) =>
        _sqlite3_bind_blob(p0, p1, p2, p3, ᴍwindow0: default);

    internal static @int _sqlite3_bind_blob(ж<struct_sqlite3_stmt> p0, @int p1, @unsafe.Pointer p2, ulonglong p3, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_bind_blob", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        global::go.golib.GoCgoPin g2 = global::go.golib.GoCgoArgs.PinVoidPointer(p2, "_sqlite3_bind_blob", out global::go.golib.GoCgoWordMirror? w2);

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f2 = g2)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            nint a2 = g2.Address(f2);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = _sqlite3_bind_blobᴍnative(a0, (int32)p1, a2, (uint64)global::go.golib.GoCgoArgs.Word((ulong)(uint64)p3, "_sqlite3_bind_blob"));
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            w2?.RequireWordsOutsidePin(g0, f0, "_sqlite3_bind_blob");
            w2?.RequireWordsOutsidePin(g2, f2, "_sqlite3_bind_blob");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "_sqlite3_bind_blob");

        w2?.CopyBack(copies, "_sqlite3_bind_blob");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C._sqlite3_bind_step_columns, defined in sqlite3.go's preamble: side-built, slot 2 of its table (cgo Phase 4).
    private static int _sqlite3_bind_step_columnsᴍnative(nint p0, nint p1, int p2, nint p3, nint p4, nint p5, int p6, nint p7) => ((delegate* unmanaged[Cdecl]<nint, nint, int, nint, nint, nint, int, nint, int>)ᴍside3[2])(p0, p1, p2, p3, p4, p5, p6, p7);

    internal static @int _sqlite3_bind_step_columns(ж<struct_sqlite3_stmt> p0, ж<struct___0> p1, @int p2, ж<@int> p3, ж<@int> p4, ж<struct___0> p5, @int p6, ж<@int> p7) =>
        _sqlite3_bind_step_columns(p0, p1, p2, p3, p4, p5, p6, p7, ᴍwindow0: default);

    internal static @int _sqlite3_bind_step_columns(ж<struct_sqlite3_stmt> p0, ж<struct___0> p1, @int p2, ж<@int> p3, ж<@int> p4, ж<struct___0> p5, @int p6, ж<@int> p7, global::go.golib.GoCgoWindow ᴍwindow0 = default, global::go.golib.GoCgoWindow ᴍwindow1 = default, global::go.golib.GoCgoWindow ᴍwindow5 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();
        _Ctype_struct___0ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_bind_step_columns", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        _Ctype_struct___0ᴍ m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.StructPointer(p1, "_sqlite3_bind_step_columns", ref images, out nuint n1, out global::go.golib.GoCgoPin g1, out struct___0[]? b1, out nint x1);
        global::go.golib.GoCgoElements<struct___0, _Ctype_struct___0ᴍ>? e1 = null;

        if (k1 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e1 = new(b1!, x1, ᴍwindow1, ᴍin__Ctype_struct___0ᴍ);
            g1 = e1.Pin;
            k1 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct___0ᴍ(ref m1, p1.Value, ᴍwindow1.Single);
            a1 = (nint)(&m1);
        }

        int m3 = default;
        global::go.golib.GoCgoStructPointer k3 = global::go.golib.GoCgoArgs.ScalarPointer(p3, "_sqlite3_bind_step_columns", ref images, out nuint n3, out global::go.golib.GoCgoPin g3);
        nint a3 = (nint)n3;

        if (k3 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m3 = (int32)p3.Value;
            a3 = (nint)(&m3);
        }

        int m4 = default;
        global::go.golib.GoCgoStructPointer k4 = global::go.golib.GoCgoArgs.ScalarPointer(p4, "_sqlite3_bind_step_columns", ref images, out nuint n4, out global::go.golib.GoCgoPin g4);
        nint a4 = (nint)n4;
        bool s4 = false;

        if (k4 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            if (k3 == global::go.golib.GoCgoStructPointer.Mirror && global::System.Runtime.CompilerServices.Unsafe.AreSame(ref p4.Value, ref p3.Value))
            {
                s4 = true;
                a4 = a3;
            }
            else
            {
                m4 = (int32)p4.Value;
                a4 = (nint)(&m4);
            }
        }

        _Ctype_struct___0ᴍ m5 = default;
        global::go.golib.GoCgoStructPointer k5 = global::go.golib.GoCgoArgs.StructPointer(p5, "_sqlite3_bind_step_columns", ref images, out nuint n5, out global::go.golib.GoCgoPin g5, out struct___0[]? b5, out nint x5);
        global::go.golib.GoCgoElements<struct___0, _Ctype_struct___0ᴍ>? e5 = null;

        if (k5 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e5 = new(b5!, x5, ᴍwindow5, ᴍin__Ctype_struct___0ᴍ);
            g5 = e5.Pin;
            k5 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a5 = (nint)n5;
        bool s5 = false;

        if (k5 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            if (k1 == global::go.golib.GoCgoStructPointer.Mirror && global::System.Runtime.CompilerServices.Unsafe.AreSame(ref p5.Value, ref p1.Value))
            {
                s5 = true;
                a5 = a1;
            }
            else
            {
                ᴍin__Ctype_struct___0ᴍ(ref m5, p5.Value, ᴍwindow5.Single);
                a5 = (nint)(&m5);
            }
        }

        int m7 = default;
        global::go.golib.GoCgoStructPointer k7 = global::go.golib.GoCgoArgs.ScalarPointer(p7, "_sqlite3_bind_step_columns", ref images, out nuint n7, out global::go.golib.GoCgoPin g7);
        nint a7 = (nint)n7;
        bool s7 = false;

        if (k7 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            if (k3 == global::go.golib.GoCgoStructPointer.Mirror && global::System.Runtime.CompilerServices.Unsafe.AreSame(ref p7.Value, ref p3.Value))
            {
                s7 = true;
                a7 = a3;
            }
            else if (k4 == global::go.golib.GoCgoStructPointer.Mirror && global::System.Runtime.CompilerServices.Unsafe.AreSame(ref p7.Value, ref p4.Value))
            {
                s7 = true;
                a7 = a4;
            }
            else
            {
                m7 = (int32)p7.Value;
                a7 = (nint)(&m7);
            }
        }

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        fixed (byte* f3 = g3)
        fixed (byte* f4 = g4)
        fixed (byte* f5 = g5)
        fixed (byte* f7 = g7)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);
            if (k3 == global::go.golib.GoCgoStructPointer.Pinned)
                a3 = g3.Address(f3);
            if (k4 == global::go.golib.GoCgoStructPointer.Pinned)
                a4 = g4.Address(f4);
            if (k5 == global::go.golib.GoCgoStructPointer.Pinned)
                a5 = g5.Address(f5);
            if (k7 == global::go.golib.GoCgoStructPointer.Pinned)
                a7 = g7.Address(f7);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = _sqlite3_bind_step_columnsᴍnative(a0, a1, (int32)p2, a3, a4, a5, (int32)p6, a7);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
            e1?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g0, f0, "_sqlite3_bind_step_columns");
            e1?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g1, f1, "_sqlite3_bind_step_columns");
            e1?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g3, f3, "_sqlite3_bind_step_columns");
            e1?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g4, f4, "_sqlite3_bind_step_columns");
            e1?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g5, f5, "_sqlite3_bind_step_columns");
            e1?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g7, f7, "_sqlite3_bind_step_columns");
            e5?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g0, f0, "_sqlite3_bind_step_columns");
            e5?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g1, f1, "_sqlite3_bind_step_columns");
            e5?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g3, f3, "_sqlite3_bind_step_columns");
            e5?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g4, f4, "_sqlite3_bind_step_columns");
            e5?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g5, f5, "_sqlite3_bind_step_columns");
            e5?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g7, f7, "_sqlite3_bind_step_columns");

            if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            {
                ᴍpin__Ctype_struct___0ᴍ(in m1, g0, f0, "_sqlite3_bind_step_columns");
                ᴍpin__Ctype_struct___0ᴍ(in m1, g1, f1, "_sqlite3_bind_step_columns");
                ᴍpin__Ctype_struct___0ᴍ(in m1, g3, f3, "_sqlite3_bind_step_columns");
                ᴍpin__Ctype_struct___0ᴍ(in m1, g4, f4, "_sqlite3_bind_step_columns");
                ᴍpin__Ctype_struct___0ᴍ(in m1, g5, f5, "_sqlite3_bind_step_columns");
                ᴍpin__Ctype_struct___0ᴍ(in m1, g7, f7, "_sqlite3_bind_step_columns");
            }
            if (k5 == global::go.golib.GoCgoStructPointer.Mirror && !s5)
            {
                ᴍpin__Ctype_struct___0ᴍ(in m5, g0, f0, "_sqlite3_bind_step_columns");
                ᴍpin__Ctype_struct___0ᴍ(in m5, g1, f1, "_sqlite3_bind_step_columns");
                ᴍpin__Ctype_struct___0ᴍ(in m5, g3, f3, "_sqlite3_bind_step_columns");
                ᴍpin__Ctype_struct___0ᴍ(in m5, g4, f4, "_sqlite3_bind_step_columns");
                ᴍpin__Ctype_struct___0ᴍ(in m5, g5, f5, "_sqlite3_bind_step_columns");
                ᴍpin__Ctype_struct___0ᴍ(in m5, g7, f7, "_sqlite3_bind_step_columns");
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(_Ctype_struct___0ᴍ), p1) : default,
            k3 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m3, (nuint)sizeof(int), p3) : default,
            k4 == global::go.golib.GoCgoStructPointer.Mirror && !s4 ? new(&m4, (nuint)sizeof(int), p4) : default,
            k5 == global::go.golib.GoCgoStructPointer.Mirror && !s5 ? new(&m5, (nuint)sizeof(_Ctype_struct___0ᴍ), p5) : default,
            k7 == global::go.golib.GoCgoStructPointer.Mirror && !s7 ? new(&m7, (nuint)sizeof(int), p7) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "_sqlite3_bind_step_columns");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct___0ᴍ(ref p1.Value, m1, copies, "_sqlite3_bind_step_columns");

        e1?.CopyBack(ᴍout__Ctype_struct___0ᴍ, copies, "_sqlite3_bind_step_columns");

        if (k3 == global::go.golib.GoCgoStructPointer.Mirror)
            p3.Value = (@int)(int32)m3;

        if (k4 == global::go.golib.GoCgoStructPointer.Mirror && !s4)
            p4.Value = (@int)(int32)m4;

        if (k5 == global::go.golib.GoCgoStructPointer.Mirror && !s5)
            ᴍout__Ctype_struct___0ᴍ(ref p5.Value, m5, copies, "_sqlite3_bind_step_columns");

        e5?.CopyBack(ᴍout__Ctype_struct___0ᴍ, copies, "_sqlite3_bind_step_columns");

        if (k7 == global::go.golib.GoCgoStructPointer.Mirror && !s7)
            p7.Value = (@int)(int32)m7;

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C._sqlite3_bind_text, defined in sqlite3.go's preamble: side-built, slot 3 of its table (cgo Phase 4).
    private static int _sqlite3_bind_textᴍnative(nint p0, int p1, nint p2, ulong p3) => ((delegate* unmanaged[Cdecl]<nint, int, nint, ulong, int>)ᴍside3[3])(p0, p1, p2, p3);

    internal static @int _sqlite3_bind_text(ж<struct_sqlite3_stmt> p0, @int p1, ж<@char> p2, ulonglong p3) =>
        _sqlite3_bind_text(p0, p1, p2, p3, ᴍwindow0: default);

    internal static @int _sqlite3_bind_text(ж<struct_sqlite3_stmt> p0, @int p1, ж<@char> p2, ulonglong p3, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_bind_text", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m2 = default;
        global::go.golib.GoCgoStructPointer k2 = global::go.golib.GoCgoArgs.ScalarPointer(p2, "_sqlite3_bind_text", ref images, out nuint n2, out global::go.golib.GoCgoPin g2);
        nint a2 = (nint)n2;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m2 = (int8)p2.Value;
            a2 = (nint)(&m2);
        }

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f2 = g2)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k2 == global::go.golib.GoCgoStructPointer.Pinned)
                a2 = g2.Address(f2);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = _sqlite3_bind_textᴍnative(a0, (int32)p1, a2, (uint64)global::go.golib.GoCgoArgs.Word((ulong)(uint64)p3, "_sqlite3_bind_text"));
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default,
            k2 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m2, (nuint)sizeof(sbyte), p2) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "_sqlite3_bind_text");

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
            p2.Value = (@char)(int8)m2;

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C._sqlite3_column_values, defined in sqlite3.go's preamble: side-built, slot 4 of its table (cgo Phase 4).
    private static void _sqlite3_column_valuesᴍnative(nint p0, int p1, nint p2) => ((delegate* unmanaged[Cdecl]<nint, int, nint, void>)ᴍside3[4])(p0, p1, p2);

    internal static @void _sqlite3_column_values(ж<struct_sqlite3_stmt> p0, @int p1, ж<struct___0> p2) =>
        _sqlite3_column_values(p0, p1, p2, ᴍwindow0: default);

    internal static @void _sqlite3_column_values(ж<struct_sqlite3_stmt> p0, @int p1, ж<struct___0> p2, global::go.golib.GoCgoWindow ᴍwindow0 = default, global::go.golib.GoCgoWindow ᴍwindow2 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();
        _Ctype_struct___0ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_column_values", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        _Ctype_struct___0ᴍ m2 = default;
        global::go.golib.GoCgoStructPointer k2 = global::go.golib.GoCgoArgs.StructPointer(p2, "_sqlite3_column_values", ref images, out nuint n2, out global::go.golib.GoCgoPin g2, out struct___0[]? b2, out nint x2);
        global::go.golib.GoCgoElements<struct___0, _Ctype_struct___0ᴍ>? e2 = null;

        if (k2 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e2 = new(b2!, x2, ᴍwindow2, ᴍin__Ctype_struct___0ᴍ);
            g2 = e2.Pin;
            k2 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a2 = (nint)n2;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct___0ᴍ(ref m2, p2.Value, ᴍwindow2.Single);
            a2 = (nint)(&m2);
        }

        fixed (byte* f0 = g0)
        fixed (byte* f2 = g2)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k2 == global::go.golib.GoCgoStructPointer.Pinned)
                a2 = g2.Address(f2);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                _sqlite3_column_valuesᴍnative(a0, (int32)p1, a2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
            e2?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g0, f0, "_sqlite3_column_values");
            e2?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g2, f2, "_sqlite3_column_values");

            if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
            {
                ᴍpin__Ctype_struct___0ᴍ(in m2, g0, f0, "_sqlite3_column_values");
                ᴍpin__Ctype_struct___0ᴍ(in m2, g2, f2, "_sqlite3_column_values");
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default,
            k2 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m2, (nuint)sizeof(_Ctype_struct___0ᴍ), p2) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "_sqlite3_column_values");

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct___0ᴍ(ref p2.Value, m2, copies, "_sqlite3_column_values");

        e2?.CopyBack(ᴍout__Ctype_struct___0ᴍ, copies, "_sqlite3_column_values");

        images.CopyBack();

        return default;
    }

    // C._sqlite3_create_function, defined in sqlite3.go's preamble: side-built, slot 5 of its table (cgo Phase 4).
    private static int _sqlite3_create_functionᴍnative(nint p0, nint p1, int p2, int p3, ulong p4, nint p5, nint p6, nint p7) => ((delegate* unmanaged[Cdecl]<nint, nint, int, int, ulong, nint, nint, nint, int>)ᴍside3[5])(p0, p1, p2, p3, p4, p5, p6, p7);

    internal static @int _sqlite3_create_function(ж<struct_sqlite3> p0, ж<@char> p1, @int p2, @int p3, @ulong p4, ж<array<byte>> p5, ж<array<byte>> p6, ж<array<byte>> p7) =>
        _sqlite3_create_function(p0, p1, p2, p3, p4, p5, p6, p7, ᴍwindow0: default);

    internal static @int _sqlite3_create_function(ж<struct_sqlite3> p0, ж<@char> p1, @int p2, @int p3, @ulong p4, ж<array<byte>> p5, ж<array<byte>> p6, ж<array<byte>> p7, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_create_function", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "_sqlite3_create_function", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        nint a5 = global::go.golib.GoCgoArgs.FunctionPointer(p5, "_sqlite3_create_function");

        nint a6 = global::go.golib.GoCgoArgs.FunctionPointer(p6, "_sqlite3_create_function");

        nint a7 = global::go.golib.GoCgoArgs.FunctionPointer(p7, "_sqlite3_create_function");

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = _sqlite3_create_functionᴍnative(a0, a1, (int32)p2, (int32)p3, (uint64)global::go.golib.GoCgoArgs.Word((ulong)(uint64)p4, "_sqlite3_create_function"), a5, a6, a7);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "_sqlite3_create_function");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C._sqlite3_exec_no_args, defined in sqlite3.go's preamble: side-built, slot 6 of its table (cgo Phase 4).
    private static int _sqlite3_exec_no_argsᴍnative(nint p0, nint p1, int p2, nint p3, nint p4, nint p5, nint p6) => ((delegate* unmanaged[Cdecl]<nint, nint, int, nint, nint, nint, nint, int>)ᴍside3[6])(p0, p1, p2, p3, p4, p5, p6);

    internal static @int _sqlite3_exec_no_args(ж<struct_sqlite3> p0, ж<@char> p1, @int p2, ж<longlong> p3, ж<longlong> p4, ж<ж<@char>> p5, ж<@int> p6) =>
        _sqlite3_exec_no_args(p0, p1, p2, p3, p4, p5, p6, ᴍwindow0: default);

    internal static @int _sqlite3_exec_no_args(ж<struct_sqlite3> p0, ж<@char> p1, @int p2, ж<longlong> p3, ж<longlong> p4, ж<ж<@char>> p5, ж<@int> p6, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_exec_no_args", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "_sqlite3_exec_no_args", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        long m3 = default;
        global::go.golib.GoCgoStructPointer k3 = global::go.golib.GoCgoArgs.ScalarPointer(p3, "_sqlite3_exec_no_args", ref images, out nuint n3, out global::go.golib.GoCgoPin g3);
        nint a3 = (nint)n3;

        if (k3 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m3 = (int64)p3.Value;
            a3 = (nint)(&m3);
        }

        long m4 = default;
        global::go.golib.GoCgoStructPointer k4 = global::go.golib.GoCgoArgs.ScalarPointer(p4, "_sqlite3_exec_no_args", ref images, out nuint n4, out global::go.golib.GoCgoPin g4);
        nint a4 = (nint)n4;
        bool s4 = false;

        if (k4 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            if (k3 == global::go.golib.GoCgoStructPointer.Mirror && global::System.Runtime.CompilerServices.Unsafe.AreSame(ref p4.Value, ref p3.Value))
            {
                s4 = true;
                a4 = a3;
            }
            else
            {
                m4 = (int64)p4.Value;
                a4 = (nint)(&m4);
            }
        }

        nint m5 = default;
        global::go.golib.GoCgoStructPointer k5 = global::go.golib.GoCgoArgs.OutParameter(p5, "_sqlite3_exec_no_args", out nuint n5, out ж<@char>? q5, out global::go.golib.GoCgoPin g5, out global::go.golib.GoCgoWordMirror? w5);
        nint a5 = (nint)n5;

        if (k5 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m5 = (nint)n5;
            a5 = (nint)(&m5);
        }

        int m6 = default;
        global::go.golib.GoCgoStructPointer k6 = global::go.golib.GoCgoArgs.ScalarPointer(p6, "_sqlite3_exec_no_args", ref images, out nuint n6, out global::go.golib.GoCgoPin g6);
        nint a6 = (nint)n6;

        if (k6 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m6 = (int32)p6.Value;
            a6 = (nint)(&m6);
        }

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        fixed (byte* f3 = g3)
        fixed (byte* f4 = g4)
        fixed (byte* f5 = g5)
        fixed (byte* f6 = g6)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);
            if (k3 == global::go.golib.GoCgoStructPointer.Pinned)
                a3 = g3.Address(f3);
            if (k4 == global::go.golib.GoCgoStructPointer.Pinned)
                a4 = g4.Address(f4);
            if (k5 == global::go.golib.GoCgoStructPointer.Pinned)
                a5 = g5.Address(f5);
            if (k6 == global::go.golib.GoCgoStructPointer.Pinned)
                a6 = g6.Address(f6);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = _sqlite3_exec_no_argsᴍnative(a0, a1, (int32)p2, a3, a4, a5, a6);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m5, g0, f0, "_sqlite3_exec_no_args");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m5, g1, f1, "_sqlite3_exec_no_args");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m5, g3, f3, "_sqlite3_exec_no_args");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m5, g4, f4, "_sqlite3_exec_no_args");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m5, g5, f5, "_sqlite3_exec_no_args");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m5, g6, f6, "_sqlite3_exec_no_args");

            w5?.RequireWordsOutsidePin(g0, f0, "_sqlite3_exec_no_args");
            w5?.RequireWordsOutsidePin(g1, f1, "_sqlite3_exec_no_args");
            w5?.RequireWordsOutsidePin(g3, f3, "_sqlite3_exec_no_args");
            w5?.RequireWordsOutsidePin(g4, f4, "_sqlite3_exec_no_args");
            w5?.RequireWordsOutsidePin(g5, f5, "_sqlite3_exec_no_args");
            w5?.RequireWordsOutsidePin(g6, f6, "_sqlite3_exec_no_args");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default,
            k3 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m3, (nuint)sizeof(long), p3) : default,
            k4 == global::go.golib.GoCgoStructPointer.Mirror && !s4 ? new(&m4, (nuint)sizeof(long), p4) : default,
            k5 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m5, (nuint)sizeof(nint), p5) : default,
            k6 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m6, (nuint)sizeof(int), p6) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "_sqlite3_exec_no_args");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        if (k3 == global::go.golib.GoCgoStructPointer.Mirror)
            p3.Value = (longlong)(int64)m3;

        if (k4 == global::go.golib.GoCgoStructPointer.Mirror && !s4)
            p4.Value = (longlong)(int64)m4;

        if (k5 == global::go.golib.GoCgoStructPointer.Mirror)
            p5.ValueSlot = global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)m5, q5, n5, copies, "_sqlite3_exec_no_args");

        w5?.CopyBack(copies, "_sqlite3_exec_no_args");

        if (k6 == global::go.golib.GoCgoStructPointer.Mirror)
            p6.Value = (@int)(int32)m6;

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C._sqlite3_limit, defined in sqlite3.go's preamble: side-built, slot 7 of its table (cgo Phase 4).
    private static int _sqlite3_limitᴍnative(nint p0, int p1, int p2) => ((delegate* unmanaged[Cdecl]<nint, int, int, int>)ᴍside3[7])(p0, p1, p2);

    internal static @int _sqlite3_limit(ж<struct_sqlite3> p0, @int p1, @int p2) =>
        _sqlite3_limit(p0, p1, p2, ᴍwindow0: default);

    internal static @int _sqlite3_limit(ж<struct_sqlite3> p0, @int p1, @int p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_limit", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = _sqlite3_limitᴍnative(a0, (int32)p1, (int32)p2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "_sqlite3_limit");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C._sqlite3_open_v2, defined in sqlite3.go's preamble: side-built, slot 8 of its table (cgo Phase 4).
    private static int _sqlite3_open_v2ᴍnative(nint p0, nint p1, int p2, nint p3) => ((delegate* unmanaged[Cdecl]<nint, nint, int, nint, int>)ᴍside3[8])(p0, p1, p2, p3);

    internal static @int _sqlite3_open_v2(ж<@char> p0, ж<ж<struct_sqlite3>> p1, @int p2, ж<@char> p3)
    {
        sbyte m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.ScalarPointer(p0, "_sqlite3_open_v2", out nuint n0, out global::go.golib.GoCgoPin g0);
        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m0 = (int8)p0.Value;
            a0 = (nint)(&m0);
        }

        nint m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.OutParameter(p1, "_sqlite3_open_v2", out nuint n1, out ж<struct_sqlite3>? q1, out global::go.golib.GoCgoPin g1, out global::go.golib.GoCgoWordMirror? w1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (nint)n1;
            a1 = (nint)(&m1);
        }

        sbyte m3 = default;
        global::go.golib.GoCgoStructPointer k3 = global::go.golib.GoCgoArgs.ScalarPointer(p3, "_sqlite3_open_v2", out nuint n3, out global::go.golib.GoCgoPin g3);
        nint a3 = (nint)n3;
        bool s3 = false;

        if (k3 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Mirror && global::System.Runtime.CompilerServices.Unsafe.AreSame(ref p3.Value, ref p0.Value))
            {
                s3 = true;
                a3 = a0;
            }
            else
            {
                m3 = (int8)p3.Value;
                a3 = (nint)(&m3);
            }
        }

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        fixed (byte* f3 = g3)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);
            if (k3 == global::go.golib.GoCgoStructPointer.Pinned)
                a3 = g3.Address(f3);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = _sqlite3_open_v2ᴍnative(a0, a1, (int32)p2, a3);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m1, g0, f0, "_sqlite3_open_v2");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m1, g1, f1, "_sqlite3_open_v2");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m1, g3, f3, "_sqlite3_open_v2");

            w1?.RequireWordsOutsidePin(g0, f0, "_sqlite3_open_v2");
            w1?.RequireWordsOutsidePin(g1, f1, "_sqlite3_open_v2");
            w1?.RequireWordsOutsidePin(g3, f3, "_sqlite3_open_v2");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(sbyte), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(nint), p1) : default,
            k3 == global::go.golib.GoCgoStructPointer.Mirror && !s3 ? new(&m3, (nuint)sizeof(sbyte), p3) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            p0.Value = (@char)(int8)m0;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.ValueSlot = global::go.golib.GoCgoArgs.PointerMemberBack<struct_sqlite3>((nuint)m1, q1, n1, copies, "_sqlite3_open_v2");

        w1?.CopyBack(copies, "_sqlite3_open_v2");

        if (k3 == global::go.golib.GoCgoStructPointer.Mirror && !s3)
            p3.Value = (@char)(int8)m3;

        return (@int)(int32)r;
    }

    // C._sqlite3_prepare_v2_internal, defined in sqlite3.go's preamble: side-built, slot 9 of its table (cgo Phase 4).
    private static int _sqlite3_prepare_v2_internalᴍnative(nint p0, nint p1, int p2, nint p3, nint p4) => ((delegate* unmanaged[Cdecl]<nint, nint, int, nint, nint, int>)ᴍside3[9])(p0, p1, p2, p3, p4);

    internal static @int _sqlite3_prepare_v2_internal(ж<struct_sqlite3> p0, ж<@char> p1, @int p2, ж<ж<struct_sqlite3_stmt>> p3, ж<ж<@char>> p4) =>
        _sqlite3_prepare_v2_internal(p0, p1, p2, p3, p4, ᴍwindow0: default);

    internal static @int _sqlite3_prepare_v2_internal(ж<struct_sqlite3> p0, ж<@char> p1, @int p2, ж<ж<struct_sqlite3_stmt>> p3, ж<ж<@char>> p4, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_prepare_v2_internal", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "_sqlite3_prepare_v2_internal", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        nint m3 = default;
        global::go.golib.GoCgoStructPointer k3 = global::go.golib.GoCgoArgs.OutParameter(p3, "_sqlite3_prepare_v2_internal", out nuint n3, out ж<struct_sqlite3_stmt>? q3, out global::go.golib.GoCgoPin g3, out global::go.golib.GoCgoWordMirror? w3);
        nint a3 = (nint)n3;

        if (k3 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m3 = (nint)n3;
            a3 = (nint)(&m3);
        }

        nint m4 = default;
        global::go.golib.GoCgoStructPointer k4 = global::go.golib.GoCgoArgs.OutParameter(p4, "_sqlite3_prepare_v2_internal", out nuint n4, out ж<@char>? q4, out global::go.golib.GoCgoPin g4, out global::go.golib.GoCgoWordMirror? w4);
        nint a4 = (nint)n4;

        if (k4 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m4 = (nint)n4;
            a4 = (nint)(&m4);
        }

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        fixed (byte* f3 = g3)
        fixed (byte* f4 = g4)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);
            if (k3 == global::go.golib.GoCgoStructPointer.Pinned)
                a3 = g3.Address(f3);
            if (k4 == global::go.golib.GoCgoStructPointer.Pinned)
                a4 = g4.Address(f4);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = _sqlite3_prepare_v2_internalᴍnative(a0, a1, (int32)p2, a3, a4);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m3, g0, f0, "_sqlite3_prepare_v2_internal");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m3, g1, f1, "_sqlite3_prepare_v2_internal");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m3, g3, f3, "_sqlite3_prepare_v2_internal");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m3, g4, f4, "_sqlite3_prepare_v2_internal");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m4, g0, f0, "_sqlite3_prepare_v2_internal");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m4, g1, f1, "_sqlite3_prepare_v2_internal");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m4, g3, f3, "_sqlite3_prepare_v2_internal");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m4, g4, f4, "_sqlite3_prepare_v2_internal");

            w3?.RequireWordsOutsidePin(g0, f0, "_sqlite3_prepare_v2_internal");
            w3?.RequireWordsOutsidePin(g1, f1, "_sqlite3_prepare_v2_internal");
            w3?.RequireWordsOutsidePin(g3, f3, "_sqlite3_prepare_v2_internal");
            w3?.RequireWordsOutsidePin(g4, f4, "_sqlite3_prepare_v2_internal");
            w4?.RequireWordsOutsidePin(g0, f0, "_sqlite3_prepare_v2_internal");
            w4?.RequireWordsOutsidePin(g1, f1, "_sqlite3_prepare_v2_internal");
            w4?.RequireWordsOutsidePin(g3, f3, "_sqlite3_prepare_v2_internal");
            w4?.RequireWordsOutsidePin(g4, f4, "_sqlite3_prepare_v2_internal");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default,
            k3 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m3, (nuint)sizeof(nint), p3) : default,
            k4 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m4, (nuint)sizeof(nint), p4) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "_sqlite3_prepare_v2_internal");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        if (k3 == global::go.golib.GoCgoStructPointer.Mirror)
            p3.ValueSlot = global::go.golib.GoCgoArgs.PointerMemberBack<struct_sqlite3_stmt>((nuint)m3, q3, n3, copies, "_sqlite3_prepare_v2_internal");

        w3?.CopyBack(copies, "_sqlite3_prepare_v2_internal");

        if (k4 == global::go.golib.GoCgoStructPointer.Mirror)
            p4.ValueSlot = global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)m4, q4, n4, copies, "_sqlite3_prepare_v2_internal");

        w4?.CopyBack(copies, "_sqlite3_prepare_v2_internal");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C._sqlite3_reset_clear, defined in sqlite3.go's preamble: side-built, slot 10 of its table (cgo Phase 4).
    private static int _sqlite3_reset_clearᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside3[10])(p0);

    internal static @int _sqlite3_reset_clear(ж<struct_sqlite3_stmt> p0) =>
        _sqlite3_reset_clear(p0, ᴍwindow0: default);

    internal static @int _sqlite3_reset_clear(ж<struct_sqlite3_stmt> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_reset_clear", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = _sqlite3_reset_clearᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "_sqlite3_reset_clear");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C._sqlite3_result_blob, defined in callback.go's preamble: side-built, slot 1 of its table (cgo Phase 4).
    private static void _sqlite3_result_blobᴍnative(nint p0, nint p1, int p2) => ((delegate* unmanaged[Cdecl]<nint, nint, int, void>)ᴍside1[1])(p0, p1, p2);

    internal static @void _sqlite3_result_blob(ж<struct_sqlite3_context> p0, @unsafe.Pointer p1, @int p2) =>
        _sqlite3_result_blob(p0, p1, p2, ᴍwindow0: default);

    internal static @void _sqlite3_result_blob(ж<struct_sqlite3_context> p0, @unsafe.Pointer p1, @int p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_contextᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_contextᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_result_blob", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_context[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_context, _Ctype_struct_sqlite3_contextᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_contextᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_contextᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        global::go.golib.GoCgoPin g1 = global::go.golib.GoCgoArgs.PinVoidPointer(p1, "_sqlite3_result_blob", out global::go.golib.GoCgoWordMirror? w1);

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            nint a1 = g1.Address(f1);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                _sqlite3_result_blobᴍnative(a0, a1, (int32)p2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            w1?.RequireWordsOutsidePin(g0, f0, "_sqlite3_result_blob");
            w1?.RequireWordsOutsidePin(g1, f1, "_sqlite3_result_blob");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_contextᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_contextᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_contextᴍ, copies, "_sqlite3_result_blob");

        w1?.CopyBack(copies, "_sqlite3_result_blob");

        images.CopyBack();

        return default;
    }

    // C._sqlite3_result_text, defined in callback.go's preamble: side-built, slot 2 of its table (cgo Phase 4).
    private static void _sqlite3_result_textᴍnative(nint p0, nint p1, int p2) => ((delegate* unmanaged[Cdecl]<nint, nint, int, void>)ᴍside1[2])(p0, p1, p2);

    internal static @void _sqlite3_result_text(ж<struct_sqlite3_context> p0, ж<@char> p1, @int p2) =>
        _sqlite3_result_text(p0, p1, p2, ᴍwindow0: default);

    internal static @void _sqlite3_result_text(ж<struct_sqlite3_context> p0, ж<@char> p1, @int p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_contextᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_contextᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_result_text", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_context[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_context, _Ctype_struct_sqlite3_contextᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_contextᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_contextᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "_sqlite3_result_text", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                _sqlite3_result_textᴍnative(a0, a1, (int32)p2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_contextᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_contextᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_contextᴍ, copies, "_sqlite3_result_text");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        images.CopyBack();

        return default;
    }

    // C._sqlite3_step_columns, defined in sqlite3.go's preamble: side-built, slot 11 of its table (cgo Phase 4).
    private static int _sqlite3_step_columnsᴍnative(nint p0, nint p1, nint p2) => ((delegate* unmanaged[Cdecl]<nint, nint, nint, int>)ᴍside3[11])(p0, p1, p2);

    internal static @int _sqlite3_step_columns(ж<struct_sqlite3_stmt> p0, ж<@int> p1, ж<@int> p2) =>
        _sqlite3_step_columns(p0, p1, p2, ᴍwindow0: default);

    internal static @int _sqlite3_step_columns(ж<struct_sqlite3_stmt> p0, ж<@int> p1, ж<@int> p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_step_columns", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "_sqlite3_step_columns", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int32)p1.Value;
            a1 = (nint)(&m1);
        }

        int m2 = default;
        global::go.golib.GoCgoStructPointer k2 = global::go.golib.GoCgoArgs.ScalarPointer(p2, "_sqlite3_step_columns", ref images, out nuint n2, out global::go.golib.GoCgoPin g2);
        nint a2 = (nint)n2;
        bool s2 = false;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            if (k1 == global::go.golib.GoCgoStructPointer.Mirror && global::System.Runtime.CompilerServices.Unsafe.AreSame(ref p2.Value, ref p1.Value))
            {
                s2 = true;
                a2 = a1;
            }
            else
            {
                m2 = (int32)p2.Value;
                a2 = (nint)(&m2);
            }
        }

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        fixed (byte* f2 = g2)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);
            if (k2 == global::go.golib.GoCgoStructPointer.Pinned)
                a2 = g2.Address(f2);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = _sqlite3_step_columnsᴍnative(a0, a1, a2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(int), p1) : default,
            k2 == global::go.golib.GoCgoStructPointer.Mirror && !s2 ? new(&m2, (nuint)sizeof(int), p2) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "_sqlite3_step_columns");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@int)(int32)m1;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror && !s2)
            p2.Value = (@int)(int32)m2;

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C._sqlite3_step_row_internal, defined in sqlite3.go's preamble: side-built, slot 12 of its table (cgo Phase 4).
    private static int _sqlite3_step_row_internalᴍnative(nint p0, nint p1, nint p2) => ((delegate* unmanaged[Cdecl]<nint, nint, nint, int>)ᴍside3[12])(p0, p1, p2);

    internal static @int _sqlite3_step_row_internal(ж<struct_sqlite3_stmt> p0, ж<longlong> p1, ж<longlong> p2) =>
        _sqlite3_step_row_internal(p0, p1, p2, ᴍwindow0: default);

    internal static @int _sqlite3_step_row_internal(ж<struct_sqlite3_stmt> p0, ж<longlong> p1, ж<longlong> p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_step_row_internal", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        long m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "_sqlite3_step_row_internal", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int64)p1.Value;
            a1 = (nint)(&m1);
        }

        long m2 = default;
        global::go.golib.GoCgoStructPointer k2 = global::go.golib.GoCgoArgs.ScalarPointer(p2, "_sqlite3_step_row_internal", ref images, out nuint n2, out global::go.golib.GoCgoPin g2);
        nint a2 = (nint)n2;
        bool s2 = false;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            if (k1 == global::go.golib.GoCgoStructPointer.Mirror && global::System.Runtime.CompilerServices.Unsafe.AreSame(ref p2.Value, ref p1.Value))
            {
                s2 = true;
                a2 = a1;
            }
            else
            {
                m2 = (int64)p2.Value;
                a2 = (nint)(&m2);
            }
        }

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        fixed (byte* f2 = g2)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);
            if (k2 == global::go.golib.GoCgoStructPointer.Pinned)
                a2 = g2.Address(f2);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = _sqlite3_step_row_internalᴍnative(a0, a1, a2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(long), p1) : default,
            k2 == global::go.golib.GoCgoStructPointer.Mirror && !s2 ? new(&m2, (nuint)sizeof(long), p2) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "_sqlite3_step_row_internal");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (longlong)(int64)m1;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror && !s2)
            p2.Value = (longlong)(int64)m2;

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C._sqlite3_step_values, defined in sqlite3.go's preamble: side-built, slot 13 of its table (cgo Phase 4).
    private static int _sqlite3_step_valuesᴍnative(nint p0, int p1, nint p2) => ((delegate* unmanaged[Cdecl]<nint, int, nint, int>)ᴍside3[13])(p0, p1, p2);

    internal static @int _sqlite3_step_values(ж<struct_sqlite3_stmt> p0, @int p1, ж<struct___0> p2) =>
        _sqlite3_step_values(p0, p1, p2, ᴍwindow0: default);

    internal static @int _sqlite3_step_values(ж<struct_sqlite3_stmt> p0, @int p1, ж<struct___0> p2, global::go.golib.GoCgoWindow ᴍwindow0 = default, global::go.golib.GoCgoWindow ᴍwindow2 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();
        _Ctype_struct___0ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "_sqlite3_step_values", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        _Ctype_struct___0ᴍ m2 = default;
        global::go.golib.GoCgoStructPointer k2 = global::go.golib.GoCgoArgs.StructPointer(p2, "_sqlite3_step_values", ref images, out nuint n2, out global::go.golib.GoCgoPin g2, out struct___0[]? b2, out nint x2);
        global::go.golib.GoCgoElements<struct___0, _Ctype_struct___0ᴍ>? e2 = null;

        if (k2 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e2 = new(b2!, x2, ᴍwindow2, ᴍin__Ctype_struct___0ᴍ);
            g2 = e2.Pin;
            k2 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a2 = (nint)n2;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct___0ᴍ(ref m2, p2.Value, ᴍwindow2.Single);
            a2 = (nint)(&m2);
        }

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f2 = g2)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k2 == global::go.golib.GoCgoStructPointer.Pinned)
                a2 = g2.Address(f2);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = _sqlite3_step_valuesᴍnative(a0, (int32)p1, a2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
            e2?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g0, f0, "_sqlite3_step_values");
            e2?.RequirePointersOutsidePin(ᴍpin__Ctype_struct___0ᴍ, g2, f2, "_sqlite3_step_values");

            if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
            {
                ᴍpin__Ctype_struct___0ᴍ(in m2, g0, f0, "_sqlite3_step_values");
                ᴍpin__Ctype_struct___0ᴍ(in m2, g2, f2, "_sqlite3_step_values");
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default,
            k2 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m2, (nuint)sizeof(_Ctype_struct___0ᴍ), p2) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "_sqlite3_step_values");

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct___0ᴍ(ref p2.Value, m2, copies, "_sqlite3_step_values");

        e2?.CopyBack(ᴍout__Ctype_struct___0ᴍ, copies, "_sqlite3_step_values");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // //export authorizerTrampoline: the native entry point C calls (cgo Phase 5, E1).
    [global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = new[] { typeof(global::System.Runtime.CompilerServices.CallConvCdecl) })]
    internal static int authorizerTrampolineᴍexport(nint p0, int p1, nint p2, nint p3, nint p4)
    {
        if (!global::go.golib.GoCgoCallback.Enter("authorizerTrampoline"))
            return default;

        global::go.runtime_package.GoCallbackCrossing crossing = default;

        try
        {
            crossing = global::go.runtime_package.syscallCallbackEnter();
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("authorizerTrampoline", e);
        }
        int r = default;

        try
        {
            r = (int32)sqlite3_package.authorizerTrampoline(new @unsafe.Pointer((uintptr)(nuint)p0), (@int)(int32)p1, global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)p2, null, 0), global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)p3, null, 0), global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)p4, null, 0));
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.Panicked(e);
        }

        try
        {
            global::go.runtime_package.syscallCallbackExit(crossing);
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("authorizerTrampoline", e);
        }

        return r;
    }

    // C.authorizerTrampoline used as a value: the address of its thunk (cgo Phase 5, E2).
    internal static @unsafe.Pointer authorizerTrampolineᴍfunc => new((uintptr)(nuint)(nint)(delegate* unmanaged[Cdecl]<nint, int, nint, nint, nint, int>)&authorizerTrampolineᴍexport);

    // //export callbackTrampoline: the native entry point C calls (cgo Phase 5, E1).
    [global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = new[] { typeof(global::System.Runtime.CompilerServices.CallConvCdecl) })]
    internal static void callbackTrampolineᴍexport(nint p0, int p1, nint p2)
    {
        if (!global::go.golib.GoCgoCallback.Enter("callbackTrampoline"))
            return;

        global::go.runtime_package.GoCallbackCrossing crossing = default;

        try
        {
            crossing = global::go.runtime_package.syscallCallbackEnter();
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("callbackTrampoline", e);
        }

        try
        {
            sqlite3_package.callbackTrampoline(global::go.golib.GoCgoArgs.PointerMemberBack<struct_sqlite3_context>((nuint)p0, null, 0), (@int)(int32)p1, global::go.golib.GoCgoArgs.PointerMemberBack<ж<struct_sqlite3_value>>((nuint)p2, null, 0));
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.Panicked(e);
        }

        try
        {
            global::go.runtime_package.syscallCallbackExit(crossing);
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("callbackTrampoline", e);
        }
    }

    // C.callbackTrampoline used as a value: the address of its thunk (cgo Phase 5, E2).
    internal static @unsafe.Pointer callbackTrampolineᴍfunc => new((uintptr)(nuint)(nint)(delegate* unmanaged[Cdecl]<nint, int, nint, void>)&callbackTrampolineᴍexport);

    // //export commitHookTrampoline: the native entry point C calls (cgo Phase 5, E1).
    [global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = new[] { typeof(global::System.Runtime.CompilerServices.CallConvCdecl) })]
    internal static int commitHookTrampolineᴍexport(nint p0)
    {
        if (!global::go.golib.GoCgoCallback.Enter("commitHookTrampoline"))
            return default;

        global::go.runtime_package.GoCallbackCrossing crossing = default;

        try
        {
            crossing = global::go.runtime_package.syscallCallbackEnter();
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("commitHookTrampoline", e);
        }
        int r = default;

        try
        {
            r = (int32)sqlite3_package.commitHookTrampoline(new @unsafe.Pointer((uintptr)(nuint)p0));
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.Panicked(e);
        }

        try
        {
            global::go.runtime_package.syscallCallbackExit(crossing);
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("commitHookTrampoline", e);
        }

        return r;
    }

    // C.commitHookTrampoline used as a value: the address of its thunk (cgo Phase 5, E2).
    internal static @unsafe.Pointer commitHookTrampolineᴍfunc => new((uintptr)(nuint)(nint)(delegate* unmanaged[Cdecl]<nint, int>)&commitHookTrampolineᴍexport);

    // //export compareTrampoline: the native entry point C calls (cgo Phase 5, E1).
    [global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = new[] { typeof(global::System.Runtime.CompilerServices.CallConvCdecl) })]
    internal static int compareTrampolineᴍexport(nint p0, int p1, nint p2, int p3, nint p4)
    {
        if (!global::go.golib.GoCgoCallback.Enter("compareTrampoline"))
            return default;

        global::go.runtime_package.GoCallbackCrossing crossing = default;

        try
        {
            crossing = global::go.runtime_package.syscallCallbackEnter();
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("compareTrampoline", e);
        }
        int r = default;

        try
        {
            r = (int32)sqlite3_package.compareTrampoline(new @unsafe.Pointer((uintptr)(nuint)p0), (@int)(int32)p1, global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)p2, null, 0), (@int)(int32)p3, global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)p4, null, 0));
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.Panicked(e);
        }

        try
        {
            global::go.runtime_package.syscallCallbackExit(crossing);
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("compareTrampoline", e);
        }

        return r;
    }

    // C.compareTrampoline used as a value: the address of its thunk (cgo Phase 5, E2).
    internal static @unsafe.Pointer compareTrampolineᴍfunc => new((uintptr)(nuint)(nint)(delegate* unmanaged[Cdecl]<nint, int, nint, int, nint, int>)&compareTrampolineᴍexport);

    // //export doneTrampoline: the native entry point C calls (cgo Phase 5, E1).
    [global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = new[] { typeof(global::System.Runtime.CompilerServices.CallConvCdecl) })]
    internal static void doneTrampolineᴍexport(nint p0)
    {
        if (!global::go.golib.GoCgoCallback.Enter("doneTrampoline"))
            return;

        global::go.runtime_package.GoCallbackCrossing crossing = default;

        try
        {
            crossing = global::go.runtime_package.syscallCallbackEnter();
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("doneTrampoline", e);
        }

        try
        {
            sqlite3_package.doneTrampoline(global::go.golib.GoCgoArgs.PointerMemberBack<struct_sqlite3_context>((nuint)p0, null, 0));
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.Panicked(e);
        }

        try
        {
            global::go.runtime_package.syscallCallbackExit(crossing);
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("doneTrampoline", e);
        }
    }

    // C.doneTrampoline used as a value: the address of its thunk (cgo Phase 5, E2).
    internal static @unsafe.Pointer doneTrampolineᴍfunc => new((uintptr)(nuint)(nint)(delegate* unmanaged[Cdecl]<nint, void>)&doneTrampolineᴍexport);

    // C.free, bound to libc.so.6.
    [global::System.Runtime.InteropServices.LibraryImport("libc.so.6", EntryPoint = "free")]
    [global::System.Runtime.InteropServices.UnmanagedCallConv(CallConvs = new[] { typeof(global::System.Runtime.CompilerServices.CallConvCdecl) })]
    private static partial void freeᴍnative(nint p0);

    internal static @void free(@unsafe.Pointer p0)
    {
        global::go.golib.GoCgoPin g0 = global::go.golib.GoCgoArgs.PinVoidPointer(p0, "free", out global::go.golib.GoCgoWordMirror? w0);

        fixed (byte* f0 = g0)
        {
            nint a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                freeᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            w0?.RequireWordsOutsidePin(g0, f0, "free");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies = default;

        w0?.CopyBack(copies, "free");

        return default;
    }

    // C.malloc: cmd/cgo gives it a wrapper of its own, whose result is never nil.
    internal static @unsafe.Pointer malloc(@ulong p0)
    {
        return new @unsafe.Pointer((uintptr)ᴍallocate((nuint)(uint64)p0));
    }

    // C.my_result_blob, defined in sqlite3_context.go's preamble: side-built, slot 1 of its table (cgo Phase 4).
    private static void my_result_blobᴍnative(nint p0, nint p1, int p2) => ((delegate* unmanaged[Cdecl]<nint, nint, int, void>)ᴍside4[1])(p0, p1, p2);

    internal static @void my_result_blob(ж<struct_sqlite3_context> p0, @unsafe.Pointer p1, @int p2) =>
        my_result_blob(p0, p1, p2, ᴍwindow0: default);

    internal static @void my_result_blob(ж<struct_sqlite3_context> p0, @unsafe.Pointer p1, @int p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_contextᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_contextᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "my_result_blob", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_context[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_context, _Ctype_struct_sqlite3_contextᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_contextᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_contextᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        global::go.golib.GoCgoPin g1 = global::go.golib.GoCgoArgs.PinVoidPointer(p1, "my_result_blob", out global::go.golib.GoCgoWordMirror? w1);

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            nint a1 = g1.Address(f1);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                my_result_blobᴍnative(a0, a1, (int32)p2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            w1?.RequireWordsOutsidePin(g0, f0, "my_result_blob");
            w1?.RequireWordsOutsidePin(g1, f1, "my_result_blob");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_contextᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_contextᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_contextᴍ, copies, "my_result_blob");

        w1?.CopyBack(copies, "my_result_blob");

        images.CopyBack();

        return default;
    }

    // C.my_result_text, defined in sqlite3_context.go's preamble: side-built, slot 2 of its table (cgo Phase 4).
    private static void my_result_textᴍnative(nint p0, nint p1, int p2) => ((delegate* unmanaged[Cdecl]<nint, nint, int, void>)ᴍside4[2])(p0, p1, p2);

    internal static @void my_result_text(ж<struct_sqlite3_context> p0, ж<@char> p1, @int p2) =>
        my_result_text(p0, p1, p2, ᴍwindow0: default);

    internal static @void my_result_text(ж<struct_sqlite3_context> p0, ж<@char> p1, @int p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_contextᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_contextᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "my_result_text", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_context[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_context, _Ctype_struct_sqlite3_contextᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_contextᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_contextᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "my_result_text", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                my_result_textᴍnative(a0, a1, (int32)p2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_contextᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_contextᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_contextᴍ, copies, "my_result_text");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        images.CopyBack();

        return default;
    }

    // //export rollbackHookTrampoline: the native entry point C calls (cgo Phase 5, E1).
    [global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = new[] { typeof(global::System.Runtime.CompilerServices.CallConvCdecl) })]
    internal static void rollbackHookTrampolineᴍexport(nint p0)
    {
        if (!global::go.golib.GoCgoCallback.Enter("rollbackHookTrampoline"))
            return;

        global::go.runtime_package.GoCallbackCrossing crossing = default;

        try
        {
            crossing = global::go.runtime_package.syscallCallbackEnter();
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("rollbackHookTrampoline", e);
        }

        try
        {
            sqlite3_package.rollbackHookTrampoline(new @unsafe.Pointer((uintptr)(nuint)p0));
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.Panicked(e);
        }

        try
        {
            global::go.runtime_package.syscallCallbackExit(crossing);
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("rollbackHookTrampoline", e);
        }
    }

    // C.rollbackHookTrampoline used as a value: the address of its thunk (cgo Phase 5, E2).
    internal static @unsafe.Pointer rollbackHookTrampolineᴍfunc => new((uintptr)(nuint)(nint)(delegate* unmanaged[Cdecl]<nint, void>)&rollbackHookTrampolineᴍexport);

    // C.sqlite3_aggregate_context, defined in sqlite3.go's preamble: side-built, slot 14 of its table (cgo Phase 4).
    private static nint sqlite3_aggregate_contextᴍnative(nint p0, int p1) => ((delegate* unmanaged[Cdecl]<nint, int, nint>)ᴍside3[14])(p0, p1);

    internal static @unsafe.Pointer sqlite3_aggregate_context(ж<struct_sqlite3_context> p0, @int p1) =>
        sqlite3_aggregate_context(p0, p1, ᴍwindow0: default);

    internal static @unsafe.Pointer sqlite3_aggregate_context(ж<struct_sqlite3_context> p0, @int p1, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_contextᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_contextᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_aggregate_context", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_context[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_context, _Ctype_struct_sqlite3_contextᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_contextᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_contextᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        nint r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_aggregate_contextᴍnative(a0, (int32)p1);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_contextᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_contextᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_contextᴍ, copies, "sqlite3_aggregate_context");

        images.CopyBack();

        return new @unsafe.Pointer((uintptr)(nuint)r);
    }

    // C.sqlite3_backup_finish, defined in backup.go's preamble: side-built, slot 1 of its table (cgo Phase 4).
    private static int sqlite3_backup_finishᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside0[1])(p0);

    internal static @int sqlite3_backup_finish(ж<struct_sqlite3_backup> p0) =>
        sqlite3_backup_finish(p0, ᴍwindow0: default);

    internal static @int sqlite3_backup_finish(ж<struct_sqlite3_backup> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_backupᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_backupᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_backup_finish", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_backup[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_backup, _Ctype_struct_sqlite3_backupᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_backupᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_backupᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_backup_finishᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_backupᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_backupᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_backupᴍ, copies, "sqlite3_backup_finish");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_backup_init, defined in backup.go's preamble: side-built, slot 2 of its table (cgo Phase 4).
    private static nint sqlite3_backup_initᴍnative(nint p0, nint p1, nint p2, nint p3) => ((delegate* unmanaged[Cdecl]<nint, nint, nint, nint, nint>)ᴍside0[2])(p0, p1, p2, p3);

    internal static ж<struct_sqlite3_backup> sqlite3_backup_init(ж<struct_sqlite3> p0, ж<@char> p1, ж<struct_sqlite3> p2, ж<@char> p3) =>
        sqlite3_backup_init(p0, p1, p2, p3, ᴍwindow0: default);

    internal static ж<struct_sqlite3_backup> sqlite3_backup_init(ж<struct_sqlite3> p0, ж<@char> p1, ж<struct_sqlite3> p2, ж<@char> p3, global::go.golib.GoCgoWindow ᴍwindow0 = default, global::go.golib.GoCgoWindow ᴍwindow2 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_backup_init", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "sqlite3_backup_init", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        _Ctype_struct_sqlite3ᴍ m2 = default;
        global::go.golib.GoCgoStructPointer k2 = global::go.golib.GoCgoArgs.StructPointer(p2, "sqlite3_backup_init", ref images, out nuint n2, out global::go.golib.GoCgoPin g2, out struct_sqlite3[]? b2, out nint x2);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e2 = null;

        if (k2 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e2 = new(b2!, x2, ᴍwindow2, ᴍin__Ctype_struct_sqlite3ᴍ);
            g2 = e2.Pin;
            k2 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a2 = (nint)n2;
        bool s2 = false;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Mirror && global::System.Runtime.CompilerServices.Unsafe.AreSame(ref p2.Value, ref p0.Value))
            {
                s2 = true;
                a2 = a0;
            }
            else
            {
                ᴍin__Ctype_struct_sqlite3ᴍ(ref m2, p2.Value, ᴍwindow2.Single);
                a2 = (nint)(&m2);
            }
        }

        sbyte m3 = default;
        global::go.golib.GoCgoStructPointer k3 = global::go.golib.GoCgoArgs.ScalarPointer(p3, "sqlite3_backup_init", ref images, out nuint n3, out global::go.golib.GoCgoPin g3);
        nint a3 = (nint)n3;
        bool s3 = false;

        if (k3 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            if (k1 == global::go.golib.GoCgoStructPointer.Mirror && global::System.Runtime.CompilerServices.Unsafe.AreSame(ref p3.Value, ref p1.Value))
            {
                s3 = true;
                a3 = a1;
            }
            else
            {
                m3 = (int8)p3.Value;
                a3 = (nint)(&m3);
            }
        }

        nint r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        fixed (byte* f2 = g2)
        fixed (byte* f3 = g3)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);
            if (k2 == global::go.golib.GoCgoStructPointer.Pinned)
                a2 = g2.Address(f2);
            if (k3 == global::go.golib.GoCgoStructPointer.Pinned)
                a3 = g3.Address(f3);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_backup_initᴍnative(a0, a1, a2, a3);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)r, g0, f0, "sqlite3_backup_init");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)r, g1, f1, "sqlite3_backup_init");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)r, g2, f2, "sqlite3_backup_init");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)r, g3, f3, "sqlite3_backup_init");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default,
            k2 == global::go.golib.GoCgoStructPointer.Mirror && !s2 ? new(&m2, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p2) : default,
            k3 == global::go.golib.GoCgoStructPointer.Mirror && !s3 ? new(&m3, (nuint)sizeof(sbyte), p3) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_backup_init");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror && !s2)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p2.Value, m2);

        e2?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_backup_init");

        if (k3 == global::go.golib.GoCgoStructPointer.Mirror && !s3)
            p3.Value = (@char)(int8)m3;

        images.CopyBack();

        return global::go.golib.GoCgoArgs.PointerMemberBack<struct_sqlite3_backup>((nuint)r, null, 0, copies, "sqlite3_backup_init");
    }

    // C.sqlite3_backup_pagecount, defined in backup.go's preamble: side-built, slot 3 of its table (cgo Phase 4).
    private static int sqlite3_backup_pagecountᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside0[3])(p0);

    internal static @int sqlite3_backup_pagecount(ж<struct_sqlite3_backup> p0) =>
        sqlite3_backup_pagecount(p0, ᴍwindow0: default);

    internal static @int sqlite3_backup_pagecount(ж<struct_sqlite3_backup> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_backupᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_backupᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_backup_pagecount", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_backup[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_backup, _Ctype_struct_sqlite3_backupᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_backupᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_backupᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_backup_pagecountᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_backupᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_backupᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_backupᴍ, copies, "sqlite3_backup_pagecount");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_backup_remaining, defined in backup.go's preamble: side-built, slot 4 of its table (cgo Phase 4).
    private static int sqlite3_backup_remainingᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside0[4])(p0);

    internal static @int sqlite3_backup_remaining(ж<struct_sqlite3_backup> p0) =>
        sqlite3_backup_remaining(p0, ᴍwindow0: default);

    internal static @int sqlite3_backup_remaining(ж<struct_sqlite3_backup> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_backupᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_backupᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_backup_remaining", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_backup[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_backup, _Ctype_struct_sqlite3_backupᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_backupᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_backupᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_backup_remainingᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_backupᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_backupᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_backupᴍ, copies, "sqlite3_backup_remaining");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_backup_step, defined in backup.go's preamble: side-built, slot 5 of its table (cgo Phase 4).
    private static int sqlite3_backup_stepᴍnative(nint p0, int p1) => ((delegate* unmanaged[Cdecl]<nint, int, int>)ᴍside0[5])(p0, p1);

    internal static @int sqlite3_backup_step(ж<struct_sqlite3_backup> p0, @int p1) =>
        sqlite3_backup_step(p0, p1, ᴍwindow0: default);

    internal static @int sqlite3_backup_step(ж<struct_sqlite3_backup> p0, @int p1, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_backupᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_backupᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_backup_step", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_backup[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_backup, _Ctype_struct_sqlite3_backupᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_backupᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_backupᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_backup_stepᴍnative(a0, (int32)p1);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_backupᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_backupᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_backupᴍ, copies, "sqlite3_backup_step");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_bind_double, defined in sqlite3.go's preamble: side-built, slot 15 of its table (cgo Phase 4).
    private static int sqlite3_bind_doubleᴍnative(nint p0, int p1, double p2) => ((delegate* unmanaged[Cdecl]<nint, int, double, int>)ᴍside3[15])(p0, p1, p2);

    internal static @int sqlite3_bind_double(ж<struct_sqlite3_stmt> p0, @int p1, @double p2) =>
        sqlite3_bind_double(p0, p1, p2, ᴍwindow0: default);

    internal static @int sqlite3_bind_double(ж<struct_sqlite3_stmt> p0, @int p1, @double p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_bind_double", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_bind_doubleᴍnative(a0, (int32)p1, (float64)p2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "sqlite3_bind_double");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_bind_int, defined in sqlite3.go's preamble: side-built, slot 16 of its table (cgo Phase 4).
    private static int sqlite3_bind_intᴍnative(nint p0, int p1, int p2) => ((delegate* unmanaged[Cdecl]<nint, int, int, int>)ᴍside3[16])(p0, p1, p2);

    internal static @int sqlite3_bind_int(ж<struct_sqlite3_stmt> p0, @int p1, @int p2) =>
        sqlite3_bind_int(p0, p1, p2, ᴍwindow0: default);

    internal static @int sqlite3_bind_int(ж<struct_sqlite3_stmt> p0, @int p1, @int p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_bind_int", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_bind_intᴍnative(a0, (int32)p1, (int32)p2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "sqlite3_bind_int");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_bind_int64, defined in sqlite3.go's preamble: side-built, slot 17 of its table (cgo Phase 4).
    private static int sqlite3_bind_int64ᴍnative(nint p0, int p1, long p2) => ((delegate* unmanaged[Cdecl]<nint, int, long, int>)ᴍside3[17])(p0, p1, p2);

    internal static @int sqlite3_bind_int64(ж<struct_sqlite3_stmt> p0, @int p1, longlong p2) =>
        sqlite3_bind_int64(p0, p1, p2, ᴍwindow0: default);

    internal static @int sqlite3_bind_int64(ж<struct_sqlite3_stmt> p0, @int p1, longlong p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_bind_int64", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_bind_int64ᴍnative(a0, (int32)p1, (int64)global::go.golib.GoCgoArgs.Word((ulong)(int64)p2, "sqlite3_bind_int64"));
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "sqlite3_bind_int64");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_bind_null, defined in sqlite3.go's preamble: side-built, slot 18 of its table (cgo Phase 4).
    private static int sqlite3_bind_nullᴍnative(nint p0, int p1) => ((delegate* unmanaged[Cdecl]<nint, int, int>)ᴍside3[18])(p0, p1);

    internal static @int sqlite3_bind_null(ж<struct_sqlite3_stmt> p0, @int p1) =>
        sqlite3_bind_null(p0, p1, ᴍwindow0: default);

    internal static @int sqlite3_bind_null(ж<struct_sqlite3_stmt> p0, @int p1, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_bind_null", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_bind_nullᴍnative(a0, (int32)p1);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "sqlite3_bind_null");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_bind_parameter_count, defined in sqlite3.go's preamble: side-built, slot 19 of its table (cgo Phase 4).
    private static int sqlite3_bind_parameter_countᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside3[19])(p0);

    internal static @int sqlite3_bind_parameter_count(ж<struct_sqlite3_stmt> p0) =>
        sqlite3_bind_parameter_count(p0, ᴍwindow0: default);

    internal static @int sqlite3_bind_parameter_count(ж<struct_sqlite3_stmt> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_bind_parameter_count", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_bind_parameter_countᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "sqlite3_bind_parameter_count");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_bind_parameter_index, defined in sqlite3.go's preamble: side-built, slot 20 of its table (cgo Phase 4).
    private static int sqlite3_bind_parameter_indexᴍnative(nint p0, nint p1) => ((delegate* unmanaged[Cdecl]<nint, nint, int>)ᴍside3[20])(p0, p1);

    internal static @int sqlite3_bind_parameter_index(ж<struct_sqlite3_stmt> p0, ж<@char> p1) =>
        sqlite3_bind_parameter_index(p0, p1, ᴍwindow0: default);

    internal static @int sqlite3_bind_parameter_index(ж<struct_sqlite3_stmt> p0, ж<@char> p1, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_bind_parameter_index", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "sqlite3_bind_parameter_index", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_bind_parameter_indexᴍnative(a0, a1);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "sqlite3_bind_parameter_index");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_close_v2, defined in sqlite3.go's preamble: side-built, slot 21 of its table (cgo Phase 4).
    private static int sqlite3_close_v2ᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside3[21])(p0);

    internal static @int sqlite3_close_v2(ж<struct_sqlite3> p0) =>
        sqlite3_close_v2(p0, ᴍwindow0: default);

    internal static @int sqlite3_close_v2(ж<struct_sqlite3> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_close_v2", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_close_v2ᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_close_v2");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_column_decltype, defined in sqlite3.go's preamble: side-built, slot 22 of its table (cgo Phase 4).
    private static nint sqlite3_column_decltypeᴍnative(nint p0, int p1) => ((delegate* unmanaged[Cdecl]<nint, int, nint>)ᴍside3[22])(p0, p1);

    internal static ж<@char> sqlite3_column_decltype(ж<struct_sqlite3_stmt> p0, @int p1) =>
        sqlite3_column_decltype(p0, p1, ᴍwindow0: default);

    internal static ж<@char> sqlite3_column_decltype(ж<struct_sqlite3_stmt> p0, @int p1, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_column_decltype", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        nint r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_column_decltypeᴍnative(a0, (int32)p1);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)r, g0, f0, "sqlite3_column_decltype");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "sqlite3_column_decltype");

        images.CopyBack();

        return global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)r, null, 0, copies, "sqlite3_column_decltype");
    }

    // C.sqlite3_column_name, defined in sqlite3.go's preamble: side-built, slot 23 of its table (cgo Phase 4).
    private static nint sqlite3_column_nameᴍnative(nint p0, int p1) => ((delegate* unmanaged[Cdecl]<nint, int, nint>)ᴍside3[23])(p0, p1);

    internal static ж<@char> sqlite3_column_name(ж<struct_sqlite3_stmt> p0, @int p1) =>
        sqlite3_column_name(p0, p1, ᴍwindow0: default);

    internal static ж<@char> sqlite3_column_name(ж<struct_sqlite3_stmt> p0, @int p1, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_column_name", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        nint r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_column_nameᴍnative(a0, (int32)p1);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)r, g0, f0, "sqlite3_column_name");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "sqlite3_column_name");

        images.CopyBack();

        return global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)r, null, 0, copies, "sqlite3_column_name");
    }

    // C.sqlite3_commit_hook, defined in sqlite3.go's preamble: side-built, slot 24 of its table (cgo Phase 4).
    private static nint sqlite3_commit_hookᴍnative(nint p0, nint p1, nint p2) => ((delegate* unmanaged[Cdecl]<nint, nint, nint, nint>)ᴍside3[24])(p0, p1, p2);

    internal static @unsafe.Pointer sqlite3_commit_hook(ж<struct_sqlite3> p0, ж<array<byte>> p1, @unsafe.Pointer p2) =>
        sqlite3_commit_hook(p0, p1, p2, ᴍwindow0: default);

    internal static @unsafe.Pointer sqlite3_commit_hook(ж<struct_sqlite3> p0, ж<array<byte>> p1, @unsafe.Pointer p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_commit_hook", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        nint a1 = global::go.golib.GoCgoArgs.FunctionPointer(p1, "sqlite3_commit_hook");

        global::go.golib.GoCgoPin g2 = global::go.golib.GoCgoArgs.PinVoidPointer(p2, "sqlite3_commit_hook", out global::go.golib.GoCgoWordMirror? w2);

        nint r;

        fixed (byte* f0 = g0)
        fixed (byte* f2 = g2)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            nint a2 = g2.Address(f2);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_commit_hookᴍnative(a0, a1, a2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            w2?.RequireWordsOutsidePin(g0, f0, "sqlite3_commit_hook");
            w2?.RequireWordsOutsidePin(g2, f2, "sqlite3_commit_hook");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_commit_hook");

        w2?.CopyBack(copies, "sqlite3_commit_hook");

        images.CopyBack();

        return new @unsafe.Pointer((uintptr)(nuint)r);
    }

    // C.sqlite3_create_collation, defined in sqlite3.go's preamble: side-built, slot 25 of its table (cgo Phase 4).
    private static int sqlite3_create_collationᴍnative(nint p0, nint p1, int p2, nint p3, nint p4) => ((delegate* unmanaged[Cdecl]<nint, nint, int, nint, nint, int>)ᴍside3[25])(p0, p1, p2, p3, p4);

    internal static @int sqlite3_create_collation(ж<struct_sqlite3> p0, ж<@char> p1, @int p2, @unsafe.Pointer p3, ж<array<byte>> p4) =>
        sqlite3_create_collation(p0, p1, p2, p3, p4, ᴍwindow0: default);

    internal static @int sqlite3_create_collation(ж<struct_sqlite3> p0, ж<@char> p1, @int p2, @unsafe.Pointer p3, ж<array<byte>> p4, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_create_collation", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "sqlite3_create_collation", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        global::go.golib.GoCgoPin g3 = global::go.golib.GoCgoArgs.PinVoidPointer(p3, "sqlite3_create_collation", out global::go.golib.GoCgoWordMirror? w3);

        nint a4 = global::go.golib.GoCgoArgs.FunctionPointer(p4, "sqlite3_create_collation");

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        fixed (byte* f3 = g3)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);
            nint a3 = g3.Address(f3);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_create_collationᴍnative(a0, a1, (int32)p2, a3, a4);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            w3?.RequireWordsOutsidePin(g0, f0, "sqlite3_create_collation");
            w3?.RequireWordsOutsidePin(g1, f1, "sqlite3_create_collation");
            w3?.RequireWordsOutsidePin(g3, f3, "sqlite3_create_collation");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_create_collation");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        w3?.CopyBack(copies, "sqlite3_create_collation");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_db_filename, defined in sqlite3.go's preamble: side-built, slot 26 of its table (cgo Phase 4).
    private static nint sqlite3_db_filenameᴍnative(nint p0, nint p1) => ((delegate* unmanaged[Cdecl]<nint, nint, nint>)ᴍside3[26])(p0, p1);

    internal static ж<@char> sqlite3_db_filename(ж<struct_sqlite3> p0, ж<@char> p1) =>
        sqlite3_db_filename(p0, p1, ᴍwindow0: default);

    internal static ж<@char> sqlite3_db_filename(ж<struct_sqlite3> p0, ж<@char> p1, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_db_filename", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "sqlite3_db_filename", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        nint r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_db_filenameᴍnative(a0, a1);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            if (r != a1)
            {
                global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)r, g0, f0, "sqlite3_db_filename");
                global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)r, g1, f1, "sqlite3_db_filename");
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_db_filename");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        images.CopyBack();

        if (r != 0 && r == a1)
            return p1;

        return global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)r, null, 0, copies, "sqlite3_db_filename");
    }

    // C.sqlite3_deserialize, defined in sqlite3_opt_serialize.go's preamble: side-built, slot 1 of its table (cgo Phase 4).
    private static int sqlite3_deserializeᴍnative(nint p0, nint p1, nint p2, long p3, long p4, uint p5) => ((delegate* unmanaged[Cdecl]<nint, nint, nint, long, long, uint, int>)ᴍside6[1])(p0, p1, p2, p3, p4, p5);

    internal static @int sqlite3_deserialize(ж<struct_sqlite3> p0, ж<@char> p1, ж<uchar> p2, longlong p3, longlong p4, @uint p5) =>
        sqlite3_deserialize(p0, p1, p2, p3, p4, p5, ᴍwindow0: default);

    internal static @int sqlite3_deserialize(ж<struct_sqlite3> p0, ж<@char> p1, ж<uchar> p2, longlong p3, longlong p4, @uint p5, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_deserialize", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "sqlite3_deserialize", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        byte m2 = default;
        global::go.golib.GoCgoStructPointer k2 = global::go.golib.GoCgoArgs.ScalarPointer(p2, "sqlite3_deserialize", ref images, out nuint n2, out global::go.golib.GoCgoPin g2);
        nint a2 = (nint)n2;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m2 = (uint8)p2.Value;
            a2 = (nint)(&m2);
        }

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        fixed (byte* f2 = g2)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);
            if (k2 == global::go.golib.GoCgoStructPointer.Pinned)
                a2 = g2.Address(f2);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_deserializeᴍnative(a0, a1, a2, (int64)global::go.golib.GoCgoArgs.Word((ulong)(int64)p3, "sqlite3_deserialize"), (int64)global::go.golib.GoCgoArgs.Word((ulong)(int64)p4, "sqlite3_deserialize"), (uint32)p5);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default,
            k2 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m2, (nuint)sizeof(byte), p2) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_deserialize");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
            p2.Value = (uchar)(uint8)m2;

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_enable_load_extension, defined in sqlite3_load_extension.go's preamble: side-built, slot 1 of its table (cgo Phase 4).
    private static int sqlite3_enable_load_extensionᴍnative(nint p0, int p1) => ((delegate* unmanaged[Cdecl]<nint, int, int>)ᴍside5[1])(p0, p1);

    internal static @int sqlite3_enable_load_extension(ж<struct_sqlite3> p0, @int p1) =>
        sqlite3_enable_load_extension(p0, p1, ᴍwindow0: default);

    internal static @int sqlite3_enable_load_extension(ж<struct_sqlite3> p0, @int p1, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_enable_load_extension", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_enable_load_extensionᴍnative(a0, (int32)p1);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_enable_load_extension");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_errcode, defined in sqlite3.go's preamble: side-built, slot 27 of its table (cgo Phase 4).
    private static int sqlite3_errcodeᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside3[27])(p0);

    internal static @int sqlite3_errcode(ж<struct_sqlite3> p0) =>
        sqlite3_errcode(p0, ᴍwindow0: default);

    internal static @int sqlite3_errcode(ж<struct_sqlite3> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_errcode", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_errcodeᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_errcode");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_errmsg, defined in sqlite3.go's preamble: side-built, slot 28 of its table (cgo Phase 4).
    private static nint sqlite3_errmsgᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, nint>)ᴍside3[28])(p0);

    internal static ж<@char> sqlite3_errmsg(ж<struct_sqlite3> p0) =>
        sqlite3_errmsg(p0, ᴍwindow0: default);

    internal static ж<@char> sqlite3_errmsg(ж<struct_sqlite3> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_errmsg", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        nint r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_errmsgᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)r, g0, f0, "sqlite3_errmsg");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_errmsg");

        images.CopyBack();

        return global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)r, null, 0, copies, "sqlite3_errmsg");
    }

    // C.sqlite3_errstr, defined in error.go's preamble: side-built, slot 1 of its table (cgo Phase 4).
    private static nint sqlite3_errstrᴍnative(int p0) => ((delegate* unmanaged[Cdecl]<int, nint>)ᴍside2[1])(p0);

    internal static ж<@char> sqlite3_errstr(@int p0)
    {

        nint r;
        global::go.runtime_package.syscallEntersyscall();

        try
        {
            r = sqlite3_errstrᴍnative((int32)p0);
        }
        finally
        {
            global::go.runtime_package.syscallExitsyscall();
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies = default;

        return global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)r, null, 0, copies, "sqlite3_errstr");
    }

    // C.sqlite3_exec, defined in sqlite3.go's preamble: side-built, slot 29 of its table (cgo Phase 4).
    private static int sqlite3_execᴍnative(nint p0, nint p1, nint p2, nint p3, nint p4) => ((delegate* unmanaged[Cdecl]<nint, nint, nint, nint, nint, int>)ᴍside3[29])(p0, p1, p2, p3, p4);

    internal static @int sqlite3_exec(ж<struct_sqlite3> p0, ж<@char> p1, ж<array<byte>> p2, @unsafe.Pointer p3, ж<ж<@char>> p4) =>
        sqlite3_exec(p0, p1, p2, p3, p4, ᴍwindow0: default);

    internal static @int sqlite3_exec(ж<struct_sqlite3> p0, ж<@char> p1, ж<array<byte>> p2, @unsafe.Pointer p3, ж<ж<@char>> p4, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_exec", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "sqlite3_exec", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        nint a2 = global::go.golib.GoCgoArgs.FunctionPointer(p2, "sqlite3_exec");

        global::go.golib.GoCgoPin g3 = global::go.golib.GoCgoArgs.PinVoidPointer(p3, "sqlite3_exec", out global::go.golib.GoCgoWordMirror? w3);

        nint m4 = default;
        global::go.golib.GoCgoStructPointer k4 = global::go.golib.GoCgoArgs.OutParameter(p4, "sqlite3_exec", out nuint n4, out ж<@char>? q4, out global::go.golib.GoCgoPin g4, out global::go.golib.GoCgoWordMirror? w4);
        nint a4 = (nint)n4;

        if (k4 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m4 = (nint)n4;
            a4 = (nint)(&m4);
        }

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        fixed (byte* f3 = g3)
        fixed (byte* f4 = g4)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);
            nint a3 = g3.Address(f3);
            if (k4 == global::go.golib.GoCgoStructPointer.Pinned)
                a4 = g4.Address(f4);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_execᴍnative(a0, a1, a2, a3, a4);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m4, g0, f0, "sqlite3_exec");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m4, g1, f1, "sqlite3_exec");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m4, g3, f3, "sqlite3_exec");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m4, g4, f4, "sqlite3_exec");

            w3?.RequireWordsOutsidePin(g0, f0, "sqlite3_exec");
            w3?.RequireWordsOutsidePin(g1, f1, "sqlite3_exec");
            w3?.RequireWordsOutsidePin(g3, f3, "sqlite3_exec");
            w3?.RequireWordsOutsidePin(g4, f4, "sqlite3_exec");
            w4?.RequireWordsOutsidePin(g0, f0, "sqlite3_exec");
            w4?.RequireWordsOutsidePin(g1, f1, "sqlite3_exec");
            w4?.RequireWordsOutsidePin(g3, f3, "sqlite3_exec");
            w4?.RequireWordsOutsidePin(g4, f4, "sqlite3_exec");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default,
            k4 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m4, (nuint)sizeof(nint), p4) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_exec");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        w3?.CopyBack(copies, "sqlite3_exec");

        if (k4 == global::go.golib.GoCgoStructPointer.Mirror)
            p4.ValueSlot = global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)m4, q4, n4, copies, "sqlite3_exec");

        w4?.CopyBack(copies, "sqlite3_exec");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_extended_errcode, defined in sqlite3.go's preamble: side-built, slot 30 of its table (cgo Phase 4).
    private static int sqlite3_extended_errcodeᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside3[30])(p0);

    internal static @int sqlite3_extended_errcode(ж<struct_sqlite3> p0) =>
        sqlite3_extended_errcode(p0, ᴍwindow0: default);

    internal static @int sqlite3_extended_errcode(ж<struct_sqlite3> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_extended_errcode", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_extended_errcodeᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_extended_errcode");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_file_control, defined in sqlite3.go's preamble: side-built, slot 31 of its table (cgo Phase 4).
    private static int sqlite3_file_controlᴍnative(nint p0, nint p1, int p2, nint p3) => ((delegate* unmanaged[Cdecl]<nint, nint, int, nint, int>)ᴍside3[31])(p0, p1, p2, p3);

    internal static @int sqlite3_file_control(ж<struct_sqlite3> p0, ж<@char> p1, @int p2, @unsafe.Pointer p3) =>
        sqlite3_file_control(p0, p1, p2, p3, ᴍwindow0: default);

    internal static @int sqlite3_file_control(ж<struct_sqlite3> p0, ж<@char> p1, @int p2, @unsafe.Pointer p3, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_file_control", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "sqlite3_file_control", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        global::go.golib.GoCgoPin g3 = global::go.golib.GoCgoArgs.PinVoidPointer(p3, "sqlite3_file_control", out global::go.golib.GoCgoWordMirror? w3);

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        fixed (byte* f3 = g3)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);
            nint a3 = g3.Address(f3);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_file_controlᴍnative(a0, a1, (int32)p2, a3);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            w3?.RequireWordsOutsidePin(g0, f0, "sqlite3_file_control");
            w3?.RequireWordsOutsidePin(g1, f1, "sqlite3_file_control");
            w3?.RequireWordsOutsidePin(g3, f3, "sqlite3_file_control");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_file_control");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        w3?.CopyBack(copies, "sqlite3_file_control");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_finalize, defined in sqlite3.go's preamble: side-built, slot 32 of its table (cgo Phase 4).
    private static int sqlite3_finalizeᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside3[32])(p0);

    internal static @int sqlite3_finalize(ж<struct_sqlite3_stmt> p0) =>
        sqlite3_finalize(p0, ᴍwindow0: default);

    internal static @int sqlite3_finalize(ж<struct_sqlite3_stmt> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_finalize", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_finalizeᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "sqlite3_finalize");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_free, defined in sqlite3_load_extension.go's preamble: side-built, slot 2 of its table (cgo Phase 4).
    private static void sqlite3_freeᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, void>)ᴍside5[2])(p0);

    internal static @void sqlite3_free(@unsafe.Pointer p0)
    {
        global::go.golib.GoCgoPin g0 = global::go.golib.GoCgoArgs.PinVoidPointer(p0, "sqlite3_free", out global::go.golib.GoCgoWordMirror? w0);

        fixed (byte* f0 = g0)
        {
            nint a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                sqlite3_freeᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            w0?.RequireWordsOutsidePin(g0, f0, "sqlite3_free");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies = default;

        w0?.CopyBack(copies, "sqlite3_free");

        return default;
    }

    // C.sqlite3_get_autocommit, defined in sqlite3.go's preamble: side-built, slot 33 of its table (cgo Phase 4).
    private static int sqlite3_get_autocommitᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside3[33])(p0);

    internal static @int sqlite3_get_autocommit(ж<struct_sqlite3> p0) =>
        sqlite3_get_autocommit(p0, ᴍwindow0: default);

    internal static @int sqlite3_get_autocommit(ж<struct_sqlite3> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_get_autocommit", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_get_autocommitᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_get_autocommit");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_interrupt, defined in sqlite3.go's preamble: side-built, slot 34 of its table (cgo Phase 4).
    private static void sqlite3_interruptᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, void>)ᴍside3[34])(p0);

    internal static @void sqlite3_interrupt(ж<struct_sqlite3> p0) =>
        sqlite3_interrupt(p0, ᴍwindow0: default);

    internal static @void sqlite3_interrupt(ж<struct_sqlite3> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_interrupt", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                sqlite3_interruptᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_interrupt");

        images.CopyBack();

        return default;
    }

    // C.sqlite3_libversion, defined in sqlite3.go's preamble: side-built, slot 35 of its table (cgo Phase 4).
    private static nint sqlite3_libversionᴍnative() => ((delegate* unmanaged[Cdecl]<nint>)ᴍside3[35])();

    internal static ж<@char> sqlite3_libversion()
    {

        nint r;
        global::go.runtime_package.syscallEntersyscall();

        try
        {
            r = sqlite3_libversionᴍnative();
        }
        finally
        {
            global::go.runtime_package.syscallExitsyscall();
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies = default;

        return global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)r, null, 0, copies, "sqlite3_libversion");
    }

    // C.sqlite3_libversion_number, defined in sqlite3.go's preamble: side-built, slot 36 of its table (cgo Phase 4).
    private static int sqlite3_libversion_numberᴍnative() => ((delegate* unmanaged[Cdecl]<int>)ᴍside3[36])();

    internal static @int sqlite3_libversion_number()
    {
        int r;
        global::go.runtime_package.syscallEntersyscall();

        try
        {
            r = sqlite3_libversion_numberᴍnative();
        }
        finally
        {
            global::go.runtime_package.syscallExitsyscall();
        }

        return (@int)(int32)r;
    }

    // C.sqlite3_load_extension, defined in sqlite3_load_extension.go's preamble: side-built, slot 3 of its table (cgo Phase 4).
    private static int sqlite3_load_extensionᴍnative(nint p0, nint p1, nint p2, nint p3) => ((delegate* unmanaged[Cdecl]<nint, nint, nint, nint, int>)ᴍside5[3])(p0, p1, p2, p3);

    internal static @int sqlite3_load_extension(ж<struct_sqlite3> p0, ж<@char> p1, ж<@char> p2, ж<ж<@char>> p3) =>
        sqlite3_load_extension(p0, p1, p2, p3, ᴍwindow0: default);

    internal static @int sqlite3_load_extension(ж<struct_sqlite3> p0, ж<@char> p1, ж<@char> p2, ж<ж<@char>> p3, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_load_extension", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "sqlite3_load_extension", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        sbyte m2 = default;
        global::go.golib.GoCgoStructPointer k2 = global::go.golib.GoCgoArgs.ScalarPointer(p2, "sqlite3_load_extension", ref images, out nuint n2, out global::go.golib.GoCgoPin g2);
        nint a2 = (nint)n2;
        bool s2 = false;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            if (k1 == global::go.golib.GoCgoStructPointer.Mirror && global::System.Runtime.CompilerServices.Unsafe.AreSame(ref p2.Value, ref p1.Value))
            {
                s2 = true;
                a2 = a1;
            }
            else
            {
                m2 = (int8)p2.Value;
                a2 = (nint)(&m2);
            }
        }

        nint m3 = default;
        global::go.golib.GoCgoStructPointer k3 = global::go.golib.GoCgoArgs.OutParameter(p3, "sqlite3_load_extension", out nuint n3, out ж<@char>? q3, out global::go.golib.GoCgoPin g3, out global::go.golib.GoCgoWordMirror? w3);
        nint a3 = (nint)n3;

        if (k3 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m3 = (nint)n3;
            a3 = (nint)(&m3);
        }

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        fixed (byte* f2 = g2)
        fixed (byte* f3 = g3)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);
            if (k2 == global::go.golib.GoCgoStructPointer.Pinned)
                a2 = g2.Address(f2);
            if (k3 == global::go.golib.GoCgoStructPointer.Pinned)
                a3 = g3.Address(f3);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_load_extensionᴍnative(a0, a1, a2, a3);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m3, g0, f0, "sqlite3_load_extension");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m3, g1, f1, "sqlite3_load_extension");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m3, g2, f2, "sqlite3_load_extension");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m3, g3, f3, "sqlite3_load_extension");

            w3?.RequireWordsOutsidePin(g0, f0, "sqlite3_load_extension");
            w3?.RequireWordsOutsidePin(g1, f1, "sqlite3_load_extension");
            w3?.RequireWordsOutsidePin(g2, f2, "sqlite3_load_extension");
            w3?.RequireWordsOutsidePin(g3, f3, "sqlite3_load_extension");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default,
            k2 == global::go.golib.GoCgoStructPointer.Mirror && !s2 ? new(&m2, (nuint)sizeof(sbyte), p2) : default,
            k3 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m3, (nuint)sizeof(nint), p3) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_load_extension");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror && !s2)
            p2.Value = (@char)(int8)m2;

        if (k3 == global::go.golib.GoCgoStructPointer.Mirror)
            p3.ValueSlot = global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)m3, q3, n3, copies, "sqlite3_load_extension");

        w3?.CopyBack(copies, "sqlite3_load_extension");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_malloc64, defined in sqlite3_opt_serialize.go's preamble: side-built, slot 2 of its table (cgo Phase 4).
    private static nint sqlite3_malloc64ᴍnative(ulong p0) => ((delegate* unmanaged[Cdecl]<ulong, nint>)ᴍside6[2])(p0);

    internal static @unsafe.Pointer sqlite3_malloc64(ulonglong p0)
    {

        nint r;
        global::go.runtime_package.syscallEntersyscall();

        try
        {
            r = sqlite3_malloc64ᴍnative((uint64)global::go.golib.GoCgoArgs.Word((ulong)(uint64)p0, "sqlite3_malloc64"));
        }
        finally
        {
            global::go.runtime_package.syscallExitsyscall();
        }

        return new @unsafe.Pointer((uintptr)(nuint)r);
    }

    // C.sqlite3_reset, defined in sqlite3.go's preamble: side-built, slot 37 of its table (cgo Phase 4).
    private static int sqlite3_resetᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside3[37])(p0);

    internal static @int sqlite3_reset(ж<struct_sqlite3_stmt> p0) =>
        sqlite3_reset(p0, ᴍwindow0: default);

    internal static @int sqlite3_reset(ж<struct_sqlite3_stmt> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_reset", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_resetᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "sqlite3_reset");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_result_double, defined in callback.go's preamble: side-built, slot 3 of its table (cgo Phase 4).
    private static void sqlite3_result_doubleᴍnative(nint p0, double p1) => ((delegate* unmanaged[Cdecl]<nint, double, void>)ᴍside1[3])(p0, p1);

    internal static @void sqlite3_result_double(ж<struct_sqlite3_context> p0, @double p1) =>
        sqlite3_result_double(p0, p1, ᴍwindow0: default);

    internal static @void sqlite3_result_double(ж<struct_sqlite3_context> p0, @double p1, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_contextᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_contextᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_result_double", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_context[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_context, _Ctype_struct_sqlite3_contextᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_contextᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_contextᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                sqlite3_result_doubleᴍnative(a0, (float64)p1);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_contextᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_contextᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_contextᴍ, copies, "sqlite3_result_double");

        images.CopyBack();

        return default;
    }

    // C.sqlite3_result_error, defined in callback.go's preamble: side-built, slot 4 of its table (cgo Phase 4).
    private static void sqlite3_result_errorᴍnative(nint p0, nint p1, int p2) => ((delegate* unmanaged[Cdecl]<nint, nint, int, void>)ᴍside1[4])(p0, p1, p2);

    internal static @void sqlite3_result_error(ж<struct_sqlite3_context> p0, ж<@char> p1, @int p2) =>
        sqlite3_result_error(p0, p1, p2, ᴍwindow0: default);

    internal static @void sqlite3_result_error(ж<struct_sqlite3_context> p0, ж<@char> p1, @int p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_contextᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_contextᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_result_error", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_context[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_context, _Ctype_struct_sqlite3_contextᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_contextᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_contextᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "sqlite3_result_error", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                sqlite3_result_errorᴍnative(a0, a1, (int32)p2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_contextᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_contextᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_contextᴍ, copies, "sqlite3_result_error");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        images.CopyBack();

        return default;
    }

    // C.sqlite3_result_error_toobig, defined in callback.go's preamble: side-built, slot 5 of its table (cgo Phase 4).
    private static void sqlite3_result_error_toobigᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, void>)ᴍside1[5])(p0);

    internal static @void sqlite3_result_error_toobig(ж<struct_sqlite3_context> p0) =>
        sqlite3_result_error_toobig(p0, ᴍwindow0: default);

    internal static @void sqlite3_result_error_toobig(ж<struct_sqlite3_context> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_contextᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_contextᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_result_error_toobig", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_context[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_context, _Ctype_struct_sqlite3_contextᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_contextᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_contextᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                sqlite3_result_error_toobigᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_contextᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_contextᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_contextᴍ, copies, "sqlite3_result_error_toobig");

        images.CopyBack();

        return default;
    }

    // C.sqlite3_result_int, defined in sqlite3_context.go's preamble: side-built, slot 3 of its table (cgo Phase 4).
    private static void sqlite3_result_intᴍnative(nint p0, int p1) => ((delegate* unmanaged[Cdecl]<nint, int, void>)ᴍside4[3])(p0, p1);

    internal static @void sqlite3_result_int(ж<struct_sqlite3_context> p0, @int p1) =>
        sqlite3_result_int(p0, p1, ᴍwindow0: default);

    internal static @void sqlite3_result_int(ж<struct_sqlite3_context> p0, @int p1, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_contextᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_contextᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_result_int", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_context[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_context, _Ctype_struct_sqlite3_contextᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_contextᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_contextᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                sqlite3_result_intᴍnative(a0, (int32)p1);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_contextᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_contextᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_contextᴍ, copies, "sqlite3_result_int");

        images.CopyBack();

        return default;
    }

    // C.sqlite3_result_int64, defined in callback.go's preamble: side-built, slot 6 of its table (cgo Phase 4).
    private static void sqlite3_result_int64ᴍnative(nint p0, long p1) => ((delegate* unmanaged[Cdecl]<nint, long, void>)ᴍside1[6])(p0, p1);

    internal static @void sqlite3_result_int64(ж<struct_sqlite3_context> p0, longlong p1) =>
        sqlite3_result_int64(p0, p1, ᴍwindow0: default);

    internal static @void sqlite3_result_int64(ж<struct_sqlite3_context> p0, longlong p1, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_contextᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_contextᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_result_int64", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_context[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_context, _Ctype_struct_sqlite3_contextᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_contextᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_contextᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                sqlite3_result_int64ᴍnative(a0, (int64)global::go.golib.GoCgoArgs.Word((ulong)(int64)p1, "sqlite3_result_int64"));
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_contextᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_contextᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_contextᴍ, copies, "sqlite3_result_int64");

        images.CopyBack();

        return default;
    }

    // C.sqlite3_result_null, defined in callback.go's preamble: side-built, slot 7 of its table (cgo Phase 4).
    private static void sqlite3_result_nullᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, void>)ᴍside1[7])(p0);

    internal static @void sqlite3_result_null(ж<struct_sqlite3_context> p0) =>
        sqlite3_result_null(p0, ᴍwindow0: default);

    internal static @void sqlite3_result_null(ж<struct_sqlite3_context> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_contextᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_contextᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_result_null", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_context[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_context, _Ctype_struct_sqlite3_contextᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_contextᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_contextᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                sqlite3_result_nullᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_contextᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_contextᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_contextᴍ, copies, "sqlite3_result_null");

        images.CopyBack();

        return default;
    }

    // C.sqlite3_result_zeroblob, defined in sqlite3_context.go's preamble: side-built, slot 4 of its table (cgo Phase 4).
    private static void sqlite3_result_zeroblobᴍnative(nint p0, int p1) => ((delegate* unmanaged[Cdecl]<nint, int, void>)ᴍside4[4])(p0, p1);

    internal static @void sqlite3_result_zeroblob(ж<struct_sqlite3_context> p0, @int p1) =>
        sqlite3_result_zeroblob(p0, p1, ᴍwindow0: default);

    internal static @void sqlite3_result_zeroblob(ж<struct_sqlite3_context> p0, @int p1, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_contextᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_contextᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_result_zeroblob", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_context[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_context, _Ctype_struct_sqlite3_contextᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_contextᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_contextᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                sqlite3_result_zeroblobᴍnative(a0, (int32)p1);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_contextᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_contextᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_contextᴍ, copies, "sqlite3_result_zeroblob");

        images.CopyBack();

        return default;
    }

    // C.sqlite3_rollback_hook, defined in sqlite3.go's preamble: side-built, slot 38 of its table (cgo Phase 4).
    private static nint sqlite3_rollback_hookᴍnative(nint p0, nint p1, nint p2) => ((delegate* unmanaged[Cdecl]<nint, nint, nint, nint>)ᴍside3[38])(p0, p1, p2);

    internal static @unsafe.Pointer sqlite3_rollback_hook(ж<struct_sqlite3> p0, ж<array<byte>> p1, @unsafe.Pointer p2) =>
        sqlite3_rollback_hook(p0, p1, p2, ᴍwindow0: default);

    internal static @unsafe.Pointer sqlite3_rollback_hook(ж<struct_sqlite3> p0, ж<array<byte>> p1, @unsafe.Pointer p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_rollback_hook", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        nint a1 = global::go.golib.GoCgoArgs.FunctionPointer(p1, "sqlite3_rollback_hook");

        global::go.golib.GoCgoPin g2 = global::go.golib.GoCgoArgs.PinVoidPointer(p2, "sqlite3_rollback_hook", out global::go.golib.GoCgoWordMirror? w2);

        nint r;

        fixed (byte* f0 = g0)
        fixed (byte* f2 = g2)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            nint a2 = g2.Address(f2);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_rollback_hookᴍnative(a0, a1, a2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            w2?.RequireWordsOutsidePin(g0, f0, "sqlite3_rollback_hook");
            w2?.RequireWordsOutsidePin(g2, f2, "sqlite3_rollback_hook");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_rollback_hook");

        w2?.CopyBack(copies, "sqlite3_rollback_hook");

        images.CopyBack();

        return new @unsafe.Pointer((uintptr)(nuint)r);
    }

    // C.sqlite3_serialize, defined in sqlite3_opt_serialize.go's preamble: side-built, slot 3 of its table (cgo Phase 4).
    private static nint sqlite3_serializeᴍnative(nint p0, nint p1, nint p2, uint p3) => ((delegate* unmanaged[Cdecl]<nint, nint, nint, uint, nint>)ᴍside6[3])(p0, p1, p2, p3);

    internal static ж<uchar> sqlite3_serialize(ж<struct_sqlite3> p0, ж<@char> p1, ж<longlong> p2, @uint p3) =>
        sqlite3_serialize(p0, p1, p2, p3, ᴍwindow0: default);

    internal static ж<uchar> sqlite3_serialize(ж<struct_sqlite3> p0, ж<@char> p1, ж<longlong> p2, @uint p3, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_serialize", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        sbyte m1 = default;
        global::go.golib.GoCgoStructPointer k1 = global::go.golib.GoCgoArgs.ScalarPointer(p1, "sqlite3_serialize", ref images, out nuint n1, out global::go.golib.GoCgoPin g1);
        nint a1 = (nint)n1;

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m1 = (int8)p1.Value;
            a1 = (nint)(&m1);
        }

        long m2 = default;
        global::go.golib.GoCgoStructPointer k2 = global::go.golib.GoCgoArgs.ScalarPointer(p2, "sqlite3_serialize", ref images, out nuint n2, out global::go.golib.GoCgoPin g2);
        nint a2 = (nint)n2;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            m2 = (int64)p2.Value;
            a2 = (nint)(&m2);
        }

        nint r;

        fixed (byte* f0 = g0)
        fixed (byte* f1 = g1)
        fixed (byte* f2 = g2)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            if (k1 == global::go.golib.GoCgoStructPointer.Pinned)
                a1 = g1.Address(f1);
            if (k2 == global::go.golib.GoCgoStructPointer.Pinned)
                a2 = g2.Address(f2);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_serializeᴍnative(a0, a1, a2, (uint32)p3);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)r, g0, f0, "sqlite3_serialize");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)r, g1, f1, "sqlite3_serialize");
            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)r, g2, f2, "sqlite3_serialize");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default,
            k1 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m1, (nuint)sizeof(sbyte), p1) : default,
            k2 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m2, (nuint)sizeof(long), p2) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_serialize");

        if (k1 == global::go.golib.GoCgoStructPointer.Mirror)
            p1.Value = (@char)(int8)m1;

        if (k2 == global::go.golib.GoCgoStructPointer.Mirror)
            p2.Value = (longlong)(int64)m2;

        images.CopyBack();

        return global::go.golib.GoCgoArgs.PointerMemberBack<uchar>((nuint)r, null, 0, copies, "sqlite3_serialize");
    }

    // C.sqlite3_set_authorizer, defined in sqlite3.go's preamble: side-built, slot 39 of its table (cgo Phase 4).
    private static int sqlite3_set_authorizerᴍnative(nint p0, nint p1, nint p2) => ((delegate* unmanaged[Cdecl]<nint, nint, nint, int>)ᴍside3[39])(p0, p1, p2);

    internal static @int sqlite3_set_authorizer(ж<struct_sqlite3> p0, ж<array<byte>> p1, @unsafe.Pointer p2) =>
        sqlite3_set_authorizer(p0, p1, p2, ᴍwindow0: default);

    internal static @int sqlite3_set_authorizer(ж<struct_sqlite3> p0, ж<array<byte>> p1, @unsafe.Pointer p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_set_authorizer", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        nint a1 = global::go.golib.GoCgoArgs.FunctionPointer(p1, "sqlite3_set_authorizer");

        global::go.golib.GoCgoPin g2 = global::go.golib.GoCgoArgs.PinVoidPointer(p2, "sqlite3_set_authorizer", out global::go.golib.GoCgoWordMirror? w2);

        int r;

        fixed (byte* f0 = g0)
        fixed (byte* f2 = g2)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            nint a2 = g2.Address(f2);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_set_authorizerᴍnative(a0, a1, a2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            w2?.RequireWordsOutsidePin(g0, f0, "sqlite3_set_authorizer");
            w2?.RequireWordsOutsidePin(g2, f2, "sqlite3_set_authorizer");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_set_authorizer");

        w2?.CopyBack(copies, "sqlite3_set_authorizer");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_sourceid, defined in sqlite3.go's preamble: side-built, slot 40 of its table (cgo Phase 4).
    private static nint sqlite3_sourceidᴍnative() => ((delegate* unmanaged[Cdecl]<nint>)ᴍside3[40])();

    internal static ж<@char> sqlite3_sourceid()
    {

        nint r;
        global::go.runtime_package.syscallEntersyscall();

        try
        {
            r = sqlite3_sourceidᴍnative();
        }
        finally
        {
            global::go.runtime_package.syscallExitsyscall();
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies = default;

        return global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)r, null, 0, copies, "sqlite3_sourceid");
    }

    // C.sqlite3_stmt_readonly, defined in sqlite3.go's preamble: side-built, slot 41 of its table (cgo Phase 4).
    private static int sqlite3_stmt_readonlyᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside3[41])(p0);

    internal static @int sqlite3_stmt_readonly(ж<struct_sqlite3_stmt> p0) =>
        sqlite3_stmt_readonly(p0, ᴍwindow0: default);

    internal static @int sqlite3_stmt_readonly(ж<struct_sqlite3_stmt> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_stmtᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_stmtᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_stmt_readonly", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_stmt[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_stmt, _Ctype_struct_sqlite3_stmtᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_stmtᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_stmt_readonlyᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_stmtᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_stmtᴍ, copies, "sqlite3_stmt_readonly");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_system_errno, defined in sqlite3.go's preamble: side-built, slot 42 of its table (cgo Phase 4).
    private static int sqlite3_system_errnoᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside3[42])(p0);

    internal static @int sqlite3_system_errno(ж<struct_sqlite3> p0) =>
        sqlite3_system_errno(p0, ᴍwindow0: default);

    internal static @int sqlite3_system_errno(ж<struct_sqlite3> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_system_errno", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_system_errnoᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_system_errno");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_threadsafe, defined in sqlite3.go's preamble: side-built, slot 43 of its table (cgo Phase 4).
    private static int sqlite3_threadsafeᴍnative() => ((delegate* unmanaged[Cdecl]<int>)ᴍside3[43])();

    internal static @int sqlite3_threadsafe()
    {
        int r;
        global::go.runtime_package.syscallEntersyscall();

        try
        {
            r = sqlite3_threadsafeᴍnative();
        }
        finally
        {
            global::go.runtime_package.syscallExitsyscall();
        }

        return (@int)(int32)r;
    }

    // C.sqlite3_update_hook, defined in sqlite3.go's preamble: side-built, slot 44 of its table (cgo Phase 4).
    private static nint sqlite3_update_hookᴍnative(nint p0, nint p1, nint p2) => ((delegate* unmanaged[Cdecl]<nint, nint, nint, nint>)ᴍside3[44])(p0, p1, p2);

    internal static @unsafe.Pointer sqlite3_update_hook(ж<struct_sqlite3> p0, ж<array<byte>> p1, @unsafe.Pointer p2) =>
        sqlite3_update_hook(p0, p1, p2, ᴍwindow0: default);

    internal static @unsafe.Pointer sqlite3_update_hook(ж<struct_sqlite3> p0, ж<array<byte>> p1, @unsafe.Pointer p2, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3ᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3ᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_update_hook", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3, _Ctype_struct_sqlite3ᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3ᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3ᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        nint a1 = global::go.golib.GoCgoArgs.FunctionPointer(p1, "sqlite3_update_hook");

        global::go.golib.GoCgoPin g2 = global::go.golib.GoCgoArgs.PinVoidPointer(p2, "sqlite3_update_hook", out global::go.golib.GoCgoWordMirror? w2);

        nint r;

        fixed (byte* f0 = g0)
        fixed (byte* f2 = g2)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);
            nint a2 = g2.Address(f2);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_update_hookᴍnative(a0, a1, a2);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            w2?.RequireWordsOutsidePin(g0, f0, "sqlite3_update_hook");
            w2?.RequireWordsOutsidePin(g2, f2, "sqlite3_update_hook");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3ᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3ᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3ᴍ, copies, "sqlite3_update_hook");

        w2?.CopyBack(copies, "sqlite3_update_hook");

        images.CopyBack();

        return new @unsafe.Pointer((uintptr)(nuint)r);
    }

    // C.sqlite3_user_data, defined in callback.go's preamble: side-built, slot 8 of its table (cgo Phase 4).
    private static nint sqlite3_user_dataᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, nint>)ᴍside1[8])(p0);

    internal static @unsafe.Pointer sqlite3_user_data(ж<struct_sqlite3_context> p0) =>
        sqlite3_user_data(p0, ᴍwindow0: default);

    internal static @unsafe.Pointer sqlite3_user_data(ж<struct_sqlite3_context> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_contextᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_contextᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_user_data", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_context[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_context, _Ctype_struct_sqlite3_contextᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_contextᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_contextᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        nint r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_user_dataᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_contextᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_contextᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_contextᴍ, copies, "sqlite3_user_data");

        images.CopyBack();

        return new @unsafe.Pointer((uintptr)(nuint)r);
    }

    // C.sqlite3_value_blob, defined in callback.go's preamble: side-built, slot 9 of its table (cgo Phase 4).
    private static nint sqlite3_value_blobᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, nint>)ᴍside1[9])(p0);

    internal static @unsafe.Pointer sqlite3_value_blob(ж<struct_sqlite3_value> p0) =>
        sqlite3_value_blob(p0, ᴍwindow0: default);

    internal static @unsafe.Pointer sqlite3_value_blob(ж<struct_sqlite3_value> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_valueᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_valueᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_value_blob", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_value[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_value, _Ctype_struct_sqlite3_valueᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_valueᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_valueᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        nint r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_value_blobᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_valueᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_valueᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_valueᴍ, copies, "sqlite3_value_blob");

        images.CopyBack();

        return new @unsafe.Pointer((uintptr)(nuint)r);
    }

    // C.sqlite3_value_bytes, defined in callback.go's preamble: side-built, slot 10 of its table (cgo Phase 4).
    private static int sqlite3_value_bytesᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside1[10])(p0);

    internal static @int sqlite3_value_bytes(ж<struct_sqlite3_value> p0) =>
        sqlite3_value_bytes(p0, ᴍwindow0: default);

    internal static @int sqlite3_value_bytes(ж<struct_sqlite3_value> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_valueᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_valueᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_value_bytes", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_value[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_value, _Ctype_struct_sqlite3_valueᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_valueᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_valueᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_value_bytesᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_valueᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_valueᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_valueᴍ, copies, "sqlite3_value_bytes");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // C.sqlite3_value_double, defined in callback.go's preamble: side-built, slot 11 of its table (cgo Phase 4).
    private static double sqlite3_value_doubleᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, double>)ᴍside1[11])(p0);

    internal static @double sqlite3_value_double(ж<struct_sqlite3_value> p0) =>
        sqlite3_value_double(p0, ᴍwindow0: default);

    internal static @double sqlite3_value_double(ж<struct_sqlite3_value> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_valueᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_valueᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_value_double", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_value[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_value, _Ctype_struct_sqlite3_valueᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_valueᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_valueᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        double r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_value_doubleᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_valueᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_valueᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_valueᴍ, copies, "sqlite3_value_double");

        images.CopyBack();

        return (@double)(float64)r;
    }

    // C.sqlite3_value_int64, defined in callback.go's preamble: side-built, slot 12 of its table (cgo Phase 4).
    private static long sqlite3_value_int64ᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, long>)ᴍside1[12])(p0);

    internal static longlong sqlite3_value_int64(ж<struct_sqlite3_value> p0) =>
        sqlite3_value_int64(p0, ᴍwindow0: default);

    internal static longlong sqlite3_value_int64(ж<struct_sqlite3_value> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_valueᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_valueᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_value_int64", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_value[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_value, _Ctype_struct_sqlite3_valueᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_valueᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_valueᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        long r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_value_int64ᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_valueᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_valueᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_valueᴍ, copies, "sqlite3_value_int64");

        images.CopyBack();

        return (longlong)(int64)r;
    }

    // C.sqlite3_value_text, defined in callback.go's preamble: side-built, slot 13 of its table (cgo Phase 4).
    private static nint sqlite3_value_textᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, nint>)ᴍside1[13])(p0);

    internal static ж<uchar> sqlite3_value_text(ж<struct_sqlite3_value> p0) =>
        sqlite3_value_text(p0, ᴍwindow0: default);

    internal static ж<uchar> sqlite3_value_text(ж<struct_sqlite3_value> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_valueᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_valueᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_value_text", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_value[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_value, _Ctype_struct_sqlite3_valueᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_valueᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_valueᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        nint r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_value_textᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }

            global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)r, g0, f0, "sqlite3_value_text");
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_valueᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_valueᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_valueᴍ, copies, "sqlite3_value_text");

        images.CopyBack();

        return global::go.golib.GoCgoArgs.PointerMemberBack<uchar>((nuint)r, null, 0, copies, "sqlite3_value_text");
    }

    // C.sqlite3_value_type, defined in callback.go's preamble: side-built, slot 14 of its table (cgo Phase 4).
    private static int sqlite3_value_typeᴍnative(nint p0) => ((delegate* unmanaged[Cdecl]<nint, int>)ᴍside1[14])(p0);

    internal static @int sqlite3_value_type(ж<struct_sqlite3_value> p0) =>
        sqlite3_value_type(p0, ᴍwindow0: default);

    internal static @int sqlite3_value_type(ж<struct_sqlite3_value> p0, global::go.golib.GoCgoWindow ᴍwindow0 = default)
    {
        _Ctype_struct_sqlite3_valueᴍ.CheckLayoutᴍ();

        global::go.golib.GoCgoImages images = default;

        _Ctype_struct_sqlite3_valueᴍ m0 = default;
        global::go.golib.GoCgoStructPointer k0 = global::go.golib.GoCgoArgs.StructPointer(p0, "sqlite3_value_type", ref images, out nuint n0, out global::go.golib.GoCgoPin g0, out struct_sqlite3_value[]? b0, out nint x0);
        global::go.golib.GoCgoElements<struct_sqlite3_value, _Ctype_struct_sqlite3_valueᴍ>? e0 = null;

        if (k0 == global::go.golib.GoCgoStructPointer.Elements)
        {
            e0 = new(b0!, x0, ᴍwindow0, ᴍin__Ctype_struct_sqlite3_valueᴍ);
            g0 = e0.Pin;
            k0 = global::go.golib.GoCgoStructPointer.Pinned;
        }

        nint a0 = (nint)n0;

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
        {
            ᴍin__Ctype_struct_sqlite3_valueᴍ(ref m0, p0.Value, ᴍwindow0.Single);
            a0 = (nint)(&m0);
        }

        int r;

        fixed (byte* f0 = g0)
        {
            if (k0 == global::go.golib.GoCgoStructPointer.Pinned)
                a0 = g0.Address(f0);

            global::go.runtime_package.syscallEntersyscall();

            try
            {
                r = sqlite3_value_typeᴍnative(a0);
            }
            finally
            {
                global::go.runtime_package.syscallExitsyscall();
            }
        }

        global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> copies =
        [
            k0 == global::go.golib.GoCgoStructPointer.Mirror ? new(&m0, (nuint)sizeof(_Ctype_struct_sqlite3_valueᴍ), p0) : default
        ];

        if (k0 == global::go.golib.GoCgoStructPointer.Mirror)
            ᴍout__Ctype_struct_sqlite3_valueᴍ(ref p0.Value, m0);

        e0?.CopyBack(ᴍout__Ctype_struct_sqlite3_valueᴍ, copies, "sqlite3_value_type");

        images.CopyBack();

        return (@int)(int32)r;
    }

    // //export stepTrampoline: the native entry point C calls (cgo Phase 5, E1).
    [global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = new[] { typeof(global::System.Runtime.CompilerServices.CallConvCdecl) })]
    internal static void stepTrampolineᴍexport(nint p0, int p1, nint p2)
    {
        if (!global::go.golib.GoCgoCallback.Enter("stepTrampoline"))
            return;

        global::go.runtime_package.GoCallbackCrossing crossing = default;

        try
        {
            crossing = global::go.runtime_package.syscallCallbackEnter();
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("stepTrampoline", e);
        }

        try
        {
            sqlite3_package.stepTrampoline(global::go.golib.GoCgoArgs.PointerMemberBack<struct_sqlite3_context>((nuint)p0, null, 0), (@int)(int32)p1, global::go.golib.GoCgoArgs.PointerMemberBack<ж<struct_sqlite3_value>>((nuint)p2, null, 0));
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.Panicked(e);
        }

        try
        {
            global::go.runtime_package.syscallCallbackExit(crossing);
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("stepTrampoline", e);
        }
    }

    // C.stepTrampoline used as a value: the address of its thunk (cgo Phase 5, E2).
    internal static @unsafe.Pointer stepTrampolineᴍfunc => new((uintptr)(nuint)(nint)(delegate* unmanaged[Cdecl]<nint, int, nint, void>)&stepTrampolineᴍexport);

    // //export updateHookTrampoline: the native entry point C calls (cgo Phase 5, E1).
    [global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = new[] { typeof(global::System.Runtime.CompilerServices.CallConvCdecl) })]
    internal static void updateHookTrampolineᴍexport(nint p0, int p1, nint p2, nint p3, long p4)
    {
        if (!global::go.golib.GoCgoCallback.Enter("updateHookTrampoline"))
            return;

        global::go.runtime_package.GoCallbackCrossing crossing = default;

        try
        {
            crossing = global::go.runtime_package.syscallCallbackEnter();
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("updateHookTrampoline", e);
        }

        try
        {
            sqlite3_package.updateHookTrampoline(new @unsafe.Pointer((uintptr)(nuint)p0), (@int)(int32)p1, global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)p2, null, 0), global::go.golib.GoCgoArgs.PointerMemberBack<@char>((nuint)p3, null, 0), (int64)(int64)p4);
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.Panicked(e);
        }

        try
        {
            global::go.runtime_package.syscallCallbackExit(crossing);
        }
        catch (global::System.Exception e)
        {
            global::go.golib.GoCgoCallback.CrossingFailed("updateHookTrampoline", e);
        }
    }

    // C.updateHookTrampoline used as a value: the address of its thunk (cgo Phase 5, E2).
    internal static @unsafe.Pointer updateHookTrampolineᴍfunc => new((uintptr)(nuint)(nint)(delegate* unmanaged[Cdecl]<nint, int, nint, nint, long, void>)&updateHookTrampolineᴍexport);

    // The package's C libraries, as the converter captured them, registered with golib's resolver for this
    // assembly's own [LibraryImport] bindings when the module loads.
    [global::System.Runtime.CompilerServices.ModuleInitializer]
    internal static void registerᴍlibraries() => global::go.golib.GoCgoLibraries.Register(typeof(sqlite3ꓸC_package).Assembly, "linux/amd64",
        new global::go.golib.GoCgoLibrary("-ldl", "libc.so.6"));

    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 0)]
    internal struct _Ctype_struct_sqlite3_stmtᴍ
    {

        internal static void CheckLayoutᴍ()
        {
        }

        private static void Holdᴍ(string member, string clrType, int clrSize, int cSize)
        {
            if (clrSize != cSize)
                throw new global::System.InvalidOperationException($"cgo mirror _Ctype_struct_sqlite3_stmt: member {member} is {clrSize} bytes as {clrType} and {cSize} bytes in C, so the mirror cannot cross");
        }
    }

    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 40)]
    internal struct _Ctype_struct___0ᴍ
    {
        [global::System.Runtime.InteropServices.FieldOffset(0)] public int typ;
        [global::System.Runtime.InteropServices.FieldOffset(8)] public long i64;
        [global::System.Runtime.InteropServices.FieldOffset(16)] public double f64;
        [global::System.Runtime.InteropServices.FieldOffset(24)] public nint ptr;
        [global::System.Runtime.InteropServices.FieldOffset(32)] public int n;

        internal static void CheckLayoutᴍ()
        {
            Holdᴍ("typ", "int", global::System.Runtime.CompilerServices.Unsafe.SizeOf<int>(), 4);
            Holdᴍ("i64", "long", global::System.Runtime.CompilerServices.Unsafe.SizeOf<long>(), 8);
            Holdᴍ("f64", "double", global::System.Runtime.CompilerServices.Unsafe.SizeOf<double>(), 8);
            Holdᴍ("ptr", "nint", global::System.Runtime.CompilerServices.Unsafe.SizeOf<nint>(), 8);
            Holdᴍ("n", "int", global::System.Runtime.CompilerServices.Unsafe.SizeOf<int>(), 4);
        }

        private static void Holdᴍ(string member, string clrType, int clrSize, int cSize)
        {
            if (clrSize != cSize)
                throw new global::System.InvalidOperationException($"cgo mirror _Ctype_struct___0: member {member} is {clrSize} bytes as {clrType} and {cSize} bytes in C, so the mirror cannot cross");
        }
    }

    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 0)]
    internal struct _Ctype_struct_sqlite3ᴍ
    {

        internal static void CheckLayoutᴍ()
        {
        }

        private static void Holdᴍ(string member, string clrType, int clrSize, int cSize)
        {
            if (clrSize != cSize)
                throw new global::System.InvalidOperationException($"cgo mirror _Ctype_struct_sqlite3: member {member} is {clrSize} bytes as {clrType} and {cSize} bytes in C, so the mirror cannot cross");
        }
    }

    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 0)]
    internal struct _Ctype_struct_sqlite3_contextᴍ
    {

        internal static void CheckLayoutᴍ()
        {
        }

        private static void Holdᴍ(string member, string clrType, int clrSize, int cSize)
        {
            if (clrSize != cSize)
                throw new global::System.InvalidOperationException($"cgo mirror _Ctype_struct_sqlite3_context: member {member} is {clrSize} bytes as {clrType} and {cSize} bytes in C, so the mirror cannot cross");
        }
    }

    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 0)]
    internal struct _Ctype_struct_sqlite3_backupᴍ
    {

        internal static void CheckLayoutᴍ()
        {
        }

        private static void Holdᴍ(string member, string clrType, int clrSize, int cSize)
        {
            if (clrSize != cSize)
                throw new global::System.InvalidOperationException($"cgo mirror _Ctype_struct_sqlite3_backup: member {member} is {clrSize} bytes as {clrType} and {cSize} bytes in C, so the mirror cannot cross");
        }
    }

    [global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 0)]
    internal struct _Ctype_struct_sqlite3_valueᴍ
    {

        internal static void CheckLayoutᴍ()
        {
        }

        private static void Holdᴍ(string member, string clrType, int clrSize, int cSize)
        {
            if (clrSize != cSize)
                throw new global::System.InvalidOperationException($"cgo mirror _Ctype_struct_sqlite3_value: member {member} is {clrSize} bytes as {clrType} and {cSize} bytes in C, so the mirror cannot cross");
        }
    }

    // _Ctype_struct___0's copy-in and copy-out, member by member.
    private static void ᴍin__Ctype_struct___0ᴍ(ref _Ctype_struct___0ᴍ m, in struct___0 v, global::go.golib.GoCgoCheck k = default)
    {
        m.typ = (int32)v.typ;
        m.i64 = (int64)v.i64;
        m.f64 = (float64)v.f64;
        m.ptr = (nint)global::go.golib.GoCgoArgs.VoidPointerMember(v.ptr, k);
        m.n = (int32)v.n;
    }

    private static void ᴍout__Ctype_struct___0ᴍ(ref struct___0 v, in _Ctype_struct___0ᴍ m, global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> c, string function)
    {
        v.typ = (@int)(int32)m.typ;
        v.i64 = (longlong)(int64)m.i64;
        v.f64 = (@double)(float64)m.f64;
        {
            nuint ᴍword = global::go.golib.GoCgoArgs.VoidPointerMemberBack((nuint)m.ptr, c, function);
            v.ptr = ᴍword == 0 ? default! : ᴍword == global::go.golib.GoCgoArgs.VoidPointerMember(v.ptr) ? v.ptr : new @unsafe.Pointer((uintptr)ᴍword);
        }
        v.n = (@int)(int32)m.n;
    }

    // _Ctype_struct___0's copy-out against the snapshot of its copy-in (an element of a mirrored Go array).
    private static void ᴍout__Ctype_struct___0ᴍ(ref struct___0 v, in _Ctype_struct___0ᴍ m, in _Ctype_struct___0ᴍ s, global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> c, string function)
    {
        v.typ = (@int)(int32)m.typ;
        v.i64 = (longlong)(int64)m.i64;
        v.f64 = (@double)(float64)m.f64;
        {
            nuint ᴍword = global::go.golib.GoCgoArgs.VoidPointerMemberBack((nuint)m.ptr, c, function);
            v.ptr = ᴍword == (nuint)s.ptr ? v.ptr : ᴍword == 0 ? default! : new @unsafe.Pointer((uintptr)ᴍword);
        }
        v.n = (@int)(int32)m.n;
    }

    // _Ctype_struct___0's pointer members, each checked against one pinned argument inside the wrapper's `fixed`.
    private static void ᴍpin__Ctype_struct___0ᴍ(in _Ctype_struct___0ᴍ m, in global::go.golib.GoCgoPin g, byte* f, string function)
    {
        global::go.golib.GoCgoArgs.RequireWordOutsidePin((nuint)m.ptr, g, f, function);
    }

    // _Ctype_struct_sqlite3_backup's copy-in and copy-out, member by member.
    private static void ᴍin__Ctype_struct_sqlite3_backupᴍ(ref _Ctype_struct_sqlite3_backupᴍ m, in struct_sqlite3_backup v, global::go.golib.GoCgoCheck k = default)
    {
    }

    private static void ᴍout__Ctype_struct_sqlite3_backupᴍ(ref struct_sqlite3_backup v, in _Ctype_struct_sqlite3_backupᴍ m)
    {
    }

    // _Ctype_struct_sqlite3_backup's copy-out against the snapshot of its copy-in (an element of a mirrored Go array).
    private static void ᴍout__Ctype_struct_sqlite3_backupᴍ(ref struct_sqlite3_backup v, in _Ctype_struct_sqlite3_backupᴍ m, in _Ctype_struct_sqlite3_backupᴍ s, global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> c, string function)
    {
    }

    // _Ctype_struct_sqlite3_context's copy-in and copy-out, member by member.
    private static void ᴍin__Ctype_struct_sqlite3_contextᴍ(ref _Ctype_struct_sqlite3_contextᴍ m, in struct_sqlite3_context v, global::go.golib.GoCgoCheck k = default)
    {
    }

    private static void ᴍout__Ctype_struct_sqlite3_contextᴍ(ref struct_sqlite3_context v, in _Ctype_struct_sqlite3_contextᴍ m)
    {
    }

    // _Ctype_struct_sqlite3_context's copy-out against the snapshot of its copy-in (an element of a mirrored Go array).
    private static void ᴍout__Ctype_struct_sqlite3_contextᴍ(ref struct_sqlite3_context v, in _Ctype_struct_sqlite3_contextᴍ m, in _Ctype_struct_sqlite3_contextᴍ s, global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> c, string function)
    {
    }

    // _Ctype_struct_sqlite3_stmt's copy-in and copy-out, member by member.
    private static void ᴍin__Ctype_struct_sqlite3_stmtᴍ(ref _Ctype_struct_sqlite3_stmtᴍ m, in struct_sqlite3_stmt v, global::go.golib.GoCgoCheck k = default)
    {
    }

    private static void ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref struct_sqlite3_stmt v, in _Ctype_struct_sqlite3_stmtᴍ m)
    {
    }

    // _Ctype_struct_sqlite3_stmt's copy-out against the snapshot of its copy-in (an element of a mirrored Go array).
    private static void ᴍout__Ctype_struct_sqlite3_stmtᴍ(ref struct_sqlite3_stmt v, in _Ctype_struct_sqlite3_stmtᴍ m, in _Ctype_struct_sqlite3_stmtᴍ s, global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> c, string function)
    {
    }

    // _Ctype_struct_sqlite3_value's copy-in and copy-out, member by member.
    private static void ᴍin__Ctype_struct_sqlite3_valueᴍ(ref _Ctype_struct_sqlite3_valueᴍ m, in struct_sqlite3_value v, global::go.golib.GoCgoCheck k = default)
    {
    }

    private static void ᴍout__Ctype_struct_sqlite3_valueᴍ(ref struct_sqlite3_value v, in _Ctype_struct_sqlite3_valueᴍ m)
    {
    }

    // _Ctype_struct_sqlite3_value's copy-out against the snapshot of its copy-in (an element of a mirrored Go array).
    private static void ᴍout__Ctype_struct_sqlite3_valueᴍ(ref struct_sqlite3_value v, in _Ctype_struct_sqlite3_valueᴍ m, in _Ctype_struct_sqlite3_valueᴍ s, global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> c, string function)
    {
    }

    // _Ctype_struct_sqlite3's copy-in and copy-out, member by member.
    private static void ᴍin__Ctype_struct_sqlite3ᴍ(ref _Ctype_struct_sqlite3ᴍ m, in struct_sqlite3 v, global::go.golib.GoCgoCheck k = default)
    {
    }

    private static void ᴍout__Ctype_struct_sqlite3ᴍ(ref struct_sqlite3 v, in _Ctype_struct_sqlite3ᴍ m)
    {
    }

    // _Ctype_struct_sqlite3's copy-out against the snapshot of its copy-in (an element of a mirrored Go array).
    private static void ᴍout__Ctype_struct_sqlite3ᴍ(ref struct_sqlite3 v, in _Ctype_struct_sqlite3ᴍ m, in _Ctype_struct_sqlite3ᴍ s, global::System.ReadOnlySpan<global::go.golib.GoCgoStackCopy> c, string function)
    {
    }

    // malloc, bound to libc.so.6: what C.CString, C.CBytes and C.malloc allocate with. As cmd/cgo's own stub does, a
    // request for no bytes that returns nil asks for one, and a nil result ends the program.
    [global::System.Runtime.InteropServices.LibraryImport("libc.so.6", EntryPoint = "malloc")]
    [global::System.Runtime.InteropServices.UnmanagedCallConv(CallConvs = new[] { typeof(global::System.Runtime.CompilerServices.CallConvCdecl) })]
    private static partial nint mallocᴍnative(nuint p0);

    private static nuint ᴍallocate(nuint size)
    {
        nint r;
        global::go.runtime_package.syscallEntersyscall();

        try
        {
            r = mallocᴍnative(size);

            if (r == 0 && size == 0)
                r = mallocᴍnative(1);
        }
        finally
        {
            global::go.runtime_package.syscallExitsyscall();
        }

        return global::go.golib.GoCgoArgs.Allocated(r);
    }

    // The table of backup.go's preamble, in the side-built libgo2cs-cgo-sqlite3-977cf3f4.so (cgo Phase 4).
    // Slot 0 is the side library's errno location, then the address of each name Go uses that the preamble
    // defines. Read once, on first use.
    private static nint ᴍside0ᴍtable;

    private static nint* ᴍside0 => (nint*)(ᴍside0ᴍtable != 0 ? ᴍside0ᴍtable : (ᴍside0ᴍtable = global::go.golib.GoCgoLibraries.SideTable(typeof(sqlite3ꓸC_package).Assembly, "libgo2cs-cgo-sqlite3-977cf3f4.so", "go2cs_cgo_table_0")));

    // The table of callback.go's preamble, in the side-built libgo2cs-cgo-sqlite3-977cf3f4.so (cgo Phase 4).
    // Slot 0 is the side library's errno location, then the address of each name Go uses that the preamble
    // defines. Read once, on first use.
    private static nint ᴍside1ᴍtable;

    private static nint* ᴍside1 => (nint*)(ᴍside1ᴍtable != 0 ? ᴍside1ᴍtable : (ᴍside1ᴍtable = global::go.golib.GoCgoLibraries.SideTable(typeof(sqlite3ꓸC_package).Assembly, "libgo2cs-cgo-sqlite3-977cf3f4.so", "go2cs_cgo_table_1")));

    // The table of error.go's preamble, in the side-built libgo2cs-cgo-sqlite3-977cf3f4.so (cgo Phase 4).
    // Slot 0 is the side library's errno location, then the address of each name Go uses that the preamble
    // defines. Read once, on first use.
    private static nint ᴍside2ᴍtable;

    private static nint* ᴍside2 => (nint*)(ᴍside2ᴍtable != 0 ? ᴍside2ᴍtable : (ᴍside2ᴍtable = global::go.golib.GoCgoLibraries.SideTable(typeof(sqlite3ꓸC_package).Assembly, "libgo2cs-cgo-sqlite3-977cf3f4.so", "go2cs_cgo_table_2")));

    // The table of sqlite3.go's preamble, in the side-built libgo2cs-cgo-sqlite3-977cf3f4.so (cgo Phase 4).
    // Slot 0 is the side library's errno location, then the address of each name Go uses that the preamble
    // defines. Read once, on first use.
    private static nint ᴍside3ᴍtable;

    private static nint* ᴍside3 => (nint*)(ᴍside3ᴍtable != 0 ? ᴍside3ᴍtable : (ᴍside3ᴍtable = global::go.golib.GoCgoLibraries.SideTable(typeof(sqlite3ꓸC_package).Assembly, "libgo2cs-cgo-sqlite3-977cf3f4.so", "go2cs_cgo_table_3")));

    // The table of sqlite3_context.go's preamble, in the side-built libgo2cs-cgo-sqlite3-977cf3f4.so (cgo Phase 4).
    // Slot 0 is the side library's errno location, then the address of each name Go uses that the preamble
    // defines. Read once, on first use.
    private static nint ᴍside4ᴍtable;

    private static nint* ᴍside4 => (nint*)(ᴍside4ᴍtable != 0 ? ᴍside4ᴍtable : (ᴍside4ᴍtable = global::go.golib.GoCgoLibraries.SideTable(typeof(sqlite3ꓸC_package).Assembly, "libgo2cs-cgo-sqlite3-977cf3f4.so", "go2cs_cgo_table_4")));

    // The table of sqlite3_load_extension.go's preamble, in the side-built libgo2cs-cgo-sqlite3-977cf3f4.so (cgo Phase 4).
    // Slot 0 is the side library's errno location, then the address of each name Go uses that the preamble
    // defines. Read once, on first use.
    private static nint ᴍside5ᴍtable;

    private static nint* ᴍside5 => (nint*)(ᴍside5ᴍtable != 0 ? ᴍside5ᴍtable : (ᴍside5ᴍtable = global::go.golib.GoCgoLibraries.SideTable(typeof(sqlite3ꓸC_package).Assembly, "libgo2cs-cgo-sqlite3-977cf3f4.so", "go2cs_cgo_table_5")));

    // The table of sqlite3_opt_serialize.go's preamble, in the side-built libgo2cs-cgo-sqlite3-977cf3f4.so (cgo Phase 4).
    // Slot 0 is the side library's errno location, then the address of each name Go uses that the preamble
    // defines. Read once, on first use.
    private static nint ᴍside6ᴍtable;

    private static nint* ᴍside6 => (nint*)(ᴍside6ᴍtable != 0 ? ᴍside6ᴍtable : (ᴍside6ᴍtable = global::go.golib.GoCgoLibraries.SideTable(typeof(sqlite3ꓸC_package).Assembly, "libgo2cs-cgo-sqlite3-977cf3f4.so", "go2cs_cgo_table_6")));

    // cmd/cgo's _Cgo_ptr: a C function's address, unchanged (cgo Phase 5, E2).
    internal static @unsafe.Pointer _Cgo_ptr(@unsafe.Pointer ptr) => ptr;
}
