---
code: INC-STO-013
team: storefront
service: catalog-api
title: Prices were one hundred times too high
date: 2026-09-08
---

## What happened

At 06:15 a price import changed 4,200 products. A shirt for 25.00 cost 2,500 in the shop. Customers reported it at 07:30.

## Cause

A supplier sent its file with a comma instead of a point in the prices. The import removed the comma and read 25,00 as 2500.

## Fix

The buy button was hidden at 07:40. The old prices were restored at 08:05. No order had been made at a wrong price.

## Follow-up

The import now stops when more than 100 prices change by over 50%, and the alert `PRICE-CHECK-FAILED` fires. RB-STO-012 was written.
