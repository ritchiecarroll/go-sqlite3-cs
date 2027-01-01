<!-- go-sqlite3-cs:tests -->
# Tests

This page tracks github.com/mattn/go-sqlite3's own Go tests, converted to C# and run. The package is converted with
`go2cs -cgo -tests`, its test host is built and run, and its results are compared, test by test, with native `go test`
on the same machine. A count is every result `go test` reports, tests and subtests together.

go-sqlite3 is a cgo package: it calls SQLite's C code. go2cs converts the Go side to C# and compiles the package's own C
(the SQLite amalgamation and go-sqlite3's C helpers) into a native library the converted code calls, so the comparison
runs real SQLite on both sides.

## linux/amd64

| Package | Native `go test` | Converted | Status |
|:--|:--|:--|:--|
| `github.com/mattn/go-sqlite3` | 110 pass | 110 pass | **matches**: 110 of 110 |

Measured on 2027-01-01 with the go2cs 1.26.12.3 tool from nuget.org and go2cs's source at commit `f23b0523c3`, Go 1.26.12, the .NET 10 SDK, a Release build, and
github.com/mattn/go-sqlite3 v1.14.53, over a writable copy of the module. Seven benchmarks are not run.

**One harness condition.** `go test` runs in the package's directory. Converted from Go's module cache, which is
read-only, go itself fails `TestOpenNoCreate` and `TestOpenWithVFS`: each creates a database file in its working
directory. The converted tests run in a writable directory of their own and pass, and `TestOpenNoCreate` checks that its
file really exists.

## darwin

<!-- Source: os-matrix run 46333524765, go2cs master f015f9e960 plus commit d76863e7b5, over a writable copy of the
     module; both darwin legs read status validated, matched true, 101 go pass / go2cs pass. -->

| Package | Target | Native `go test` | Converted, before the release | Status |
|:--|:--|:--|:--|:--|
| `github.com/mattn/go-sqlite3` | darwin/arm64 | 101 pass | 101 pass | **matches**: 101 of 101 |
| `github.com/mattn/go-sqlite3` | darwin/amd64 | 101 pass | 101 pass | **matches**: 101 of 101 |

Measured on hosted macOS runners, with the same toolchain and module version as linux.

## windows/amd64

| Package | Native `go test` | Converted | Status |
|:--|:--|:--|:--|
| `github.com/mattn/go-sqlite3` | 110 pass | 110 pass | **matches**: 110 of 110 |

Measured at go2cs commit `6ff6fd60b1`, before the 1.26.12.1 release.

<!-- /go-sqlite3-cs:tests -->
