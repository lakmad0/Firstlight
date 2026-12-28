---
code: INC-PAY-017
team: payments
service: payments-api
title: Certificate was valid but not accepted
date: 2026-10-27
---

## What happened

At 13:02 all calls to the second provider failed with `TLS-CHAIN-INVALID`. The certificate had been renewed at 13:00 and was valid for a year.

## Cause

The certificate had been saved without the certificate of the company that signed it. Without that second part, the other side cannot check it. The error is not the same as `TLS-CERT-EXPIRED`.

## Fix

The complete certificate was saved at 13:40, followed by a rolling restart. Calls worked at 13:46.

## What did not help

Starting `renew-certificate` a second time. It created another certificate with the same missing part.

## Follow-up

The job now refuses to save an incomplete certificate.
