---
code: INC-PAY-011
team: payments
service: payments-api
title: Half of the payments failed after a key change
date: 2026-10-14
---

## What happened

At 10:05 about half of all payments failed with `PROV-401`. The rest worked normally.

## Cause

The key for the card provider had been changed that morning. The new key was saved in region north only. Region west still used the old key, which was deleted at 10:04.

## Fix

The new key was saved in region west at 10:29, and the instances there were restarted. All payments worked at 10:34.

## Follow-up

RB-PAY-017 now names both regions and asks for a test payment in each.
