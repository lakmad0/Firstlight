---
code: INC-PAY-018
team: payments
service: ledger-worker
title: Only one ledger worker was running
date: 2026-07-30
---

## What happened

At 05:25 the alert `LEDGER-QUEUE-HIGH` fired with 8,400 waiting messages. Disk space was normal, and no message had a high attempt number.

## Cause

Two servers had been restarted for updates during the night. Two of the three workers did not start again, because their servers were still marked as "in maintenance".

## Fix

The mark was removed at 05:50, and the workers were scaled to 5. The queue was empty at 06:35.

## Follow-up

An alert now fires when fewer than 3 workers run for ten minutes.
