---
code: RB-STO-001
team: storefront
service: web-shop
title: Web shop shows errors
date: 2026-05-28
---

## Symptoms

- Alert `SHOP-ERRORS-HIGH`: more than 2% of pages answer with an error.

## Checks

1. Find which page fails. Product pages use `catalog-api`, and the search page uses `search-service`.
2. If all pages fail at once, check the certificate date first. Follow RB-STO-004.
3. Check whether a release or a settings change happened in the last hour.

## Steps

- Only product pages fail: follow RB-STO-002.
- Only search fails: switch on `shop.simple-search`. Customers can then still find products by name.
- A change happened: roll it back.
