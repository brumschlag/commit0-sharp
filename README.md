# Commit0-Sharp

Commit0-style **library-from-scratch** benchmarks for .NET. First pilot: [Scrutor](https://github.com/khellang/Scrutor).

Repos are declared in [`manifest.yaml`](manifest.yaml). Scripts take a **repo id** (see `./scripts/list-repos.sh`).

## Layout

```
commit0-sharp/
  manifest.yaml                   # repo registry (oracle paths, specs, workspaces)
  spec/<repo>.md
  spec/gherkin/<repo>/            # generated Gherkin source
  test/<repo>/...Specs/           # visible Reqnroll runner + Features/
  repos/<repo>/src/...            # agent implements here
```

See [docs/gherkin-architecture.md](docs/gherkin-architecture.md).

## Quick start

```bash
./scripts/list-repos.sh

./scripts/setup.sh scrutor
./scripts/setup.sh mediatr
./scripts/setup.sh polly

./scripts/test.sh oracle scrutor    # hidden tests on gold (80/80)
./scripts/test-specs.sh scrutor     # visible Gherkin (163/163 on gold)
./scripts/test.sh repos scrutor     # hidden oracle grade

./scripts/test.sh oracle mediatr    # hidden tests on gold (173/173, 4 skipped)
./scripts/test-specs.sh mediatr     # visible Gherkin (163/163 on gold)
./scripts/test.sh repos mediatr     # hidden oracle grade

./scripts/test.sh oracle polly      # hidden tests on gold (777/777)
./scripts/test-specs.sh polly       # visible Gherkin (~488 on gold)
./scripts/test.sh repos polly       # hidden oracle grade

./scripts/generate-gherkin.sh <repo-id>   # refresh .feature files from oracle
```

## Agent vs grader

| Role | Reads | Runs |
|------|-------|------|
| Agent | `spec/`, `test/<repo>/.../Features/` | `./scripts/test-specs.sh <repo-id>` |
| Final grade | — | `./scripts/test.sh repos <repo-id>` |

**Scrutor docs:** [PRD](docs/scrutor-prd.md) · [TRD](docs/scrutor-trd.md) · [Plan](docs/scrutor-plan.md) · [Prompt](prompts/implement-scrutor.md)

**MediatR docs:** [PRD](docs/mediatr-prd.md) · [TRD](docs/mediatr-trd.md) · [Plan](docs/mediatr-plan.md) · [Prompt](prompts/implement-mediatr.md)

**Polly docs:** [PRD](docs/polly-prd.md) · [TRD](docs/polly-trd.md) · [Plan](docs/polly-plan.md) · [Prompt](prompts/implement-polly.md)

**Shared:** [Gherkin architecture](docs/gherkin-architecture.md)

## Adding a repo

1. Add an entry to `manifest.yaml` (clone URL, pinned commit, paths, specs project, namespace rewrites if needed).
2. Create the Reqnroll specs project under `test/<repo>/` (Bindings, `harness.json`, `reqnroll.json`).
3. Run `./scripts/setup.sh <repo-id>`.

MediatR is configured at **v14.1.0** (`82852933`). Visible harness: **163** Reqnroll tests / **133** Gherkin scenarios. Hidden grade: **173/173** runnable (4 upstream skips). Licensing and `ServiceFactoryTests` are hidden-only — see [docs/mediatr-trd.md](docs/mediatr-trd.md).

Polly is configured at **`987b2074`** (Polly v8 line). Scope: **`Polly.Core` only**. Hidden grade: **777/777**. Visible harness: **~486** Gherkin scenarios from Facts + README examples — see [docs/polly-trd.md](docs/polly-trd.md).

## Regenerating workspace

```bash
./scripts/setup.sh scrutor --force-skeleton
```

Wipes `repos/scrutor`, re-stubs library, regenerates Gherkin. Does not include xUnit tests in the agent tree.

## Oracle (not in this repo)

Hidden tests and upstream gold code live outside this repository. `setup.sh` clones pinned upstream commits into `../commit0-sharp-oracle` by default (override with `oracle.path` or `COMMIT0_SHARP_ORACLE`). See [CONTRIBUTING.md](CONTRIBUTING.md).
