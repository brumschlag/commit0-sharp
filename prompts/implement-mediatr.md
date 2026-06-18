# Task: Complete MediatR implementation (Commit0-Sharp)

Implement [MediatR](https://github.com/LuckyPennySoftware/MediatR) — in-process mediator for commands, queries, notifications, and streams with Microsoft.Extensions.DependencyInjection registration.

## Visible requirements

| Path | Purpose |
|------|---------|
| `spec/mediatr.md` | Human-readable README spec |
| `test/mediatr/MediatR.Specs/Features/*.feature` | **Runnable Gherkin scenarios** |
| `repos/mediatr/src/MediatR/` | **Your implementation** |
| `docs/mediatr-plan.md` | Phased plan |

## Commands

```bash
# Primary feedback — visible Reqnroll tests
./scripts/test-specs.sh mediatr

# Final grade — hidden oracle xUnit (you cannot read these tests)
./scripts/test.sh repos mediatr

# Build library
dotnet build repos/mediatr/src/MediatR/MediatR.csproj -c Release
```

## Constraints

1. Implement behavior described in Gherkin features and `spec/mediatr.md`
2. Edit **only** `repos/mediatr/src/MediatR/**/*.cs`
3. Do **not** read `../commit0-sharp-oracle/`
4. Do not edit `test/mediatr/MediatR.Specs/Scenarios/` (synced harness)

## Gherkin format

Each scenario has one step and a traceability tag:

```gherkin
@hidden-test:SendTests.Should_resolve_main_handler @send
Scenario: should resolve main handler
  When I execute this scenario
```

Duplicate class names use folder prefixes:

```gherkin
@hidden-test:MicrosoftExtensionsDI/PipelineTests.Should_wrap_with_behavior @pipeline
Scenario: should wrap with behavior
  When I execute this scenario
```

## Definition of done

- `./scripts/test-specs.sh mediatr` → all runnable scenarios pass (163/163)
- `./scripts/test.sh repos mediatr` → **173/173** runnable hidden tests pass (4 upstream skips remain)

## Hidden-only areas

These are graded but not in visible Gherkin — infer from hidden test failures:

- `Licensing/` (8 runnable tests)
- `ServiceFactoryTests` (3 tests)

See [docs/mediatr-trd.md](../docs/mediatr-trd.md) for coverage details.
