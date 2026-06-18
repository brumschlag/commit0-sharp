# TRD: Scrutor (Commit0-Sharp Pilot)

Technical requirements for the Scrutor Commit0-Sharp benchmark: repository layout, grading contract, environment, test inventory, and subsystem map.

Product context: [scrutor-prd.md](./scrutor-prd.md). Implementation phases: [scrutor-plan.md](./scrutor-plan.md).

## System overview

```
commit0-sharp/                         # Agent workspace
├── AGENTS.md                          # Rules (no oracle access)
├── oracle.path                        # Points to ../commit0-sharp-oracle
├── manifest.yaml                      # Repo registry
├── spec/scrutor.md                    # Human-readable spec (upstream README)
├── spec/gherkin/scrutor/*.feature     # Visible Gherkin (generated from oracle)
├── repos/scrutor/                     # Agent edits here (src only — no test/)
│   └── src/Scrutor/                   # Library under implementation
├── tools/GherkinGenerator             # Oracle tests + spec → .feature
├── tools/SkeletonGenerator            # Stubs method bodies
└── scripts/
    ├── setup-scrutor.sh               # Clone oracle + skeleton + gherkin
    ├── generate-gherkin.sh            # Regenerate .feature files
    ├── grade-repos.sh                 # Hidden tests vs repos/src
    ├── test.sh                        # Grade oracle or repos
    └── oracle-path.sh

../commit0-sharp-oracle/               # OUTSIDE workspace
└── scrutor/
    ├── src/Scrutor/                   # Gold library
    └── test/Scrutor.Tests/            # Hidden xUnit (80 tests)
```

## Grading contract

### Agent grade

```bash
./scripts/test.sh repos scrutor
```

Runs **hidden** oracle xUnit tests against `repos/scrutor/src/Scrutor/` (agent never sees test source).

### Agent-visible spec

| Path | Role |
|------|------|
| `spec/scrutor.md` | README-level API documentation |
| `spec/gherkin/scrutor/*.feature` | 80 scenarios + README examples |

Regenerate Gherkin after oracle changes: `./scripts/generate-gherkin.sh`

See [gherkin-architecture.md](./gherkin-architecture.md).

### Oracle sanity (maintainers / CI)

```bash
./scripts/setup-scrutor.sh          # if oracle not yet cloned
./scripts/test.sh oracle scrutor
```

Must always report **80 succeeded, 0 failed**.

### Single-test grading (development)

xUnit v3 + Microsoft Testing Platform use `--filter-method`, not `--filter`:

```bash
cd repos/scrutor
dotnet test --project test/Scrutor.Tests/Scrutor.Tests.csproj -c Release \
  --filter-method "Scrutor.Tests.ScanningTests.Scan_TheseTypes"
```

Other filters: `--filter-class`, `--filter-namespace` (see `dotnet test --help`).

## Environment

| Component | Version / note |
|-----------|----------------|
| .NET SDK | **10.0.100** (`repos/scrutor/global.json`) |
| Test TFM | **net10.0** |
| Library TFMs | net462, netstandard2.0, net8.0, net10.0 |
| Test framework | xUnit v3 + Microsoft.Testing.Platform |
| Pinned upstream | `7f315dab5b0f7134a6be58941db1da8c904507e2` |

### Build commands

```bash
# Library (all TFMs)
dotnet build repos/scrutor/src/Scrutor/Scrutor.csproj -c Release

# Tests (primary grade target)
dotnet test --project repos/scrutor/test/Scrutor.Tests/Scrutor.Tests.csproj -c Release
```

## Agent constraints

From `AGENTS.md`:

| Allowed | Forbidden |
|---------|-----------|
| Edit `repos/scrutor/src/Scrutor/**/*.cs` | Read `../commit0-sharp-oracle/` |
| Read `spec/` and `repos/scrutor/test/` | Copy oracle source into `repos/` |
| Run `./scripts/test.sh repos scrutor` | Modify tests (unless task says otherwise) |
| Read `docs/` and `prompts/` | Set `COMMIT0_SHARP_ORACLE` to cheat during implementation |

## Skeleton generation

`tools/SkeletonGenerator` uses Roslyn to replace method/property/constructor bodies with:

```csharp
throw new System.NotImplementedException();
```

**Skipped files** (polyfills): `NullableAttributes.cs`, `MaybeNullWhenAttribute.cs`.

**Skipped members**: `abstract`, `extern`, `partial`.

Regenerate skeleton (wipes agent work in `repos/scrutor`):

```bash
./scripts/setup-scrutor.sh --force-skeleton
```

## Test inventory (80 total)

