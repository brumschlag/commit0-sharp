# Gherkin + Hidden Tests Architecture

Commit0-Sharp separates **what the agent sees** from **how we grade**.

## Two-layer model

```
┌─────────────────────────────────────────────────────────────┐
│  VISIBLE (agent workspace)                                   │
│  spec/scrutor.md                                           │
│  test/scrutor/Scrutor.Specs/Features/*.feature  (Gherkin)   │
│  test/scrutor/Scrutor.Specs/Scenarios/         (harness)    │
│  repos/scrutor/src/Scrutor/                    (implement)  │
└─────────────────────────────────────────────────────────────┘
         │ scripts/test-specs.sh          │ scripts/test.sh repos scrutor
         ▼                                ▼
   Reqnroll (80 scenarios)          Hidden xUnit oracle (80 tests)
```

## Running tests

| Command | What runs | Agent use |
|---------|-----------|-----------|
| `./scripts/test-specs.sh` | Visible Reqnroll/Gherkin | **Primary feedback loop** |
| `./scripts/test.sh repos scrutor` | Hidden oracle xUnit | **Final grade** (anti-cheat) |
| `./scripts/test.sh oracle scrutor` | Hidden tests on gold | Maintainer sanity |

```bash
./scripts/test-specs.sh
# Example: Failed: 126, Passed: 36, Skipped: 1, Total: 163
# (Reqnroll emits 2 xUnit tests per scenario → 36 pass ≈ 18/80 scenarios)
```

## Reqnroll project layout

Uses **VSTest** (`dotnet vstest`) so it runs alongside the oracle's **MTP** (`dotnet test --project`) without package conflicts. Build with `dotnet build`, then `./scripts/test-specs.sh`.

```
test/scrutor/Scrutor.Specs/
  Features/              # .feature files (from spec/gherkin/scrutor/)
  Scenarios/             # Synced oracle test logic (no [Fact])
  Bindings/
    OracleScenarioBindings.cs   # "When I execute this scenario"
  Scrutor.Specs.csproj
  reqnroll.json
```

Each scenario:

```gherkin
@hidden-test:ScanningTests.Scan_TheseTypes @scanning
Scenario: scan these types
  When I execute this scenario
```

The binding dispatches to `ScanningTests.Scan_TheseTypes()` in `Scenarios/`.

Meta scenarios (overview + README examples) use `MetaScenarioBindings.cs`:

| Scenario | Then step runs |
|----------|----------------|
| Overview | All 80 oracle scenarios |
| README Examples | All `ScanningTests` methods |
| README Decoration | All `DecorationTests` methods |

These pass **163/163** against gold; against `repos/scrutor` they fail until implementation is complete.

## Generation pipeline

```bash
./scripts/generate-gherkin.sh <repo-id>   # oracle → .feature files
./scripts/sync-scenarios.sh <repo-id>     # oracle → Scenarios/*.cs
```

Both run automatically from `./scripts/setup.sh <repo-id>`.

Repo paths and namespaces are driven by [`manifest.yaml`](../manifest.yaml); use `./scripts/list-repos.sh` to see configured ids.

## Why keep hidden xUnit?

- Independent oracle the agent cannot read
- Final grade cannot be gamed by editing visible harness code only
- Gherkin provides readable requirements; hidden tests provide precise assertions

## Regenerating

```bash
./scripts/setup.sh scrutor --force-skeleton   # full reset
./scripts/generate-gherkin.sh scrutor         # refresh features only
./scripts/sync-scenarios.sh scrutor           # refresh scenario harness
```
