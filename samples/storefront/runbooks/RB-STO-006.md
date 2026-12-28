---
code: RB-STO-006
team: storefront
service: login-service
title: Customers cannot log in
date: 2026-07-06
---

## Symptoms

- Alert `LOGIN-FAILS-HIGH`: more than 20% of logins fail.

## Checks

1. Read the reason in the log. `LOGIN-KEY-EXPIRED` means that the signing key is too old.
2. Check the number of attempts. If it is ten times higher than usual, follow RB-STO-007.
3. Check whether the database of `login-service` answers.

## Steps

- The key is too old: start the job `new-login-key`. Customers who are logged in stay logged in.
- The database does not answer: switch on `shop.guest-checkout`, so that customers can buy without an account, and call the database engineer on duty.

## Note

A failed login does not stop guests from buying.
