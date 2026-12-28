---
code: INC-STO-024
team: storefront
service: login-service
title: Real customers were blocked as bots
date: 2026-10-19
---

## What happened

At 18:05 customers of one mobile phone company could not log in. The number of attempts was normal, and `LOGIN-FAILS-HIGH` did not fire, because blocked customers never reached the service.

## Cause

During a small bot attack at 16:30, an engineer had blocked a whole network address range in the firewall. Thousands of phones share these addresses.

## Fix

The block was removed at 18:50, after customer support had received 75 calls.

## Follow-up

Blocks in the firewall now end after one hour. RB-STO-007 warns against blocking mobile networks.
