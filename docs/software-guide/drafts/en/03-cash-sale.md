---
screen: Cash Sale
area: Transactions → Sale
route: /transactions/br-cash-sale (entry screen at /transactions/br-cash-sale-transaction)
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Cash Sale

## 1. What is this screen?

This is where a branch records a sale that is paid for immediately. It creates the invoice, reduces the stock of the items sold, and posts the amount to the cash account.

## 2. Who uses it

Branch sales staff and the branch manager.

## 3. Before you start

- Check the branch chip and the year chip at the top are correct.
- Know which store (godown) each item is coming out of.
- For a sale of Rs. 100,000 or more, you will need the customer's NIC or NTN.

## 4. The list page

**Top bar:** Add New, Filters (branch and financial year), Refresh, and a search box where you type an invoice number and press Enter.

**Columns:** Sr#, Date, INV #, Remarks, Customer Name, Mobile #, Total, Action.

**Actions:** View (eye) and Edit (pencil). The edit button disappears once the invoice has been posted.

## 5. Fields — what each one means

### Top of the invoice

| Field | Notes |
|---|---|
| Branch | Fixed to the branch you are working in. |
| INV # | The invoice number. Type a number and press Enter to open that invoice; the up and down arrows move to the previous or next invoice. |
| A/C Code | The cash account the money goes into. If your user has a default cash account, this is filled and locked. |
| Trn Date / Time | Date and time of the sale. |
| Remarks | Maximum 60 characters, saved in capitals. |
| Mobile # | Type the customer's mobile. See the check explained below. |
| Name | Maximum 40 characters, saved in capitals. |
| Address | Maximum 100 characters. |
| NIC | The customer's CNIC. |
| NTN | The customer's tax number. |
| Salesman | The employee credited with the sale. |

**What the mobile number check does.** After you type a complete mobile number the system looks it up:

- If the number is black-listed, you get the warning *"The Mobile # is in Black List!!"*.
- If the customer has bought before, the name, address, NIC, NTN and salesman are filled in for you and the screen shows **REPEATED** with their details.
- If the number is new, the screen shows **\*\* NEW \*\***.

### The item table

| Column | Notes |
|---|---|
| Item Code | Type the code, or press Enter to open the item list. |
| Description | Filled by the system. |
| Store | The godown the item is taken from. Press Enter to pick from the list. |
| Sale Rate | The price charged. Checked against MRP, Saleman Rate and Lock Rate — see the rules below. |
| Qnt | Quantity sold. |
| Serial # | Only shown when serial numbers are switched on in the system and the item is being sold from the showroom. Click it to enter the serial numbers. |
| Amount | Rate × quantity. |
| MRP Rate | The item's MRP. |
| Tax Rate / Tax Amt | Tax on the line. |
| SM Rate | The saleman rate. Hidden until you press the **Code** button. |
| Action | Delete the row. A truck icon means that line has already been delivered out of the godown, with its issue number. |

## 6. Buttons and shortcuts

| Button | Shortcut | What it does |
|---|---|---|
| Save | Alt + S | Saves the invoice and then asks *"Do you want Print?"*. After saving, the form clears so the next sale can be entered. |
| Delivery Order | Alt + D | Prints the delivery order. |
| Customer | Alt + C | Prints the customer copy. |
| Office Copy | Alt + O | Prints the office copy. |
| Gate Pass | Alt + G | Prints the gate pass. |
| Print | Alt + P | Prints all of the above together. |
| Code | — | Shows or hides the SM Rate column. |
| Clear | Alt + R | Clears the form so you can start a new invoice. |
| View Commissions | — | Admin and Super Admin only. |

## 7. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Sale Rate Greater Than MRP! Are you sure to continue?* | The rate you typed is above the item's MRP. | Confirm to keep your rate (the MRP on this invoice is then set to it), or cancel to go back to the MRP. |
| *Sale Rate cannot be less than Saleman Rate!!* | The rate is below the saleman rate and your user is not allowed to go below it. | Raise the rate, or get approval for the user to sell below saleman rate. |
| *Sale Rate cannot be less than Lock Rate!!* | The rate is below the locked minimum and neither your branch nor your user is exempt. | Raise the rate. |
| *In-Transit store cannot be used for a sale!!* | Stock that is still moving between locations cannot be sold. | Receive the stock first, then sell it. |
| *Store Code … Not Found!!!* | The store code typed does not exist. | Press Enter in the store box and pick from the list. |
| *Please Enter Store Code of Item: …* | A line has an item but no store. | Fill the Store column for that line. |
| *Please Enter Quantity of Item: …* | A line has an item but no quantity. | Enter the quantity. |
| *Please Add Serial # of Item: …* | The item needs serial numbers and they are missing or fewer than the quantity. | Open the Serial # box on that line and add one serial per piece. |
| *Item Code … Already Added!!!* | The same item is already on another line. | Change the quantity on the existing line instead. |
| *Please Enter at-least 1 Item For Sale!!* | The table is empty. | Add at least one item. |
| *Mandatory Fields Required!!!* | A required field at the top is empty. For Rs. 100,000 and above, NIC or NTN becomes required. | Fill the highlighted fields. |
| *Can't Add/Edit Transaction in Previous Financial Year (…)* | The year chip is on a closed year. | Switch to the current year. Only Admin and Super Admin may work in a closed year. |
| A quantity or amount warning | The total quantity or amount is above the limit set for normal transactions. | It is a typing check. Confirm if it is genuinely that large. |
| *Already Saved* | Your save reached the server twice, for example after a double click or a slow connection. | Nothing was saved twice. The form clears — check the list for the invoice. |
| *Item … is already issued from GD … You cannot change or remove this item!* | You are editing an invoice whose item has already gone out of the godown. | The delivered line cannot be changed. Handle it with a sale return instead. |
| *Salesman Rate Cannot be zero of Item …* | The item has no saleman rate set. | Get the rate updated in the price list, then save again. |

## 8. How the numbers are calculated

- **Line amount** = Sale Rate × Quantity.
- **Invoice total** = the sum of the line amounts. This is what is posted to the cash account.
- **Stock** — each line reduces the stock of that item in the store shown on the line.
- **Rate checks** compare your Sale Rate against the item's MRP, Saleman Rate and Lock Rate. Some branches and some users are exempt from the lock rate and saleman rate checks; this is set centrally.

## 9. Common questions

**The customer's details filled in by themselves. Why?**
The mobile number matched an earlier customer, so the software reused their details. Anything wrong can be typed over.

**I cannot edit an old invoice.**
Either it has been posted (it shows DOCUMENT IS POSTED), or it belongs to a closed financial year, or you do not have the Edit right.

**The serial number box is not showing.**
It only appears for showroom sales when serial numbers are enabled in the system, and only for items marked as needing a serial number.

**Can I sell below the lock rate?**
Only if your branch or your user has been given that permission centrally.

**After saving, my invoice disappeared.**
Saving clears the form on purpose so the next sale can be entered straight away. The invoice is in the list — search by its number.

## 10. Related screens

- Sale Return — for taking items back.
- Branch Item Issue — for delivering items out of the godown.
- Item Maintenance — the source of the item, MRP and serial setting.
- Black List Mobile Number — the list behind the black list warning.
- Document Posting — where invoices get posted and locked.

## 11. Points to confirm (reviewer)

- Which roles are normally allowed to sell below Lock Rate and below Saleman Rate?
- The Rs. 100,000 NIC/NTN rule — is this an FBR requirement we should state plainly?
- What exactly does **View Commissions** show?
- Should the guide say who is allowed to clear the black list flag?
