---
screen: Black List Mobile Number
area: Files
route: /files/black-list-mobile-number
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Black List Mobile Number

## 1. What is this screen?

This is the list of mobile numbers the company does not want to deal with again. When a number on this list is typed on a sale screen, the software shows a warning straight away: *"The Mobile # is in Black List!!"*.

## 2. Who uses it

Head Office staff — normally recovery or management, since a number is black-listed because of what happened with that customer earlier.

## 3. The list page

Add New, the All / Active / In-Active chips with counts, per-column filters, clear-all-filters, refresh and search.

**Columns:** Sr#, Mobile #, Name, Address, Status, Action.

The list loads up to 100 numbers. Delete needs the **Edit right and Super Admin**.

Actions are View, Edit and — for a Super Admin — Delete. The footer shows the total.

## 4. Fields

| Field | Required | Notes |
|---|---|---|
| Mobile Number | Yes | The number to black-list. The form checks straight away whether it is already on the list, and shows *Mobile # is available* or *Mobile # already exists*. There is no code on this screen — the number itself identifies the record. |
| Name | Yes | Whose number it is. Maximum 20 characters. |
| Address | No | Maximum 40 characters. |
| Status | — | Active or In-Active. Making it In-Active is how a number is taken off the list without losing the record. |

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | Mobile number or name is empty. | Fill the highlighted fields. |
| *The Mobile # Already Exist!!* / *Mobile Number Already Exist!* | The number is already on the list. | Open the existing record instead. |
| *Not Found!* | The record being updated no longer exists. | Refresh the list. |
| *Black List Mobile Number (…) Deleted Successfully!* | The record was marked deleted. | Super Admin only. |
| *Access Denied* | No right to view this screen. | Ask for the right in User Rights. |

## 6. Common questions

**Does black-listing stop a sale?**
No. The sale screens show a **warning** when the number is entered. Whether to continue is the branch's decision, as per company policy.

**How do I take a number off the list?**
Edit it and make it In-Active. That keeps the record and the reason, but stops the warning.

**A customer says they were wrongly black-listed.**
Open the record — the name and address explain who it is. Make it In-Active after management approval rather than deleting it.

**Where does this warning appear?**
On the sale screens (Cash Sale, Installment Sale and the other branch sale screens) as soon as a complete mobile number is typed.

**Is the black list per branch?**
No. A black-listed number is black-listed for the **whole company** — the check does not look at the branch at all.

But the **"REPEATED customer"** details that the sale screen fills in (name, address, NIC, NTN, salesman) are not company-wide: they are taken from the customer history of **the branch you are in and the other branches in its group**. So a customer known at another group of branches may still come up as new.

## 7. Related screens

- Cash Sale and Installment Sale (I-) — where the warning is shown.
- Customer Maintenance and Customer Booking — where the customer's number is kept.

## 8. Points to confirm (reviewer)

- Who approves black-listing a number? The reason is recorded nowhere — the record keeps only a mobile number, a name and an address. Should a reason field be added?
- Should the software block the sale outright instead of only warning?
