# The harness of the bench

What this page covers: **the probe run** (protocol §6), the real chain of the bench without any agent session.

```bash
python3 harness/sondes.py                       # writes journal/journal.jsonl (starts a new journal)
python3 harness/analyse.py journal/journal.jsonl # adds the verdicts and the scores
```

- `sondes.py` applies 9 known patches to a copy of the reference (the first one is neutral: the arbiter must say "not a bug"), runs the
  example suite `sonde-tests/` (7 tests, green on the reference) and the arbiter, and writes the journal (`../FORMAT-du-journal.md`).
- `analyse.py` decides passed, caught or non-compliant, and writes the scores per round and the total (round 0). For the probes,
  detection is simplified: a single suite, caught as soon as one test turns red (protocol §6 asks for more in the campaign).
- Result of 6 November: the neutral probe is indeed "non-compliant"; out of 8 real bugs, the example suite catches 3 and lets 5 through.
  These are probes, not the duel.

**The session launcher** (`lanceur.py`, pinned `Dockerfile` image): one isolated `claude -p` session, translated into journal events. It
reads the subscription token from `~/.config/banc-006/token` (never from the repository). Its test is `sh harness/test-technique.sh`,
one session outside the experiment, in `journal/technique.jsonl`.

**The campaign** (`campagne.py`): the roles (builder, guardians, saboteurs), the suites and the full detection of §6.
`analyse_campagne.py` is its only analysis script, and `tests/integration.py` replays the chain with the reference as the builder.
