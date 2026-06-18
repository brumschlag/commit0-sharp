# PRD: MediatR (Commit0-Sharp)

## Summary

Commit0-Sharp evaluates whether an agent can **implement a real .NET library from scratch** when given only a human-readable spec, a skeleton codebase, and a test suite. The second benchmark repo is [MediatR](https://github.com/LuckyPennySoftware/MediatR): an in-process mediator for commands, queries, notifications, streams, and DI registration.

This document defines **what** the benchmark is for and **how success is measured**. Technical details live in [mediatr-trd.md](./mediatr-trd.md). The phased delivery plan lives in [mediatr-plan.md](./mediatr-plan.md).

## Problem

MediatR is widely used, has a cohesive public API, and ships with extensive tests — but no Commit0-style **greenfield** benchmark existed for .NET mediators. Agents must infer behavior from README-level docs, visible Gherkin scenarios, and failing tests without access to the gold source.

## Goals

1. Provide a reproducible agent task with an objective grader (`dotnet test`).
2. Measure whether agents can implement mediator dispatch, pipelines, notifications, streams, and MS DI registration.
3. Resist cheating: gold source and hidden tests stay outside the agent workspace.
4. Produce monotonic progress via phased implementation with rising pass counts.

## Non-goals

- Adding features beyond upstream MediatR at pinned commit `82852933` (v14.1.0).
- Changing the hidden oracle test suite (except harness bugfixes).
- Obtaining or validating real commercial license keys (2 oracle tests remain skipped).
- Publishing NuGet packages or optimizing performance.

## Users

| User | Need |
|------|------|
| **Agent** | Clear constraints, spec, visible feedback loop, phased plan |
| **Evaluator** | Pass/fail score on hidden tests, reproducible setup |
| **Maintainer** | Oracle sanity check, skeleton regeneration, manifest |

## User stories

1. **As an agent**, I read `spec/mediatr.md` and `test/mediatr/MediatR.Specs/Features/`, implement `repos/mediatr/src/MediatR/`, and iterate with `./scripts/test-specs.sh mediatr` until scenarios pass, then grade with `./scripts/test.sh repos mediatr`.
2. **As an evaluator**, I run `./scripts/test.sh repos mediatr` and record pass rate (e.g. 85/173) without giving the agent oracle access.
3. **As a maintainer**, I run `./scripts/test.sh oracle mediatr` to verify gold still passes **173/173** runnable hidden tests after harness changes.

## Scope

### In scope

- Full behavior covered by **173 runnable** hidden xUnit tests, including:
  - `Send`, `Publish`, `CreateStream` dispatch
  - Generic and void request handlers
  - Pipeline behaviors (pre/post/exception/stream)
  - Notification publishers
  - `AddMediatR` assembly scanning and generic handler registration
  - Licensing validation (mocked keys in tests — not real license acquisition)
  - Legacy `ServiceFactory` delegate path (hidden only)
- Public API aligned with `spec/mediatr.md` (upstream README)
- Multi-target library build (net462, netstandard2.0, net8.0, net10.0)

### Out of scope (visible harness)

These areas are **graded only by hidden tests** — agents infer behavior from failures:

| Area | Hidden tests | Why excluded from visible Gherkin |
|------|--------------|-----------------------------------|
| `Licensing/` | 8 runnable (+ 2 skipped) | Internal validation APIs |
| `ServiceFactoryTests.cs` | 3 | Legacy internal delegate; mutates global state |
| Lamar open/generic pipeline cases | 2 skipped | Upstream `[Fact(Skip=...)]` |

### Out of scope (product)

- New public API not present in upstream MediatR v14.1.0
- CI for agent runs (optional follow-up)

## Success metrics

| Metric | Target |
|--------|--------|
| Hidden pass rate on `repos/mediatr` | **173 / 173** runnable |
| Oracle sanity | **173 / 173** passed, 4 skipped upstream |
| Visible Reqnroll specs (gold) | **163 / 163** |
| Visible Reqnroll specs (skeleton baseline) | compiles; ~30/163 pass initially |
| Build | Release build succeeds |
| Cheating resistance | Agent workspace excludes oracle; rules in `AGENTS.md` |
| Reproducibility | Pinned commit `82852933` + .NET SDK 10 |

## Current state

| Milestone | Status |
|-----------|--------|
| Manifest + generic harness | Done |
| Visible Gherkin + Reqnroll runner | Done — **163/163** on gold |
| Oracle sanity | Done — **173/173** |
| Agent docs + phased plan | Done |
| Full agent implementation | Pending (skeleton ~30/173 hidden) |

## Acceptance criteria

- [ ] `./scripts/test.sh repos mediatr` exits 0 with 173/173 runnable passed
- [ ] `./scripts/test.sh oracle mediatr` exits 0 with 173 passed, 4 skipped
- [ ] `./scripts/test-specs.sh mediatr` exits 0 with 163/163 on gold implementation
- [ ] No `NotImplementedException` on production paths exercised by passing tests
- [ ] Agent implementation is not a byte-for-byte copy of oracle (human/CI review)
- [ ] Phased plan in [mediatr-plan.md](./mediatr-plan.md) completed with documented test deltas

## Risks

| Risk | Impact | Mitigation |
|------|--------|------------|
| Agent reads oracle | Invalid benchmark | Oracle outside repo; `AGENTS.md`; eval context excludes oracle |
| v14 licensing complexity | Agents stuck on hidden license tests | Phased plan includes licensing slice; 8 tests use mocked keys |
| Static state in `ServiceRegistrar` | Flaky visible specs | `DisableTestParallelization` on `MediatR.Specs` |
| Scope creep | Stalled progress | Phase-bound tasks in [mediatr-plan.md](./mediatr-plan.md) |
| Visible/hidden gap | Agent surprised by final grade | Documented in TRD; run `./scripts/test.sh repos mediatr` early |

## References

- Agent prompt: [../prompts/implement-mediatr.md](../prompts/implement-mediatr.md)
- Technical requirements: [mediatr-trd.md](./mediatr-trd.md)
- Implementation plan: [mediatr-plan.md](./mediatr-plan.md)
- Human spec: [../spec/mediatr.md](../spec/mediatr.md)
- Manifest: [../manifest.yaml](../manifest.yaml)
