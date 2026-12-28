---
code: RB-STO-012
team: storefront
service: catalog-api
title: Prices in the shop are wrong
date: 2026-09-10
---

## Symptoms

- Alert `PRICE-CHECK-FAILED`: more than 100 prices changed by over 50% in one import.
- Customers or colleagues report a strange price.

## Steps

1. Is it one product? Correct the price in the product system, and start `refresh-product` for it.
2. Are there many? Switch on `shop.hide-buy-button` for the affected group first, so that nobody buys at a wrong price.
3. Start the job `restore-prices`. It brings back the prices from before the last import.
4. Check five products by hand, and switch the setting off.

## Escalate

Tell the sales manager on duty if orders were made at a wrong price. They decide whether the orders are kept.
