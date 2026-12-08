---
screen: Item Maintenance
area: Files
route: /files/item-maintenance (add/edit opens at /files/add-item and /files/edit-item)
mcode: 01-005-000
status: draft
reviewed: no
---

# Item Maintenance

## 1. What is this screen?

This is where every product the company deals in is created and kept up to date — its code, its name, which company and category it belongs to, its tax setting, and whether it needs a serial number.

Nothing can be purchased, sold, issued or reported on until it exists here. If an item is missing from a sale screen, the usual reason is that it has not been created here, it has been marked In-Active, or it is not made visible to that branch.

**Important:** the selling and purchase rates are **not** entered here. They are shown here as read-only values and are set from the price list / cost sheet screens.

## 2. Who uses it

Users who have been given rights on this screen (View, Add, Edit). On the live system these are Admin-level accounts; ordinary User-level accounts have no rights here. Deleting an item is possible only for the Super Admin, and only with Edit right.

## 3. Before you start

Before adding an item, these must already exist (each can also be created on the spot with the small **+** button next to the field):

- Type
- Company
- Category
- Capacity

## 4. The list page

The list opens with 100 items per page and loads the next page as you move through it, so it stays fast even with thousands of items.

**Top bar**

| Control | What it does |
|---|---|
| Add New | Opens a blank item form in a new browser tab. Only visible with Add right. |
| All / Active / In-Active chips | Filters the list, and shows how many items are in each state. |
| Dormant chip | Shows Active items that have had no transaction for 12 months and have no stock anywhere, with their count. |
| Regular / Local chips | Filters by item type, with counts. |
| List / Tree buttons | List is the normal table. Tree groups items under Company or Category so you can open one group at a time. |
| Insights (chart icon) | Loads the full item list and shows a summary: percentage active, how many Regular and Local, how many need serial numbers, and the top companies and categories. Clicking a company or category filters the list to it. |
| Health (shield icon) | Checks the data and reports two problems: duplicate item codes, and items with a blank description. Clicking a problem shows only those items. |
| Filter (funnel icon) | Shows a filter box under the Code and Description columns. |
| Refresh | Reloads the list and the counts. |
| Search box | Searches item code and description as you type. |

Insights, Health and Tree only count the items that match the status and type chips you have selected.

**Columns:** Sr#, Item Code, Item Description, Item Type (Regular / Local), Serial No. (Required / Optional), MRP Print (Yes / No), Status (Active / In-Active), Action.

**Actions:** Edit (pencil) opens the item in a new browser tab; it is shown only to users with Edit right (others see *No Access*). Delete (bin) is shown only to a Super Admin who also has Edit right, and asks for confirmation first. Delete does not check stock.

Users without Print or Excel right cannot copy from the list: Ctrl + C shows *You are Not Allowed to Copy the Content!* and right-click does not work.

## 5. Fields — what each one means

The form is divided into five sections. The chips at the top jump to a section and turn green when that section is complete. The counter in the corner shows how many required fields are still empty.

### Identity

| Field | Required | Notes |
|---|---|---|
| Model Number | Yes | This is the item code. Maximum 15 characters. Spaces are removed and letters become capital automatically. It must be unique, also against In-Active items. When you leave the field the system checks it: a green tick means it is free; if it is taken a popup shows *The Code Already Exist!!*. It cannot be changed after the item is saved. |
| PCT Code | No | Tax classification code, maximum 8 characters, capital letters automatically. It is filled in from the Category when you choose one. If the Category's PCT Code is changed in Category Maintenance, it is changed on every item of that category. It is sent to FBR with each invoice line, shown as HS Code in the **Sale Tax Register**, and shown against each line in the invoice detail of the **FBR Sale Report** (always the item's current code). |
| Warranty | No | Free text, for example *1 YEAR / 10 YEARS COMPRESSOR*. Maximum 40 characters, capital letters automatically. |
| Description | Yes | The item name shown everywhere else in the software. Maximum 50 characters, capital letters automatically. It must also be unique (capital and small letters count as the same). |

### Classification

| Field | Required | Notes |
|---|---|---|
| Type | Yes | Filled in from the Category when you choose one; you can still change it. |
| Company | Yes | The brand / manufacturer. |
| Category | Yes | |
| Capacity | Yes | |
| Series | No | Can be cleared again after being set. |
| Visible On Branches | No | Starts with **All** selected. Choose which branches may use this item; only Active branches are listed. **All** means every branch, including branches added later. If you leave it empty, the item is also saved as visible on every branch. If an item does not appear at a branch, check this field first. |

### Tax & Stock

| Field | Required | Notes |
|---|---|---|
| Tax | Yes | Yes or No; a new item starts at No (default set in Global Settings). **It is one of the checks for whether a sale reaches FBR.** When an invoice is uploaded, the software looks at its items: if not a single item has Tax = Yes, the invoice is not sent. |
| Tax Rate (%) | Yes | Starts at 18 for a new item (default set in Global Settings). If an item's Tax Rate is 0, the form shows this default when you open the item, and Save writes it. On the branch sale screens it is copied onto each sale line and used to work out the GST included in the MRP, whether Tax is Yes or No. It is also written onto the invoice line that goes to FBR, together with the item's PCT code. |

