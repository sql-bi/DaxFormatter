# AGENTS.md

Client packages for the DAX Formatter service: the .NET library `Dax.Formatter` (NuGet) in `dotnet/`, and the stdio MCP server `@sqlbi/daxformatter-mcp` (npm) in `typescript/packages/daxformatter-mcp/`. The service itself is maintained elsewhere.

Each language folder builds and tests on its own. Its commands and rules are in [`dotnet/AGENTS.md`](dotnet/AGENTS.md) and [`typescript/AGENTS.md`](typescript/AGENTS.md).

## Rules

- Work on a branch, never on `master`. Commits and pull requests follow [`CONTRIBUTING.md`](CONTRIBUTING.md#commits-and-pull-requests).
- Ask before changing `.github/workflows/`, `.github/dependabot.yml`, `.github/CODEOWNERS`, a `version.json`, a package id, a tag or release convention, the wire format of a request or response, or a dependency.
- Never commit a secret, a token or a signing key. Never force-push `master`, move or delete a tag, or run a release workflow unless asked.
- This repository is public. Never put the name of a private repository, an internal host, a cloud resource or a private package feed in a file, a commit message or a pull request.
- The [client design rules](docs/design/architecture.md#client-design-rules) are binding. If a change contradicts one, stop and ask.
- Document only what the code can't show. The reason behind a piece of code goes in a comment next to it. Don't add decision records, plans or documents that describe the code.

## Before you finish

- The build and the tests pass in every language folder you changed.
- Every relative link in the Markdown files you changed resolves.
- The documents your change affects are up to date:
  - the REST contract → [`docs/design/rest-api.md`](docs/design/rest-api.md) and every implementation it lists;
  - the packages, their versions and releases, or a client design rule → [`docs/design/architecture.md`](docs/design/architecture.md);
  - planned work → [`docs/backlog.md`](docs/backlog.md), where a new item takes the `Next ID` and IDs are never reused.

## Workflows

- Name a workflow `<language>-ci.yml` or `<language>-release-<package>.yml`, set its `name:` to the file name without `.yml`, and start CI job ids with the language, such as `dotnet-build-and-test`.
- Follow GitHub's [secure use reference](https://docs.github.com/en/actions/reference/security/secure-use): pin each action to a full commit SHA with the version in a comment on the same line, set `permissions: contents: read` at the top and grant write permissions only to the job that needs them, pass expressions to scripts through `env`, and set `persist-credentials: false` on every checkout.
- Renaming the .NET CI workflow breaks the badge in `dotnet/README.md`. A new or renamed .NET release workflow needs a nuget.org Trusted Publishing policy for its file name, which a maintainer adds before the next release.

## Adding a package

Put it in its language folder with its own `version.json`. Then add a release workflow, the command that prints its version in the language folder's `AGENTS.md`, a `.github/dependabot.yml` entry if none covers its folder, an option in the component dropdown of the issue forms, a row in the package table of `README.md`, and its description in [`docs/design/architecture.md`](docs/design/architecture.md).
