# TRD: Polly (Commit0-Sharp)

Technical requirements for the Polly.Core benchmark.

Product context: [polly-prd.md](./polly-prd.md). Phases: [polly-plan.md](./polly-plan.md).

## Layout

```
commit0-sharp/
├── manifest.yaml                         # polly entry (pinned 987b2074)
├── spec/polly.md                         # upstream README
├── spec/gherkin/polly/*.feature          # generated (~486 scenarios)
├── test/polly/Polly.Specs/
│   ├── Features/                         # runnable Gherkin
│   ├── Scenarios/                        # synced from Polly.Core.Tests
│   ├── Support/Polly.TestUtils/          # synced test helpers (not implemented)
│   └── Bindings/
└── repos/polly/
    └── src/
        ├── Polly.Core/                   # agent implements (stubbed)
        └── Polly.Testing/                # oracle gold (do not edit)
```

## Grading

| Command | Purpose |
|---------|---------|
| `./scripts/test-specs.sh polly` | Visible Reqnroll feedback |
| `./scripts/test.sh repos polly` | Hidden grade (777 tests) |
| `./scripts/test.sh oracle polly` | Maintainer sanity |

## Test inventory (pinned commit)

| Layer | Count |
|-------|-------|
| Hidden `[Fact]` + `[Theory]` expansions | **777** runnable |
| Gherkin `@hidden-test:` scenarios | **~486** (Facts only; Theories excluded) |
| Visible Reqnroll total | **~488+** (includes overview + README examples) |

## SDK note

Upstream pins SDK `10.0.301`. Commit0-Sharp overrides workspace `global.json` to **10.0.100** with `rollForward: latestFeature` via `sdk_version_override` in `manifest.yaml`.

## Companion packages

| Package | Role |
|---------|------|
| `Polly.Testing` | Pipeline composition assertions — stays in workspace as gold |
| `Polly.TestUtils` | Test helpers — copied to visible specs `Support/` only |

## Subsystem map (implementation order)

1. **Core types** — `Outcome`, `ResilienceContext`, `ResilienceProperties`, pools
2. **Pipeline builder** — `ResiliencePipelineBuilder`, validation, strategy registration
3. **Pipeline execution** — sync/async `ResiliencePipeline` / `ResiliencePipeline<T>`
4. **Strategies** — Retry, CircuitBreaker, Timeout, Fallback, Hedging, RateLimiter, Chaos
5. **Registry** — `ResiliencePipelineRegistry`, keyed pipelines
6. **Predicates** — `PredicateBuilder`, exception handling filters

## Visible vs hidden

- Gherkin covers every non-skipped `[Fact]` in `Polly.Core.Tests`
- `[Theory]` cases are hidden-only (still graded, no visible scenario)
- README examples become `@spec` meta scenarios
