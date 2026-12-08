---
screen: Branch Item Issue
area: Transactions → Issue / Receive
route: /transactions/item-issue
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Branch Item Issue

## 1. What is this screen?

This is where a branch sends stock back to Head Office. The branch records what is going out, from which godown, and saves it as an **issue** (document type ISS). The stock leaves the branch here, and Head Office receives it on their own Item Receive screen.

## 2. Who uses it

Branch storekeeper or branch manager.

## 3. Before you start

- Know which godown the stock is leaving from. Showroom stock cannot be issued directly.
- Have the serial numbers ready for items that carry them.
- Check the branch chip and the year chip at the top.

## 4. The list page

Add New, Filters (branch and financial year), Refresh, and a search box for the issue number.

**Columns:** Sr#, Date, ISS #, Remarks, Total, Action.

## 5. Fields — what each one means

The entry screen opens as a window over the list.

### Top of the document

| Field | Required | Notes |
|---|---|---|
| Select Branch | — | Fixed to your branch. |
| ISS # | — | The issue number, given by the system. |
| Shop | — | The Head Office account the stock is being sent to. Filled in and read-only. |
| Trn Date / Time | — | Date and time of the issue. |
| Remarks | Yes | Maximum 100 characters. Say why the stock is going back. |
| Store Code | Yes | The godown the stock is leaving from. When you choose it here, it is applied to every line in the table. |

### The item table

| Column | Notes |
|---|---|
| Item Code | Type it, or press Enter to pick from the list. |
| Description | Filled by the system. |
| Loc | The godown for that line. It follows the Store Code chosen above but can be changed per line. |
| Quantity | How many pieces are going out. |
| Serial # | For items that carry serial numbers. |
| Rate | The rate used for the issue. |
| Amount | Rate × quantity. |
| Action | Delete the row. |

**Stock** is shown next to the table for the item you are working on, so you can see what is available before entering the quantity.

## 6. Buttons and shortcuts

| Button | Shortcut | What it does |
|---|---|---|
| Save | Alt + S | Saves the issue, then asks *"Do you want Print?"*. |
| Print | Alt + P | Prints the issue. |
| Download PDF | — | Saves the issue as a PDF. |
| Close | Alt + C | Closes the window. |

## 7. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Showroom Code 02 Not Allowed!!!* | Stock cannot be issued straight out of the showroom. | Move it into a godown first, then issue it. |
| *GoDown Code … Not Found!!!* | The store code typed does not exist. | Press Enter and pick from the list. |
| *Item Issue cannot saved with Zero Quantity* | Every line has zero quantity. | Enter the quantities. |
| *Demand cannot saved with Zero Amount* | The total amount is zero. | Check the rates on the lines. |
| *Item Code … Already Added!!!* | The same item is on another line. | Change the quantity on the existing line. |
| *Please Enter Location of Item: …* / *Please Enter Store Code of Item: …* | A line has no godown. | Fill the Loc column. |
| *Please Add Serial # of Item: …* | Serial numbers are missing or fewer than the quantity. | Add one serial per piece. |
| *Mandatory Fields Required!!!* | Remarks or Store Code is empty. | Fill the highlighted fields. |
| *Item Issue is already received. You cannot edit this transaction!* | Head Office has already received this issue. | It can no longer be changed. Any correction has to be handled at Head Office. |
| *Cannot save this transaction because SM Rate is zero of Item …* | The item has no saleman rate. | Get the rate set in the price list, then save again. |
| *Serial Number Data of Item … Will be Removed* | You reduced the quantity below the number of serials already entered. | Confirm to clear the serials and enter them again, or cancel to keep the old quantity. |

## 8. How the numbers are calculated

- **Line amount** = Rate × Quantity.
- **Total** = the sum of the line amounts.
- **Stock** — each line reduces the stock of that item in the godown on the line. Until Head Office receives it, the stock sits in transit and cannot be sold.

## 9. Common questions

**Where does this stock go?**
To Head Office. Head Office then receives it on their Item Receive screen, and only after that does it count as their stock.

**Why can I not issue from the showroom?**
Showroom stock is the stock kept for selling. Anything going back to Head Office is moved into a godown first so the movement is recorded properly.

**I need to correct an issue I saved yesterday.**
If Head Office has not received it yet, edit it. Once it has been received, it is locked and the correction has to be made at Head Office.

**The item shows stock but the issue is refused.**
Check that the stock is in the godown you selected and not in the showroom or in transit.

## 10. Related screens

- Item Receive (Head Office) — the other half of this movement.
- Item Movement — transfers between stores.
- Sale Return — an issue can also be raised against a sale return.
- Item Stock Report — to confirm the stock left the branch.

## 11. Points to confirm (reviewer)

- Confirm that this screen is only branch → Head Office, and never branch → branch.
- Which rate should the branch use when issuing stock back, and who checks it?
- How long may an issue stay unreceived at Head Office before someone follows it up?
- Is a printed gate pass required for this document?
