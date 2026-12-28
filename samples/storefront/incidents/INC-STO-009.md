---
code: INC-STO-009
team: storefront
service: web-shop
title: Half of the orders stopped at payment
date: 2026-10-14
---

## What happened

At 10:07 the alert `CHECKOUT-FAILS-HIGH` fired. About half of the orders failed at the payment step. All other pages worked.

## Cause

`payments-api` answered with errors. The storefront team first searched in its own release of the day before, and lost 15 minutes.

## Fix

The payments engineer on duty was called at 10:22 and was already working on it. Orders were normal at 10:34.

## Follow-up

The dashboard "Checkout" now shows the answers of `payments-api`, and RB-STO-010 was updated.
