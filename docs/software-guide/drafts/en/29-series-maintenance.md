---
screen: Series Maintenance
area: Files
route: /files/series-maintenance
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Series Maintenance

## 1. What is this screen?

A series is the product line a model belongs to inside a brand — for example an "inverter" series or an "economy" series. It is an optional tag on an item, used to group models that belong together.

## 2. Who uses it

Head Office staff who look after the product master.

## 3. The list page

Add New, the All / Active / In-Active chips with counts, refresh and search.

**Columns:** Sr#, Code, Series Description, Status, Action.

## 4. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits, filled in by the system when adding. Read-only when editing. |
| Series Description | Yes | Maximum 40 characters. |
| Status | — | Active or In-Active. |

The list loads up to 1000 series. Delete is shown only to a **Super Admin**.

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | Code or description is empty. | Fill the highlighted fields. |
| *The Code Already Exist!!* | Another series uses this code. | Use the code the system suggests. |
| *Access Denied* | No right to view this screen. | Ask for the right in User Rights. |

## 6. Common questions

**Is series compulsory on an item?**
No. Type, company, category and capacity are required; series is optional and can be cleared again.

**How is series different from category?**
Category is what the product is (an air conditioner). Series is the product line it belongs to within the brand.

**Which reports use series?**
None. Unlike type, company, category and capacity, no report filters or groups on series — it is only a tag kept on the item.

**Can I add a series while creating an item?**
Yes — the item form has a **+** button next to the Series field.

## 7. Related screens

- Item Maintenance — where the series is set on an item.
- Type, Company, Category and Capacity Maintenance.

## 8. Points to confirm (reviewer)

All confirmed — nothing open on this screen.
