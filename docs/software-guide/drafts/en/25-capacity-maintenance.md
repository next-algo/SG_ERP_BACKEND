---
screen: Capacity Maintenance
area: Files
route: /files/capacity-maintenance
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Capacity Maintenance

## 1. What is this screen?

Capacity is the size or rating of a product — for example 1.0 ton, 1.5 ton, 32 inch, 200 litre. Every item must have one, and it is used to tell similar products apart in lists and reports.

The product structure runs: **Type → Company → Category → Capacity → Item**.

## 2. Who uses it

Head Office staff who look after the product master.

## 3. The list page

Add New, the All / Active / In-Active chips with counts, refresh and search.

**Columns:** Sr#, Code, Capacity Description, Status, Action.

## 4. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits, filled in by the system when adding (highest used + 1). Read-only when editing. |
| Capacity Description | Yes | Maximum 40 characters. |
| Status | — | Active or In-Active. |

The list loads up to 1000 capacities. Delete is shown only to a **Super Admin**. Unlike Category and Company, a capacity can be made In-Active even when its items hold stock.

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | Code or description is empty. | Fill the highlighted fields. |
| *The Code Already Exist!!* | Another capacity uses this code. | Use the code the system suggests. |
| *Incorrect Format!* | The value sent to the server was not in the expected format. | Refresh the page (Ctrl + F5) and try again. |

## 6. Common questions

**Do capacities belong to a category?**
On the item form, the capacity list is narrowed by the category chosen, so only sensible capacities are offered.

**Can I add a capacity while creating an item?**
Yes — the item form has a **+** button next to the Capacity field.

**How should capacities be written?**
Keep one style for all of them, for example "1.5 TON" everywhere rather than "1.5 Ton" in some places and "1.5T" in others. Reports group on this text.

## 7. Related screens

- Type, Company and Category Maintenance.
- Item Maintenance — capacity is required on every item.
- Item reports — filter by capacity.

## 8. Points to confirm (reviewer)

- Is there a naming standard for capacities that should be written into this guide?
