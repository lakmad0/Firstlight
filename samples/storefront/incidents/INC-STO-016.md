---
code: INC-STO-016
team: storefront
service: search-service
title: One product stopped the search update
date: 2026-07-21
---

## What happened

At 07:55 the alert `SEARCH-INDEX-OLD` fired. The job `update-search-index` had failed four times. Disk space was normal.

## Cause

One product had a description of 9 million characters, because a complete picture had been pasted in as text. The search server refused it with `SEARCH-413`, and the job stopped at that product each time.

## Fix

The description was shortened at 08:40. The job continued from the same place and finished at 08:52.

## Follow-up

The job now skips a product that is refused and writes it in a list.
