# AGENTS.md

npm packages, one folder each under `packages/`. Today there is one: `packages/daxformatter-mcp`, the stdio MCP server `@sqlbi/daxformatter-mcp`, with its own TypeScript port of the DAX Formatter client in `src/daxformatter/`. The root [`AGENTS.md`](../AGENTS.md) applies too.

## Commands

Run from the package folder. There are no npm workspaces, so each package installs and builds on its own.

```bash
cd packages/daxformatter-mcp
npm ci
npm run typecheck
npm run build
npm test
npm pack --dry-run
# The version a release would publish. Off an up-to-date master it has a commit suffix.
# The nbgv CLI needs .NET on the PATH.
npx --no nbgv get-version --variable NpmPackageVersion
```

- Use a current release of the Node.js major set in `.github/workflows/typescript-ci.yml`. The build and test tools need a newer Node.js than the published package, which keeps working on the versions in `engines`.
- `npm pack --dry-run` must still list only `dist/**`, `README.md` and `package.json`.

## Rules

- Ask before changing `name`, `bin`, `files` or `engines` in `package.json`, or the tool's name, description, input schema or output schema: AI clients depend on them.
- Never set `version` in `package.json`. It holds a placeholder, and the release workflow writes the real version.
- Any change in the package folder, the README included, raises the package's version ([how](../docs/design/architecture.md#deployment)).
- Never write to stdout outside the MCP protocol: stdout carries the stdio transport. Log to stderr.
- Tests never call the network. Inject a mock `fetch` or `DaxFormatServiceFactory`, as the existing tests do.
- The package README is written for npm: only what a package user needs, with absolute URLs only. How to connect an AI client is documented on SQLBI Docs ([stdio](https://docs.sqlbi.com/dax-formatter/mcp-stdio), [remote](https://docs.sqlbi.com/dax-formatter/mcp-http)), and the README just links there.
