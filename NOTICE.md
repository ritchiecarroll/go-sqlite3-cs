# Notices

This repository will carry C# converted by go2cs from the Go module below. The converted code is a derivative of that
module and of the SQLite source it bundles, and their notices apply to it. They are kept verbatim in
[LICENSES/](LICENSES/), named `<module>--<file>`.

| Code | Notices |
|---|---|
| github.com/mattn/go-sqlite3 v1.14.53 (the driver) | `github.com-mattn-go-sqlite3--LICENSE` (MIT) |
| SQLite 3.54.1, as bundled in github.com/mattn/go-sqlite3 (the amalgamation, `sqlite3-binding.c`) | `github.com-mattn-go-sqlite3--sqlite3-binding.c-HEADER` (SQLite's public-domain dedication, as the amalgamation carries it) |

The LICENSE file is copied byte for byte from the module. The second file is the first 43 lines of the module's
`sqlite3-binding.c`, byte for byte: the amalgamation's header and SQLite's dedication ("The author disclaims copyright
to this source code"), which is how upstream carries SQLite's public-domain notice. The SQLite C code itself is compiled
from the module's own source into a native library beside the converted C#; it is not converted.

This repository's own files (the demos, scripts and documentation) are under the MIT License in [LICENSE](LICENSE).
