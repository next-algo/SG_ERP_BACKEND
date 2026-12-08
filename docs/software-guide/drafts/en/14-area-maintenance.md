---
screen: Area Manager Maintenance
area: Files
route: /files/basic-maintenance/area-maintenance
mcode: 01-012-012
status: draft
reviewed: no
---

# Area Manager Maintenance

## 1. What is this screen?

This is where area managers are created. In the records saved today, each name is a person's name (some with a phone number) or a group name such as "13=NEW ACCOUNT" or "19= VEHICLE A/C BAD DEBITS"; none is the name of a place. A customer can be linked to one area, and an area to one regional manager. This is what lets recovery be seen area by area and manager by manager. Both links are optional on older records: some customers have no area and some areas have no regional manager.

The screen is titled **Area Manager Maintenance** inside the software.

## 2. Who uses it

Anyone given the View right on this screen. Adding needs the Insert right and editing needs the Edit right. Only a **Super Admin** sees Delete.

## 3. Before you start

Regional Manager is a required field here, and the list shows only **Active** regional managers. If the manager is not there yet, add one with the **+** button next to the field; the new manager is then selected for you.

## 4. The list page

Add New, the All / Active / In-Active chips with counts, and a search box (*Search code, description, manager…*) that filters the loaded list. Each row has View, Edit and (Super Admin only) Delete buttons. The footer shows the total.

**Columns:** Sr#, Code, Description, Manager, Status, Action. Manager shows — when the area has no regional manager.

## 5. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Two digits. When adding, the system fills in the highest code already used plus one (deleted codes count too). When you leave the box it says whether the code is free. When editing, the Code box is not shown — the code appears under the heading and cannot be changed. |
| Area Manager Name | Yes | Maximum 40 characters — a counter shows how many are used, and the box stops at 40. Turned into capital letters as you type. |
| Regional Manager | Yes | Who this area reports to. Only Active regional managers are listed. A new one can be added with the **+** button. |
| Status | — | Shown only when editing: Active or In-Active. A new area is always saved as Active. An In-Active area is no longer offered on Customer Maintenance, but still appears in the report filters. |

The list loads up to 1000 areas. Delete is shown only to a **Super Admin**; it asks *You want to delete this Area* and, on **Confirm**, shows *Area (code) Deleted Successfully!*. A deleted code cannot be used again. Save stays greyed until you change something; **Enter** saves and **Esc** closes the form.

> **Note:** the save messages name a regional manager even though an **area** was saved: *"New Regional Manager Added Successfully!"* after adding, and *"Regional Manager (…) Updated Successfully!"* after editing. It is only the wording of the message; the area is saved correctly.

## 6. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | You pressed Enter while a required field is empty. | Fill the field marked in red. |
| *Code is required* / *Area name is required* / *Regional Manager is required* | A required field is empty. | Fill it in. |
| *Code already exists* / *The Code Already Exist!!* / *Code Already Exist!* | Another area — including a deleted one — uses this code. *Code already exists* also shows if you leave the box with only one digit typed. | Type both digits, or use the code the system suggests. |
| *Not Found!* | The area being updated no longer exists (for example, someone deleted it meanwhile). | Close the form and reload the page. |
| *Access Denied* | You have no View right on this screen, or opened it without using the menu. | Ask for the View right. |
| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C without having both the Print and the Excel right. Right-click is blocked too. | — |

## 7. Common questions

**What is the difference between an area and a regional manager?**
An area is the smaller unit and belongs to one regional manager. A customer can be linked to one area, and the regional manager is known through that area.

**Can I move an area to another regional manager?**
Yes — edit the area and change the Regional Manager. The reports always use the area's current regional manager, so after the change all of the area's customers — old periods too — show under the new manager. The old link is not kept.

## 8. Related screens

- Regional Manager — the managers this screen links to.
- Customer Maintenance — where the customer's area is set.
- Installment Recovery — filters by area manager and regional manager.

## 9. Points to confirm (reviewer)

- Some area records carry a group name instead of a person's name (13=NEW ACCOUNT, 19= VEHICLE A/C BAD DEBITS, 11=DOCTOR SB. LIST, 22= ZERO COLLECTION GROUP). Please confirm how these group records are meant to be used, so the guide can explain them.
- The search box inside the Regional Manager drop-down on this form does not filter: it looks for a field the manager list does not have. Fix in software?
