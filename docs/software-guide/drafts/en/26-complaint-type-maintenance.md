---
screen: Complaint Type Maintenance
area: Files
route: /files/complaint-type-maintenance
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Complaint Type Maintenance

## 1. What is this screen?

This is the list of complaint kinds a customer can register — for example gas leakage, not cooling, installation problem. Every complaint booked in the software is tagged with these types, and the complaint reports group on them.

A complaint can carry **more than one type at a time** — the complaint screen lets several be ticked together, so one visit that covers two faults is recorded as it really is.

## 2. Who uses it

Head Office service department staff.

## 3. The list page

Add New, the All / Active / In-Active chips with counts, refresh and search.

**Columns:** Sr#, Code, Complaint Type Name, Complaint Type Description, Status, Action.

## 4. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits, filled in by the system when adding. Read-only when editing. |
| Complaint Type Name | Yes | The short name. Maximum 20 characters. **The name has to be unique** — no two complaint types may share it. |
| Complaint Type Description | Yes | The fuller explanation. Maximum 40 characters. |
| Status | — | Active or In-Active. |

The list loads up to 1000 complaint types. Delete is shown only to a **Super Admin**.

> Complaint types, technicians and installers are kept in **one shared table**, separated by a tag (`COM`, `TEC`, `INS`). Codes and names only have to be unique **within their own kind** — a technician and a complaint type may share a code.

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | Name or description is empty. | Fill the highlighted fields. |
| *Code Already Exist!* | Another complaint type uses this code. | Use the code the system suggests. |
| *Name Already Exist!* | Another complaint type already has this name. | Use a different name. |
| *Access Denied* | No right to view this screen. | Ask for the right in User Rights. |

## 6. Common questions

**Why keep both a Name and a Description?**
The name is the short label shown in lists and on the complaint screen; the description explains it in full so staff choose the right one.

**A complaint type is no longer used.**
Make it In-Active. Old complaints keep their type, and it stops being offered for new ones.

**Is a complaint type tied to a product category?**
No. Any complaint type can be used on any complaint — the software puts no restriction on it.

**Can one complaint have two types?**
Yes. The complaint screen allows several types to be selected on the same complaint.

**Should I add a type for every small problem?**
No. Too many types make the complaint reports hard to read. Keep the list to the kinds the service team actually reports on.

## 7. Related screens

- Complaint Booking and the Complaint Management console.
- Technician Maintenance — who attends the complaint.
- Complaint Reports and the Complaint Aging Report.

## 8. Points to confirm (reviewer)

All confirmed — nothing open on this screen.
