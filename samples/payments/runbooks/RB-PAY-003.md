---
code: RB-PAY-003
team: payments
service: payments-api
title: Card provider is slow or down
date: 2026-04-18
---

## Symptoms

- Alert `PAY-PROVIDER-SLOW`, or many answers with code `PROV-504`.
- Database connections are normal, or rise slowly after the provider becomes slow.

## Steps

1. Check the status page of the card provider.
2. Turn on the setting `payments.use-backup-provider`. New payments then go to the second provider.
3. Do not repeat failed payments by hand. The `ledger-worker` repeats them safely.
4. Turn the setting off when the provider has been normal for 30 minutes.

## Note

The backup provider does not support saved cards. Tell customer support before you switch.
