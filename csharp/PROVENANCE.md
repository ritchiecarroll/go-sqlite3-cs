# Provenance of the converted C#

Converted by the go2cs 1.26.12.1 release from this repository's `demo/` and `demo/perf/` at commit
`796400040ba332f9be0a93cf59f32a283d4b9a2b`, with Go 1.26.12.

- **Converter**: go2cs 1.26.12.1, built from go2cs commit `a6dc9887b85fb7ec1c29896c7a3985f820a23773`.
- **Readings**: the builds and runs were measured on these trees, against the `go.*` packages that commit built
  (`1.26.12.1-ci.51875726870`).
- **Command**, once per demo, from inside the demo's folder:

  ```
  go2cs -cgo -recurse=nuget <demo> <out>
  ```

- **Environment**: `GOTOOLCHAIN=local`, `CGO_ENABLED=1`, gcc.
- **Standard library**: referenced as the `go.*` 1.26.12.1 packages on nuget.org.
- **Native library**: each tree carries the shared library go2cs compiled from go-sqlite3's C sources during the
  conversion (`pkg/github.com/mattn/go-sqlite3/cgo/linux-amd64/`), beside the generated C files it was built with.

| Folder | Target | Demo |
|---|---|---|
| `linux-amd64/demo` | linux/amd64 | `demo/` |
| `linux-amd64/demo-perf` | linux/amd64 | `demo/perf/` |

Build output (`.artifacts/`) is not included. Build a demo with
`dotnet build <folder>/src/sqlite3cs/demo[/perf]/sqlite3cs.demo[.perf].csproj -c Release`.
