---
code: INC-PAY-028
team: payments
service: refund-service
title: 112 refunds were paid twice
date: 2026-03-26
---

## What happened

At 15:10 the finance team reported refunds that had been paid two times.

## Cause

The day before, 112 refunds were stuck in the state "sent". An engineer sent all of them again without checking the provider's page. The provider had already paid them, and only the answer was late.

## Fix

The money could not be taken back automatically. Customer support wrote to the 112 customers, and most returned it.

## Follow-up

RB-PAY-009 now starts with a check at the provider, and refunds can be sent again only one at a time.
