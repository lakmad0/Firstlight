---
code: RB-STO-004
team: storefront
service: web-shop
title: Web shop certificate
date: 2026-01-15
---

## Symptoms

- Browsers show a security warning on every page.
- Alert `CERT-EXPIRES-SOON` for the name of the shop.

## Steps

1. Start the job `renew-shop-certificate`.
2. Wait two minutes. The load balancer loads the new certificate by itself, so no restart is needed.
3. Open the shop in a private window and check the date.
