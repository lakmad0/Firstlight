---
code: INC-PAY-015
team: payments
service: payments-api
title: Some customers paid twice
date: 2026-01-17
---

## What happened

At 09:00 customer support reported 63 customers who had been charged two times for one order. No alert had fired.

## Cause

A new version of the mobile app repeated a payment when the answer took longer than 5 seconds. It created a new payment number each time, so our service saw two different payments.

## Fix

The repeat was switched off in the app settings at 10:20. All second payments were refunded the same day.

## Follow-up

The app now sends the same payment number when it repeats. There is no runbook and no alert for double payments yet.
