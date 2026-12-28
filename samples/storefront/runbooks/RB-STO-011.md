---
code: RB-STO-011
team: storefront
service: email-sender
title: Order emails are late
date: 2026-08-03
---

## Symptoms

- Alert `EMAIL-QUEUE-HIGH`: more than 3,000 emails wait.
- Customers call because they have no order confirmation.

## Checks

1. Look at the answer of the email provider. `MAIL-LIMIT` means that today's limit is used up.
2. Check whether marketing sends a newsletter today.

## Steps

- The limit is used up: pause the newsletter with the job `pause-newsletter`. Ask the provider for a higher limit by phone.
- The provider is down: wait. Emails are kept for three days and sent later.
- One email fails again and again: move it to the queue `email-parked`.

## Note

The order is safe even if the email is late. Customers can see it under "My orders".
