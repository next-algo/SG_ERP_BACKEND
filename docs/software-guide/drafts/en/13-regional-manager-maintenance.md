---
screen: Regional Manager
area: Files
route: /files/basic-maintenance/regional-manager-mainten
mcode: 01-012-011
status: draft
reviewed: no
---

# Regional Manager Maintenance

## 1. What is this screen?

This is the list of regional managers. In the menu it is called **Regional Manager** (Files → Basic Maintenance); the page title reads Regional Manager Maintenance. An area can be linked to one regional manager, and a customer can be linked to one area — so recovery can be reported by regional manager. Both links are optional on older records: some areas have no regional manager, and the Area field on Customer Maintenance is not required.

## 2. Who uses it

Anyone given the View right on this screen. Adding needs the Insert right and editing needs the Edit right. Only a **Super Admin** sees Delete.

## 3. The list page

Add New, the All / Active / In-Active chips with counts, and a search box (*Search code, name…*) that filters the loaded list. Each row has View, Edit and (Super Admin only) Delete buttons. The footer shows the total.

**Columns:** Sr#, Code, Name, Status, Action.

## 4. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits. When adding, the system fills in the highest code already used plus one (deleted codes count too). When you leave the box it checks the code. When editing, the Code box is not shown — the code appears under the heading and cannot be changed. |
| Regional Manager Name | Yes | Maximum 40 characters. Turned into capital letters as you type. |
| Status | — | Shown only when editing: Active or In-Active. A new record is always saved as Active. An In-Active manager is no longer offered on Area Manager Maintenance, but still appears in the report filters. |

The list loads up to 1000 managers. Delete is shown only to a **Super Admin**; it asks *You want to delete this Regional Manager* and, on **Confirm**, marks the record deleted (*Regional Manager (code) Deleted Successfully!*), after which it is hidden everywhere. A deleted code cannot be used again. Save stays greyed until you change something; **Enter** saves and **Esc** closes the form.

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | You pressed Enter while the code or name is empty, or the name is longer than 40 characters. | Fix the field marked in red. |
| *The Code Already Exist!!* / *Code Already Exist!* | Another manager — including a deleted one — uses this code. The note *Code already exists* under the box also shows if you leave the box before all three digits are typed. | Type all three digits, or use the code the system suggests. |
| *Access Denied* | You have no View right on this screen, or opened it without using the menu. | Ask for the View right. |
| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C without having both the Print and the Excel right. Right-click is blocked too. | — |

## 6. Common questions

**Where does the regional manager appear?**
On Area Manager Maintenance (each area's manager). In the reports it always comes through the area the customer belongs to: **Installment Recovery** and **Installment Sale Report** can be filtered by it, and **Instal. Performance Comp** shows it as its own summary table.

**Does this give the manager a login?**
No. This record is only a name used for reporting. A login is created separately in User Maintenance.

**A manager has left. Should I delete the record?**
Make it In-Active instead. Delete does not check whether any area still points to that manager: those areas keep the manager's code, but the name no longer shows on them and the manager can no longer be picked in report filters.

## 7. Related screens

- Area Manager Maintenance — each area is linked to a regional manager.
- Customer Maintenance — the customer's area.
- Installment Recovery, Installment Sale Report — filter by regional manager; Instal. Performance Comp — summary by regional manager.

## 8. Points to confirm (reviewer)

All confirmed — nothing open on this screen.
