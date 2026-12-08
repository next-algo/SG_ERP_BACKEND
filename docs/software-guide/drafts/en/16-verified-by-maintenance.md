---
screen: Verified By Maintenance
area: Files
route: /files/basic-maintenance/verified-by-maintenance
mcode: 01-012-013
status: draft
reviewed: no
---

# Verified By Maintenance

## 1. What is this screen?

This is the list of people who verify customers. Every customer in Customer Maintenance, and every booking in Customer Booking, has a **Verified By** field that is filled from this list, and recovery can then be reported by who verified the customer.

## 2. Who uses it

Anyone given the View right on this screen. Adding needs the Insert right and editing needs the Edit right. Only a **Super Admin** sees Delete.

## 3. The list page

Add New, the All / Active / In-Active chips with counts, and a search box (*Search code, name…*) that filters the loaded list. Each row has View, Edit and (Super Admin only) Delete buttons. The footer shows the total.

**Columns:** Sr#, Code, Name, Status, Action.

## 4. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits. When adding, the system fills in the highest code already used plus one (deleted codes count too). When you leave the box it checks the code. When editing, the Code box is not shown — the code appears under the heading and cannot be changed. |
| Verified By Name | Yes | Maximum 40 characters. Turned into capital letters as you type. |
| Status | — | Shown only when editing: Active or In-Active. A new record is saved as Active. An In-Active record is no longer offered on Customer Maintenance or Customer Booking, but still appears in the report filters. |

The list loads up to 1000 records. Delete is shown only to a **Super Admin**; it asks *You want to delete this Verified By* and needs **Confirm**. A deleted code cannot be used again. Save stays greyed until you change something; **Enter** saves and **Esc** closes the form.

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | You pressed Enter while the code or name is empty, or the name is longer than 40 characters. | Fix the field marked in red. |
| *The Code Already Exist!!* / *Code Already Exist!* | Another record — including a deleted one — uses this code. The note *Code already exists* under the box also shows if you leave the box before all three digits are typed. | Type all three digits, or use the code the system suggests. |
| *Verified By (code) Deleted Successfully!* | The record was marked deleted. | Super Admin only. |
| *Access Denied* | You have no View right on this screen, or opened it without using the menu. | Ask for the View right. |
| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C without having both the Print and the Excel right. Right-click is blocked too. | — |

## 6. Common questions

**Why does it matter who verified a customer?**
Because recovery performance is measured against it. The **Verify By Perf Summary** report groups customers by who verified them — so a verifier whose customers do not pay can be identified. **Installment Recovery** and **Installment Sale Report** can also be filtered by Verify By.

**New customers get code 001.**
Code **001 is not a person — it is the record named "001= NEW ACCOUNT"**, a holding place until the customer is actually verified. Both the Customer Maintenance and the Customer Booking form start on it, so change it to the person who really did the verification. These defaults are set in Global Settings → Files Settings (*Customer — Verified By*, *Booking — Verified By*); only an Admin or Super Admin can change them.

## 7. Related screens

- Customer Maintenance — where Verified By is set on the customer.
- Customer Booking — where Verified By is set on the booking.
- Installment Recovery, Installment Sale Report — filter by Verify By.
- Verify By Perf Summary, Cust Booking Verify By Wise.

## 8. Points to confirm (reviewer)

- What does verification involve in practice — a physical visit, document check, or a phone call?
(Code 001 is confirmed as the "001= NEW ACCOUNT" holding record, not a person.)
