---
screen: Company Maintenance
area: Files
route: /files/company-maintenance
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Company Maintenance

## 1. What is this screen?

This is the list of the brands whose products are dealt in — the manufacturer behind each item. It also holds the settings that decide whether **incentive** is worked out for that brand, and which accounts that incentive posts to.

## 2. Who uses it

Head Office staff who look after the product master and the incentive arrangements with brands.

## 3. Before you start

The **Control A/C**, and the incentive debit and credit accounts, must already exist in Account Code Maintenance.

## 4. The list page

Add New, the All / Active / In-Active chips with counts, refresh and search.

**Columns:** Sr#, Code, Company Description, Abbreviation, Incentive Abbrev., Incen. Allowed, Inc. Allowed On, Control Code, Status, Action.

## 5. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits, filled in by the system when adding (highest used + 1). Read-only when editing. |
| Company Description | Yes | The brand name. Maximum 40 characters. |
| Company Abbreviation | No | Short form, maximum 10 characters. |
| Control A/C | No | The control account this company's accounts sit under. |
| Incentive Abbreviation | No | Short form used on incentive documents. Maximum 10 characters. |
| Incentive Allowed | — | On or off. When off, no incentive is worked out for this brand. **Switching it on makes the Incentive Abbreviation, Incentive Debit A/C and Incentive Credit A/C compulsory.** |
| Incentive Applicable On | — | **Invoice Date** or **Transaction Date** — which date decides the incentive period. |
| Incentive Debit A/C / Incentive Credit A/C | No | The two accounts the incentive entry posts to. |
| Status | — | Active or In-Active. |

## 6. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | Code or description is empty. | Fill the highlighted fields. |
| *The Code Already Exist!!* | Another company uses this code. | Use the code the system suggests. |
| *This item is currently in stock at the branch and cannot be marked as inactive.* | You tried to make the company In-Active while its items still have stock at a branch. | Clear that stock first. |
| *This item is currently in stock at the Head Office and cannot be marked as inactive.* | Same, but the stock is at Head Office. | Clear the Head Office stock first. |
| *Not Found!* | The company being updated no longer exists. | Refresh the list. |
| *Access Denied* | No right to view this screen. | Ask for the right in User Rights. |

The list loads up to 1000 companies. Delete is shown only to a **Super Admin**.

## 7. Common questions

**What is the difference between Invoice Date and Transaction Date for incentive?**
It decides which date the software uses when working out which period an incentive belongs to. Invoice Date uses the supplier's invoice date; Transaction Date uses the date the entry was made in the software.

**Incentive is not being worked out for a brand.**
Check **Incentive Allowed** here first, then the incentive accounts.

**Can I add a company while creating an item?**
Yes — the item form has a **+** button next to the Company field.

## 8. Related screens

- Item Maintenance — every item belongs to a company.
- Category Maintenance — categories sit under a type and are used with companies.
- Incentive JV and Company Incentive Report.
- Account Code Maintenance — the accounts used here.

## 9. Points to confirm (reviewer)

- Which date is correct for our incentive agreements — Invoice Date or Transaction Date? Is it different per brand?
- What exactly is the incentive: a claim from the brand, or a payment to staff?
- Where is **Incentive Abbreviation** printed?
