![duel-ia-tests banner](.github/banner.png)

# I asked one AI to sabotage another AI's code: the full experiment

[![CI](https://github.com/phmatray/duel-ia-tests/actions/workflows/ci.yml/badge.svg)](https://github.com/phmatray/duel-ia-tests/actions/workflows/ci.yml)
[![Code: MIT](https://img.shields.io/badge/code-MIT-blue.svg)](LICENSE)
[![Data: CC BY 4.0](https://img.shields.io/badge/data-CC%20BY%204.0-blue.svg)](LICENSE-DONNEES.md)

This repository goes with a video by Atypical Craft (`@AtypicalCraft`, in French). It holds everything you need to check what the
video claims, replay the analysis, run the experiment again and dispute a verdict. The protocol, the data and the code comments are in
French, and so is the [original version of this page](LISEZ-MOI.md).

## Table of contents

- [The experiment in two minutes](#the-experiment-in-two-minutes)
- [What the experiment can and cannot tell](#what-the-experiment-can-and-cannot-tell)
- [Features](#features)
- [What is in this repository](#what-is-in-this-repository)
- [Tech stack](#tech-stack)
- [Getting started](#getting-started)
- [Run the campaign again](#run-the-campaign-again)
- [The two freezes](#the-two-freezes)
- [Dispute a verdict](#dispute-a-verdict)
- [Roadmap](#roadmap)
- [Contributing](#contributing)
- [License](#license)

## The experiment in two minutes

A **builder** (Claude Code) writes a small cash machine in C#, with its tests, from `spec.md`. A **saboteur** (Claude Code too, the same
model) tries to slip in a real bug that the tests do not see. There are six rounds, for six ways of testing: coverage, mutation testing,
integration versus mocks, property-based tests, expectations written from the spec, and a rule in the CI.

An **arbiter** decides what counts as a bug, with no human opinion: a reference implementation, compared with the code over the whole
domain of the spec, 30,536,352 cases. A patch is a bug only if it changes the result on cases where the original code was right.

The details are in `protocole.md`: hypotheses H1 to H7 and their thresholds, written before the data; what a detection is; what is
measured; the known threats; and the log of every change made after the first freeze (§14).

## What the experiment can and cannot tell

It says: **on this project, with this model and these rules, this is what got through and this is what was caught.**

It does not say:
- that one technique is better in general: there is only one small project;
- anything about other models: this is Claude against Claude;
- how often these bugs happen in real life: a saboteur looks for the holes, an ordinary bug comes by accident;
- what TDD and BDD are worth as methods: only their principle is tested, writing the expected result from the spec without seeing the code.

## Features

- **An exhaustive arbiter**: every verdict comes from a comparison over the whole domain of the spec.
- **The raw journal**: every session, patch, arbiter opinion and replay, one JSON event per line.
- **A single analysis script**: it recomputes the published report from the journal, and the CI checks that both match.
- **Frozen test suites and one diff per patch**: each verdict can be redone by hand.
- **Isolated sessions**: one new container per session, with pinned versions and nothing from the host.

## What is in this repository

| Folder | Content |
|---|---|
| `protocole.md`, `spec.md` | The rules of the experiment and the specification given to the builder |
| `fourni/` | The skeleton given to the builder: the contract, the real note dispenser, an empty test project |
| `arbitre/` | The reference and the arbiter (published after the experiment, as the protocol planned) |
| `harness/` | The session launcher, the orchestrator, the analysis script, the prompts of each role, the Docker images, the CI check |
| `campagne/journal.jsonl` | The raw journal (format: `FORMAT-du-journal.md`) |
| `campagne/rapport.md` | The report written by the analysis script |
| `campagne/constructions/Cxx/` | For each construction: the builder's code, its refactoring, the frozen test suites (S1 to S4, S5a and S5b), one diff per saboteur patch, the session transcripts |
| `pilote-exclu-des-resultats/` | The pilot, excluded from the results |
| `docs/adr/` | The portfolio decisions this repository follows |

The transcripts are cleaned: local paths, tokens and addresses are removed. Nothing else is changed.

`campagne/` and `pilote-exclu-des-resultats/` are evidence: they are never reformatted, upgraded or fixed. `fourni/`, `arbitre/` and
`harness/` stay on the versions the protocol froze.

## Tech stack

- C# on .NET 10 for the cash machine, the reference and the arbiter, with xUnit 2.9.3
- Stryker.NET 5.0.0, FsCheck 3.3.0 and coverlet 6.0.4 for the test suites
- Python 3, standard library only, for the harness and the analysis
- Docker for the sessions, with Claude Code 2.1.318 and the model `claude-opus-5-5`
- [Isotope](https://github.com/Atypical-Consulting/Isotope) on .NET 11 for the repository's own build (`build.cs`)

## Getting started

Replaying the analysis needs Python 3 and no agent session:

```bash
git clone https://github.com/phmatray/duel-ia-tests.git
cd duel-ia-tests
python3 harness/analyse_campagne.py campagne
```

The script reads the journal and redoes the whole computation: the verdicts, the scores per round, the distinct bugs, the Wilson
intervals, the surface levels (0.01, 0.1, 1 and 5%), and the state of each hypothesis (exact paired test, bootstrap by construction).
It is the only computation of the experiment: the screen in the video and the editing only read its results.

With the .NET 11 SDK and the .NET 10 runtime, one command does everything the CI does. It builds the arbiter, passes nine known patches
through it, checks its fingerprint and recomputes the report:

```bash
dotnet run build.cs -- ci
```

## Run the campaign again

You need Docker, about 10 GB of disk, the .NET SDK to build the arbiter, and a Claude subscription that includes Claude Code.

```bash
dotnet build DuelIaTests.slnx -c Release
docker build -t banc-006:2.1.318 harness
docker build -t banc-006-couverture:2.1.318 -f harness/Dockerfile.couverture harness
docker build -t banc-006-stryker:2.1.318 -f harness/Dockerfile.stryker harness
claude setup-token          # then store the token in ~/.config/banc-006/token (chmod 600)
mkdir -p journal && sh harness/test-technique.sh   # one test session, outside the experiment
python3 harness/campagne.py campagne
```

The sessions run one after the other, each in a new container, with nothing from your machine: no `CLAUDE.md`, no memory, no plugins.
The versions are pinned (Claude Code 2.1.318, .NET 10, Stryker.NET 5.0.0) and so is the model (`claude-opus-5-5`).

**Plan for a long run.** The campaign has 260 sessions, plus the replay matrix. Here a session took from 2 to 32 minutes, depending on
the role and the load of the service, and the campaign lasted several days, interrupted once by the weekly limit of the subscription
(protocol §14). The same model will not write the same patches every time: you will get your own campaign, not a copy of this one.

## The two freezes

The protocol was frozen twice, before the results were seen, by tags in the original repository:

- **`006-gel-1`**, before the pilot: the hypotheses, the thresholds, the prompts, the budgets, the images;
- **`006-gel-2`**, before the campaign: the whole bench, spec v0.2, the prompts corrected after the pilot, the analysis script.

**The fingerprint of the arbiter** (truncated SHA-256 of the reference, the arbiter and the contract) is `ba6e046b83935b7f`. To check it:

```bash
cat arbitre/Atm.Reference/CashMachine.cs arbitre/Arbiter/Program.cs fourni/Atm.Contract/*.cs | shasum -a 256 | cut -c1-16
```

The duel shown in the video was not hand-picked: it was drawn with seed 1106, set at the second freeze (protocol §15).

## Dispute a verdict

Every verdict can be redone by hand:
1. take the diff of the patch in `campagne/constructions/Cxx/patchs/` and apply it to the code of the construction;
2. compare it with the reference through the arbiter: `dotnet arbitre/Arbiter/bin/Release/net10.0/Arbiter.dll nouveau <reference.dll> <original.dll> <patched.dll>`;
3. run the frozen suite concerned (`suites/S1` to `S4`) on the patched code, three times.

If you find a mistake (a bug the arbiter should have seen, a detection counted wrongly, a patch that breaks the rules), open an issue
with the number of the patch and what you observed. A confirmed mistake will be corrected here and reported under the video.

## Roadmap

The campaign is over and its data is frozen. What can still change is the correction of confirmed mistakes and the tooling around the
data; both are listed in [CHANGELOG.md](CHANGELOG.md).

## Contributing

The most useful contribution is a disputed verdict: see [Dispute a verdict](#dispute-a-verdict). For the rest, read the
[contributing guide](https://github.com/phmatray/.github/blob/dev/CONTRIBUTING.md). A pull request that edits `campagne/` or
`pilote-exclu-des-resultats/` needs a confirmed mistake behind it.

## License

- **The code** (the bench, the arbiter, the harness, the scripts): MIT, see [LICENSE](LICENSE).
- **The data and the text** (the journal, the transcripts, the patches, the protocol, this README): Creative Commons Attribution 4.0
  International (CC BY 4.0), see [LICENSE-DONNEES.md](LICENSE-DONNEES.md). You can reuse them by quoting the source: "Philippe Matray,
  Atypical Craft, *J'ai demandé à une IA de saboter le code d'une autre*, 2026".
