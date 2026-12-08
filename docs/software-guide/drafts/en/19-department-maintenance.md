---
screen: Department Maintenance
area: Files
route: /files/department-maintenance
mcode: 01-012-010
status: draft
reviewed: no
---

# Department Maintenance

## 1. What is this screen?

This is the list of departments chosen on an employee — for example SALES, HEAD OFFICE, WAREHOUSE, HR and IT. The same list is used in Employee Maintenance and in the HR module (Master Employee Maintenance, job postings and job applications), and HR attendance reports can be filtered by department.

## 2. Who uses it

HR and Head Office staff.

## 3. The list page

Add New (needs the Insert right), the All / Active / In-Active chips with counts, and search.

**Columns:** Sr#, Code, Description, Status, Action. In Action: View (needs the View right), Edit (needs the Edit right) and Delete.

## 4. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits. When adding, the system fills in the next code (the highest code ever used, deleted ones included, plus one). You can type another code; it is checked when you leave the box. When editing, the Code box is not shown — the code appears at the top of the form and cannot be changed. |
| Department Description | Yes | Maximum 40 characters. Letters change to capitals as you type. |
| Status | — | Active or In-Active. A newly added department is always saved as Active. |

The Save button stays off until you change something and every field is valid. Pressing Enter in the form also saves.

The list loads up to 5000 departments. Delete is shown only to a **Super Admin**. Delete does not check whether employees are still in the department.

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | Code or description is empty, or the description is longer than 40 characters. | Fill the highlighted fields. |
| *The Code Already Exist!!* | Another department uses this code. | Use the code the system suggests. |
| *Code Already Exist!* | On Save, the code was already taken (a deleted department's code counts too). | Type a different code. |
| *Access Denied* | No right to view this screen. | Ask an administrator for the View right on this screen (User Maintenance → Privileges). |
| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C. Copying needs both the Print right and the Excel right, and you are missing at least one. | — |

## 6. Common questions

**A department is no longer used.**
Make it In-Active. Employees already in it keep it. Note: an In-Active department still appears in the Department list of Employee Maintenance and Master Employee Maintenance, so it can still be picked.

**Can I rename a department?**
Yes — edit and save. Everywhere it is shown, the new name appears.

**Does each branch keep its own departments?**
No. There is one list of departments, shared by every branch.

## 7. Related screens

- Employee Maintenance — where the department is chosen.
- Designation Maintenance — job titles. A designation is not tied to any department.
- Master Employee Maintenance (HR) — where the department is also chosen.
- HR attendance reports — can be filtered by department.
- User Maintenance → HR → Location Access → Departments — which departments' staff an HR user can see.

## 8. Points to confirm (reviewer)

- An In-Active department is still offered in the Department list of Employee Maintenance and Master Employee Maintenance. Is that intended?
