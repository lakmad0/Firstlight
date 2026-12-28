---
code: INC-STO-002
team: storefront
service: catalog-api
title: Catalog API ran out of connections
date: 2026-06-11
---

## What happened

At 15:02 the alert `CATALOG-LATENCY-HIGH` fired. The cache hit rate was normal, at 93%.

## Cause

A new export for a partner forgot to close its database connections. After two hours all 100 were in use.

## Fix

A rolling restart at 15:20 freed the connections, and the export was switched off at 15:24.

## Lesson

The restart alone would have helped for about two hours.
