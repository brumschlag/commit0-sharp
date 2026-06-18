# PRD: Polly (Commit0-Sharp)

## Summary

Third Commit0-Sharp benchmark repo: [Polly.Core](https://github.com/App-vNext/Polly) — resilience pipelines (retry, circuit breaker, timeout, hedging, fallback, rate limiting, chaos).

**Scope:** `Polly.Core` only. `Polly.Testing` ships as oracle gold in the agent workspace for test assertions; agents implement `repos/polly/src/Polly.Core/`.

Related: [polly-trd.md](./polly-trd.md) · [polly-plan.md](./polly-plan.md) · [../prompts/implement-polly.md](../prompts/implement-polly.md)

## Why Polly after MediatR?

| Dimension | Scrutor | MediatR | Polly.Core |
|-----------|---------|---------|------------|
| Hidden tests | 80 | 173 | **777** |
| Gherkin scenarios (`[Fact]`) | ~80 | ~133 | **~486** |
| Core challenge | DI scanning | Pipelines + messaging | Async resilience + state machines |
| Lines of library code | ~3k | ~5k | **~2.4k** (dense logic) |

Polly is **harder** than MediatR by test volume and concurrency/timing edge cases, even though the public API surface is smaller.

## Success metrics

| Metric | Target |
|--------|--------|
| Hidden grade | **777 / 777** on `test/Polly.Core.Tests` |
| Visible specs | All tagged Gherkin scenarios pass |
| Oracle sanity | `./scripts/test.sh oracle polly` → 777/777 |
| Agent constraint | Edit only `repos/polly/src/Polly.Core/**/*.cs` |

## Non-goals

- Implementing `Polly.Extensions`, `Polly.RateLimiting`, or legacy `Polly` package
- Changing upstream tests
- Performance tuning beyond correctness

## Users

Same as Scrutor/MediatR: **agent** (implement + `./scripts/test-specs.sh polly`), **evaluator** (hidden grade), **maintainer** (oracle sanity + harness).

## Acceptance criteria

1. `./scripts/setup.sh polly` produces skeleton + Gherkin + scenario harness
2. Oracle passes 777/777 before skeleton reset
3. Skeleton compiles; visible specs show partial pass baseline
4. Documented phased plan in [polly-plan.md](./polly-plan.md)
