---
screen: Item Stock Report
area: Reports → Item Reports
route: /reports/item-stock-report
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Item Stock Report

## 1. What is this screen?

This report answers one question: **how much stock of each item was there, as at a chosen date?**

It can be run for one branch or all, for one store or all, and narrowed down by company, category, type, capacity or a single item.

## 2. Who uses it

Branch storekeeper and manager for their own stock; Head Office for stock across branches.

## 3. Before you start

- Decide the date you want the stock as at.
- Decide whether you want the whole branch or one store (godown / showroom).

## 4. Filters

| Filter | Notes |
|---|---|
| Branch | Which branch's stock. Head Office is not selected by default. |
| To | The date you want the stock as at. |
| Preview Stock | **Opening** or **Closing**. Opening takes the same date; Closing takes one day back. |
| Year | The financial year the stock is counted from. |
| Type | Item type. |
| Company | Brand. |
| Category | Item category. |
| Store | The godown or showroom. Leave as All for the whole branch. |
| Capacity | Item capacity. |
| Stock | Which rows to show: All, Non Zero, Positive, Negative, Zero, More Than 1. |
| Status | Active or Non-Active items. |
| Search | Type at least 3 characters to search for an item. |
| Item | Pick one specific item. |

Press **Apply** (Alt + A) to run it.

## 5. Columns

| Column | What it shows |
|---|---|
| Sr# | Row number. |
| Code | Item code. |
| Descritpion | Item description. |
| Quantity | The stock on hand as at the date. |

The footer shows the **total quantity** of all rows.

## 6. Buttons

- **Apply** (Alt + A) — runs the report.
- **Print** (Alt + P).
- **Download** — PDF or Excel.
- **Return** (Alt + R).

## 7. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Fields Required* | A filter is missing. | Fill in branch, date and year. |
| *Invalid To Date Formate: (dd/mm/yyyy) or Within Financial Year* | The date is not valid, or is outside the financial year. | Enter it as dd/mm/yyyy inside the year selected. |
| *Please Enter atleast 3 Charachter* | The item search text is too short. | Type at least three characters. |

## 8. How the numbers are calculated

Stock is not stored as a number anywhere — it is worked out each time from the item's transactions.

For the branch, store and date you chose, the system takes every transaction of that financial year up to that date and adds them up:

| Transaction | Effect on stock |
|---|---|
| Sale invoice (INV) | **Reduces** stock |
| Purchase return (PRN) | **Reduces** stock |
| Issue (ISS) | **Reduces** stock |
| Everything else (receives, purchases, sale returns and so on) | **Increases** stock |

Two things are left out on purpose:

- transactions still **pending** (not yet confirmed);
- branches marked **not active**.

**Stock filter.** After the totals are worked out, the Stock filter decides which rows you see — for example *Negative* shows only items whose stock has gone below zero, which usually points to an entry mistake worth investigating.

**Rates.** When you run the report for an earlier date, the system also picks up the rate that applied on that date from the price sheets, rather than today's rate.

## 9. Common questions

**My stock figure does not match the physical count.**
Check the date and the store first. Then look for transactions still pending, and for negative rows — both usually explain the difference.

**What is the difference between Opening and Closing?**
Opening counts up to the same date; Closing counts up to one day before it.

**Why is an item's stock negative?**
Something was sold or issued that was never received into that store, or it was received into a different store. Check the item's ledger.

**Does this include stock that is in transit?**
Stock that has been issued has already left the store it was issued from, and only counts at the other end once it is received there.

## 10. Related screens

- Item Ledger and Serial Number Ledger — the entry-by-entry movement behind a figure.
- Item Stock (Serial Number Wise) — stock counted by serial number.
- Item Movement — transfers between stores.
- Item Maintenance — where the item and its serial setting are kept.

## 11. Points to confirm (reviewer)

- **Opening vs Closing** — please confirm the wording, since the on-screen tooltip ("Opening: Same Date, Closing: One Day Back") is easy for staff to read the wrong way round.
- Is this report intended for branches only, or is it also used at Head Office?
- Should the guide explain what staff should do when they find negative stock — who do they report it to?
