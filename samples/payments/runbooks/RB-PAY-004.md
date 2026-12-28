---
code: RB-PAY-004
team: payments
service: payments-api
title: Certificate has expired or will expire
date: 2026-02-11
---

## Symptoms

- Alert `CERT-EXPIRES-SOON`, 14 days before the date.
- After the date, every call fails at once with `TLS-CERT-EXPIRED`.

## Steps

1. Find the certificate named in the alert.
2. Start the job `renew-certificate` for that name.
3. Restart the services that use it, one instance at a time. They read the certificate only when they start.
4. Confirm the new date with the check `certificate-dates`.

## Note

Renewal without a restart is not enough. The service keeps using the old certificate.
