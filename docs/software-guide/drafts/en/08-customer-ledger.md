---
screen: Customer Ledger
area: Reports → Ledgers
route: /reports/customer-ledger
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Customer Ledger

## 1. What is this screen?

This report shows everything that happened on one customer's account between two dates: what they were invoiced, what they returned, what they paid, and what the balance is after each entry.

It is the report to open when a customer asks *"how much do I owe?"* or disputes a figure.

## 2. Who uses it

Accounts staff, the branch manager, and anyone dealing with a customer's balance.

## 3. Before you start

- Know the customer's account code, or enough of their name to find it in the dropdown.
- The From and To dates must fall inside the financial year selected.

## 4. Filters

| Filter | Notes |
|---|---|
| Branch | The branch whose books you are looking at. |
| From / To | The date range. Both must be inside the selected financial year. |
| Year | The financial year. |
| A/C | The customer account. The list is filtered to the credit customer accounts of the branch selected. |
| Type | Which document types to include. You can pick more than one: All, Cash Receipt Voucher, Cash Payment Voucher, Bank Receipt Voucher, Bank Payment Voucher, Journal Voucher, Item Purchase, Item Purchase Return, Item Receive, Item Issue, Item Sale, Item Sale Return. |

Press **Apply** (Alt + A) to run the report, **Return** (Alt + R) to go back, **Print** (Alt + P) to print.

## 5. Columns

| Column | What it shows |
|---|---|
| Sr# | Row number. |
| Date | Date of the entry. |
| Type | Document type. A sale invoice is shown as **SAL**. |
| Trans # | The document number. |
| Description | The item description, or the voucher narration. |
| Rate | The rate, on item lines. |
| Quantity | The quantity, on item lines. |
| Debit | Amount charged to the customer. |
| Credit | Amount credited to the customer. |
| Amount | The running balance after this entry. |

**Footer totals:** total quantity, total debit, total credit, and the closing balance.

## 6. Buttons

- **Apply** (Alt + A) — runs the report.
- **Print** (Alt + P).
- **Download** — PDF or Excel.
- **Return** (Alt + R) — back to the report list.

## 7. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Account Code Required* | No customer account was selected. | Pick the account. |
| *Invalid From Date Formate: (dd/mm/yyyy) or Within Financial Year* | The From date is not a valid date, or falls outside the financial year. | Enter it as dd/mm/yyyy, inside the year selected. |
| *Invalid To Date Formate: (dd/mm/yyyy) or Within Financial Year* | Same problem on the To date. | As above. |
| *Enter Valid From and To Date* | The From date is after the To date. | Swap them. |
| *Fields Required* | A filter is missing. | Fill in branch, dates, year and account. |

## 8. How the numbers are calculated

**Opening Balance.** When **Type** is set to *All*, the first row of the report is an opening balance row. It is the customer's balance as it stood on the day before the From date.

**Running balance.** Each row after that is worked out as:

> Balance = previous row's balance + Debit − Credit

So the last row's balance is the closing balance for the period, and that is also the figure shown in the footer.

**Which entries appear.** Sales, sale returns, receipts, payments, purchases, issues, receives and journal vouchers on that account, within the dates. Selecting types narrows this down.

**Bank Payment Vouchers** are shown as two rows — the net amount and the tax amount separately — so the tax is visible in the ledger.

**Total quantity** adds up the item quantities, treating goods going out and goods coming in in opposite directions.

> **Note:** the opening balance row is only shown when Type is *All*. If you filter to particular document types, the report shows only those entries and there is no opening balance line, so the running balance is not the customer's true account balance.

## 9. Common questions

**Why does my closing balance look wrong?**
Check the Type filter. Unless it is set to *All*, entries are being left out and there is no opening balance row.

**What does SAL mean in the Type column?**
It is a sale invoice.

**The customer says they paid but I cannot see it.**
Check the date range, and check the branch — the receipt may have been entered at another branch or on a date outside your range.

**Can I export this?**
Yes — Download gives PDF or Excel.

## 10. Related screens

- General Ledger — the same view for any account.
- Supplier Ledger, Item Ledger, Installment Ledger — the same idea for other account types.
- Cash Receipt Voucher — where customer receipts are entered.
- Cash Sale and Sale Return — where the invoices come from.

## 11. Points to confirm (reviewer)

- This screen lists **credit customer** accounts. Installment customers are followed in the Installment Ledger. Should the guide say this plainly at the top so staff do not open the wrong report?
- Should the account list be restricted differently for Head Office users? (Head Office sees a wider account range than branches.)
- Is the split of Bank Payment Vouchers into net and tax rows something users ask about?
