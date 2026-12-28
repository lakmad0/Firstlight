---
code: RB-STO-002
team: storefront
service: catalog-api
title: Catalog API is slow or failing
date: 2026-05-28
---

## Symptoms

- Alert `CATALOG-LATENCY-HIGH`, or product pages without prices.

## Checks

1. Look at the cache hit rate. Normal is above 90%.
2. Look at database connections in use. The pool limit is 100.

## Steps

- Hit rate dropped suddenly: the cache was emptied or restarted. Start the job `warm-catalog-cache` and wait ten minutes.
- Connections are at the limit and the hit rate is normal: restart `catalog-api` one instance at a time.

## Do not

Do not empty the cache to "start clean". All requests then go to the database at the same moment.
