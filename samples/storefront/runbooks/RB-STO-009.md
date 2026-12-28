---
code: RB-STO-009
team: storefront
service: web-shop
title: Prepare for a big sale
date: 2026-11-02
---

## When

One week before a sale with more than three times the usual visitors, such as Black Friday.

## Steps

1. Scale `web-shop` to 20 instances and `catalog-api` to 12, one day before.
2. Start `warm-catalog-cache` two hours before the sale begins.
3. Check that the memory of the cart store is below 40%.
4. Tell the payments team the start time and the expected number of orders.
5. Stop all releases from two days before until one day after.

## During the sale

If pages need longer than 4 seconds, switch on `shop.waiting-room`. New visitors wait in line, and those already inside can finish buying.
