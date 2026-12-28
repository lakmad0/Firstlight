---
code: INC-STO-027
team: storefront
service: email-sender
title: A newsletter blocked order emails
date: 2026-07-28
---

## What happened

At 11:45 the alert `EMAIL-QUEUE-HIGH` fired with 5,100 waiting emails. The email provider answered with `MAIL-LIMIT`.

## Cause

Marketing had sent a newsletter to 400,000 customers at 10:00. Newsletters and order emails share the same daily limit, and it was used up.

## Fix

The newsletter was paused at 12:05. The provider raised the limit by phone at 12:40, and all order emails were sent by 13:10.

## Follow-up

Order emails will get their own account at the provider. This is planned but not done yet.
