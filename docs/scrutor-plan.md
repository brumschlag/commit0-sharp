# Implementation Plan: Scrutor (Commit0-Sharp)

Phased plan to implement `repos/scrutor/src/Scrutor/` until **80/80** tests pass. Each phase ends with a measurable test delta and a full-suite regression check.

**Do not read the oracle.** Use `spec/scrutor.md`, failing tests, and this plan.

Related: [scrutor-prd.md](./scrutor-prd.md) · [scrutor-trd.md](./scrutor-trd.md) · [../prompts/implement-scrutor.md](../prompts/implement-scrutor.md)

## Progress tracker

| Phase | Description | Target tests | Status |
|-------|-------------|--------------|--------|
| 0 | `FromTypes` scanning slice | 4/80 | **Done** |
| 1 | Assembly scanning + `AddClasses` | ~20/80 | **Done (18/80)** |
| 2 | Filters + registration strategies | ~32/80 | **Partial** (filters + strategies done; folded into Phase 1) |
| 3 | Attribute-based registration | ~40/80 | Pending |
| 4 | Keyed services (scanning path) | ~48/80 | Pending |
| 5 | Closed-type decoration | ~65/80 | Pending |
| 6 | Open-generic decoration | 80/80 | Pending |

*Targets are approximate; actual counts depend on overlap between phases.*

## Phase loop (repeat every session)

```bash
# 1. Baseline
./scripts/test.sh repos scrutor

# 2. Focus on one failing test class
dotnet test --project repos/scrutor/test/Scrutor.Tests/Scrutor.Tests.csproj -c Release \
  --filter-class "Scrutor.Tests.ScanningTests"

# 3. Implement in repos/scrutor/src/Scrutor/

# 4. Build all TFMs
dotnet build repos/scrutor/src/Scrutor/Scrutor.csproj -c Release

# 5. Full grade
./scripts/test.sh repos scrutor
```

Report: **before → after** pass count, files touched, blockers.

---

## Phase 0: `FromTypes` slice ✅

**Goal**: Minimal fluent scan without assembly discovery.

**Passing behavior**:
- `Scan(action)` entry point
- `FromTypes<T1, T2>()` via `TypeSelectorExtensions`
- `AsImplementedInterfaces(predicate)`
- `WithSingletonLifetime()` (and siblings)
- `RegistrationStrategy.Append`
- Basic reflection: `IsNonAbstractClass`, `IsBasedOn`, `HasMatchingGenericArity`, `GetRegistrationType`

**Anchor test**:
- `Scan_TheseTypes`

**Files implemented** (representative):
- `ServiceCollectionExtensions.Scanning.cs`
- `TypeSourceSelector.cs` (partial — `FromTypes` only)
- `ImplementationTypeSelector.cs`
- `ServiceTypeSelector.cs`
- `LifetimeSelector.cs`
- `RegistrationStrategy.cs`
- `ReflectionExtensions.cs` (subset)
- `Preconditions.cs`, `TypeMap.cs`, `TypeFactoryMap.cs`, `TypeSelectorExtensions.cs`

---

## Phase 1: Assembly scanning ✅

**Goal**: `FromAssemblyOf<T>()` + `AddClasses()` with filters.

**Result**: **18/35** `ScanningTests` pass; **18/80** overall (2025-06-18).

**Implemented**:
- `GetLoadableTypes` on assemblies
- `ImplementationTypeFilter` (AssignableTo, namespaces, attributes opt-in, Where)
- `AddClasses(Action<IImplementationTypeFilter>)`
- Registration strategies (Skip/Append/Throw/Replace) — also covered Phase 2

**Still failing in ScanningTests** (next phases):
- Attribute scanning (`UsingAttributes`) — Phase 3
- `AsSelfWithInterfaces` — Phase 7
- `AsMatchingInterface` — Phase 3
- Keyed services (`WithServiceKey`) — Phase 4

---

## Phase 2: Filters and registration strategies

**Goal**: `AddClasses(classes => …)` and `UsingRegistrationStrategy`.

