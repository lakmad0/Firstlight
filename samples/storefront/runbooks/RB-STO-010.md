---
code: RB-STO-010
team: storefront
service: web-shop
title: Checkout fails
date: 2026-10-15
---

## Symptoms

- Alert `CHECKOUT-FAILS-HIGH`: more than 5% of orders stop at the payment step.
- The other pages of the shop work.

## Checks

1. Look at the answers from `payments-api` on the dashboard "Checkout".
2. Check whether `web-shop` was released today.

## Steps

- `payments-api` is slow or answers with errors: call the payments engineer on duty. The storefront team cannot repair it.
- Our own release is the cause: roll it back.
- It takes longer than 15 minutes: switch on `shop.pay-by-invoice` for customers with an account.

## Do not

Do not ask customers to try again many times. They may have paid already.
