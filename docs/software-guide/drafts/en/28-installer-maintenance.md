---
screen: Installer Maintenance
area: Files
route: /files/installer-maintenance
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Installer Maintenance

## 1. What is this screen?

This is the list of installers — the people who install sold products at the customer's place — together with the **rate** each installer is paid, brand by brand.

Installations recorded elsewhere in the software use this list, and the installer's payment is worked out from the rates kept here.

## 2. Who uses it

Head Office service department, and accounts when installer payments are worked out.

## 3. Before you start

The company (brand) must already exist, and the category if the rate is being set at category level.

## 4. The list page

Add New, the All / Active / In-Active chips with counts, refresh and search.

**Columns:** Sr#, Code, Installer Name, Installer Description, Status, Action.

## 5. Fields — what each one means

### The installer

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits, filled in by the system when adding. Read-only when editing. |
| Installer Name | Yes | Maximum 20 characters. **The name has to be unique** among installers. |
| Mobile # / Phone # | No | Must be complete if entered. |
| Installer Description | Yes | |
| Address | No | |
| Status | — | Active or In-Active. |

### The installer's rates

Against an installer you set what he is paid, per brand:

| Field | Required | Notes |
|---|---|---|
| Installer | Yes | Which installer this rate is for. |
| Select Company | Yes | The brand the rate applies to. |
| Category | No | Leave empty for the whole brand, or set it for one category only. |
| Enter Rate | Yes | What the installer is paid per installation. |
| Status | — | Active or In-Active. |

A rate list button shows all the rates already set for an installer, and a history icon shows what has changed.

## 6. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | A required field is empty. | Fill the highlighted fields. |
| *The Code Already Exist!!* | Another installer uses this code. | Use the code the system suggests. |
| *Access Denied* | No right to view this screen. | Ask for the right in User Rights. |

## 7. Common questions

**What is the difference between an installer and a technician?**
An installer fits a newly sold product at the customer's place. A technician attends a complaint on a product already in use.

**An installer's payment is wrong.**
Check the rate set here for that brand, and whether a category-level rate exists that is being used instead of the brand rate.

**Can one installer have different rates for different brands?**
Yes — that is exactly what the rate list is for. One row per brand, and optionally per category.

**If a brand rate and a category rate both exist, which one is used?**
The **category** rate wins. The software first looks for a row matching the item's brand *and* its category; if there is none, it falls back to that brand's row with no category on it; if neither exists, the rate comes out as zero. So a zero rate on an installation usually means no row has been set up for that brand.

## 8. Related screens

- Installation Booking and Installation Management.
- Installer Price List.
- Installation reports — daily, monthly and installer comparison.

## 9. Points to confirm (reviewer)

- Are installers paid per installation only, or is there a monthly arrangement as well?
