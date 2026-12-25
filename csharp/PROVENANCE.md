# Provenance of the converted C#

Converted by the go2cs 1.26.12.1 release from this repository's `demo/` and `demo/perf/` at commit
`796400040ba332f9be0a93cf59f32a283d4b9a2b`, with Go 1.26.12.

- **Converter**: go2cs 1.26.12.1, built from go2cs commit `e7577748f5e86ace03ae07e053c0347e6229d309`.
- **Readings**: the builds and runs were measured on the trees as converted one converter fix earlier, at
  `90b6bccf64`; their C# files are the same as these.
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
