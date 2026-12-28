---
code: INC-PAY-027
team: payments
service: refund-service
title: Refunds waited for a missing file
date: 2026-07-09
---

## What happened

At 10:00 the alert `REFUND-STUCK` fired for 520 refunds. All had the state "sent".

## Cause

The card provider had changed the name of its daily result file. Our job looked for the old name, found nothing, and ended without an error. The customers had already received their money.

## Fix

The job `read-refund-results` was started with the new file name at 11:30. All refunds had the state "done" at 11:42.

## Follow-up

The job now fails with an error when no file has arrived by 06:00.
