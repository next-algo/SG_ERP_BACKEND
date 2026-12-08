---
screen: Collector Maintenance
area: Files
route: /files/basic-maintenance/collector-maintenance
mcode: 01-012-008
status: draft
reviewed: no
---

# Collector Maintenance

## 1. What is this screen?

This is the list of collectors. Every customer saved in Customer Maintenance must have one collector (some older customers have none), and recovery is then reported collector by collector.

## 2. Who uses it

Anyone given the View right on this screen. Adding needs the Insert right and editing needs the Edit right. Only a **Super Admin** sees Delete.

## 3. The list page

Add New, the All / Active / In-Active chips with counts, and a search box (*Search code, name…*) that filters the loaded list. Each row has View, Edit and (Super Admin only) Delete buttons. The footer shows the total.

**Columns:** Sr#, Code, Name, Status, Action.

## 4. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits. When adding, the system fills in the highest code already used plus one (deleted codes count too). When you leave the box it checks the code. When editing, the Code box is not shown — the code appears under the heading and cannot be changed. |
| Collector Name | Yes | Maximum 40 characters. Turned into capital letters as you type. |
| Status | — | Shown only when editing: Active or In-Active. A new collector is always saved as Active. An In-Active collector is no longer offered on Customer Maintenance, but still appears in the report filters. |

The list loads up to 1000 collectors. Delete is shown only to a **Super Admin**; it asks *You want to delete this Collector* and needs **Confirm**. A deleted code cannot be used again. Save stays greyed until you change something; **Enter** saves and **Esc** closes the form.

> **Note:** the save messages name a regional manager even though a **collector** was saved: *"New Regional Manager Added Successfully!"* after adding, and *"Regional Manager (…) Updated Successfully!"* after editing. It is only the wording of the message; the collector is saved correctly.

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | You pressed Enter while the code or name is empty, or the name is longer than 40 characters. | Fix the field marked in red. |
| *The Code Already Exist!!* / *Code Already Exist!* | Another collector — including a deleted one — uses this code. The note *Code already exists* under the box also shows if you leave the box before all three digits are typed. | Type all three digits, or use the code the system suggests. |
| *Collector (code) Deleted Successfully!* | The collector was marked deleted. | Super Admin only. |
| *Access Denied* | You have no View right on this screen, or opened it without using the menu. | Ask for the View right. |
| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C without having both the Print and the Excel right. Right-click is blocked too. | — |

## 6. Common questions

**Where is the collector used?**
On the customer's record in Customer Maintenance. **Collector Perf Summary** totals recovery per collector, **Collector Collection Report** lists each receipt under the customer's collector, and **Installment Recovery** and **Installment Sale Report** can be filtered by collector.

**A collector has left the company.**
Make him In-Active; he is then no longer offered for customers. Customers already linked to him stay linked until you move them, one by one, by editing each customer. Note: the reports always use the customer's current collector, so once a customer is moved, all of that customer's collections — old ones too — show under the new collector.

**Is the collector the same thing as the "Inspector" status on a receipt?**
Not in the software. The collector is a field on the customer. The **I (Inspector)** status is set per receipt on the Cash Receipt Voucher, and it is what the Installment Recovery report counts as "Inspector" collection. Nothing links the two, so a receipt marked I is not checked against the customer's collector.

**New customers get collector 013. Why?**
Collector **013 is not a person — it is the record named "013= NEW ACCOUNTS"**, used as a holding place until a real collector is given to the customer. The Customer Maintenance form starts on it (also when you edit an old customer that has no collector), so change it to the actual collector once one is assigned. This default is set in Global Settings → Files Settings (*Customer — Collector*); only an Admin or Super Admin can change it.

## 7. Related screens

- Customer Maintenance — where a customer's collector is set.
- Installment Recovery, Installment Sale Report — filter by collector.
- Collector Collection Report, Collector Perf Summary.

## 8. Points to confirm (reviewer)

(Collector 013 is confirmed as the "013= NEW ACCOUNTS" holding record, not a person.)
- The software does not link a collector to the Inspector (I) receipt status. In practice, is the person who collects the same as the inspector?
