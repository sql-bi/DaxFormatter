# Backlog

Next ID: B-25

User reports and requests live in [GitHub Issues](https://github.com/sql-bi/DaxFormatter/issues). An item here links its issue instead of copying it.

- B-1 Move the MCP workflows to a supported Node.js LTS. `typescript-ci.yml` and `typescript-release-daxformatter-mcp.yml` pin Node.js 20, which reached end of life in April 2026. Do this before the next MCP release, and leave `engines` in `package.json` alone: changing it changes the published package.
- B-2 Publish the MCP server with npm trusted publishing instead of a long-lived token. Needs B-1, because trusted publishing requires Node.js 22.14 and npm 11.5.1 or later.
- B-3 List the stdio server in the MCP registry, with a `server.json` whose `repository.subfolder` is `typescript/packages/daxformatter-mcp`.
- B-15 Run each release job in a GitHub environment that only `master` can deploy to, and name that environment in the nuget.org Trusted Publishing policy. Today only a branch check inside the workflow stops a release from another branch. Also remove the nuget.org policy that still names `release.yml`, the old name of the .NET release workflow.
- B-14 Fix the MCP tool description in `typescript/packages/daxformatter-mcp/src/format-tool.ts` and the comment in `src/daxformatter/types.ts`: both say `formatted` is null for invalid DAX, but the service returns an empty string.
- B-23 After 2.0.0 is on nuget.org, set `PackageValidationBaselineVersion` to `2.0.0` in `Dax.Formatter.csproj`, so that a pack fails on a breaking change ([package validation](https://learn.microsoft.com/dotnet/fundamentals/apicompat/package-validation/overview)).
- B-5 TypeScript client library in `typescript/packages/daxformatter`, ported from the .NET client and used by the MCP server in place of its own port. As part of it, move the shared fixtures to `spec/` and set up npm workspaces rooted at `typescript/`.
- B-7 Python client in `python/`.
