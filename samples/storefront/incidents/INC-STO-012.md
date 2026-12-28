---
code: INC-STO-012
team: storefront
service: catalog-api
title: Cache became less useful every day
date: 2026-08-20
---

## What happened

At 17:40 the alert `CATALOG-LATENCY-HIGH` fired. The hit rate was 61%. It had fallen slowly for two weeks, not suddenly.

## Cause

A new filter page created a separate cache entry for each combination of color, size and price. The cache was full of entries that were used only once, and useful ones were removed.

## Fix

Filter pages were taken out of the cache at 18:30. The hit rate was 92% the next morning.

## What did not help

`warm-catalog-cache`. It helped for an hour, and then the filter pages filled the cache again.

## Follow-up

An alert now fires when the hit rate is below 85% for one hour.
