---
code: INC-STO-019
team: storefront
service: cart-service
title: Full carts became empty
date: 2026-06-18
---

## What happened

At 18:30 customer support reported 90 calls about empty carts. The log of `cart-service` showed `CART-OOM: store is full`.

## Cause

A search robot had created 2 million carts by opening links with "add to cart". The memory was full, and the store removed the oldest carts, which belonged to real customers.

## Fix

The robot was blocked at 18:55, and its carts were deleted at 19:10. The lost carts could not be brought back.

## Follow-up

A cart is now saved only after a real click. RB-STO-005 was written.
