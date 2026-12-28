---
code: RB-STO-005
team: storefront
service: cart-service
title: Carts are empty or cannot be saved
date: 2026-06-22
---

## Symptoms

- Alert `CART-ERRORS-HIGH`, or log message `CART-OOM: store is full`.
- Customers say that products disappear from the cart.

## Checks

1. Look at the memory use of the cart store. Above 90%, it removes the oldest carts.
2. Check whether `cart-service` was released today.

## Steps

- Memory is above 90%: start the job `remove-guest-carts`. It deletes carts of visitors who have been away for more than 14 days.
- Memory is still high afterwards: double the memory of the store. This takes five minutes and keeps the carts.
- A release happened: roll it back.

## Do not

Never restart the cart store. All carts live in memory and would be lost.
