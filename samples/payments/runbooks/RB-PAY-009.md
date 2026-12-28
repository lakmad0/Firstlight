---
code: RB-PAY-009
team: payments
service: refund-service
title: Refunds are stuck
date: 2026-04-02
---

## Symptoms

- Alert `REFUND-STUCK`: a refund has the state "sent" for more than 24 hours.
- Customers ask support where their money is.

## Checks

1. Search for the refund number on the card provider's own page.
2. Check whether the daily result file from the provider has arrived. It normally comes at 05:00.

## Steps

- The provider has the refund: start the job `read-refund-results`. It updates the state.
- The provider does not have it: send it again with the job `resend-refund`, one refund at a time.

## Do not

Never send a refund again before you have looked at the provider's page. The customer may get the money twice.
