// Copyright (C) 2019 Yasuhiro Matsumoto <mattn.jp@gmail.com>.
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file.

namespace go.github.com.mattn.go_sqlite3;

// import _ "unsafe" (nothing to initialize)
using syscall = syscall_package;
using C = sqlite3ꓸC_package;

partial class sqlite3_package {

partial struct ErrNo /*num:nint*/;

public static C.@int ErrNoMask => 0xff;

partial struct ErrNoExtended /*num:nint*/;

partial struct Error {
    public ErrNo Code;
    public ErrNoExtended ExtendedCode;
    public syscall.Errno SystemErrno;
    internal @string err;
}

public static readonly ж<ErrNo> ᏑErrError = new StaticBox<ErrNo>(((ErrNo)1));
public static ref ErrNo ErrError => ref ((StaticBox<ErrNo>)ᏑErrError).ValueSlot;
public static readonly ж<ErrNo> ᏑErrInternal = new StaticBox<ErrNo>(((ErrNo)2));
public static ref ErrNo ErrInternal => ref ((StaticBox<ErrNo>)ᏑErrInternal).ValueSlot;
public static readonly ж<ErrNo> ᏑErrPerm = new StaticBox<ErrNo>(((ErrNo)3));
public static ref ErrNo ErrPerm => ref ((StaticBox<ErrNo>)ᏑErrPerm).ValueSlot;
public static readonly ж<ErrNo> ᏑErrAbort = new StaticBox<ErrNo>(((ErrNo)4));
public static ref ErrNo ErrAbort => ref ((StaticBox<ErrNo>)ᏑErrAbort).ValueSlot;
public static readonly ж<ErrNo> ᏑErrBusy = new StaticBox<ErrNo>(((ErrNo)5));
public static ref ErrNo ErrBusy => ref ((StaticBox<ErrNo>)ᏑErrBusy).ValueSlot;
public static readonly ж<ErrNo> ᏑErrLocked = new StaticBox<ErrNo>(((ErrNo)6));
public static ref ErrNo ErrLocked => ref ((StaticBox<ErrNo>)ᏑErrLocked).ValueSlot;
public static readonly ж<ErrNo> ᏑErrNomem = new StaticBox<ErrNo>(((ErrNo)7));
public static ref ErrNo ErrNomem => ref ((StaticBox<ErrNo>)ᏑErrNomem).ValueSlot;
public static readonly ж<ErrNo> ᏑErrReadonly = new StaticBox<ErrNo>(((ErrNo)8));
public static ref ErrNo ErrReadonly => ref ((StaticBox<ErrNo>)ᏑErrReadonly).ValueSlot;
public static readonly ж<ErrNo> ᏑErrInterrupt = new StaticBox<ErrNo>(((ErrNo)9));
public static ref ErrNo ErrInterrupt => ref ((StaticBox<ErrNo>)ᏑErrInterrupt).ValueSlot;
public static readonly ж<ErrNo> ᏑErrIoErr = new StaticBox<ErrNo>(((ErrNo)10));
public static ref ErrNo ErrIoErr => ref ((StaticBox<ErrNo>)ᏑErrIoErr).ValueSlot;
public static readonly ж<ErrNo> ᏑErrCorrupt = new StaticBox<ErrNo>(((ErrNo)11));
public static ref ErrNo ErrCorrupt => ref ((StaticBox<ErrNo>)ᏑErrCorrupt).ValueSlot;
public static readonly ж<ErrNo> ᏑErrNotFound = new StaticBox<ErrNo>(((ErrNo)12));
public static ref ErrNo ErrNotFound => ref ((StaticBox<ErrNo>)ᏑErrNotFound).ValueSlot;
public static readonly ж<ErrNo> ᏑErrFull = new StaticBox<ErrNo>(((ErrNo)13));
public static ref ErrNo ErrFull => ref ((StaticBox<ErrNo>)ᏑErrFull).ValueSlot;
public static readonly ж<ErrNo> ᏑErrCantOpen = new StaticBox<ErrNo>(((ErrNo)14));
public static ref ErrNo ErrCantOpen => ref ((StaticBox<ErrNo>)ᏑErrCantOpen).ValueSlot;
public static readonly ж<ErrNo> ᏑErrProtocol = new StaticBox<ErrNo>(((ErrNo)15));
public static ref ErrNo ErrProtocol => ref ((StaticBox<ErrNo>)ᏑErrProtocol).ValueSlot;
public static readonly ж<ErrNo> ᏑErrEmpty = new StaticBox<ErrNo>(((ErrNo)16));
public static ref ErrNo ErrEmpty => ref ((StaticBox<ErrNo>)ᏑErrEmpty).ValueSlot;
public static readonly ж<ErrNo> ᏑErrSchema = new StaticBox<ErrNo>(((ErrNo)17));
public static ref ErrNo ErrSchema => ref ((StaticBox<ErrNo>)ᏑErrSchema).ValueSlot;
public static readonly ж<ErrNo> ᏑErrTooBig = new StaticBox<ErrNo>(((ErrNo)18));
public static ref ErrNo ErrTooBig => ref ((StaticBox<ErrNo>)ᏑErrTooBig).ValueSlot;
public static readonly ж<ErrNo> ᏑErrConstraint = new StaticBox<ErrNo>(((ErrNo)19));
public static ref ErrNo ErrConstraint => ref ((StaticBox<ErrNo>)ᏑErrConstraint).ValueSlot;
public static readonly ж<ErrNo> ᏑErrMismatch = new StaticBox<ErrNo>(((ErrNo)20));
public static ref ErrNo ErrMismatch => ref ((StaticBox<ErrNo>)ᏑErrMismatch).ValueSlot;
public static readonly ж<ErrNo> ᏑErrMisuse = new StaticBox<ErrNo>(((ErrNo)21));
public static ref ErrNo ErrMisuse => ref ((StaticBox<ErrNo>)ᏑErrMisuse).ValueSlot;
public static readonly ж<ErrNo> ᏑErrNoLFS = new StaticBox<ErrNo>(((ErrNo)22));
public static ref ErrNo ErrNoLFS => ref ((StaticBox<ErrNo>)ᏑErrNoLFS).ValueSlot;
public static readonly ж<ErrNo> ᏑErrAuth = new StaticBox<ErrNo>(((ErrNo)23));
public static ref ErrNo ErrAuth => ref ((StaticBox<ErrNo>)ᏑErrAuth).ValueSlot;
public static readonly ж<ErrNo> ᏑErrFormat = new StaticBox<ErrNo>(((ErrNo)24));
public static ref ErrNo ErrFormat => ref ((StaticBox<ErrNo>)ᏑErrFormat).ValueSlot;
public static readonly ж<ErrNo> ᏑErrRange = new StaticBox<ErrNo>(((ErrNo)25));
public static ref ErrNo ErrRange => ref ((StaticBox<ErrNo>)ᏑErrRange).ValueSlot;
public static readonly ж<ErrNo> ᏑErrNotADB = new StaticBox<ErrNo>(((ErrNo)26));
public static ref ErrNo ErrNotADB => ref ((StaticBox<ErrNo>)ᏑErrNotADB).ValueSlot;
public static readonly ж<ErrNo> ᏑErrNotice = new StaticBox<ErrNo>(((ErrNo)27));
public static ref ErrNo ErrNotice => ref ((StaticBox<ErrNo>)ᏑErrNotice).ValueSlot;
public static readonly ж<ErrNo> ᏑErrWarning = new StaticBox<ErrNo>(((ErrNo)28));
public static ref ErrNo ErrWarning => ref ((StaticBox<ErrNo>)ᏑErrWarning).ValueSlot;

internal static @string Error⁔(/*this*/ ErrNo err) {
    return new Error(Code: err).Error();
}

internal static ErrNoExtended Extend⁔(/*this*/ ErrNo err, nint by) {
    return (ErrNoExtended)((nint)err | (by << 8));
}

internal static @string Error⁔(/*this*/ ErrNoExtended err) {
    return new Error(Code: ((ErrNo)(nint)((C.@int)(((C.@int)(int32)err) & ErrNoMask))), ExtendedCode: err).Error();
}

internal static @string Error⁔(/*this*/ Error err) {
    @string str = default;
    if (err.err != ""u8) {
        str = err.err;
    } else {
        str = C.GoString(C.sqlite3_errstr((C.@int)(int32)err.Code));
    }
    if (err.SystemErrno != 0) {
        str += ": "u8 + err.SystemErrno.Error();
    }
    return str;
}

public static readonly ж<ErrNoExtended> ᏑErrIoErrRead = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrRead => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrRead).ValueSlot;
internal static void initᴛErrIoErrRead() { ErrIoErrRead = ErrIoErr.Extend(1); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrShortRead = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrShortRead => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrShortRead).ValueSlot;
internal static void initᴛErrIoErrShortRead() { ErrIoErrShortRead = ErrIoErr.Extend(2); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrWrite = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrWrite => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrWrite).ValueSlot;
internal static void initᴛErrIoErrWrite() { ErrIoErrWrite = ErrIoErr.Extend(3); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrFsync = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrFsync => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrFsync).ValueSlot;
internal static void initᴛErrIoErrFsync() { ErrIoErrFsync = ErrIoErr.Extend(4); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrDirFsync = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrDirFsync => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrDirFsync).ValueSlot;
internal static void initᴛErrIoErrDirFsync() { ErrIoErrDirFsync = ErrIoErr.Extend(5); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrTruncate = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrTruncate => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrTruncate).ValueSlot;
internal static void initᴛErrIoErrTruncate() { ErrIoErrTruncate = ErrIoErr.Extend(6); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrFstat = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrFstat => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrFstat).ValueSlot;
internal static void initᴛErrIoErrFstat() { ErrIoErrFstat = ErrIoErr.Extend(7); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrUnlock = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrUnlock => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrUnlock).ValueSlot;
internal static void initᴛErrIoErrUnlock() { ErrIoErrUnlock = ErrIoErr.Extend(8); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrRDlock = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrRDlock => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrRDlock).ValueSlot;
internal static void initᴛErrIoErrRDlock() { ErrIoErrRDlock = ErrIoErr.Extend(9); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrDelete = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrDelete => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrDelete).ValueSlot;
internal static void initᴛErrIoErrDelete() { ErrIoErrDelete = ErrIoErr.Extend(10); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrBlocked = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrBlocked => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrBlocked).ValueSlot;
internal static void initᴛErrIoErrBlocked() { ErrIoErrBlocked = ErrIoErr.Extend(11); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrNoMem = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrNoMem => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrNoMem).ValueSlot;
internal static void initᴛErrIoErrNoMem() { ErrIoErrNoMem = ErrIoErr.Extend(12); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrAccess = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrAccess => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrAccess).ValueSlot;
internal static void initᴛErrIoErrAccess() { ErrIoErrAccess = ErrIoErr.Extend(13); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrCheckReservedLock = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrCheckReservedLock => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrCheckReservedLock).ValueSlot;
internal static void initᴛErrIoErrCheckReservedLock() { ErrIoErrCheckReservedLock = ErrIoErr.Extend(14); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrLock = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrLock => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrLock).ValueSlot;
internal static void initᴛErrIoErrLock() { ErrIoErrLock = ErrIoErr.Extend(15); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrClose = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrClose => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrClose).ValueSlot;
internal static void initᴛErrIoErrClose() { ErrIoErrClose = ErrIoErr.Extend(16); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrDirClose = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrDirClose => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrDirClose).ValueSlot;
internal static void initᴛErrIoErrDirClose() { ErrIoErrDirClose = ErrIoErr.Extend(17); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrSHMOpen = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrSHMOpen => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrSHMOpen).ValueSlot;
internal static void initᴛErrIoErrSHMOpen() { ErrIoErrSHMOpen = ErrIoErr.Extend(18); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrSHMSize = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrSHMSize => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrSHMSize).ValueSlot;
internal static void initᴛErrIoErrSHMSize() { ErrIoErrSHMSize = ErrIoErr.Extend(19); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrSHMLock = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrSHMLock => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrSHMLock).ValueSlot;
internal static void initᴛErrIoErrSHMLock() { ErrIoErrSHMLock = ErrIoErr.Extend(20); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrSHMMap = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrSHMMap => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrSHMMap).ValueSlot;
internal static void initᴛErrIoErrSHMMap() { ErrIoErrSHMMap = ErrIoErr.Extend(21); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrSeek = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrSeek => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrSeek).ValueSlot;
internal static void initᴛErrIoErrSeek() { ErrIoErrSeek = ErrIoErr.Extend(22); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrDeleteNoent = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrDeleteNoent => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrDeleteNoent).ValueSlot;
internal static void initᴛErrIoErrDeleteNoent() { ErrIoErrDeleteNoent = ErrIoErr.Extend(23); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrMMap = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrMMap => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrMMap).ValueSlot;
internal static void initᴛErrIoErrMMap() { ErrIoErrMMap = ErrIoErr.Extend(24); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrGetTempPath = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrGetTempPath => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrGetTempPath).ValueSlot;
internal static void initᴛErrIoErrGetTempPath() { ErrIoErrGetTempPath = ErrIoErr.Extend(25); }
public static readonly ж<ErrNoExtended> ᏑErrIoErrConvPath = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrIoErrConvPath => ref ((StaticBox<ErrNoExtended>)ᏑErrIoErrConvPath).ValueSlot;
internal static void initᴛErrIoErrConvPath() { ErrIoErrConvPath = ErrIoErr.Extend(26); }
public static readonly ж<ErrNoExtended> ᏑErrLockedSharedCache = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrLockedSharedCache => ref ((StaticBox<ErrNoExtended>)ᏑErrLockedSharedCache).ValueSlot;
internal static void initᴛErrLockedSharedCache() { ErrLockedSharedCache = ErrLocked.Extend(1); }
public static readonly ж<ErrNoExtended> ᏑErrBusyRecovery = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrBusyRecovery => ref ((StaticBox<ErrNoExtended>)ᏑErrBusyRecovery).ValueSlot;
internal static void initᴛErrBusyRecovery() { ErrBusyRecovery = ErrBusy.Extend(1); }
public static readonly ж<ErrNoExtended> ᏑErrBusySnapshot = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrBusySnapshot => ref ((StaticBox<ErrNoExtended>)ᏑErrBusySnapshot).ValueSlot;
internal static void initᴛErrBusySnapshot() { ErrBusySnapshot = ErrBusy.Extend(2); }
public static readonly ж<ErrNoExtended> ᏑErrCantOpenNoTempDir = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrCantOpenNoTempDir => ref ((StaticBox<ErrNoExtended>)ᏑErrCantOpenNoTempDir).ValueSlot;
internal static void initᴛErrCantOpenNoTempDir() { ErrCantOpenNoTempDir = ErrCantOpen.Extend(1); }
public static readonly ж<ErrNoExtended> ᏑErrCantOpenIsDir = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrCantOpenIsDir => ref ((StaticBox<ErrNoExtended>)ᏑErrCantOpenIsDir).ValueSlot;
internal static void initᴛErrCantOpenIsDir() { ErrCantOpenIsDir = ErrCantOpen.Extend(2); }
public static readonly ж<ErrNoExtended> ᏑErrCantOpenFullPath = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrCantOpenFullPath => ref ((StaticBox<ErrNoExtended>)ᏑErrCantOpenFullPath).ValueSlot;
internal static void initᴛErrCantOpenFullPath() { ErrCantOpenFullPath = ErrCantOpen.Extend(3); }
public static readonly ж<ErrNoExtended> ᏑErrCantOpenConvPath = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrCantOpenConvPath => ref ((StaticBox<ErrNoExtended>)ᏑErrCantOpenConvPath).ValueSlot;
internal static void initᴛErrCantOpenConvPath() { ErrCantOpenConvPath = ErrCantOpen.Extend(4); }
public static readonly ж<ErrNoExtended> ᏑErrCorruptVTab = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrCorruptVTab => ref ((StaticBox<ErrNoExtended>)ᏑErrCorruptVTab).ValueSlot;
internal static void initᴛErrCorruptVTab() { ErrCorruptVTab = ErrCorrupt.Extend(1); }
public static readonly ж<ErrNoExtended> ᏑErrReadonlyRecovery = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrReadonlyRecovery => ref ((StaticBox<ErrNoExtended>)ᏑErrReadonlyRecovery).ValueSlot;
internal static void initᴛErrReadonlyRecovery() { ErrReadonlyRecovery = ErrReadonly.Extend(1); }
public static readonly ж<ErrNoExtended> ᏑErrReadonlyCantLock = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrReadonlyCantLock => ref ((StaticBox<ErrNoExtended>)ᏑErrReadonlyCantLock).ValueSlot;
internal static void initᴛErrReadonlyCantLock() { ErrReadonlyCantLock = ErrReadonly.Extend(2); }
public static readonly ж<ErrNoExtended> ᏑErrReadonlyRollback = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrReadonlyRollback => ref ((StaticBox<ErrNoExtended>)ᏑErrReadonlyRollback).ValueSlot;
internal static void initᴛErrReadonlyRollback() { ErrReadonlyRollback = ErrReadonly.Extend(3); }
public static readonly ж<ErrNoExtended> ᏑErrReadonlyDbMoved = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrReadonlyDbMoved => ref ((StaticBox<ErrNoExtended>)ᏑErrReadonlyDbMoved).ValueSlot;
internal static void initᴛErrReadonlyDbMoved() { ErrReadonlyDbMoved = ErrReadonly.Extend(4); }
public static readonly ж<ErrNoExtended> ᏑErrAbortRollback = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrAbortRollback => ref ((StaticBox<ErrNoExtended>)ᏑErrAbortRollback).ValueSlot;
internal static void initᴛErrAbortRollback() { ErrAbortRollback = ErrAbort.Extend(2); }
public static readonly ж<ErrNoExtended> ᏑErrConstraintCheck = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrConstraintCheck => ref ((StaticBox<ErrNoExtended>)ᏑErrConstraintCheck).ValueSlot;
internal static void initᴛErrConstraintCheck() { ErrConstraintCheck = ErrConstraint.Extend(1); }
public static readonly ж<ErrNoExtended> ᏑErrConstraintCommitHook = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrConstraintCommitHook => ref ((StaticBox<ErrNoExtended>)ᏑErrConstraintCommitHook).ValueSlot;
internal static void initᴛErrConstraintCommitHook() { ErrConstraintCommitHook = ErrConstraint.Extend(2); }
public static readonly ж<ErrNoExtended> ᏑErrConstraintForeignKey = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrConstraintForeignKey => ref ((StaticBox<ErrNoExtended>)ᏑErrConstraintForeignKey).ValueSlot;
internal static void initᴛErrConstraintForeignKey() { ErrConstraintForeignKey = ErrConstraint.Extend(3); }
public static readonly ж<ErrNoExtended> ᏑErrConstraintFunction = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrConstraintFunction => ref ((StaticBox<ErrNoExtended>)ᏑErrConstraintFunction).ValueSlot;
internal static void initᴛErrConstraintFunction() { ErrConstraintFunction = ErrConstraint.Extend(4); }
public static readonly ж<ErrNoExtended> ᏑErrConstraintNotNull = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrConstraintNotNull => ref ((StaticBox<ErrNoExtended>)ᏑErrConstraintNotNull).ValueSlot;
internal static void initᴛErrConstraintNotNull() { ErrConstraintNotNull = ErrConstraint.Extend(5); }
public static readonly ж<ErrNoExtended> ᏑErrConstraintPrimaryKey = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrConstraintPrimaryKey => ref ((StaticBox<ErrNoExtended>)ᏑErrConstraintPrimaryKey).ValueSlot;
internal static void initᴛErrConstraintPrimaryKey() { ErrConstraintPrimaryKey = ErrConstraint.Extend(6); }
public static readonly ж<ErrNoExtended> ᏑErrConstraintTrigger = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrConstraintTrigger => ref ((StaticBox<ErrNoExtended>)ᏑErrConstraintTrigger).ValueSlot;
internal static void initᴛErrConstraintTrigger() { ErrConstraintTrigger = ErrConstraint.Extend(7); }
public static readonly ж<ErrNoExtended> ᏑErrConstraintUnique = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrConstraintUnique => ref ((StaticBox<ErrNoExtended>)ᏑErrConstraintUnique).ValueSlot;
internal static void initᴛErrConstraintUnique() { ErrConstraintUnique = ErrConstraint.Extend(8); }
public static readonly ж<ErrNoExtended> ᏑErrConstraintVTab = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrConstraintVTab => ref ((StaticBox<ErrNoExtended>)ᏑErrConstraintVTab).ValueSlot;
internal static void initᴛErrConstraintVTab() { ErrConstraintVTab = ErrConstraint.Extend(9); }
public static readonly ж<ErrNoExtended> ᏑErrConstraintRowID = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrConstraintRowID => ref ((StaticBox<ErrNoExtended>)ᏑErrConstraintRowID).ValueSlot;
internal static void initᴛErrConstraintRowID() { ErrConstraintRowID = ErrConstraint.Extend(10); }
public static readonly ж<ErrNoExtended> ᏑErrNoticeRecoverWAL = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrNoticeRecoverWAL => ref ((StaticBox<ErrNoExtended>)ᏑErrNoticeRecoverWAL).ValueSlot;
internal static void initᴛErrNoticeRecoverWAL() { ErrNoticeRecoverWAL = ErrNotice.Extend(1); }
public static readonly ж<ErrNoExtended> ᏑErrNoticeRecoverRollback = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrNoticeRecoverRollback => ref ((StaticBox<ErrNoExtended>)ᏑErrNoticeRecoverRollback).ValueSlot;
internal static void initᴛErrNoticeRecoverRollback() { ErrNoticeRecoverRollback = ErrNotice.Extend(2); }
public static readonly ж<ErrNoExtended> ᏑErrWarningAutoIndex = new StaticBox<ErrNoExtended>(default(ErrNoExtended));
public static ref ErrNoExtended ErrWarningAutoIndex => ref ((StaticBox<ErrNoExtended>)ᏑErrWarningAutoIndex).ValueSlot;
internal static void initᴛErrWarningAutoIndex() { ErrWarningAutoIndex = ErrWarning.Extend(1); }

} // end sqlite3_package
