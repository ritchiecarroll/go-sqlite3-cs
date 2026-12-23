# go-sqlite3-cs

[![converted by go2cs](https://cdn.jsdelivr.net/gh/ritchiecarroll/go2cs@master/docs/images/go2cs-badge.svg)](https://go2cs.net)

[github.com/mattn/go-sqlite3](https://pkg.go.dev/github.com/mattn/go-sqlite3), the cgo SQLite driver for Go's
`database/sql`, converted to C# by [go2cs](https://github.com/ritchiecarroll/go2cs), and run against its own tests.

> [!IMPORTANT]
> **This is a work in progress, and a proof of what go2cs can do, i.e., produce operational .NET code transpiled from
> Go source, here a Go package that calls C through cgo. The code in this repository is _not_ intended to replace any
> existing SQLite libraries for .NET.** To use SQLite in .NET, use the official
> [Microsoft.Data.Sqlite](https://learn.microsoft.com/dotnet/standard/data/sqlite/) or another maintained package. This
> repository is not affiliated with or endorsed by the SQLite project or by the authors of github.com/mattn/go-sqlite3.

Its sibling, [sqlite-cs](https://github.com/ritchiecarroll/sqlite-cs), converts modernc.org/sqlite, a pure-Go SQLite
(C transpiled to Go). go-sqlite3 is the other way to reach SQLite from Go: it calls SQLite's own C code through cgo.
The two repositories share the in-memory demo and the design of the performance workload, so their results compare
directly.

## Status

The status below is measured, and it changes as the work moves. It is stated as it is today, failures included.

| Stage | linux/amd64 | windows/amd64 | darwin |
|---|---|---|---|
| Conversion to C# (`go2cs -cgo`) | **completes** | **completes** | **completes** (arm64 and amd64) |
| C# build | **builds**, 0 errors, no stand-ins | **builds**, 0 errors, no stand-ins | **builds**, 0 errors, no stand-ins |
| The demo and the 100,000-row workload, converted | output **byte-identical** to native Go | the workload's output **equals** native Go | not measured |
| [go-sqlite3's own tests, converted](TESTS.md) | **match native** `go test`: 110 of 110 | **match native** `go test`: 110 of 110 | **match native** `go test`: 101 of 101, on arm64 and amd64 |

The linux/amd64 readings were measured on 2026-12-23 with go2cs 1.26.12.1, Go 1.26.12, the .NET 10 SDK and
github.com/mattn/go-sqlite3 v1.14.53. The windows/amd64 readings were measured at go2cs commit `6ff6fd60b1` and the
darwin readings on an earlier go2cs commit, both before the release.

go-sqlite3 is a cgo package: its Go code calls SQLite's C code. go2cs converts the Go side to C#, and compiles the
package's own C (the SQLite amalgamation it bundles and its C helpers) into a native library that the converted code
calls through P/Invoke. Building that library needs a C compiler on the machine that converts. The SQLite code that runs
is therefore SQLite's own, compiled from the source go-sqlite3 ships.

Performance parity is not a _current_ goal of go2cs, nor of this proof (see the
[FAQ](https://go2cs.net/FAQ.html#is-converted-code-slower-than-go)). go2cs brings Go code to .NET with behavioral
parity first, while keeping the converted code close to the Go it came from; performance passes come later. Expect
the converted go-sqlite3 code to run slower in .NET than the native Go build. Measured times, and where the time goes,
will be added in PERFORMANCE.md after the 1.26.12.1 release.

## What is converted

| Module | Version | Role |
|---|---|---|
| github.com/mattn/go-sqlite3 | v1.14.53 | the driver: Go code converted to C#; SQLite 3.54.1 and the driver's C helpers compiled from its own C source |

The Go standard library is not converted here: go2cs ships it already converted.

## Reproduce

Requirements: Go 1.26.12, the .NET 10 SDK, a C compiler (`go env CC`), and the go2cs tool 1.26.12.1 (`dotnet tool
install -g go2cs`). Earlier go2cs releases do not convert this package.

The demo opens an in-memory database through `database/sql`, creates a table, inserts three rows and queries them. It
runs the same statements as sqlite-cs's demo. It is not part of github.com/mattn/go-sqlite3.

```
# the native oracle
cd demo
go run .
```

To convert it with its module, run go2cs from inside the demo's folder. `<demo>` is this repository's `demo/` folder
and `<out>` is an empty output folder. Always give `<out>`: without it, go2cs writes beside its input.

```
cd <demo>
go2cs -cgo -recurse=nuget <demo> <out>
```

`demo/perf/` is the performance workload, its own Go module: one database file, 100,000 rows inserted in one
transaction, an index, one aggregate over every row and 10,000 lookups through the index. It prints three result lines,
and each phase's time to stderr. Convert, build and compare it the same way, with `demo/perf/` as `<demo>`.

The converted C# for linux/amd64 is published in [csharp/](csharp/), one tree per demo, with the native library
compiled from go-sqlite3's C sources; [csharp/PROVENANCE.md](csharp/PROVENANCE.md) records how it was made. Build and
run a tree without converting it yourself:

```
dotnet build csharp/linux-amd64/demo/src/sqlite3cs/demo/sqlite3cs.demo.csproj -c Release
```

Every file's SHA-256 is in [csharp/MANIFEST.sha256](csharp/MANIFEST.sha256); check it from the repository root with
`sha256sum -c csharp/MANIFEST.sha256`.

## NuGet

A NuGet package of the converted driver is **planned**, after go2cs 1.26.12.1, once the package
converts, builds and matches its tests on every target it ships for.

## Provenance

- **Converted:** with `go2cs -cgo -recurse=nuget`, go2cs 1.26.12.1.
- **Built:** against go.* `1.26.12.1` with the .NET 10 SDK and gcc.
- **Compared:** against go1.26.12 building the same Go sources, unmodified.

## Licenses

- The converted code derives from github.com/mattn/go-sqlite3 (MIT) and SQLite itself (public domain), whose notices
  are kept verbatim in [LICENSES/](LICENSES/); [NOTICE.md](NOTICE.md) says which notice covers which code.
- This repository's own files (the demos, scripts and documentation) are under the MIT License in [LICENSE](LICENSE).
- go2cs, the converter, is licensed separately; see its repository.
