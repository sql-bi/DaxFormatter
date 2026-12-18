# AGENTS.md

The .NET client library `Dax.Formatter`, published on NuGet, and its tests. The root [`AGENTS.md`](../AGENTS.md) applies too.

## Commands

Run from `dotnet/`, not from the repository root: only there does the `dotnet` CLI find the SDK pinned in `global.json`.

```bash
dotnet build ./Dax.Formatter.sln --configuration Release
dotnet test ./tests/Dax.Formatter.Tests/Dax.Formatter.Tests.csproj --configuration Release
dotnet pack ./src/Dax.Formatter/Dax.Formatter.csproj --configuration Release
# The version a release would publish. Off an up-to-date master it has a commit suffix.
dotnet msbuild ./src/Dax.Formatter/Dax.Formatter.csproj -restore -target:GetBuildVersion -getProperty:NuGetPackageVersion
```

- Build, tests and pack must finish with no warnings. Fix a warning: don't suppress it, lower `AnalysisMode` or `AnalysisLevel`, or run `dotnet format`.
- The test project also targets `net472`, which runs only on Windows. Elsewhere, add `--framework net10.0` to `dotnet test`.
- The tests run offline. The ones in `tests/Dax.Formatter.Tests/Live/` call the live service and are skipped unless `DAXFORMATTER_LIVE_TESTS` is set. To run only those, add `--filter "Category=Live"`. Run them whenever a change touches what the client sends or how it reads a response.
- If a live test fails while the offline tests pass, the service has changed. Say so, and don't edit a fixture to make the test pass.

## Rules

- Ask before changing `Directory.Build.props`, a package reference, a target framework or the public API. `PublicApiTests` fails when the public API changes: update `PublicApi.approved.txt` only once the change is approved.
- Never edit `global.json` or `nuget.config` to make a build pass.
- Tests never call the network outside `Live/`. Use `FormatterHarness` and the `Respond` responders, as the existing tests do.
- The answers in `tests/Dax.Formatter.Tests/Fixtures/` are recorded from the service, never written by hand.
- Follow the root `.editorconfig` in the lines you change, and don't reformat the rest of the file.
- Above a type or a member, write XML documentation (`<summary>`, `<remarks>`, `<returns>`), never a `//` comment. `//` comments go only inside method bodies. Document every public member, and an internal one only when its signature doesn't say enough.
- Tests use xUnit 2 with hand-written fakes and no mocking library. In a test, `ConfigureAwait(true)` satisfies both CA2007 and xUnit1030.
- When the public API or the client's behavior changes, update `README.md` in this folder, which ships inside the package. Nothing compiles its code examples, so check them by hand.
- A new test project must be added to the test step of `dotnet-ci.yml` and of the release workflow, which name the project they run.

## Version

`version.json` holds the next version to publish, written by hand as three numbers.

- Right after a release, a one-line pull request raises the patch number: `2.0.0` → `2.0.1`.
- A pull request that adds a feature sets the minor number, and one with a breaking change sets the major number.
- A preview is written out in full: `2.0.0-beta.1`, `2.0.0-beta.2`, then `2.0.0`.
- After changing it, check on an up-to-date `master` that the version command above prints the same version.

## Pitfalls

- The library targets `netstandard2.0` and `net10.0`, and the tests also run it on .NET Framework. An API that only .NET 10 has needs an `#if NET` branch or a polyfill in `src/Dax.Formatter/Polyfills/`. Analyzers on one target can ask for something the other lacks, so build both before trusting a fix.
- Local builds aren't strong-named. The build signs only when `src/Dax.Formatter/DaxFormatter.snk` exists, and only the release workflow writes that file. If its path changes in `Directory.Build.props`, change it in `dotnet-release-dax-formatter.yml` too: a mismatch builds an unsigned package with no error.
- `version.json` must never be identical to the root `version.json` that existed before the move to `dotnet/` (`git show 6df1bf0^:version.json`: version `1.2`, path filter `src/Dax.Formatter`). While the two match, NBGV computes the height from the old root. Keep the path filter `./src/Dax.Formatter`.
