# Polly.Core — specs-only proof run (paste this in a fresh agent session)

You are implementing **Polly.Core** for the Commit0-Sharp benchmark. Your job is to prove an agent can reach **777/777 hidden tests** using **only visible specs and BDD scenarios** — not by copying upstream/oracle source.

---

## Paste this to start

```
Implement Polly.Core for Commit0-Sharp under strict specs-only rules.

Read and follow: prompts/implement-polly-specs-only-proof.md

Work one phase at a time from docs/polly-plan.md. Start at Phase 0 unless I say otherwise.

Before coding: run ./scripts/test-specs.sh polly and ./scripts/test.sh repos polly and report baseline counts.

Rules: edit only repos/polly/src/Polly.Core/**/*.cs. Do NOT read commit0-sharp-oracle/, do NOT fetch App-vNext/Polly source from GitHub, do NOT curl raw.githubusercontent.com for Polly implementation files.
```

---

## Goal

Fill in `repos/polly/src/Polly.Core/` until:

```bash
./scripts/test.sh repos polly   # 777/777 pass (authoritative)
```

Hidden tests live in the oracle checkout; you never read that tree — you only infer behavior from visible requirements below.

---

## Allowed inputs (read-only)

| Path | Purpose |
|------|---------|
| `spec/polly.md` | Human-readable product spec (upstream README) |
| `test/polly/Polly.Specs/Features/*.feature` | Runnable Gherkin |
| `test/polly/Polly.Specs/Scenarios/**/*.cs` | **Primary behavioral spec** (synced xUnit logic) |
| `test/polly/Polly.Specs/Support/**` | Test helpers (Polly.TestUtils, Shared) — do not edit |
| `docs/polly-plan.md` | Phased targets |
| `docs/polly-prd.md`, `docs/polly-trd.md` | Context |
| [pollydocs.org](https://www.pollydocs.org/) | Public **documentation** for API semantics |

## Forbidden (instant disqualification for proof run)

- Reading, listing, grepping, or opening **`../commit0-sharp-oracle/`** (or any oracle clone)
- Fetching **App-vNext/Polly** source (GitHub raw, clone, submodule, etc.)
- Using **`curl` / `WebFetch`** on Polly implementation file URLs
- Copy-pasting from any Polly **source repository** at any commit
- Editing **`Polly.Testing`**, **`test/polly/Polly.Specs/**`**, or hidden test projects
- Bulk-syncing directories from upstream

## Edit scope

**Only** `repos/polly/src/Polly.Core/**/*.cs`

`Polly.Testing` in the agent workspace is oracle gold — never modify it.

---

## Commands (run every phase)

```bash
cd /home/brian/source/ai/commit0-sharp   # or repo root

dotnet build repos/polly/src/Polly.Core/Polly.Core.csproj -c Release
./scripts/test-specs.sh polly            # visible feedback (~487 Reqnroll tests)
./scripts/test.sh repos polly            # hidden grade (777 tests)
```

Report **before → after** pass counts for both visible and hidden every session.

---

## Reset to stub baseline (maintainer, before a clean proof)

```bash
./scripts/setup.sh polly --force-skeleton
```

This re-stubs `Polly.Core` (throws `NotImplementedException` in method bodies). Use when starting a fresh proof from zero.

---

## Phases (from `docs/polly-plan.md`)

| Phase | Implement | Hidden target | Anchor scenario classes |
|-------|-----------|---------------|-------------------------|
| **0** | Outcome, context, pool, properties, predicates | ~50–90 | `OutcomeTests`, `ResilienceContextTests`, `ResilienceContextPoolTests`, `ResiliencePropertiesTests`, `ResiliencePropertyKeyTests`, `PredicateResultTests`, `ExecutionRejectedExceptionTests` |
| **1** | Pipeline builder/execution, retry | ~200 | `Scenarios/Retry/*`, `ResiliencePipelineBuilderTests`, `Utils/Pipeline/*` |
| **2** | Circuit breaker, timeout | ~350 | `Scenarios/CircuitBreaker/*`, `Scenarios/Timeout/*`, `CancellationTokenSourcePool*` |
| **3** | Fallback, hedging | ~500 | `Scenarios/Fallback/*`, `Scenarios/Hedging/*`, telemetry event types |
| **4** | Registry, legacy | ~650 | `Scenarios/Registry/*`, `LegacySupport.cs` |
| **5** | Simmy chaos, remaining edge cases | **777** | `Scenarios/Simmy/**/*` (under `Polly.Core/Simmy/`) |

**Note:** Rate limiting is in the separate `Polly.RateLimiting` package — not in this benchmark. Phase 4 here means **registry**, not rate limiter.

---

## How to implement (no cheating)

1. **Run tests** — note failing visible scenarios for the current phase.
2. **Read the scenario `.cs` file** — assertions define required behavior (often clearer than Gherkin).
3. **Read related stub** in `repos/polly/src/Polly.Core/` — implement method bodies to satisfy tests.
4. **Use `spec/polly.md` and pollydocs** for intent/naming when tests are ambiguous.
5. **Build → test-specs → test.sh** — report counts; do not advance phase until anchor tests pass.
6. **Minimal diff** — only touch files needed for the current phase.

### Gherkin → scenario mapping

```gherkin
@hidden-test:Retry/RetryHelperTests.Constant_Ok
Scenario: constant ok
  When I execute this scenario
```

The step runs the method `Constant_Ok` in `test/polly/Polly.Specs/Scenarios/Retry/RetryHelperTests.cs`.

### Test helpers

Scenarios use `Polly.TestUtils` (e.g. `.AsPipeline()`, `ExecuteOutcomeAsync`) from `test/polly/Polly.Specs/Support/Polly.TestUtils/` — already synced; do not reimplement in Polly.Core unless the scenario imports Polly APIs directly.

### Time-based tests

Use `FakeTimeProvider` / `Microsoft.Extensions.TimeProvider.Testing` as scenarios do.

---

## Dependency order (within a phase)

Prefer bottom-up:

1. `Utils/*` (Guard, ObjectPool, ValidationHelper, pipeline components)
2. `Telemetry/*` (when strategies report events)
3. Strategy folders (`Retry/`, `CircuitBreaker/`, …)
4. `ResiliencePipeline*` and builders

---

## Session handoff template

End each session with:

```
Phase N complete.
Hidden: X/777 → Y/777
Visible: A/487 → B/487
Files touched: (list)
Next: Phase N+1 — focus on (scenario folders)
```

---

## Success criteria (proof complete)

- [ ] `./scripts/test.sh repos polly` → **777/777** on net8, net9, net10
- [ ] Zero `NotImplementedException` stubs in `Polly.Core` (except unreachable skeleton noise)
- [ ] No oracle/source fetch during any session
- [ ] Phased log shows monotonic hidden progress

---

## Cursor rule

Project rule `.cursor/rules/polly-specs-only-proof.mdc` mirrors these constraints — keep it enabled for Polly.Core files.
