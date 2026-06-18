# Implementation Plan: Polly.Core (Commit0-Sharp)

Phased plan for `repos/polly/src/Polly.Core/` until **777/777** hidden tests pass.

**Do not read the oracle.** Use `spec/polly.md`, `test/polly/Polly.Specs/Features/`, failing tests, and this plan.

Related: [polly-prd.md](./polly-prd.md) · [polly-trd.md](./polly-trd.md) · [../prompts/implement-polly.md](../prompts/implement-polly.md)

## Progress tracker

| Phase | Description | Hidden target | Status |
|-------|-------------|---------------|--------|
| 0 | Core types + empty pipeline | ~50/777 | Pending |
| 1 | Retry + outcome handling | ~200/777 | Pending |
| 2 | Circuit breaker + timeout | ~350/777 | Pending |
| 3 | Fallback + hedging | ~500/777 | Pending |
| 4 | Rate limiter + registry | ~650/777 | Pending |
| 5 | Chaos + edge cases | 777/777 | Pending |

*Run `./scripts/test.sh repos polly` for authoritative counts.*

## Phase loop

```bash
./scripts/test.sh repos polly
dotnet build repos/polly/src/Polly.Core/Polly.Core.csproj -c Release
./scripts/test-specs.sh polly
```

Report **before → after** pass count each session.

## Phase 0 anchor tests

- `OutcomeTests`
- `ResilienceContextTests`
- `ResilienceContextPoolTests`
- `ResiliencePipelineBuilderTests` (validation-only cases)

## Notes

- Prefer implementing strategy folders in dependency order (Utils → Strategy → feature folder)
- Time-based tests use `FakeTimeProvider` / `Microsoft.Extensions.TimeProvider.Testing`
- Do not edit `Polly.Testing` — it is graded as oracle gold
