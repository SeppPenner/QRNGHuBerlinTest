# Project rules for Claude

## What this is

QRNGHuBerlinTest is a small Windows Forms demo that fetches random numbers from the quantum random
number generator service of the Humboldt-Universität zu Berlin
(<https://qrng.physik.hu-berlin.de/>). It does not implement any randomness itself, it is a thin
GUI on top of the native library `libqrng.dll`, which the service provides. The repository is a
code example, it is **not** published as a NuGet package and it has **no** installer: no
`GeneratePackageOnBuild`, no push script, no `Setup` folder, no `.iss`.

One solution `src/QRNG.sln` with exactly one project:

- `src/QRNG/QRNG.csproj`, `OutputType` `WinExe`, `StartupObject` `QRNG.Program`,
  `UseWindowsForms`, `RuntimeIdentifiers` `win-x64`.

Layout inside `src/QRNG`:

- `Program.cs`: `Main` with `[STAThread]`, enables visual styles and runs the form.
- `Main.cs` plus `Main.Designer.cs` plus `Main.resx`: the only form. Four handlers,
  `ButtonConnectClick` (connect and disconnect on the same button), `ButtonIntegerClick`,
  `ButtonFloatClick` and `ButtonTestingClick` (mean value test over growing sample sizes). All
  output goes into the `Memo` list box, there is no other view.
- `LIBQRNG.cs`: the `QRNG` class, a plain `DllImport` wrapper around `libqrng.dll` plus the
  `qrng_error_strings` array and `CheckDLL`. Taken from the HU Berlin sample code, see the quirks
  below.
- `GlobalUsings.cs`: all usings of the project.
- `Atom.ico` (the application icon) and `License.txt` (copied to the output directory).

Repository root: `Readme.md` (the only user documentation), `Changelog.md`, `License.txt` (MIT),
`Screenshot.PNG`, `.gitignore` and `.gitattributes`. There is no `Updating.md`, no `HowToUse.md`
and no test project.

## Build

```powershell
dotnet build src/QRNG.sln -c Release
```

- Single target framework `net10.0-windows` in the one project, no multi-targeting.
  `RuntimeIdentifiers` is `win-x64`, so the produced binary is 64 bit and needs a 64 bit
  `libqrng.dll`.
- All build properties live directly in `src/QRNG/QRNG.csproj`. There is **no**
  `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled, so every warning breaks the build, NuGet warnings (`NU****`)
  from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- `GitVersion.MsBuild` is the only package reference. Versions come from the git tags, for example
  `1.0.8-1` for the first commit after tag `1.0.8`. Never edit a version property or an assembly
  version by hand.
- Restore needs nuget.org. If a private feed is configured globally on the machine and answers 404
  for public packages, restore fails with `NU1301`. Then build with an explicit source:
  `dotnet build src/QRNG.sln --source https://api.nuget.org/v3/index.json`.
- **There are no tests.** There is no test project and no test data. A behaviour change is verified
  by building warning free and by starting the published executable, everything beyond the start of
  the form needs `libqrng.dll` and an account at the service. Never claim a run against the service
  happened without actually having one.

## Code conventions

Follow the surrounding code:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into `GlobalUsings.cs`, inside the existing `#pragma warning disable
  IDE0065` block, never at the top of a file. The editorconfig requires usings inside the namespace
  (`csharp_using_directive_placement=inside_namespace:warning`), which global usings cannot satisfy,
  that is what the pragma is for. Do not add other pragmas. The comment text in that block is German
  because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`).
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.
- User visible strings in `Main.cs` are English and hardcoded, several of them as verbatim strings
  (`@"Warning"`) so that the analyzer does not ask for localization. There is no language file and
  no resource based localization in this project.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **`libqrng.dll` is not in the repository.** It comes from the HU Berlin service and has to sit
  next to `QRNG.exe`. Without it every call fails, which is what the "loading library libQRNG.dll
  failed" path in `ButtonConnectClick` is for. `.gitignore` covers `*.exe` but not `*.dll`, so a
  copy dropped into the tree would show up as an untracked file, do not commit it.
- **The class `QRNG` lives in the namespace `QRNG`.** Call sites therefore read
  `QRNG.qrng_connect(...)`, which resolves to the class, not the namespace. Renaming either one
  touches every call site in `Main.cs`.
- **`LIBQRNG.cs` keeps the naming of the native API.** `qrng_connect`, `qrng_get_int_array`,
  `qrng_error_strings` and so on are snake_case on purpose, the `DllImport` names have to match the
  exports of `libqrng.dll` and the array is kept next to them. Do not "fix" that to PascalCase.
  The odd `//{+ ... }` and `//{= ... }` comment markers are leftovers of the HU Berlin sample, they
  carry the original documentation text and are kept.
- **Error codes are array indices.** `qrng_error_strings[returnValue]` maps the return code of a
  native call to its name. Every call site wraps that in a `try`/`catch` because a code outside the
  array throws, the fallback prints the raw number. That is the intended safety net, not dead code.
- **`Main.Designer.cs` is generated.** Block-scoped namespace, fully qualified type names, a German
  region comment and a control named `Memo` that is a `ListBox`, not a text box. Leave the file to
  the designer, the conventions above apply to hand written code.
- **`src/Atom.ico` is an unused duplicate** of `src/QRNG/Atom.ico`, byte for byte identical. The
  `ApplicationIcon` in the project file resolves relative to the project directory, so only the copy
  inside `src/QRNG` is used. The same holds for `License.txt`, which exists in the root and in
  `src/QRNG`, where it is copied to the output directory.
- **The Readme publishes a demo account** for the service (a throwaway address at `tempr.email`).
  That is deliberate, the account exists so that the demo can be tried out. Do not treat it as a
  leaked secret and do not put real credentials there.
- **AppVeyor badge without CI in the repository.** `Readme.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
- **`src/QRNG.sln.DotSettings`** is tracked and holds nothing but a ReSharper user dictionary
  (`H_00E4mmer`, `libqrng`, `QRNG`). Leave it alone.
- **`.gitattributes` sets `* text=auto`** and every rule of the Visual Studio template below it is
  commented out. Any binary file that must not be normalized needs its own rule.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.8.0 (2026-08-15)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.8`, `1.0.7`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.8.0`), the tag has three (`1.0.8`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.8-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
