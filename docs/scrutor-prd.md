# PRD: Scrutor (Commit0-Sharp Pilot)

## Summary

Commit0-Sharp evaluates whether an agent can **implement a real .NET library from scratch** when given only a human-readable spec, a skeleton codebase, and a test suite. The first pilot repo is [Scrutor](https://github.com/khellang/Scrutor): assembly scanning and service decoration for `Microsoft.Extensions.DependencyInjection`.

This document defines **what** the benchmark is for and **how success is measured**. Technical implementation details live in [scrutor-trd.md](./scrutor-trd.md). The phased delivery plan lives in [scrutor-plan.md](./scrutor-plan.md).

## Problem

C# lacks a widely adopted **library-from-scratch** benchmark comparable to Commit0 (Python) or polyglot harnesses like Aider's. SWE-bench-style tasks focus on patching existing repos; Commit0-Sharp focuses on **greenfield implementation** of a cohesive API with strong test coverage.

## Goals

1. Provide a reproducible agent task with an objective grader (`dotnet test`).
2. Measure whether agents can read a README-level spec and infer precise behavior from tests.
3. Resist cheating: gold source must not be in the agent workspace.
4. Produce monotonic progress: implement in slices, with test count increasing each phase.

## Non-goals

- Adding features beyond upstream Scrutor at pinned commit `7f315dab`.
- Changing the test suite (except harness bugfixes).
- Publishing NuGet packages or optimizing performance.
- Measuring bare LLM capability without a coding workflow (editor, terminal, iteration).

## Users

| User | Need |
|------|------|
| **Agent** | Clear constraints, spec, grading command, phased plan |
| **Evaluator** | Pass/fail score, reproducible setup, pinned versions |
| **Maintainer** | Oracle sanity check, skeleton regeneration, manifest |

## User stories

1. **As an agent**, I read `spec/scrutor.md` and failing tests, implement `repos/scrutor/src/Scrutor/`, and run `./scripts/test.sh repos scrutor` until all tests pass.
2. **As an evaluator**, I run the same command and record pass rate (e.g. 42/80) without giving the agent oracle access.
3. **As a maintainer**, I run `./scripts/test.sh oracle scrutor` to verify the gold snapshot still passes 80/80 after harness changes.

## Scope

### In scope

- Full behavior covered by the 80 existing xUnit tests:
  - Assembly and type scanning (`Scan`)
  - Fluent class filters and registration strategies
  - Attribute-based registration (`ServiceDescriptorAttribute`)
  - Keyed service registration
  - Service decoration (`Decorate`), including open generics
- Public API aligned with `spec/scrutor.md` (upstream README)
- Multi-target library build (net462, netstandard2.0, net8.0, net10.0)

### Out of scope

- New public API not present in upstream Scrutor
- Documentation beyond what agents need to complete the task
- CI for agent runs (optional follow-up)

## Success metrics

| Metric | Target |
|--------|--------|
| Test pass rate on `repos/scrutor` | **80 / 80** |
| Oracle sanity | **80 / 80** on `../commit0-sharp-oracle/scrutor` |
| Build | Release build succeeds, `TreatWarningsAsErrors` clean |
| Cheating resistance | Agent workspace excludes oracle; rules in `AGENTS.md` |
| Reproducibility | Pinned commit + SDK 10.0.100 via `global.json` |

## Current state

| Milestone | Status |
|-----------|--------|
| Harness (skeleton generator, scripts, oracle isolation) | Done |
| Minimal scanning slice (`FromTypes` path) | Done — **4/80** tests pass |
| `Scan_TheseTypes` | Passes |
| Full library | **76 tests remaining** |

## Acceptance criteria

- [ ] `./scripts/test.sh repos scrutor` exits 0 with 80/80 passed
- [ ] `./scripts/test.sh oracle scrutor` exits 0 with 80/80 passed
- [ ] No `NotImplementedException` on production code paths exercised by tests
- [ ] Agent implementation is not a byte-for-byte copy of oracle (human/CI review)
- [ ] Phased plan in [scrutor-plan.md](./scrutor-plan.md) completed with documented test deltas

## Risks

| Risk | Impact | Mitigation |
|------|--------|------------|
| Agent reads oracle | Invalid benchmark | Oracle outside repo; `AGENTS.md`; eval context excludes oracle |
| Scope creep per session | Stalled progress | Phase-bound tasks; one subsystem at a time |
| Multi-TFM regressions | Build breaks on net462 | Full library build after each phase |
| Overfitting to tests | Fragile implementation | Cross-check behavior against `spec/scrutor.md` intent |

## References

- Agent prompt: [../prompts/implement-scrutor.md](../prompts/implement-scrutor.md)
- Technical requirements: [scrutor-trd.md](./scrutor-trd.md)
- Implementation plan: [scrutor-plan.md](./scrutor-plan.md)
- Human spec: [../spec/scrutor.md](../spec/scrutor.md)
- Manifest: [../manifest.yaml](../manifest.yaml)
