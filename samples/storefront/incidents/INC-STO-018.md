---
code: INC-STO-018
team: storefront
service: search-service
title: Search was down for 17 minutes
date: 2026-10-08
---

## What happened

At 10:02 the search page showed only errors, and the alert `SHOP-ERRORS-HIGH` fired. Product pages worked.

## Cause

Two of the three search servers were restarted for updates at the same time. The last one refuses to answer alone, because it cannot know whether its data is complete.

## Fix

`shop.simple-search` was switched on at 10:09, so customers could find products by name. The servers were ready at 10:19.

## Follow-up

Search servers are now updated one at a time, and the next one waits until all three are healthy.
