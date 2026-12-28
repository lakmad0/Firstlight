---
code: INC-STO-003
team: storefront
service: search-service
title: New products missing from search for a day
date: 2026-04-22
---

## What happened

The buying team reported at 09:10 that yesterday's products could not be found. No alert had fired.

## Cause

The disk of one search server was 97% full, so the index had become read-only. The alert `SEARCH-INDEX-OLD` had been switched off during maintenance and was never switched on again.

## Fix

Old indexes were removed at 09:40, and the update finished at 10:25.

## Follow-up

Alerts that are switched off for maintenance now switch on again after four hours.
