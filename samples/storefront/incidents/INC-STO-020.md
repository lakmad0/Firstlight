---
code: INC-STO-020
team: storefront
service: cart-service
title: Carts lost after a release
date: 2026-09-24
---

## What happened

At 09:12 the alert `CART-ERRORS-HIGH` fired. Every customer with an older cart saw an error. Memory use was normal, at 48%.

## Cause

Release 3.4 saved carts in a new form and could not read the old one.

## Fix

Release 3.4 was rolled back at 09:20. Old carts worked again, but the 310 carts saved by the new version could not be read by the old one and were lost.

## Lesson

A new version must first read both forms. Only a later release may start to write the new one.