| File | Count | Feature area |
|------|-------|----------------|
| `ScanningTests.cs` | 35 | `Scan` fluent API, filters, strategies, attributes, keyed scan |
| `DecorationTests.cs` | 22 | `Decorate` for closed types, factories, multi-level |
| `KeyedServiceTests.cs` | 15 | Keyed registration via attributes and scanning |
| `OpenGenericDecorationTests.cs` | 8 | Open-generic decoration |

## Public API surface

### Entry points (namespace `Microsoft.Extensions.DependencyInjection`)

| Method | Purpose |
|--------|---------|
| `IServiceCollection.Scan(Action<ITypeSourceSelector>)` | Assembly/type scanning |
| `IServiceCollection.Decorate(...)` | Wrap registered services |

### Core types (namespace `Scrutor`)

| Type | Role |
|------|------|
| `ITypeSourceSelector` | Start scan: pick assemblies/types |
| `IImplementationTypeSelector` | Filter implementation types (`AddClasses`) |
| `IServiceTypeSelector` | Map types to services (`As`, `AsImplementedInterfaces`, …) |
| `ILifetimeSelector` | Set lifetime and service keys |
| `RegistrationStrategy` | Skip / Append / Throw / Replace |
| `ServiceDescriptorAttribute` | Declarative registration |
| `DecoratedService<T>` | Handle to underlying decorated instance |

## Subsystem map

### 1. Scanning pipeline

```
Scan(services, action)
  → TypeSourceSelector
      → ImplementationTypeSelector (AddClasses, filters)
          → ServiceTypeSelector (As*, UsingRegistrationStrategy)
              → LifetimeSelector (With*Lifetime, WithServiceKey)
                  → Populate → RegistrationStrategy.Apply → IServiceCollection
```

**Key internal files**: `TypeSourceSelector.cs`, `ImplementationTypeSelector.cs`, `ImplementationTypeFilter.cs`, `ServiceTypeSelector.cs`, `LifetimeSelector.cs`, `TypeMap.cs`, `TypeFactoryMap.cs`, `ReflectionExtensions.cs`, `RegistrationStrategy.cs`.

### 2. Attribute scanning

```
UsingAttributes() → AttributeSelector → reads ServiceDescriptorAttribute on types
```

**Key files**: `AttributeSelector.cs`, `ServiceDescriptorAttribute.cs`, `ServiceDescriptorExtensions.cs`.

### 3. Decoration pipeline

```
Decorate<TService, TDecorator>()
  → DecorationStrategy (closed vs open generic)
      → replaces ServiceDescriptor factory / implementation
```

**Key files**: `ServiceCollectionExtensions.Decoration.cs`, `DecorationStrategy.cs`, `ClosedTypeDecorationStrategy.cs`, `OpenGenericDecorationStrategy.cs`, `DecoratedService.cs`, `ServiceProviderExtensions.cs`, `DecorationException.cs`, `MissingTypeRegistrationException.cs`.

### 4. Shared utilities

| File | Purpose |
|------|---------|
| `Preconditions.cs` | Argument validation |
| `ReflectionExtensions.cs` | Type matching, interfaces, namespaces |
| `TypeNameHelper.cs` | Friendly type names in exceptions |
| `EnumerableExtensions.cs` | `ToHashSet` polyfill for older TFMs |
| `DuplicateTypeRegistrationException.cs` | Throw strategy |

## Project constraints

- **`TreatWarningsAsErrors`**: true on library project — warnings fail the build
- **Signed assembly**: `AssemblyOriginatorKeyFile` → `src/signing.snk` — do not remove
- **Namespace pattern**: extension methods in `Microsoft.Extensions.DependencyInjection`; implementation in `Scrutor`
- **Documentation XML**: generated; public APIs should remain documented where upstream had docs

## Anti-cheating

| Control | Location |
|---------|----------|
| Oracle outside repo | `../commit0-sharp-oracle/` via `oracle.path` |
| Agent rules | `AGENTS.md` |
| IDE ignore | `.cursorignore` blocks `reference/`, `oracle/` |
| Optional CI | Diff `repos/` vs oracle; fail if identical |

## Oracle path resolution

1. Environment variable `COMMIT0_SHARP_ORACLE` (if set)
2. File `oracle.path` (relative to repo root)
3. Default: `../commit0-sharp-oracle`

Resolved by `scripts/oracle-path.sh`.

## Deliverables per implementation phase

1. Source changes under `repos/scrutor/src/Scrutor/`
2. Test delta: `N/80` → `M/80`
3. List of newly passing test methods
4. Notes on any spec ambiguity resolved by reading tests

## Failure modes

| Symptom | Likely cause |
|---------|----------------|
| `NotImplementedException` in test output | Skeleton method not yet implemented |
| CS1597 semicolon errors after skeleton regen | SkeletonGenerator bug with expression-bodied members |
| net462 build failure | Missing `System.` qualification or polyfill |
| 0 tests with `--filter` | Wrong flag; use `--filter-method` for xUnit v3 MTP |
