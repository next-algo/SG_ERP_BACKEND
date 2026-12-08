---
screen: Type Maintenance
area: Files
route: /files/type-maintenance
mcode: 01-012-001
status: draft
reviewed: no
---

# Type Maintenance

## 1. What is this screen?

This is the list of product types. Every item has a **Type**, and every category is linked to a type.

On an item, Type, Company, Category and Capacity each have their own box. Only Category is itself linked to a Type: when you choose a Category on the item form, its Type is filled in for you. The item form does not narrow the Category list by Type.

## 2. Who uses it

Head Office staff who look after the product master.

## 3. The list page

Add New (needs the Insert right), the All / Active / In-Active chips with counts, and search.

**Columns:** Sr#, Code, Description, Status, Action. In Action: View (needs the View right), Edit (needs the Edit right) and Delete.

## 4. Fields

| Field | Required | Notes |
|---|---|---|
| Code | — | Three digits, filled in by the system when adding (highest used + 1). You can type another code; it is checked when you leave the box. When editing, the Code box is not shown and the code cannot be changed. |
| Type Description | Yes | Maximum 40 characters. Letters change to capitals as you type. |
| Status | — | Active or In-Active. |

The Save button stays off until you change something. Pressing Enter in the form also saves.

The list loads up to 1000 types. Delete is shown only to a **Super Admin**. Delete does not check whether items or categories still use the type.

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | The description is empty or longer than 40 characters. | Fix it. |
| *The Code Already Exist!!* | That code is already used. | Use the code the system suggests. |
| *Code Already Exist!* | Save was pressed although the code is taken (the form does not stop it). | Type a different code. |
| *Access Denied* | No right to view this screen. | Ask an administrator for the View right on this screen (User Maintenance → Privileges). |
| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C. Copying needs both the Print right and the Excel right, and you are missing at least one. | — |
| *Type (code) Deleted Successfully!* | The type was marked deleted. | Super Admin only. |

## 6. Common questions

**Where does the type show up?**
As a required field on every item, and as a filter in most item reports — stock, sale, margin and so on. Changing a category's Type in Category Maintenance does not change items already saved; only items that pick that category on the item form afterwards get the new Type.

**Can I add a type while creating an item?**
Yes. The item form has a **+** button next to the Type field that opens this screen's form.

**A type is no longer used.**
Make it In-Active so it no longer appears in the Type list of the item form. Existing items keep it. Note: choosing a category whose type is In-Active still puts that type on the item.

## 7. Related screens

- Company, Category and Capacity Maintenance — the other boxes chosen on an item.
- Item Maintenance — where the type is used.
- Item reports — filter by type.

## 8. The types in use

The types in use are: Geyser Appliances, Air Condition Appliances, Kitchen Appliances, Small Appliances, Ref & DF Appliances, Washer & Dryer Appliances, Audio & Video Appliances, Others Appliances and Discontinued Appliances.

## 9. Points to confirm (reviewer)

- **Discontinued Appliances** is a type rather than a status. Is an item moved to it when it is discontinued, instead of being made In-Active? (November 2026: 137 Active items are under Discontinued Appliances, and most In-Active items are under other types.)
