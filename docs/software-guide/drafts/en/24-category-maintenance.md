---
screen: Category Maintenance
area: Files
route: /files/category-maintenance
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Category Maintenance

## 1. What is this screen?

Categories are the product groups inside a type — for example air conditioners, refrigerators, LEDs. Every item belongs to one category, and a lot of reporting is done category-wise.

The product structure runs: **Type → Company → Category → Capacity → Item**.

## 2. Who uses it

Head Office staff who look after the product master.

## 3. Before you start

The **Type** must already exist — it is required here.

## 4. The list page

Add New, the All / Active / In-Active chips with counts, refresh and search.

**Columns:** Sr#, Code, Category Description, Abbreviation, Incentive Abbrev., PCT Code, Type, Status, Action.

## 5. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits, filled in by the system when adding (highest used + 1). Read-only when editing. |
| Category Description | Yes | Maximum 40 characters. |
| Abbreviation | No | Short form, maximum 10 characters. |
| Incentive Abbreviation | No | Short form used on incentive documents. Maximum 10 characters. |
| PCT Code | No | Tax classification code for this category. Maximum 8 characters. |
| Type | Yes | Which type this category belongs to. |
| Status | — | Active or In-Active. |

## 6. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | A required field is empty. | Fill the highlighted fields. |
| *The Code Already Exist!!* | Another category uses this code. | Use the code the system suggests. |
| *This item is currently in stock at the branch and cannot be marked as inactive.* | You tried to make the category In-Active while items in it still have stock at a branch. | Clear that stock first. |
| *This item is currently in stock at the Head Office and cannot be marked as inactive.* | Same, but the stock is at Head Office. | Clear the Head Office stock first. |

The list loads up to 1000 categories. Delete is shown only to a **Super Admin**. The same stock rule also applies to **Company Maintenance**.

## 7. Common questions

**Why can I not make a category In-Active?**
Because items in it still have stock. The software blocks it so stock can never sit under a category that is switched off.

**Where does the category show up?**
On every item, as a filter in the item reports, and in the Installment Recovery Report, where the **Item** column shows the category of what the customer bought.

**What is the PCT Code for?**
It is the tax classification for the category. Note which one the software actually uses: the **Daily FBR Sale Report** prints the **item's** PCT code, not the category's. The category's PCT code is saved and listed on this screen and in the Category List report, but nothing else reads it — so an item that needs a PCT code on the FBR report must carry it on the item itself.

## 8. Related screens

- Type, Company and Capacity Maintenance.
- Item Maintenance — items belong to a category.
- Item Sale, Item Margin and Item Stock reports — filter by category.

## 9. Points to confirm (reviewer)

- Where is the **Incentive Abbreviation** printed?
- The FBR report uses the item's PCT code, not the category's. Should the category PCT code still be filled in, and is it meant to be a default for new items?
