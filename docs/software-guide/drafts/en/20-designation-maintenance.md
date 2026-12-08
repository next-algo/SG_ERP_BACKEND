---
screen: Designation Maintenance
area: Files
route: /files/designation-maintenance
mcode: 01-012-009
status: draft
reviewed: no
---

# Designation Maintenance

## 1. What is this screen?

This is the list of job titles (designations) chosen on an employee — for example SALES OFFICER, BRANCH MANAGER and SALES MANAGER. The same list is used in Employee Maintenance and in the HR module's Master Employee Maintenance.

## 2. Who uses it

HR and Head Office staff.

## 3. The list page

Add New (needs the Insert right), the All / Active / In-Active chips with counts, and search.

**Columns:** Sr#, Code, Description, Status, Action. In Action: View (needs the View right), Edit (needs the Edit right) and Delete.

## 4. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits. When adding, the system fills in the next code (the highest code ever used, deleted ones included, plus one). You can type another code; it is checked when you leave the box. When editing, the Code box is not shown — the code appears at the top of the form and cannot be changed. |
| Designation Description | Yes | Maximum 40 characters. Letters change to capitals as you type. |
| Status | — | Active or In-Active. A newly added designation is always saved as Active. |

The Save button stays off until you change something and every field is valid. Pressing Enter in the form also saves.

The list loads up to 5000 designations. Delete is shown only to a **Super Admin**. Delete does not check whether employees still have the designation.

> **Note:** after updating, the message reads *"Department (…) Updated Successfully!"* even though a **designation** was saved. It is only the wording; the designation is saved correctly.

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | Code or description is empty, or the description is longer than 40 characters. | Fill the highlighted fields. |
| *The Code Already Exist!!* | Another designation uses this code. | Use the code the system suggests. |
| *Code Already Exist!* | On Save, the code was already taken (a deleted designation's code counts too). | Type a different code. |
| *Access Denied* | No right to view this screen. | Ask an administrator for the View right on this screen (User Maintenance → Privileges). |
| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C. Copying needs both the Print right and the Excel right, and you are missing at least one. | — |

## 6. Common questions

**Does the designation change what a user can do in the software?**
No. Access is controlled by the rights given to the user (User Maintenance → Privileges), not by designation. The designation is for records and reporting.

**Does any designation get special treatment in salary or commission?**
No. No salary or commission rule in the software looks at the designation. The same list is used by every branch.

**A designation is no longer used.**
Make it In-Active rather than deleting it. Note: an In-Active designation still appears in the Designation list of Employee Maintenance and Master Employee Maintenance, so it can still be picked.

## 7. Related screens

- Employee Maintenance — where the designation is chosen.
- Master Employee Maintenance (HR) — where the designation is also chosen.
- Department Maintenance.
- HR reports.

## 8. Points to confirm (reviewer)

- An In-Active designation is still offered in the Designation list of Employee Maintenance and Master Employee Maintenance. Is that intended?
