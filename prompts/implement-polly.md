# Task: Complete Polly.Core implementation (Commit0-Sharp)

Implement [Polly.Core](https://www.pollydocs.org/) — resilience pipelines for .NET.

## Visible requirements

| Path | Purpose |
|------|---------|
| `spec/polly.md` | Human-readable spec (upstream README) |
| `test/polly/Polly.Specs/Features/*.feature` | Runnable Gherkin scenarios |
| `repos/polly/src/Polly.Core/` | **Your implementation** |
| `docs/polly-plan.md` | Phased plan |

## Commands

```bash
./scripts/test-specs.sh polly
./scripts/test.sh repos polly
dotnet build repos/polly/src/Polly.Core/Polly.Core.csproj -c Release
```

## Constraints

1. Implement behavior from Gherkin + `spec/polly.md`
2. Edit **only** `repos/polly/src/Polly.Core/**/*.cs`
3. Do **not** read `../commit0-sharp-oracle/`
4. Do **not** edit `Polly.Testing` or `test/polly/Polly.Specs/Scenarios/`

## Scale

This is the largest Commit0-Sharp repo: **777 hidden tests**, **~486 visible scenarios**. Work in phases from [polly-plan.md](../docs/polly-plan.md).

## Gherkin format

```gherkin
@hidden-test:CircuitBreaker/CircuitBreakerStrategyOptionsTests.Validate
Scenario: validate
  When I execute this scenario
```

Each step delegates to synced oracle test logic in `Scenarios/`.
