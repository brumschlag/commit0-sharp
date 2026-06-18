# Contributing to Commit0-Sharp

## Layout

- **Harness** (this repo): specs, Gherkin, Reqnroll projects, scripts, tools.
- **Oracle** (not published): cloned by `setup.sh` to `../commit0-sharp-oracle` by default. Contains upstream libraries at pinned commits and hidden xUnit tests.

## First-time setup

```bash
./scripts/list-repos.sh
./scripts/setup.sh <repo-id>    # clones oracle + stubs repos/<repo-id>/
```

Optional: copy `oracle.path.example` to `oracle.path` if the oracle lives elsewhere.

## Running tests

| Command | Purpose |
|---------|---------|
| `./scripts/test-specs.sh <repo-id>` | Visible Reqnroll feedback |
| `./scripts/test.sh oracle <repo-id>` | Hidden tests on gold oracle |
| `./scripts/test.sh repos <repo-id>` | Hidden grade for `repos/<repo-id>/` |

## Regenerating Gherkin

After changing oracle tests or specs:

```bash
./scripts/setup.sh <repo-id>           # refresh spec + sync scenarios
./scripts/generate-gherkin.sh <repo-id> # or full setup
```

## Adding a new benchmark repo

1. Add an entry to `manifest.yaml` (upstream URL, pinned commit, paths).
2. Create `test/<repo>/...Specs/` (Reqnroll project, `harness.json`, Bindings).
3. Run `./scripts/setup.sh <repo-id>`.
4. Document in `docs/<repo>-prd.md` / `docs/<repo>-trd.md`.

## Publication / agent workspaces

`repos/<repo-id>/` ships as **stubbed skeletons** (no solutions). To reset:

```bash
./scripts/setup.sh <repo-id> --force-skeleton
```

Do not commit completed implementations to `main`.