**Unlocks tests**:
- `UsingRegistrationStrategy_None`
- `UsingRegistrationStrategy_SkipIfExists`
- `UsingRegistrationStrategy_ReplaceDefault`
- `UsingRegistrationStrategy_ReplaceServiceTypes`
- `UsingRegistrationStrategy_ReplaceImplementationTypes`
- `UsingRegistrationStrategy_Throw`
- `CanFilterTypesToScan`
- `ShouldNotIncludeCompilerGeneratedTypes`
- `ShouldNotRegisterTypesInSubNamespace`
- `ShouldAllowOptInToCompilerGeneratedTypes`

**API to implement**:
- `ImplementationTypeFilter`: `AssignableTo`, `AssignableToAny`, `InNamespaces`, `InExactNamespace`, `Where`, `WithoutAttribute`, `WithAttribute`
- `RegistrationStrategy`: Skip, Append, Throw, Replace with `ReplacementBehavior`
- `DuplicateTypeRegistrationException`
- `ServiceCollectionExtensions.HasRegistration`

**Files**:
- `ImplementationTypeFilter.cs` (full)
- `RegistrationStrategy.cs` (complete Replace logic)
- `ReflectionExtensions.cs` — `IsInNamespace`, `IsInExactNamespace`, `FindMatchingInterface` (for Phase 2/3 boundary)

**Grade checkpoint**: target **~30–35/80**

---

## Phase 3: Attribute-based registration

**Goal**: `UsingAttributes()` and `ServiceDescriptorAttribute`.

**Unlocks tests**:
- `CanScanUsingAttributes`
- `CanFilterAttributeTypes`
- `CanFilterGenericAttributeTypes`
- `CanCreateDefault`
- `ThrowsOnWrongInheritance`
- `ThrowsOnDuplicate`
- `ThrowsOnDuplicateWithMixedAttributes`
- `CanHandleMultipleAttributes`
- `AutoRegisterAsMatchingInterface`
- `AutoRegisterAsMatchingInterfaceSameNamespaceOnly`

**API to implement**:
- `ServiceDescriptorAttribute` (including generic attribute form)
- `AttributeSelector` implementing `ISelector.Populate`
- `ServiceTypeSelector.UsingAttributes()`
- `AsMatchingInterface` on `ServiceTypeSelector`

**Files**:
- `AttributeSelector.cs`
- `ServiceDescriptorAttribute.cs`
- `ServiceDescriptorExtensions.cs`

**Grade checkpoint**: target **~40–45/80**

---

## Phase 4: Keyed services (scanning)

**Goal**: Service keys during scan; keyed resolution helpers.

**Unlocks tests** (`KeyedServiceTests.cs` + scanning keyed tests):
- `CanRegisterWithServiceKey`
- `CanRegisterWithServiceKeySelector`
- `CanResolveKeyedServices`
- All 15 tests in `KeyedServiceTests.cs`

**API to implement**:
- `ILifetimeSelector.WithServiceKey` / `WithServiceKey(Func<Type, object?>)`
- Keyed `ServiceDescriptor` construction in `LifetimeSelector.Populate`
- `ServiceProviderExtensions.GetRequiredDecoratedService` (if keyed tests need it — check tests)

**Files**:
- `LifetimeSelector.cs` — service key propagation (partially stubbed)
- `ServiceProviderExtensions.cs`
- `KeyedServiceTests` may also need Phase 3 attributes — order may overlap

**Grade checkpoint**: target **~50–55/80**

---

## Phase 5: Closed-type decoration

**Goal**: `Decorate` for non-open-generic services.

**Unlocks tests** (`DecorationTests.cs` — 22 tests):
- `CanDecorateType`
- `CanDecorateMultipleLevels`
- `CanDecorateFactory`
- `CanDecorateWithServiceKey`
- `ThrowsWhenDecoratingMissingService`
- … (full file)

**API to implement**:
- `ServiceCollectionExtensions.Decoration.cs` — all `Decorate` overloads
- `DecorationStrategy`, `ClosedTypeDecorationStrategy`
- `DecoratedService<T>`, `ServiceProviderExtensions`
- `DecorationException`, `MissingTypeRegistrationException`

**Files**:
- `ServiceCollectionExtensions.Decoration.cs`
- `DecorationStrategy.cs`
- `ClosedTypeDecorationStrategy.cs`
- `DecoratedService.cs`
- `ServiceProviderExtensions.cs`
- `ServiceDescriptorExtensions.cs`

