# Architecture

## Context

DAX Formatter is a service that formats DAX and reports its syntax errors. This repository holds two clients of its REST API ([`rest-api.md`](rest-api.md)): a .NET library that applications embed, and a stdio MCP server that AI clients start on the user's machine with `npx`. The service, its REST API and its remote MCP server are maintained elsewhere. How to connect an AI client to either MCP server is documented only on SQLBI Docs ([remote](https://docs.sqlbi.com/dax-formatter/mcp-http), [stdio](https://docs.sqlbi.com/dax-formatter/mcp-stdio)).

## Packages

Each package lives in its language folder and builds with that folder's toolchain. The repository root has no toolchain files, only governance, documentation and CI.

- **`Dax.Formatter`**, in `dotnet/`. `DaxFormatterClient` formats one DAX text or thousands in a single call. It splits a large call into requests, retries transient failures and returns one result per text. One solution holds the library and its tests. The usage examples are in the package readme.
- **`@sqlbi/daxformatter-mcp`**, in `typescript/packages/daxformatter-mcp/`. It has one read-only tool, `format_dax`, which sends all the expressions in one request. It calls the service through its own TypeScript port of the client in `src/daxformatter/`. The port isn't published on its own. It predates the design rules below and doesn't follow them yet.

Each client implements the REST contract separately, and [`rest-api.md`](rest-api.md) is the only description of that contract.

## Client design rules

These rules apply to the .NET client and to any port of it. They are deliberate choices: if a change contradicts one, stop and ask. The .NET code is the reference implementation, and the JSON fixtures in `dotnet/tests/Dax.Formatter.Tests/Fixtures/` are the cases every client has to pass.

- **The public API doesn't mirror the REST contract.** Wire types stay internal, so the contract can change without breaking callers.
- **Every call states the kind of its text, and there is no default.** `Expression` is the DAX of one model object, user-defined functions included. `Auto` sends the text as is, for a query or for text of unknown kind. Neither is safe as a default: an expression sent as is can come back wrongly formatted, with no error.
- **There are no other kinds.** The client recognizes a function body on its own, so there is no `Function`. `Query` is reserved for when the service can verify that a text is a query.
- **A syntax error is a result, not an exception.** Service and network failures throw one exception type that carries a reason. When the caller cancels, the call throws the language's own cancellation exception.
- **A batch is all or nothing.** It returns one result per input, in input order, or it throws. There are no partial results, and no option changes whether a call throws.
- **A result can carry the caller's own object**, so callers never match results to inputs by position.
- **The public API only grows by addition.** New overloads and properties are fine. An existing signature or return type never changes.
- **Enums can gain values in a minor version.** The client rejects a kind or style it doesn't know. It leaves out a model-info value it doesn't know, because model info only feeds usage statistics and must never fail a call. In TypeScript and Python, the enums that the client returns are open types.
- **Public types have to work for every consumer.** In .NET that means no `record`, `init` or `required`, which C# 7.3 projects can't use, and no tuples. There is no interface next to the client: its methods are virtual, so a test can override them. The API is async only, and the package takes no new dependencies.
- **The client calls only the endpoint that takes several texts.** That endpoint formats DAX only, so the client doesn't format MDX.
- **Error positions are zero-based and refer to the text the caller passed in.** The column is an index into the line, in the unit the language indexes strings by: UTF-16 code units in .NET and TypeScript, code points in Python.

## Cross-cutting rules

- **Privacy.** The DAX text goes to the service, which does the formatting. Server and database names never leave the client: it sends their hashes instead ([hashing](rest-api.md#hashing-of-server-and-database-names)).
- **Caller identity.** Each request names the calling application and its version, for usage statistics. The MCP server adds the name and version of the AI client ([caller identity](rest-api.md#caller-identity)).
- **Errors.** A DAX syntax error is a normal result. Only transport failures, timeouts, non-success HTTP statuses and responses a client can't use are errors ([errors](rest-api.md#errors)).
- **Tests.** Both test suites run offline: the .NET tests answer from a fake `HttpMessageHandler`, and the MCP tests replace `fetch`. The .NET tests that call the live service are skipped unless requested ([`dotnet/AGENTS.md`](../../dotnet/AGENTS.md)). They check the answers recorded in the fixtures against the service.

## Deployment

Each package has its own version, tags and release workflow. Nerdbank.GitVersioning (NBGV) reads the version from the package's `version.json`, and only a build from `master` gets a version without a commit suffix.

- **`Dax.Formatter`.** `dotnet/version.json` holds the full three-part version, written by hand ([rules](../../dotnet/AGENTS.md#version)). The git height, counted over `./src/Dax.Formatter`, only shows up as the fourth number of the file version. The NBGV MSBuild package referenced in `dotnet/Directory.Build.props` stamps the version. `dotnet-release-dax-formatter.yml` publishes to nuget.org with Trusted Publishing.
- **`@sqlbi/daxformatter-mcp`.** `typescript/packages/daxformatter-mcp/version.json` holds two numbers, and NBGV adds the git height as the third. The path filter is `.`, so any change in the package folder, its README included, raises the version. `package.json` carries a placeholder version, which `nbgv-setversion` from the `nerdbank-gitversioning` npm package overwrites at release. `typescript-release-daxformatter-mcp.yml` publishes to npm with provenance.
- **Tags** are `<published id>-v<version>`, where the id is the NuGet package id or the npm name without its `@sqlbi/` scope: `Dax.Formatter-v2.0.0`, `daxformatter-mcp-v0.2.1-beta`. Older tags are `v<version>` for the .NET client and `DaxFormatter_MCP_v<version>` for the MCP server, and they stay as they are.
- **Release workflows** are started by hand and run only from `master`. Each one reads the version from the same copy of NBGV that stamps the package, because two NBGV versions can compute different heights for the same commit. After publishing to the registry, the workflow creates a draft GitHub release. The notes that GitHub generates include pull requests for other packages, so a maintainer trims them and checks the flags before publishing the draft: "Latest" for the .NET client, "Pre-release" for the MCP server.
- **CI workflows**, `dotnet-ci.yml` and `typescript-ci.yml`, run on pull requests and pushes to `master` that touch their language folder or their own file, and can also be started by hand. Their job ids start with the language, so every check name is unique across workflows.
- A required check that a path filter skips stays pending and blocks merging ([Troubleshooting required status checks](https://docs.github.com/en/pull-requests/how-tos/merge-and-close-pull-requests/troubleshooting-required-status-checks)), so a required check has to come from a job that runs on every pull request.
