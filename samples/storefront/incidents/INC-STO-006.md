---
code: INC-STO-006
team: storefront
service: web-shop
title: Security warning on every page
date: 2026-07-08
---

## What happened

At 08:00 every browser showed a security warning. The number of orders fell to zero. The alert `CERT-EXPIRES-SOON` had fired 14 days earlier.

## Cause

The job `renew-shop-certificate` had been started, but it failed, because its access to the domain company had been removed. Nobody read the result, and the alert was marked as solved.

## Fix

The access was restored at 08:35, and the job ran again. The load balancer loaded the new certificate at 08:39.

## Follow-up

The alert can now be closed only when the date of the certificate has changed.
