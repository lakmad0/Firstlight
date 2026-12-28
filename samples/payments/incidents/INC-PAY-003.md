---
code: INC-PAY-003
team: payments
service: payments-api
title: All card payments failed for 22 minutes
date: 2026-02-08
---

## What happened

At 00:00 every card payment failed with `TLS-CERT-EXPIRED`.

## Cause

The certificate for the card provider had expired. It had been renewed two days before, but the service was never restarted and still used the old one.

## Fix

A rolling restart at 00:19 loaded the new certificate. Payments worked again at 00:22.

## Follow-up

The runbook RB-PAY-004 now says that a restart is needed after renewal.
