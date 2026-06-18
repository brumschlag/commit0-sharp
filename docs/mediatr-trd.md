# TRD: MediatR (Commit0-Sharp)

Technical requirements for the MediatR Commit0-Sharp benchmark: repository layout, grading contract, environment, test inventory, visible/hidden split, and subsystem map.

Product context: [mediatr-prd.md](./mediatr-prd.md). Implementation phases: [mediatr-plan.md](./mediatr-plan.md).

## System overview

```
commit0-sharp/                              # Agent workspace
├── AGENTS.md                               # Rules (no oracle access)
├── oracle.path                             # Points to ../commit0-sharp-oracle
├── manifest.yaml                           # Repo registry
├── spec/mediatr.md                         # Human-readable spec (upstream README)
├── spec/gherkin/mediatr/*.feature          # Generated Gherkin source
├── test/mediatr/MediatR.Specs/             # Visible Reqnroll runner
│   ├── Features/                           # Runnable Gherkin scenarios
│   ├── Scenarios/                          # Synced oracle test logic (no [Fact])
│   ├── Bindings/                           # Reqnroll step bindings + invoker
│   ├── ServiceFactoryCollectionBehavior.cs # xUnit collection (serial DI tests)
│   └── harness.json                        # Paths + readme example class map
├── repos/mediatr/                          # Agent edits here (src only)
│   └── src/MediatR/                        # Library under implementation
├── tools/GherkinGenerator                  # Oracle tests + spec → .feature
├── tools/SkeletonGenerator                 # Stubs method bodies
└── scripts/
    ├── setup.sh mediatr                    # Clone oracle + skeleton + gherkin
    ├── sync-scenarios.sh mediatr            # Oracle tests → Scenarios/
    ├── generate-gherkin.sh mediatr          # Regenerate .feature files
    ├── test-specs.sh mediatr                # Visible Reqnroll grade
    ├── test.sh oracle|repos mediatr        # Hidden xUnit grade
    └── grade-repos.sh

../commit0-sharp-oracle/                    # OUTSIDE workspace
└── mediatr/
    ├── src/MediatR/                        # Gold library
    └── test/MediatR.Tests/                 # Hidden xUnit (177 total, 173 runnable)
```

## Grading contract

### Agent feedback (visible)

```bash
./scripts/test-specs.sh mediatr
```

Runs Reqnroll scenarios in `test/mediatr/MediatR.Specs/`. Each scenario delegates to synced C# logic in `Scenarios/` via `@hidden-test:Class.Method` tags.

**Gold baseline:** 163/163 passed.

**Skeleton baseline:** compiles; ~30/163 pass (partial stubs).

### Agent final grade (hidden)

```bash
./scripts/test.sh repos mediatr
```

Runs **hidden** oracle xUnit tests against `repos/mediatr/src/MediatR/`. Agent never sees test source.

**Target:** 173/173 runnable passed (4 upstream skips remain skipped).

### Oracle sanity (maintainers / CI)

```bash
./scripts/setup.sh mediatr
./scripts/test.sh oracle mediatr
```

Must report **173 passed, 0 failed, 4 skipped**.

## Visible vs hidden coverage

| Layer | Count | Notes |
|-------|-------|-------|
| Gherkin `@hidden-test:` scenarios | 133 | Generated from oracle; excludes skipped Facts |
| Visible test run total | 163 | Includes Theory expansions, overview, README examples |
| Hidden runnable tests | 173 | Full oracle suite minus 4 `[Fact(Skip=...)]` |
| Hidden-only tests | ~11 | Licensing (8 runnable), ServiceFactory (3) |

The invoker only runs scenario methods tagged in `Features/*.feature`. Oracle-skipped tests (Lamar pipeline cases) are synced to `Scenarios/` but excluded from Gherkin and `InvokeAll`.

### Excluded from visible harness

Configured in `manifest.yaml`:

```yaml
scenario_excludes:
  - ServiceFactoryTests.cs
scenario_exclude_paths:
  - Licensing
```

Agents still must pass hidden licensing and service-factory tests to achieve 173/173.

## Agent-visible spec

| Path | Role |
|------|------|
| `spec/mediatr.md` | README-level API documentation |
| `test/mediatr/MediatR.Specs/Features/*.feature` | Runnable Gherkin scenarios |
| `docs/mediatr-plan.md` | Phased implementation guide |

Regenerate after oracle changes:

```bash
./scripts/sync-scenarios.sh mediatr
./scripts/generate-gherkin.sh mediatr
```

See [gherkin-architecture.md](./gherkin-architecture.md).

## Environment

| Component | Version / note |
|-----------|----------------|
| .NET SDK | **10.0** (via repo `global.json` when present) |
| Visible test TFM | **net10.0** |
| Hidden test TFM | **net10.0** |
| Library TFMs | net462, netstandard2.0, net8.0, net10.0 |
| Visible test framework | Reqnroll + xUnit v3 |
| Hidden test framework | xUnit v2 (classic) |
| Pinned upstream | `82852933fc6f62c513c43bde41fe70400584881f` (v14.1.0) |

### Build commands

```bash
dotnet build repos/mediatr/src/MediatR/MediatR.csproj -c Release
dotnet build test/mediatr/MediatR.Specs/MediatR.Specs.csproj -c Release
```

### Single-test filtering (hidden oracle, development)

```bash
cd ../commit0-sharp-oracle/mediatr
dotnet test test/MediatR.Tests/MediatR.Tests.csproj -c Release \
  --filter "FullyQualifiedName~SendTests.Should_resolve_main_handler"
```