**Grade checkpoint**: target **~70–72/80**

**Filter command**:
```bash
--filter-class "Scrutor.Tests.DecorationTests"
```

---

## Phase 6: Open-generic decoration

**Goal**: Decorate open-generic service registrations.

**Unlocks tests** (`OpenGenericDecorationTests.cs` — 8 tests):
- Open-generic decorator registration
- Factory-based open-generic decoration
- Keyed open-generic cases (if present)

**API to implement**:
- `OpenGenericDecorationStrategy`
- Open-generic detection in `ReflectionExtensions.IsOpenGeneric`
- Generic arity matching for decoration path

**Files**:
- `OpenGenericDecorationStrategy.cs`
- Extend `DecorationStrategy.Create` routing

**Grade checkpoint**: **80/80**

```bash
./scripts/test.sh repos scrutor
# expect: succeeded: 80, failed: 0
```

---

## Phase 7: Hardening (if needed)

If full suite not green after Phase 6:

- `AsSelfWithInterfaces` and factory maps (`TypeFactoryMap`)
- `TypeNameHelper` for exception messages (if tests assert message format)
- `EnumerableExtensions` polyfill for net462
- Edge cases: `LifetimeIsPropagatedToAllRegistrations`, generic arity tests

Run per failing test:
```bash
dotnet test ... --filter-method "Scrutor.Tests.<Class>.<Method>"
```

---

## Dependency graph

```
Phase 0 (FromTypes)
    ↓
Phase 1 (Assembly scan) ──→ Phase 2 (Filters + strategies)
    ↓                              ↓
Phase 3 (Attributes) ←─────────────┘
    ↓
Phase 4 (Keyed services)
    ↓
Phase 5 (Decoration closed) ──→ Phase 6 (Open generic)
    ↓
Phase 7 (Hardening)
```

Decoration (Phases 5–6) can be attempted in parallel with Phase 4 only if scanning phases are stable — tests are mostly independent, but shared types (`ReflectionExtensions`, `Preconditions`) cause merge conflicts. **Recommended: sequential.**

---

## Test file reference

### ScanningTests.cs (35)

`Scan_TheseTypes`, `UsingRegistrationStrategy_*`, `CanFilterTypesToScan`, `CanRegisterAsSpecificType`, `CanSpecifyLifetime`, `LifetimeIsPropagatedToAllRegistrations`, `CanRegisterGenericTypes`, `CanRegisterFullyClosedGenericWithDifferentArityThanServiceType`, `CanScanUsingAttributes`, `CanFilterAttributeTypes`, `CanFilterGenericAttributeTypes`, `CanCreateDefault`, `ThrowsOnWrongInheritance`, `ThrowsOnDuplicate`, `ThrowsOnDuplicateWithMixedAttributes`, `CanHandleMultipleAttributes`, `AutoRegisterAsMatchingInterface`, `AutoRegisterAsMatchingInterfaceSameNamespaceOnly`, `ShouldRegisterOpenGenericTypes`, `ShouldNotIncludeCompilerGeneratedTypes`, `ShouldNotRegisterTypesInSubNamespace`, `ScanShouldCreateSeparateRegistrationsPerInterface`, `AsSelfWithInterfaces*`, `ShouldAllowOptInToCompilerGeneratedTypes`, `CanRegisterWithServiceKey`, `CanRegisterWithServiceKeySelector`, `CanResolveKeyedServices`

### DecorationTests.cs (22)

See `repos/scrutor/test/Scrutor.Tests/DecorationTests.cs`

### KeyedServiceTests.cs (15)

See `repos/scrutor/test/Scrutor.Tests/KeyedServiceTests.cs`

### OpenGenericDecorationTests.cs (8)

See `repos/scrutor/test/Scrutor.Tests/OpenGenericDecorationTests.cs`

---

## Definition of done

- [ ] `./scripts/test.sh repos scrutor` → 80/80
- [ ] `dotnet build repos/scrutor/src/Scrutor/Scrutor.csproj -c Release` → 0 errors, 0 warnings
- [ ] No cheating: implementation not copied from oracle
- [ ] All phases marked complete in this document
