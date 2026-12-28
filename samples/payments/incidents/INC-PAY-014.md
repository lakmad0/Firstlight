---
code: INC-PAY-014
team: payments
service: payments-api
title: Saved cards failed during a provider switch
date: 2026-09-22
---

## What happened

At 18:15 the card provider became slow. The backup provider was switched on at 18:21, as RB-PAY-003 says. From 18:25 customer support received 140 calls about saved cards.

## Cause

The backup provider does not support saved cards. Support had not been told, so they reported it as a new fault, and a second engineer searched for it for 20 minutes.

## Fix

The main provider was normal at 18:55, and the setting was turned off at 19:25.

## Follow-up

The setting now sends a message to customer support automatically.
