---
code: INC-STO-028
team: storefront
service: email-sender
title: Order emails were sent twice
date: 2026-09-02
---

## What happened

At 10:15 customers asked whether they had ordered two times. Each order had one entry in the system, but two emails.

## Cause

`email-sender` was moved to new servers, and the old ones were not switched off. Both read the same orders for 70 minutes.

## Fix

The old servers were switched off at 10:40. No order and no payment was doubled.

## Follow-up

Each email now has a number, and the same number is never sent again. There is no runbook for double emails.
