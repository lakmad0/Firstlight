---
code: INC-PAY-029
team: payments
service: payout-job
title: No payouts on a bank holiday
date: 2026-05-01
---

## What happened

At 07:00 the alert `PAYOUT-MISSED` fired. The engineer on call was woken up and searched for a fault for 50 minutes.

## Cause

It was a bank holiday. The bank accepts no files on that day, and the job had skipped it correctly. Only the alert did not know the calendar.

## Fix

None was needed. The payouts were sent on the next working day.

## Follow-up

The alert is now silent on bank holidays.
