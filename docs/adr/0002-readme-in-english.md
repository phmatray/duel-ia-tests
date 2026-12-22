---
id: 2
title: README in English
status: accepted
date: 2026-12-06
deciders:
- Philippe Matray
tags:
- subject:docs
---

# README in English

## Context and Problem Statement

READMEs across the portfolio mix French and English, and public repositories are read by an English-speaking audience.

## Decision Outcome

Every README is written in English. Virgil decides by English and French stop words; an unreadable README is unknown.

```virgil
checks:
  - builtin: readme-english
```

## Consequences

- French notes move out of READMEs.
- A README with no prose fails until it has a sentence.
