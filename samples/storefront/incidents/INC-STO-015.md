---
code: INC-STO-015
team: storefront
service: catalog-api
title: Slow product pages after a database change
date: 2026-11-04
---

## What happened

At 14:08 the alert `CATALOG-LATENCY-HIGH` fired, ten minutes after release 5.2 of `catalog-api`. The cache hit rate was 94%, and connections were at 71 of 100.

## Cause

The release added a new search by brand. The database had no index for it and read all 600,000 products each time.

## Fix

Release 5.2 was rolled back at 14:19. This was enough, because the database itself had not been changed. The index was added two days later, before the next try.

## Lesson

Queries on the product table are now tested with the full number of products.
