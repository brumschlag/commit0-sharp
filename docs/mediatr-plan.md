# Implementation Plan: MediatR (Commit0-Sharp)

Phased plan to implement `repos/mediatr/src/MediatR/` until **173/173** runnable hidden tests pass. Use visible Gherkin for day-to-day feedback; use hidden grade for final scoring.

**Do not read the oracle.** Use `spec/mediatr.md`, `test/mediatr/MediatR.Specs/Features/`, failing tests, and this plan.

Related: [mediatr-prd.md](./mediatr-prd.md) · [mediatr-trd.md](./mediatr-trd.md) · [../prompts/implement-mediatr.md](../prompts/implement-mediatr.md)

## Progress tracker

| Phase | Description | Hidden target | Status |
|-------|-------------|---------------|--------|
| 0 | Core `Mediator` + `Send` + `AddMediatR` | ~74/173 (see session) | **Done** |
| 1 | Handlers, generics, exceptions | ~74/173 | **Done** (included in Slice 2) |
| 2 | `Publish` + notifications | ~90/173 | **Done** (Slice 3) |
| 3 | Request pipeline behaviors | ~120/173 | **Done** (Slice 3) |
| 4 | Streams + stream pipeline | ~140/173 | **Done** (Slice 3) |
| 5 | `AddMediatR` + assembly scanning | ~140/173 | **Done** (Slice 2–3) |
| 6 | Licensing + service factory | 173/173 | **Done** (Slice 3) |

*Targets are approximate; run `./scripts/test.sh repos mediatr` for authoritative counts.*

## Phase D validation (2025-06-18) ✅

End-to-end agent workspace check — harness loop works without oracle access during iteration.

| Step | Command | Result |
|------|---------|--------|
| Fresh skeleton | `./scripts/setup.sh mediatr --force-skeleton` | OK |
| Visible baseline | `./scripts/test-specs.sh mediatr` | **30/165** pass, compiles |
| Hidden baseline | `./scripts/test.sh repos mediatr` | **30/173** pass |
| After implementation | (gold in `repos/mediatr/src`) | **163/165** visible, **173/173** hidden |
| Oracle sanity | `./scripts/test.sh oracle mediatr` | **173/173**, 4 skipped |
| Agent workspace restored | `./scripts/setup.sh mediatr --force-skeleton` | skeleton back |

**Passing on skeleton (no DI impl):** `UnitTests` (MediatR.Contracts `Unit` type), `GenericRequestHandlerTests` Theory cases that only exercise reflection-emit registration math.

**Agent entry:** [../prompts/implement-mediatr.md](../prompts/implement-mediatr.md) → Phase 0 → `./scripts/test-specs.sh mediatr` until `@send` scenarios pass.

## Phase 0 validation session (2025-06-18)

Incremental agent-style session from fresh skeleton (`./scripts/setup.sh mediatr --force-skeleton`):

| Slice | Files implemented | Hidden grade |
|-------|-------------------|--------------|
| Baseline | skeleton only | **31/173** |
| 1 | `Mediator`, `RequestHandlerWrapper`, `ForeachAwaitPublisher` | **31/173** (no DI yet) |
| 2 | `AddMediatR`, `MediatrServiceConfiguration`, `ServiceRegistrar` | **74/173** |
| 3 | Licensing, pipeline behaviors, notification/stream wrappers | **173/173** |

**Lesson:** Phase 0 `@send` scenarios require **Slice 2** (DI registration), not `Mediator.Send` alone. Plan target of ~20/173 was conservative; Slice 2 unlocks Send, Publish, and much of DI in one step.

Visible specs after Slice 3: **163/165** passed.

**Restore Slice 2 checkpoint** (maintainer only — copies from oracle):

```bash
./scripts/checkpoint-mediatr-slice2.sh
# expect: 74/173 hidden, ~73/165 visible
```

