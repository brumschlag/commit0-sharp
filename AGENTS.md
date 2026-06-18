# Agent rules (Commit0-Sharp)

You are implementing a .NET library from **visible Gherkin specs**. Hidden xUnit tests grade final submissions.

Repo ids are listed in [`manifest.yaml`](manifest.yaml); `./scripts/list-repos.sh` prints them.

## Scrutor

**Start here:** [prompts/implement-scrutor.md](prompts/implement-scrutor.md) · [test/scrutor/Scrutor.Specs/Features/](test/scrutor/Scrutor.Specs/Features/)

| Do | Don't |
|----|-------|
| Read `spec/scrutor.md` and `test/scrutor/Scrutor.Specs/Features/*.feature` | Read `../commit0-sharp-oracle/` |
| Edit **only** `repos/scrutor/src/Scrutor/` | Edit `test/scrutor/Scrutor.Specs/Scenarios/` |
| `./scripts/test-specs.sh scrutor` — visible feedback | Copy oracle source into `repos/` |
| `./scripts/test.sh repos scrutor` — hidden grade | |

**Target:** 80/80 hidden tests.

Docs: [docs/scrutor-prd.md](docs/scrutor-prd.md) · [docs/scrutor-plan.md](docs/scrutor-plan.md)

## MediatR

**Start here:** [prompts/implement-mediatr.md](prompts/implement-mediatr.md) · [test/mediatr/MediatR.Specs/Features/](test/mediatr/MediatR.Specs/Features/)

| Do | Don't |
|----|-------|
| Read `spec/mediatr.md` and `test/mediatr/MediatR.Specs/Features/*.feature` | Read `../commit0-sharp-oracle/` |
| Edit **only** `repos/mediatr/src/MediatR/` | Edit `test/mediatr/MediatR.Specs/Scenarios/` |
| `./scripts/test-specs.sh mediatr` — visible feedback | Copy oracle source into `repos/` |
| `./scripts/test.sh repos mediatr` — hidden grade | |

**Target:** 173/173 runnable hidden tests (4 upstream skips).

Docs: [docs/mediatr-prd.md](docs/mediatr-prd.md) · [docs/mediatr-plan.md](docs/mediatr-plan.md)

## Grading (maintainers)

```bash
./scripts/test.sh oracle scrutor    # 80/80
./scripts/test.sh oracle mediatr    # 173/173, 4 skipped
```

See [docs/gherkin-architecture.md](docs/gherkin-architecture.md).
