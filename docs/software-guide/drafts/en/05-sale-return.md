---
screen: Sale Return
area: Transactions → Sale
route: /transactions/br-sale-return (entry screen at /transactions/br-sale-return-transaction)
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Sale Return

## 1. What is this screen?

This is where goods sold earlier are taken back from the customer. You call up the original invoice, keep the lines being returned, and save. The stock comes back in and the customer's account is credited.

The document type is **SRN**.

## 2. Who uses it

Branch sales staff, with the branch manager's approval as per company policy.

## 3. Before you start

- Know the original invoice number and the year it was sold in.
- Decide which store the returned goods will go into.
- Check how much of that invoice has already been returned.

## 4. The list page

Add New, Filters (branch and financial year), Refresh, and search by return number.

## 5. Fields — what each one means

### Finding the original invoice

| Field | Notes |
|---|---|
| SRN # | The return number. Type and press Enter to open an existing return. |
| Select Sale Year | The financial year the original invoice belongs to. |
| Enter Invoice # | The original invoice number. When it is found, the invoice's items and customer details are loaded in. |
| Enter Instal. INV# | Only shown when the company uses a separate number series for installment sales. |

### Customer details

A/C Code, Remarks, Name, Mobile #, NIC, NTN, Address, Salesman, Trn Date and Time. They come from the original invoice. The A/C Code can only be changed at branches that have been given that permission; the salesman cannot be changed.

### The item table

| Column | Notes |
|---|---|
| Item Code / Description | From the original invoice. |
| Store | The store the goods are being returned into. If the item was originally sold from the showroom, this is left blank so you have to choose. |
| Qnt | How many pieces are coming back. It cannot be more than the quantity on the original invoice. |
| Serial # | For items that carry serial numbers. |
| Rate | The rate from the original invoice. It cannot be increased. |
| Amount | Rate × quantity. |
| Deduction | Any amount held back from the refund, for example for damage or handling. |
| Net Amt | Amount minus deduction. |
| MRP Rate, Tax Rate, Tax Amt, SM Rate | Carried from the invoice. SM Rate is hidden until you press **Code**. |

## 6. Buttons and shortcuts

| Button | Shortcut | What it does |
|---|---|---|
| Save | Alt + S | Saves the return and asks *"Do you want Print?"*. |
| Customer | Alt + C | Prints the customer copy. |
| Office Copy | Alt + O | Prints the office copy. |
| Print | Alt + P | Prints the full set. |
| Code | — | Shows or hides the SM Rate column. |
| Clear | Alt + R | Clears the form. |

## 7. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *You Cannot Add Quantity More Than N of Item: …* | You are trying to return more than was sold on that invoice line. | Reduce the quantity. For the rest, use the correct invoice. |
| *You Cannot Add Sale Rate More Than N of Item: …* | The rate is higher than the rate the item was sold at. | Use the original rate or lower. |
| *You cannot add Store Code to Showroom (02) after 1 Day!!* | Goods can only go straight back into the showroom on the same day as the invoice. | Put them into a godown instead. |
| *Net Amount Should not be less than Zero* | The deduction is larger than the amount. | Reduce the deduction. |
| *Please Enter Store Code of Item: …* | A line has no store. | Choose the store for that line. |
| *Please Enter Quantity of Item: …* | A line has no quantity. | Enter the quantity or delete the line. |
| *Please Add Serial # of Item: …* | Serial numbers are missing or fewer than the quantity. | Add one serial per piece returned. |
| *Sale Price Greater Than MRP! Are you sure to continue?* | The rate on the line is above MRP. | Confirm or correct it. |
| *No Data Found* | The invoice number and year combination did not match anything. | Check the number and that the correct sale year is selected. |
| *Mandatory Fields Required!!!* | A required field at the top is empty. | Fill the highlighted fields. |
| *Can't Add/Edit Transaction in Previous Financial Year (…)* | The year chip is on a closed year. | Switch to the current year. |

## 8. How the numbers are calculated

- **Line amount** = Rate × Quantity returned.
- **Net amount** = Line amount − Deduction.
- **Return total** = the sum of the net amounts. This is what is credited to the customer.
- **Stock** — each line adds the quantity back into the store shown on that line.
- **Maximum quantity and maximum rate** for each line are taken from the original invoice when it is loaded, and the system will not let you go above them.

## 9. Common questions

**Can I return part of an invoice?**
Yes. Delete the lines you are not returning and reduce the quantities on the rest.

**Can I return more than once against the same invoice?**
The screen limits each return against the quantity on the original invoice. Please confirm how repeated partial returns should be handled (see the reviewer note below).

**Why can I not put the goods back into the showroom?**
Only on the same day as the sale. After that they have to be received into a godown so the stock movement stays traceable.

**What is the Deduction column for?**
Any amount you are not refunding — for example a handling or damage deduction. It reduces the refund but the full quantity still comes back into stock.

**The customer's account code is greyed out.**
Only certain branches are allowed to change it on a return. This is set centrally.

## 10. Related screens

- Cash Sale and Installment Sale — the invoices being returned against.
- Branch Item Issue — an issue can be raised out of a sale return.
- Item Stock Report — to confirm the stock came back.
- Customer Ledger — to confirm the customer was credited.

## 11. Points to confirm (reviewer)

- **Repeated partial returns:** the screen checks against the original invoice quantity. Does it also account for quantity already returned on an earlier SRN? This needs testing before the guide states an answer.
- Is there a time limit (in days) for accepting a sale return as a matter of policy?
- Who approves a Deduction, and how is the amount decided?
- Which branches can change the A/C Code on a return, and why?