**Still stubbed at Slice 2** (implement in Slice 3+): `Licensing/`, `Pipeline/`, `Wrappers/NotificationHandlerWrapper.cs`, `Wrappers/StreamRequestHandlerWrapper.cs`, `NotificationHandlerExecutor.cs`, `NotificationPublishers/TaskWhenAllPublisher.cs`.

## Phase loop (repeat every session)

```bash
# 1. Baseline (hidden grade)
./scripts/test.sh repos mediatr

# 2. Visible feedback (primary iteration)
./scripts/test-specs.sh mediatr

# 3. Focus one area via Gherkin feature tags, e.g. @send, @pipeline, @publish

# 4. Implement in repos/mediatr/src/MediatR/

# 5. Build library
dotnet build repos/mediatr/src/MediatR/MediatR.csproj -c Release

# 6. Full hidden grade
./scripts/test.sh repos mediatr
```

Report: **before → after** pass count, files touched, blockers.

---

## Phase 0: Core mediator + Send

**Goal**: Minimal dispatch — resolve handlers and return responses.

**Unlocks** (representative):
- `UnitTests.cs` (6)
- `SendTests.cs` — basic handler resolution paths (~8–10)

**Implement**:
- `Mediator.cs` — `Send`, handler lookup
- `Wrappers/RequestHandlerWrapper.cs`
- Core contracts (`IRequest`, `IRequestHandler`, `ISender`, `IMediator`)

**Anchor scenarios**:
- `@send` features in `Features/25-send-tests.feature`
- `@unit` in `Features/28-unit-tests.feature`

**Checkpoint**: ~20/173 hidden; visible `@send` scenarios start passing.

---

## Phase 1: Generics, void requests, exceptions

**Goal**: Generic handler matching, void `IRequest`, exception propagation.

**Unlocks**:
- Remaining `SendTests.cs`
- `SendVoidInterfaceTests.cs`
- `GenericTypeConstraintsTests.cs`
- `ExceptionTests.cs` (14)

**Implement**:
- Open/closed generic handler resolution in wrappers
- Void request path
- Exception unwrapping / propagation behavior

**Checkpoint**: ~40/173 hidden.

---

## Phase 2: Publish + notifications

**Goal**: Notification dispatch and handler resolution.

**Unlocks**:
- `PublishTests.cs` (6)
- `NotificationHandlerTests.cs`
- `NotificationPublisherTests.cs`

**Implement**:
- `Publish` on `Mediator`
- `Wrappers/NotificationHandlerWrapper.cs`
- `NotificationHandlerExecutor.cs`
- Default sequential publisher behavior

**Checkpoint**: ~55/173 hidden; `@publish` scenarios passing.

---

## Phase 3: Request pipeline behaviors

**Goal**: `IPipelineBehavior` chaining, pre/post/exception processors.

**Unlocks**:
- `PipelineTests.cs` (runnable cases)
- `Pipeline/RequestPreProcessorTests.cs`
- `Pipeline/RequestPostProcessorTests.cs`
- `Pipeline/RequestExceptionHandlerTests.cs`
- `Pipeline/RequestExceptionActionTests.cs`

**Implement**:
- `Pipeline/RequestPreProcessorBehavior.cs`
- `Pipeline/RequestPostProcessorBehavior.cs`
- `Pipeline/RequestExceptionProcessorBehavior.cs`
- `Pipeline/RequestExceptionActionProcessorBehavior.cs`
- Behavior ordering in `Mediator`

**Checkpoint**: ~75/173 hidden; `@pipeline` scenarios passing.

---

## Phase 4: Streams

**Goal**: `CreateStream`, stream handlers, stream pipeline behaviors.

**Unlocks**:
- `CreateStreamTests.cs` (5)
- `StreamPipelineTests.cs` (runnable cases)
- `Pipeline/Streams/StreamPipelineBehaviorTests.cs`

**Implement**:
- `Wrappers/StreamRequestHandlerWrapper.cs`
- `IStreamPipelineBehavior` chain
- Stream dispatch on `Mediator`

