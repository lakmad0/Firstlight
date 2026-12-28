---
code: INC-STO-011
team: storefront
service: catalog-api
title: Cache was empty after an automatic update
date: 2026-07-15
---

## What happened

At 04:10 the alert `CATALOG-LATENCY-HIGH` fired. Product pages needed 9 seconds. Nobody had changed anything.

## Cause

The cache server had installed an update and restarted by itself at 04:00. After a restart the cache is empty, so the hit rate fell from 93% to 0%.

## Fix

The job `warm-catalog-cache` ran from 04:31 to 04:43. Pages were fast again.

## Follow-up

The two cache servers now update on different nights, and the job starts automatically after a restart.
