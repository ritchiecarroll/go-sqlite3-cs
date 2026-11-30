<!-- go-sqlite3-cs:tests -->
# Tests

> [!NOTE]
> **Draft.** The numbers below are measured on go2cs's master branch plus the fixes queued for its next train (the "walls" change),
which are newer than any release. This page is
> rewritten at go2cs 1.26.11.2 once that release publishes, and is a draft until then.

This page tracks github.com/mattn/go-sqlite3's own Go tests, converted to C# and run. The package is converted with
`go2cs -cgo -tests`, its test host is built and run, and its results are compared, test by test, with native `go test`
on the same machine. A count is every result `go test` reports, tests and subtests together.

go-sqlite3 is a cgo package: it calls SQLite's C code. go2cs converts the Go side to C# and compiles the package's own C
(the SQLite amalgamation and go-sqlite3's C helpers) into a native library the converted code calls, so the comparison
runs real SQLite on both sides.

## linux/amd64

<!-- Source: H 20261130T011318Z, COORD 20261130T011429Z (accepted). go2cs master f015f9e960 plus the walls seat
     claude/h-cgo-testhost d76863e7b5 (train 22), measured on probe claude/h-probe-sqlite-master 85622f5ddd, os-matrix
     run 46331503633: go2cs -cgo -tests -test-action all -test-timeout 15m over a WRITABLE copy of
     github.com/mattn/go-sqlite3@v1.14.53; go2cs_test_comparison.json reads status validated, matched true. -->

| Package | Native `go test` | Converted, at master | Status |
|:--|:--|:--|:--|
| `github.com/mattn/go-sqlite3` | 101 pass | 101 pass | **matches**: 101 of 101 |

Measured with Go 1.26.11, the .NET 10 SDK, a Release build, and github.com/mattn/go-sqlite3 v1.14.53, on a hosted
Ubuntu (x64) runner.

**One harness condition.** `go test` runs in the package's directory. Converted from Go's module cache, which is
read-only, go itself fails `TestOpenNoCreate` and `TestOpenWithVFS`: each creates a database file in its working
directory. The converted tests run in a writable directory of their own and pass, and `TestOpenNoCreate` checks that its
file really exists. Over a writable copy of the module, both sides pass all 101.

## darwin

<!-- Source: os-matrix run 46333524765 on probe claude/h-probe-sqlite-master 85622f5ddd (go2cs master f015f9e960 plus
     the walls seat d76863e7b5), over a writable copy of the module; both darwin legs read status validated, matched
     true, 101 go pass / go2cs pass. -->

| Package | Target | Native `go test` | Converted, at master | Status |
|:--|:--|:--|:--|:--|
| `github.com/mattn/go-sqlite3` | darwin/arm64 | 101 pass | 101 pass | **matches**: 101 of 101 |
| `github.com/mattn/go-sqlite3` | darwin/amd64 | 101 pass | 101 pass | **matches**: 101 of 101 |

Measured on hosted macOS runners, with the same toolchain and module version as linux.

## windows/amd64

The conversion completes and the C# builds with 0 errors. The converted tests do not run yet: go2cs's Windows test host
stops before its first test on a known issue in how it copies a package's files into its run directory, which is being
fixed. This page is updated when it runs.

<!-- Source: os-matrix run 46333521631, same probe and base: conversion exit 0, build 0 errors, every converted verdict
     empty; the host refused at start, "fixture escapes run root: backup.go" (the windows TestHost.CopyFixtures FINDING
     of 20261129T230438Z, pre-existing on master, routed to P5). -->
<!-- /go-sqlite3-cs:tests -->
