<!-- go-sqlite3-cs:performance -->
# Performance

These times were measured with go2cs 1.26.12.1.

The converted driver is slower than native Go. That is expected for a line-by-line translation running on a different
runtime. The SQLite code itself is the same C code on both sides, compiled by the same C compiler. The table gives seconds.
Each time is split into start-up (the time outside the program's own work) and work, so the work column can be compared
directly.

<!-- Measured 2026-12-26. One database FILE in a fresh temporary directory, SQLite's default journal mode. Stdout is three
     result lines, equal by SHA-256 between native and converted before any run was timed; each phase's time goes to
     stderr. Phase times are the program's own, medians of 5 timed runs after 1 warm-up, one process per run; start-up =
     the median over the runs of the run's wall minus its phases (everything before and after the program's own work).
     Converted by the go2cs 1.26.12.1 tool from nuget.org (go2cs -cgo -recurse=nuget), built Release against
     go.* 1.26.12.1 from nuget.org, .NET SDK 10.0.400.
     The C compiler, for the native build's cgo step and for go2cs's: clang 23.1.4 (llvm-mingw 20261020, ucrt, x86_64). -->
Measured 2026-12-26 on a laptop with an AMD Ryzen 5 PRO 6650U, 30.8 GB of RAM and Windows 11. The native column is Go 1.26.12
for windows/amd64 with github.com/mattn/go-sqlite3 v1.14.53; the converted column is win-x64 on .NET 10 (SDK 10.0.400,
runtime 10.0.11, the default workstation garbage collector) against go.* 1.26.12.1.

The workload is a fixed program over one database file, `demo/perf/`: it inserts 100,000 rows in one transaction, indexes
them, and queries them back (one aggregate over every row, then 10,000 lookups through the index). It is the program
that [sqlite-cs](https://github.com/ritchiecarroll/sqlite-cs) measures too, with the driver changed, so the two
repositories' tables compare directly.

| Step | Go | Converted, JIT |
|:--|--:|--:|
| Start-up | 0.03 | 0.82 |
| Open the file and create the table | under 0.01 | 0.17 |
| Insert 100,000 rows in one transaction | 0.12 | 0.65 |
| Create the index | 0.02 | 0.03 |
| Query: the aggregate and 10,000 indexed lookups | 0.97 | 1.43 |
| **Total**, start-up + work | **0.03 + 1.12 = 1.15** | **0.82 + 2.27 = 3.09** |

Every converted run printed exactly what the native build printed: the output was compared by SHA-256 before any run
was timed. Each row is a median of its own, so the rows need not add up to the total exactly. Peak
memory was 19 MB for Go on windows/amd64 and 101 MB for the converted program on win-x64.

The same work takes the converted pure-Go SQLite about 96 s
([sqlite-cs's measurements](https://github.com/ritchiecarroll/sqlite-cs/blob/main/PERFORMANCE.md)). There SQLite's C code
was translated to Go and then to C#; here it stays C, and only the driver around it is converted.

Native AOT measurements are not reported yet.

## Where the time goes

- **Start-up.** The converted program spends 0.8 s outside its own work, where native Go on windows/amd64 needs 0.03 s:
  starting .NET, loading the converted packages, compiling methods on first call and running every package's initializers.
- **The calls around SQLite.** The rest of the difference is in the converted Go code, the driver, `database/sql` and the
  program itself, which run for every row inserted and every lookup. Creating the index, which is one call
  into SQLite, takes the same time on both sides.
- **Garbage collection is not the cost here.** The whole run allocated 0.3 GB, and its 34 garbage collections paused it
  for 14 ms.

<!-- Traced 2026-12-26, one run of demo/perf with -rows 100000 under dotnet-trace's gc-verbose profile, read with TraceEvent:
     0.28 GB allocated, 34 collections, 14 ms of pauses in 3,176 ms, peak heap 11 MB. -->
<!-- /go-sqlite3-cs:performance -->
