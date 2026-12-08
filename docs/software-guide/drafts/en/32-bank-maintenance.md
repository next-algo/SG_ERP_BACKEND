---
screen: Bank Maintenance
area: Files
route: /files/bank-maintenance
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Bank Maintenance

## 1. What is this screen?

This is the list of banks used across the software — on cheque payments, online transfers and card payments, where the bank name has to be recorded.

## 2. Who uses it

Head Office accounts staff.

## 3. The list page

Add New, the All / Active / In-Active chips with counts, refresh and search.

**Columns:** Sr#, Code, Bank Description, Status, Action.

## 4. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits, filled in by the system when adding. Read-only when editing. |
| Bank Description | Yes | The bank name. Maximum 40 characters. |
| Status | — | Active or In-Active. |

The list loads up to 1000 banks. Delete is shown only to a **Super Admin**.

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | Code or description is empty. | Fill the highlighted fields. |
| *The Code Already Exist!!* | Another bank uses this code. | Use the code the system suggests. |
| *Access Denied* | No right to view this screen. | Ask for the right in User Rights. |

## 6. Common questions

**Is this the same as a bank account?**
No. This is only the list of bank names. The company's own bank **accounts** are created in Account Code Maintenance.

**Where is the bank name used?**
On the payment entries: cheque payments (bank of the cheque), online transfers (from bank and to bank) and card payments (the bank the card settles into).

**A bank is missing from a payment screen.**
Add it here, or check that it is Active.

## 7. Related screens

- Cash Receipt Voucher — the Invoice Payment window records the bank on cheque, online and card entries.
- Bank Receipt Voucher and Bank Payment Voucher.
- Bank Register and Cash & Bank Balance reports.

## 8. Points to confirm (reviewer)

- Should a branch of a bank be added separately, or only the bank itself?