A note on this section says order quantity, reorder level and supplier are managed elsewhere, and that the rates below are worked out by the system.

**Fields that are stored but do nothing.** **Warranty**, **Installment %** and **Installment Rate** are saved, but no other screen uses them (Warranty only appears in this screen's preview; Installment % is passed to the Install. Item List but not shown or used there). The item record also has **Order Quantity**, **Re-order Level** and **Web Index**, which this form does not show and nothing reads. Two of them are easy to mistake:

- The **Item Reorder Level** report does not read the Re-order Level kept here — it works from sales quantities.
- The **Install. Item List** does not use the Installment Rate kept here either; it works its own figure out (see section 8).

### Rates

All of these are **read-only** here: Purchase Rate, Sale Man Rate, Sale Rate, MRP, Fix Rate, Lock Rate, Halaf Rate, Actual Rate, Star Rate, Web Rate, Web Discount, Saleman Turnover, Branch Manager Turnover, Cash Commission and its date, Fix Commission and its date. They are changed from the screens under **Pricing & Comm Sheets** (Price List Updation, Pricing Hub, Local Price Sheet, Turnover Sheet, Web Price Sheet), not here.

Only two rate fields can be typed here: **Installment %** and **Installment Rate**.

Several of these rates are used in other parts of the software. The main ones:

| Rate | What the software does with it |
|---|---|
| **Lock Rate** | The floor for selling. On the sale screens a sale rate below the Lock Rate is refused, unless the branch or the user has been exempted centrally. |
| **Sale Man Rate** | Also a floor for selling. On the branch sale screens a sale rate below it shows *Sale Rate cannot be less than Saleman Rate!!* while typing, and Save is stopped with *Sale Rate of Item (code) cannot be less than Saleman Rate!!*. Sale orders have the same check. Users on the exempt list in Global Settings are not stopped. |
| **Fix Rate** | The benchmark for the **Greater Than Fix** commission. When the **Emp Commission Auto JV** runs, it takes every cash and credit sale line sold *above* the Fix Rate (sale returns are taken off), works out the margin above it (sale amount − Fix Rate × quantity) and pays the salesman the Employee Commission % on that margin (9% unless changed on the screen). Only employees with **Greater Than Fix = Yes** get it. It is also one of the rates the **Fix/Halaf Rate Report** and **Fix/Halaf Rate Summary** can compare sales against, and it is used in the **Fix & Lock Rate Comparison** reports. |
| **Halaf Rate** | Copied onto every sale line when the sale is made. The sale screens show it in the item's rate panel under the name **Star Fix**. The **Fix/Halaf Rate Report** and **Fix/Halaf Rate Summary** can use it as the rate to compare sales against (above / equal / below it). In the **Install. Item List** the SM Rate column shows the higher of the Saleman Rate and the Halaf Rate. It does not stop a sale and does not feed any automatic commission. |
| **Web Rate** and **Web Discount** | Written by the **Web Price Sheet**. The job that pushes Web Price Sheet prices to the website **skips any line whose Web Rate is zero or less**. When Web Discount is not zero and is below Web Rate, the website shows Web Discount as the price with Web Rate struck through. |
| **Star Rate** | Also called **SG SM Rate** or **Star Group Rate**. It is set on the **Price Sheet** in Pricing Hub, on **Price List Updation** and on the **Local Price Sheet** (typed in the sheet or uploaded); the Cost Sheet and Commission Sheet types leave it unchanged. An item whose **Saleman Rate equals its Star Rate** (and the Star Rate is not zero) counts as a **Star Group** item: it is highlighted in the Price List, the Price List HO, the Cost Sheet List, the BM Turnover List and the **Item Price and Commissions Change History** window of Price List HO, and shows **Star Group = Yes** in the Item Status HO With Comm report. It is not saved on sale lines and does not feed any calculation. |

Lock Rate, Fix Rate and Halaf Rate are copied onto each sale line when the sale is saved, and the Greater Than Fix commission reads the Fix Rate from the sale line itself — so changing an item's Fix Rate later does not change earlier sales. The exception is a Command-type Cost Sheet, which rewrites these rates on sale lines inside its date range.

For a new item, Saleman Turnover and Branch Manager Turnover start from a company-wide default setting. Both, and the Cash and Fix Commission, are copied onto each sale line. The **Emp Comm HO Auto JV** works its commission out from all four on the sale lines; the **Emp Commission Auto JV** takes only the Saleman Turnover and the Fix Commission from the sale lines.

### Settings

| Field | Notes |
|---|---|
| Item Type | **Regular Item** or **Local Item**. The Cost Sheet and Price Sheet in Pricing Hub only pick up Regular items, and Local items are priced on the **Local Price Sheet** screen. The Commission Sheet, Turnover Sheet, Web Price Sheet and Price List Updation accept both types. |
| Required Without Discount Amount Invoice Print | Yes or No. Shown in the list as the **MRP Print** column. When any item on a sale invoice has this set to Yes, the customer copy of that invoice is printed in the older layout, which shows the amount without the discount. |
| Serial Number Required | When on, a serial number must be entered for every piece of this item in purchases, purchase returns, issues, receives, movements, sales and sale returns. At branches this applies to the Showroom store. |
| Active Item | Only appears when editing. Turning it off makes the item In-Active. If the side panel shows stock, Save first asks *Item still has stock* — Deactivate or Cancel. A new item is always saved as Active. |

## 6. Buttons and shortcuts

- **Save** — or press **Alt + S**. After saving, the form stays open with the saved item.
- **Return** (back arrow) — goes back to the list without saving.
- **History** (clock icon) — change history, for Admin and Super Admin only, and only once the item has recorded changes.
- The right-hand panel shows a live preview of the item (type, status, code, description, warranty, serial, tax), a completion bar and the category, company and capacity. When editing it also shows the item's stock per Head Office godown and branch, its last sale and purchase with year-wise activity, and its rate changes.

## 7. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | A required field is empty. | The empty fields are highlighted; the chips at the top show which section they are in. |
| *The Code Already Exist!!* (when you leave Model Number) / *Code Already Exist!* (on Save) | Another item, active or not, already uses this code. | Use a different code, or search the list — the item may already exist. |
| *Item Description Already Exist!* | Another item already has exactly this description. | Make the description different, for example by adding the capacity. |
| *This item is currently in stock at the branch and cannot be marked as inactive.* | You tried to make the item In-Active while branches still hold stock of it. | Clear the stock first (sell, return or transfer it), then make it In-Active. |
| *This item is currently in stock at the Head Office and cannot be marked as inactive.* | Same as above, but the stock is at Head Office. | Clear the Head Office stock first. |
| *Item still has stock* | The side panel shows stock for this item and you turned Active Item off. | Choose Cancel, or Deactivate to try anyway (the stock messages above can still stop it). |
| *New Item Added Successfully!* / *Item Updated Successfully!* | The item was saved. | Nothing; the form stays open with the saved item. |
| *Item (undefined) Deleted Successfully!* | The item was marked deleted. The brackets currently show *undefined* instead of the code. | Only a Super Admin with Edit right can do this. |

## 8. How the numbers are calculated

This screen does not calculate anything. The stock check that blocks making an item In-Active adds up all transactions of the current financial year that are not pending — all branches together, and Head Office separately: sales, purchase returns and issues reduce the stock, everything else increases it. If the result is not zero, the item still has stock.

**The Install. Item List works out its own figures** — it does not use the Installment Rate or Installment % kept on this screen. For the tenure you pick (6 or 9 months):

> Base = the item's Fix Rate (if it is zero, the MRP)
> Installment Price = Base × 1.168 for 6 months, or × 1.252 for 9 months, rounded to the nearest 500
> Advance = 30% of the Base
> Per Month = (Installment Price − Advance) ÷ number of months

If a row comes back without this price, the list falls back to 1.5 × the higher of the Saleman Rate and the Halaf Rate, rounded to the nearest 1,000. These numbers are fixed in the software; they cannot be changed from any screen.

## 9. Common questions

**An item is not showing on the sale screen. Why?**
Check three things here: is it Active, is the branch included in **Visible On Branches**, and was the item created at all.

**Why can I not change the sale rate here?**
Rates are set on the pricing and commission sheet screens, not here. Only Installment % and Installment Rate can be typed on this screen.

**What is the difference between a Regular and a Local item?**
It decides which sheets pick the item up. The Cost Sheet and Price Sheet in Pricing Hub take only Regular items; Local items are priced on the Local Price Sheet screen. The Commission Sheet, Turnover Sheet, Web Price Sheet and Price List Updation take both.

**Why can I not change the item code?**
The item code is the item's key, and every transaction of the item stores it. The screen locks the field once the item is saved.

**What is the Health check for?**
It finds data entry problems — the same code entered twice, or an item saved without a description — so they can be cleaned up.

## 10. Related screens

- Type, Company, Category, Capacity, Series Maintenance — the lists this screen depends on.
- Price List Updation, Pricing Hub, Local Price Sheet, Turnover Sheet, Web Price Sheet — where rates come from.
- Bulk Item Visibility — change Visible On Branches for many items at once.
- Item Stock Report (QNT), Item Stock Report (AMT), Item Ledger — where item movement is checked.

## 11. Points to confirm (reviewer)

- Why the rate is called **Halaf** Rate. In the software the sale screens label it **Star Fix**; the business meaning of both names is not in the code.
- Which departments should get Add and Edit rights here (on the live system only Admin-level accounts have rights).
- The delete message shows *undefined* instead of the item code — fix in code?
- After adding a new Series with the **+** button, the Series list shows company names until the page is reopened — fix in code?
- An empty **Visible On Branches** is saved as "all branches". Is that intended?
- **Installment %** is passed to the Install. Item List but never shown there. Is it still needed?
- An item whose Tax Rate is 0 opens with the default 18, and Save writes 18 (189 such items on the live system). Is that intended?