**Checkpoint**: ~90/173 hidden.

---

## Phase 5: Microsoft.Extensions.DependencyInjection

**Goal**: `AddMediatR`, assembly scanning, generic handler registration limits.

**Unlocks** (largest block):
- `MicrosoftExtensionsDI/PipelineTests.cs` (21)
- `MicrosoftExtensionsDI/AssemblyResolutionTests.cs` (11)
- `MicrosoftExtensionsDI/TypeResolutionTests.cs` (10)
- `GenericRequestHandlerTests.cs` (8)
- Remaining `MicrosoftExtensionsDI/*` tests

**Implement**:
- `MicrosoftExtensionsDI/MediatRServiceCollectionExtensions.cs`
- `MicrosoftExtensionsDI/MediatRServiceConfiguration.cs`
- `Registration/ServiceRegistrar.cs` — scanning, generic closure, timeouts/limits
- `Internal/HandlersOrderer.cs`

**Notes**:
- Registration uses static limits — tests must run serially (harness handles this for visible specs).
- Generic registration timeout/limit tests live in visible `@generic-request-handler` feature.

**Checkpoint**: ~140/173 hidden; most `@microsoft-extensions-d-i-*` features passing.

---

## Phase 6: Licensing + service factory

**Goal**: Pass remaining hidden-only tests.

**Unlocks**:
- `Licensing/LicenseValidatorTests.cs` (8 runnable; 2 skipped upstream)
- `ServiceFactoryTests.cs` (3 — not in visible harness)

**Implement**:
- `Licensing/LicenseValidator.cs`, `LicenseAccessor.cs`, `License.cs`
- Legacy `ServiceFactory` delegate support in `Mediator` construction path

**Notes**:
- Tests use mocked/invalid keys — do not need real commercial licenses.
- Read failing hidden test output for expected validation messages.

**Checkpoint**: **173/173** hidden runnable.

```bash
./scripts/test.sh repos mediatr
# expect: Passed: 173, Failed: 0, Skipped: 4
```

---

## Dependency graph

```
Phase 0 (Send core)
    ↓
Phase 1 (Generics + exceptions)
    ↓
Phase 2 (Publish)
    ↓
Phase 3 (Pipeline) ──→ Phase 4 (Streams)
    ↓                        ↓
Phase 5 (AddMediatR + scanning)
    ↓
Phase 6 (Licensing + ServiceFactory)
```

Phase 5 is the largest slice. Phases 3–4 can overlap only after Phase 2 is stable — shared `Mediator` and wrapper code cause merge conflicts if parallelized.

---

## Visible vs hidden reminder

| Command | When to use |
|---------|-------------|
| `./scripts/test-specs.sh mediatr` | Every iteration — 133 Gherkin-driven scenarios |
| `./scripts/test.sh repos mediatr` | Phase checkpoints + final grade — 173 hidden tests |

Expect ~40 hidden tests (licensing + service factory + gaps) with no Gherkin scenario. Use hidden failures to guide implementation when visible specs are green but grade is below 173.

---

## Test file reference (hidden oracle)

High-value files by test count — tackle in phase order above:

| File | Runnable tests |
|------|----------------|
| `MicrosoftExtensionsDI/PipelineTests.cs` | 21 |
| `SendTests.cs` | 14 |
| `ExceptionTests.cs` | 14 |
| `MicrosoftExtensionsDI/AssemblyResolutionTests.cs` | 11 |
| `MicrosoftExtensionsDI/TypeResolutionTests.cs` | 10 |
| `Licensing/LicenseValidatorTests.cs` | 8 |
| `GenericRequestHandlerTests.cs` | 8 |
| `UnitTests.cs` | 6 |
| `PublishTests.cs` | 6 |
| `PipelineTests.cs` | 5 |
| `CreateStreamTests.cs` | 5 |
