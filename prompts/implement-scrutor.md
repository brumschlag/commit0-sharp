# Task: Complete Scrutor implementation (Commit0-Sharp)

Implement [Scrutor](https://github.com/khellang/Scrutor) — assembly scanning and service decoration for `Microsoft.Extensions.DependencyInjection`.

## Visible requirements

| Path | Purpose |
|------|---------|
| `spec/scrutor.md` | Human-readable README spec |
| `test/scrutor/Scrutor.Specs/Features/*.feature` | **Runnable Gherkin scenarios** |
| `repos/scrutor/src/Scrutor/` | **Your implementation** |
| `docs/scrutor-plan.md` | Phased plan |

## Commands

```bash
# Primary feedback — visible Reqnroll tests
./scripts/test-specs.sh

# Final grade — hidden oracle xUnit (you cannot read these tests)
./scripts/test.sh repos scrutor

# Build library
dotnet build repos/scrutor/src/Scrutor/Scrutor.csproj -c Release
```

## Constraints

1. Implement behavior described in Gherkin features and `spec/scrutor.md`
2. Edit **only** `repos/scrutor/src/Scrutor/**/*.cs`
3. Do **not** read `../commit0-sharp-oracle/`
4. Do not edit `test/scrutor/Scrutor.Specs/Scenarios/` (synced harness)

## Gherkin format

Each scenario has one step and a traceability tag:

```gherkin
@hidden-test:ScanningTests.Scan_TheseTypes @scanning
Scenario: scan these types
  When I execute this scenario
```

## Definition of done

- `./scripts/test-specs.sh` → all runnable scenarios pass
- `./scripts/test.sh repos scrutor` → 80/80 hidden tests pass
