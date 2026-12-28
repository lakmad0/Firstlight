---
code: RB-STO-007
team: storefront
service: login-service
title: Too many login attempts from bots
date: 2026-10-20
---

## Symptoms

- Alert `LOGIN-ATTEMPTS-HIGH`: more than 2,000 attempts per minute. Normal is about 150.
- Most attempts fail, and they use many different customer names.

## Steps

1. Check that the login page shows the puzzle. It should appear by itself. If it does not, switch on `login.show-puzzle`. People can solve the puzzle, and most bots cannot.
2. Look for a pattern: the same browser name or the same country.
3. Block the pattern in the firewall for one hour, not longer.
4. List the accounts with a successful login during the attack, and start `force-new-password` for them.

## Do not

Do not block whole networks of mobile phone companies. Thousands of real customers share one address there.
