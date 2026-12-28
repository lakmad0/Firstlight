---
code: INC-STO-022
team: storefront
service: login-service
title: Nobody could log in for 26 minutes
date: 2026-07-02
---

## What happened

At 12:00 all logins failed, and the alert `LOGIN-FAILS-HIGH` fired. The log showed `LOGIN-KEY-EXPIRED`. Customers who were already logged in noticed nothing.

## Cause

The key that signs logins is valid for one year. It had been created by hand in July 2025, and nobody had planned the next one.

## Fix

A new key was created at 12:26 with the job `new-login-key`.

## What did not help

The engineer thought of a certificate and started `renew-shop-certificate`. The two are not related.

## Follow-up

The job now runs by itself every six months. RB-STO-006 was written.
