<!-- go-sqlite3-cs:performance -->
# Performance

The table gives seconds. Each time is split into start-up (the time before any SQLite work begins) and work
(everything after it), so the work column can be compared directly. The workload is the same program design as
[sqlite-cs's PERFORMANCE.md](https://github.com/ritchiecarroll/sqlite-cs/blob/main/PERFORMANCE.md), so the two
repositories' numbers compare directly. Here only the Go driver is converted: SQLite itself is SQLite's own C code,
compiled from the source go-sqlite3 ships and called through P/Invoke.

<!-- DRAFT 2026-12-21, NO NUMBERS YET. Every TBD below is measured at go2cs 1.26.12.1, after it publishes, on ONE box
     per OS in the same session as sqlite-cs and typescript-go-cs, so the three repositories compare. Method, kept
     identical to sqlite-cs's: stdout (three result lines) equal by SHA-256 between native and converted before any run
     is timed; start-up = the median wall of the same program with `-rows 0`; work = the median wall minus that
     start-up; median of 5 timed runs after 1 warm-up, one process per run; phase times are the program's own (stderr),
     medians of the same 5 runs. -->
Measured TBD (date) on TBD (CPU, RAM, OS). The native column is Go TBD for TBD (GOOS/GOARCH) with
github.com/mattn/go-sqlite3 v1.14.53; the converted columns are TBD (RID) on .NET 10 (SDK TBD, runtime TBD, the default
workstation garbage collector) against go.* 1.26.12.1.

The workload is `demo/perf/`, a fixed program over one database file in a fresh temporary directory, in SQLite's
default journal mode: it creates t(id INTEGER PRIMARY KEY, k INTEGER, v TEXT, f REAL), inserts 100,000 rows in one
transaction through one prepared statement, creates an index on k, and queries the rows back (one GROUP BY aggregate
over every row, then 10,000 lookups through the index, each a COUNT and SUM over 100 rows). It prints three result
lines, and each phase's time to stderr.

How it is run, for both builds:

```
# native
cd demo/perf
go build -o sqlite3perf .
./sqlite3perf            # the workload
./sqlite3perf -rows 0    # start-up: the same code on an empty table

# converted
cd demo/perf
go2cs -cgo -recurse=nuget <demo/perf> <out>
dotnet build <out>/src/<...>/sqlite3perf.csproj -c Release
dotnet <out>/.artifacts/bin/<...>/Release/net10.0/<program>.dll
dotnet <out>/.artifacts/bin/<...>/Release/net10.0/<program>.dll -rows 0
```

Each time is the median of 5 timed runs after 1 warm-up, one process per run.

| Step | Go | Converted, JIT | Converted, Native AOT |
|:--|--:|--:|--:|
| Start-up (the same program on an empty table) | TBD | TBD | TBD |
| Open the file and create the table | TBD | TBD | TBD |
| Insert 100,000 rows in one transaction | TBD | TBD | TBD |
| Create the index | TBD | TBD | TBD |
| Query: the aggregate and 10,000 indexed lookups | TBD | TBD | TBD |
| **Total**, start-up + work | **TBD + TBD = TBD** | **TBD + TBD = TBD** | **TBD + TBD = TBD** |

Every converted run printed exactly what the native build printed: the output was compared by SHA-256 before any run
was timed. Peak memory was TBD for Go and TBD for the converted program.

<!-- The Native AOT column stays only if the program publishes with Native AOT in reasonable time at 1.26.12.1; if it
     does not, drop the column and say so in one sentence, as sqlite-cs does. -->

## Where the time goes

These are the largest differences measured, and each is a target for future work in go2cs.

<!-- Filled from a CPU profile and runtime GC events of a 20,000-row run at 1.26.12.1, the same instruments
     sqlite-cs used. Name each source with its share; do not carry sqlite-cs's sources over unmeasured, because here
     SQLite runs as native C and the converted side is only the driver. Candidates to measure first:
     - each call across the P/Invoke boundary (one or more per row and per lookup), and the copies of strings and
       byte slices made for it;
     - the converted database/sql and driver code on each row (Scan, value conversion);
     - allocation and garbage collection on the converted side;
     - start-up: compiling methods on first call and the closure's package initializers. -->
- **TBD.**
- **Start-up.** TBD.
<!-- /go-sqlite3-cs:performance -->
