---
code: INC-STO-010
team: storefront
service: web-shop
title: Checkout slow during the night
date: 2026-03-14
---

## What happened

At 02:09 the alert `CHECKOUT-FAILS-HIGH` fired. Customers waited up to 10 seconds at the payment step, and some gave up. Product pages were fast.

## Cause

`payments-api` was slow. The reason was inside the payments team's systems.

## Fix

Nothing was changed in the shop. The payments team solved the problem, and checkout was normal at 02:53.

## Lesson

The shop had no other way to pay. The setting `shop.pay-by-invoice` was added in April.
