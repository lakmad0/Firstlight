---
code: INC-STO-007
team: storefront
service: web-shop
title: Errors after a release of the shop
date: 2026-08-12
---

## What happened

At 13:20 the alert `SHOP-ERRORS-HIGH` fired. 6% of pages failed, six minutes after release 7.3.

## Cause

The new version could not show products without a picture. About one product in fifteen has none.

## Fix

Release 7.3 was rolled back at 13:29. The errors stopped at once.

## Follow-up

The test data now contains products without a picture, a price or a description.