## Agent constraints

| Allowed | Forbidden |
|---------|-----------|
| Edit `repos/mediatr/src/MediatR/**/*.cs` | Read `../commit0-sharp-oracle/` |
| Read `spec/`, `test/mediatr/.../Features/` | Copy oracle source into `repos/` |
| Run `./scripts/test-specs.sh mediatr` | Modify `Scenarios/` (regenerate via scripts) |
| Run `./scripts/test.sh repos mediatr` | Set `COMMIT0_SHARP_ORACLE` to cheat |

## Harness notes

### Parallelization

`ServiceRegistrar` uses static registration limits. `MediatR.Specs` disables test parallelization via `[assembly: CollectionBehavior(DisableTestParallelization = true)]`.

### Duplicate test class names

Oracle has two `PipelineTests` classes (root and `MicrosoftExtensionsDI/`). Gherkin tags use folder prefixes, e.g. `@hidden-test:MicrosoftExtensionsDI/PipelineTests.Should_wrap_with_behavior`.

### Sync transformations

`sync-scenarios.sh` strips `[Fact]` attributes, rewrites namespaces, removes unused `ITestOutputHelper` constructors, and excludes configured paths/files.

## Hidden test inventory (173 runnable)

| File | Runnable | Feature area |
|------|----------|--------------|
| `MicrosoftExtensionsDI/PipelineTests.cs` | 21 | DI pipeline behaviors |
| `SendTests.cs` | 14 | Request dispatch |
| `ExceptionTests.cs` | 14 | Exception propagation |
| `MicrosoftExtensionsDI/AssemblyResolutionTests.cs` | 11 | Assembly scanning |
| `MicrosoftExtensionsDI/TypeResolutionTests.cs` | 10 | Handler type resolution |
| `Licensing/LicenseValidatorTests.cs` | 8 | License validation (hidden-only visible) |
| `GenericRequestHandlerTests.cs` | 8 | Generic handler registration |
| `UnitTests.cs` | 6 | Core mediator |
| `PublishTests.cs` | 6 | Notifications |
| `PipelineTests.cs` | 5 | Pipeline behaviors (1 skipped upstream) |
| `CreateStreamTests.cs` | 5 | Streaming |
| `StreamPipelineTests.cs` | 3 | Stream pipeline (1 skipped upstream) |
| Other files | ≤4 each | Pre/post processors, DI edge cases, etc. |
| `ServiceFactoryTests.cs` | 3 | Legacy factory (hidden-only visible) |

**Skipped upstream (4):** 2 Lamar open/generic pipeline tests, 2 real-license tests.

## Public API surface

### Entry points

| API | Purpose |
|-----|---------|
| `IMediator` / `ISender` / `IPublisher` | Send, publish, stream |
| `AddMediatR(IServiceCollection, Action<MediatRServiceConfiguration>)` | DI registration |
| `IRequest<T>`, `IRequest`, `INotification`, `IStreamRequest<T>` | Message contracts |
| `IRequestHandler<,>`, `INotificationHandler<>`, `IStreamRequestHandler<,>` | Handlers |
| `IPipelineBehavior<,>`, `IStreamPipelineBehavior<,>` | Pipeline |
| `INotificationPublisher` | Notification dispatch strategy |

### Key implementation areas

| Folder / file | Role |
|---------------|------|
| `Mediator.cs` | Dispatch orchestration |
| `Wrappers/` | Handler invocation adapters |
| `Pipeline/` | Behavior chain, exception handling |
| `NotificationPublishers/` | Sequential vs parallel publish |
| `Registration/ServiceRegistrar.cs` | Assembly scanning, generic closure |
| `MicrosoftExtensionsDI/` | `AddMediatR`, configuration |
| `Licensing/` | v14 license validation |

## Subsystem map

```
Contracts (IRequest, INotification, handlers)
  → Mediator (Send / Publish / CreateStream)
      → Wrappers (RequestHandlerWrapper, NotificationHandlerWrapper, StreamRequestHandlerWrapper)
          → Pipeline behaviors (IPipelineBehavior chain)
              → Notification publishers (ForeachAwait, TaskWhenAll)
                  → MicrosoftExtensionsDI (AddMediatR, ServiceRegistrar)
                      → Licensing (LicenseValidator — mostly hidden-only spec)
```

## Anti-cheating

| Control | Location |
|---------|----------|
| Oracle outside repo | `../commit0-sharp-oracle/` via `oracle.path` |
| Agent rules | `AGENTS.md` |
| IDE ignore | `.cursorignore` blocks oracle paths |
| Optional CI | Diff `repos/` vs oracle; fail if identical |

## Failure modes

| Symptom | Likely cause |
|---------|----------------|
| `NotImplementedException` | Skeleton method not yet implemented |
| Visible specs flaky / wrong exception type | Parallel tests hitting `ServiceRegistrar` static state — verify `AssemblyInfo.cs` |
| `ServiceFactoryCollectionBehavior` missing | Harness file deleted — restore from repo |
| Overview scenario fails on gold | Invoker running untagged skipped test — verify `GherkinScenarioRegistry` |
| 133 visible vs 173 hidden gap | Expected — licensing, ServiceFactory, skipped Facts |

## Deliverables per implementation phase

1. Source changes under `repos/mediatr/src/MediatR/`
2. Hidden test delta: `N/173` → `M/173`
3. Visible spec delta when scenarios start passing
4. Notes on spec ambiguity resolved via failing tests
