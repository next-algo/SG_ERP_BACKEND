---
screen: Control Code Maintenance
area: Files
route: /files/control-code-maintenance
mcode: 01-012-006
status: draft
reviewed: no
---

# Control Code Maintenance

## 1. What is this screen?

A control code is the heading that a group of accounts sits under. In A/C Maintenance each account can be put under one control (the Control A/C box, which can also be left empty).

In this company the controls are mostly **suppliers and brands** (Dawlance, PEL, Waves Singer, LG, Haier and so on), along with headings such as bank groups, employees and customer groups. Control **300 — INSTALLMENT CONTROL LEDGER** is the only control the software uses by its code: every installment customer account created from Customer Maintenance is put under it.

Controls group accounts in the Control Ledger, Control Detail Ledger and Control Code Balance Report. The company set on a control is used by the Stock Vs Payable Report.

## 2. Who uses it

Head Office accounts staff. New controls are added rarely.

## 3. The list page

Add New (needs the Insert right), Filters (Status: All, Active or Non-Active — reloads the list, and when Active or Non-Active is chosen a small chip with that word shows next to Filters), the All / Active / In-Active chips with counts, and search by code, name or company.

**Columns:** Sr#, Code, Name, Company, Status, Action. In Action: View (needs the View right), Edit (needs the Edit right) and Delete.

After you add or edit a control, the list is not reloaded: the new control is put at the top and an edited row is changed in place.

## 4. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits. The system fills in the highest code used plus one, but only up to 999 — and 999 is already used, so today the box stays empty: type a free three-digit code yourself. It is checked when you leave the box, and the Save button stays off until the code is shown as available (pressing Enter still tries to save; a taken code is then refused). When editing, the Code box is not shown and the code cannot be changed. |
| Name | Yes | Maximum 40 characters. Letters change to capitals as you type. |
| Company | No | The company this control belongs to. It is shown in the list. The Stock Vs Payable Report uses it: the payable of the accounts under this control is counted for this company, and controls with no company are left out of that report's payable. |
| Status | — | Active or In-Active. A new control is saved as Active; the switch appears when editing. An In-Active control is no longer offered in the Control A/C list of A/C Maintenance. |

The list loads up to 10,000 controls. Delete is shown only to a **Super Admin**. Delete does not check whether accounts are under the control.

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | Code or name is empty, or the name is longer than 40 characters. | Fill the highlighted fields. |
| *The Code Already Exist!!* | Another control uses this code. | Type a different code. |
| *Code Already Exist!* | On Save, the code was already taken. | Type a different code. |
| *Access Denied* | No right to view this screen. | Ask an administrator for the View right on this screen (User Maintenance → Privileges). |
| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C. Copying needs both the Print right and the Excel right, and you are missing at least one. | — |

## 6. Common questions

**Do I need to create a control often?**
No. New controls are added rarely. Accounts are added in A/C Maintenance and put under an existing control.

**What happens if an account has no control?**
It does not appear in the Control Ledger or Control Detail Ledger, or in the Control Code Balance Report for a chosen control. A/C Maintenance has a data health check that finds accounts with no control.

**Can I move a control to another company?**
Yes, by editing it. The accounts under it keep their own company; what changes is the Stock Vs Payable Report, where the payable of every account under this control moves to the new company. Check with accounts first.

## 7. Related screens

- A/C Maintenance — accounts are put under these controls; its Add Control Code button opens this screen's form.
- Control Ledger, Control Detail Ledger, Control Code Balance Report.
- Customer Maintenance — every new customer account is put under control 300.
- Stock Vs Payable Report — uses the company set on each control.

## 8. Points to confirm (reviewer)

- Should the guide list the main controls by name, now that they are known to be mostly supplier and brand headings?
- Code 999 is already used, so the system can no longer suggest a code. Is 999 (IZONE AR TRADING) meant to be the last code?
- Delete does not check whether accounts are under the control (control 300 has more than 66,000 accounts). Should it be blocked?
- After editing a row while a chip or search is on, the screen's own copy of the full list gets a different row replaced. The wrong row shows when the chip or search is changed, until the list is reloaded (page reload or Filters).
