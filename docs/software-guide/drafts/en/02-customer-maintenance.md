---
screen: Customer Maintenance
area: Files
route: /files/customer-maintenance (add/edit opens at /files/add-customer and /files/edit-customer)
mcode: 01-013-000
status: draft
reviewed: no
---

# Customer Maintenance

## 1. What is this screen?

This is where an **installment customer** is registered: their personal details, their guarantor, who will collect from them, who verified them, and which documents are needed from them.

When the customer is saved, the system also opens an account for them in the chart of accounts automatically, under the installment control. That account is what the Installment Sale, Cash Receipt Voucher and recovery reports work with.

Customer codes on this screen start with **14**, which is the installment series.

## 2. Who uses it

Anyone given the View right on this screen. Adding needs the Insert right, editing needs the Edit right, and Delete is shown only to a **Super Admin** who also has the Edit right.

## 3. Before you start

Keep ready: the customer's CNIC and phone number, the guarantor's details, and the papers that have to be collected from the customer.

Area managers, Collectors and Verified By records must already exist in their own maintenance screens. Groups have no maintenance screen; the form offers the groups that already exist (A, B, C, D, DD and 006 DOCTOR SB.).

## 4. The list page

**Top bar**

| Control | What it does |
|---|---|
| Add New | Opens a blank customer form (Insert right needed). |
| Filters | Changes the branch you are working in. The current branch is shown as a chip. |
| All / Active / In-Active chips | Filters the list and shows the count of each. |
| Filter (funnel icon) | Shows filter boxes under the Code, Name, CNIC and Phone columns. These boxes only narrow the 100 customers already loaded on the page; they do not search the whole list. |
| Refresh | Reloads the list and counts. |
| Search box | Searches code, name, phone number, mobile number and CNIC as you type. |

**Columns:** Sr#, Code, Customer Name, CNIC #, Phone, Status, Action.

The list is paged on the server, 100 customers at a time, so the branch, the status chip and the search box are all applied by the server rather than to a page already loaded. Delete needs the **Edit right and Super Admin**.

**Actions:** View (eye), Edit (pencil), and Delete (bin) for a Super Admin only. View, Edit and Add New open the customer form in a new browser tab; View is read-only and has no Save button. Delete asks *You want to delete this Customer* and needs **Confirm**, then shows *Customer (…) Deleted Successfully!*. It removes only the customer: their account in the chart of accounts stays, and the code is not given out again.

## 5. Fields — what each one means

The form is one scrolling page with the sections **Identity**, **Contact**, **Account Setup** (its chip says Account), **Guarantor**, **Vehicle** and **Notes**. The chips at the top jump to a section; the **Documents** chip opens the documents pane. Most text boxes, Email too, turn what you type into capital letters.

### Identity, Contact and Account Setup

| Field | Required | Notes |
|---|---|---|
| Select Branch | Yes | Fixed to the branch you are working in; it cannot be typed. |
| Customer Code | Yes | Filled by the system when the form opens — the number after the highest one already used in that branch, in the shape `00-00-000`. It cannot be typed. A green tick means a code was filled in; a red mark means none could be given. |
| Customer Name | Yes | Maximum 40 characters. |
| Father Name | No | Maximum 40 characters. |
| Phone # | Yes | Must be complete — a half-typed number is refused. |
| Mobile # | No | If typed, it must be complete. |
| CNIC # | Yes | Must be complete. |
| Address | No | Maximum 100 characters. |
| Email | No | Must look like a valid email address. |
| Profession | No | Maximum 40 characters. |
| Area | No | The area manager. **Installment Recovery** and **Collector Perf Summary** can be filtered by it. |
| Mode | No | Self, Bank or Collector. It is only stored (and shown on the preview card); no part of the software behaves differently because of it. |
| Type | No | Normal, Margin or Risk. Also a record only. |
| Permanent Address | No | Maximum 100 characters. |
| Collector | Yes | Only Active collectors are listed. The form starts on the default set in Global Settings → Files Settings (*Customer — Collector*), today 013 (named "013= NEW ACCOUNTS"). An old customer saved without a collector also gets this default when opened for editing. |
| Employee | No | An employee of this branch. The name appears as **C/O** on the Installment Ledger. The *Clear* option removes it. |

### Guarantor and Vehicle

The boxes are labelled *Guranter Name*, *Guranter Father Name*, *Guranter Profession*, *CNIC #*, *Phone #*, *Mobile #* and *Address*. None is required by the system. Name, father name and profession take up to 40 characters, the address up to 100. CNIC, phone and mobile, if typed, must be complete.

The **Vehicle** section is marked optional: *Engine #*, *Chasis #* and *Reg #*, maximum 25 characters each.

### Account Setup — the rest, and Notes

| Field | Required | Notes |
|---|---|---|
| Verified By | Yes | Only Active records are listed. The form starts on the default set in Global Settings → Files Settings (*Customer — Verified By*), today 001 (named "001= NEW ACCOUNT"). An old customer saved without one also gets this default when opened for editing. |
| SMS | No | YES or NO. The form starts on the Global Settings default (*Customer — SMS*), today YES. The choice is only stored (and shown on the preview card); nothing else in the software reads it, so it does not decide whether any SMS is sent. |
| Group | No | Shown as code and name, for example *001 \| A*. The groups are A, B, C, D, DD and 006 DOCTOR SB. The form starts on the Global Settings default (*Customer — Group*), today 001 (A). The group is a filter in **Installment Recovery**, **Collector Collection Report**, **Collector Perf Summary**, **Verify By Perf Summary**, **Customer Search**, and the customer search window on **Cash Receipt Voucher**. |
| Remarks | No | Maximum 250 characters. |
| Active Customer (toggle) | — | Shown only for an existing customer, and saved only from Edit. Turning it off makes the customer In-Active. The customer's account in the chart of accounts is not changed. |

> **Note:** reports always use the customer's **current** Area, Collector, Verified By and Group. If you change one of them, all of this customer's recovery — old periods too — moves to the new value in those reports. The old value is kept only in the change history.

### Documents

The **Documents** chip opens the **Required Documents** pane. The document types come from **Lease Document Mainten**.

- **New customer:** the pane only says *Please save the Customer first. You will be able to set Required Documents only after the Customer has been Saved.* On Save, the active document types marked Required in Lease Document Mainten are attached to the customer automatically. Today these are CUSTOMER CNIC, GUARANTER CNIC, CUSTOMER CHEQUE, WARRANTY CARD, REQUIRMENT PAPER and ORIGINAL FORM. Open the customer again after the first save to check the list.
- **Edit:** the pane lists the documents already required for this customer, each with a tick box. **Load New** adds the other document types (those marked Required in Lease Document Mainten come ticked). Tick the documents this customer has to provide. A document you untick is removed from the customer when you save.
- Each row shows *Uploaded*, *Pending upload* or *Not required*, and the header shows how many of the required documents are uploaded. The files themselves are uploaded from Installment Sale and Installment Ledger, not from this screen.
- Once a file has been uploaded for a document, its tick can no longer be removed. Hovering over it shows: *The document has already been uploaded, so unfortunately, it cannot be unchecked or reverted to a previous state at this point.*
- Each uploaded file can be viewed (for images) or downloaded.
- Admin and Super Admin see a history icon on a document row that has changes.

## 6. Buttons and shortcuts

- **Save** — or press **Alt + S**. Saving stores the customer and then the document list.
- **Return** — or press **Alt + R**. Goes back to the list.
- **History** (clock icon) — change history, shown to Admin and Super Admin once the customer has been changed at least once.

## 7. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | A required field is empty, a number or CNIC is half-typed (also an optional one), a text is too long, or the email is not valid. | Fix the fields with a red message under them. |
| *Code Already Exist! -* | While you were filling the form, an account with the same code was created in this branch — for example another user saved a customer at the same time. | Close the form, click **Add New** again to get a fresh code, and enter the customer again. |
| *LIMITE EXCEED!* | Shown when the form opens: the branch has used up all customer codes in the installment series (the last one is 14-99-999). | Report to Head Office. No new customer can be added in this branch until this is resolved. |
| *New Customer Added Successfully!* | The customer and their account were created. | You can now enter an installment sale for them. |
| *Customer (…) Updated Successfully!* | Your changes were saved. | — |
| *No data found to update.* | You saved an existing customer with no document ticked. The customer details were saved; the document list was not changed. | Tick at least one document, or leave the list as it was. |
| *Access Denied* | You have no View right on this screen, or opened it without using the menu. | Ask for the View right. |
| *You are Not Allowed to Copy the Content!* | On the list page you pressed Ctrl + C while missing the Print or the Excel right (missing either one blocks it). Right-click is blocked too. | — |

## 8. How the numbers are calculated

**The customer code.** The system looks at the highest account code starting with 14 in that branch's chart of accounts (deleted customers' accounts count too) and adds one. Codes run as `14-01-001`, `14-01-002` … and when `999` is reached the middle part moves up, for example `14-02-001`. A branch with no such account starts at `14-01-001`. Numbers skipped in between are never reused.

**The customer account.** On save, an account with the same code and name is created in the chart of accounts of that branch, under the installment control, for the current financial year.

**Renaming a customer also renames the account.** When the customer is updated, the software writes the new name onto that chart-of-accounts record too, so the ledgers keep showing the right name. The account's **status is not** changed with the customer's, so making a customer In-Active leaves their account as it was. Deleting a customer also leaves the account as it was.

## 9. Common questions

**Can I choose my own customer code?**
No. The system fills in the next number for the branch. Codes are unique only inside one branch: the same code (for example 14-01-001) is used in many branches, each for a different customer.

**I made a mistake in the name. Can I change it?**
Yes, edit the customer and save. The change is recorded in the change history.

**The customer is not showing in the Installment Sale screen.**
The sale screen finds the customer through their account in the chart of accounts of the branch you are selling from, and only if that **account** is Active. Check the branch. Making the customer In-Active on this screen does not change the account, so it does not hide the customer there.

**Why can I not untick a document?**
Because a file has already been uploaded for it, and the screen locks the tick from then on. Removing it would remove the document row that holds the uploaded file.

## 10. Related screens

- Area Manager Maintenance, Collector Maintenance, Verified By Maintenance, Lease Document Mainten — the lists this screen uses. Global Settings → Files Settings — the starting Collector, Verified By, Group and SMS.
- Installment Sale (I-) — the sale that is booked against this customer.
- Cash Receipt Voucher — where installments are received.
- Installment Recovery, Installment Ledger — where the customer's recovery is followed. Installment Sale and Installment Ledger are also where document files are uploaded.

## 11. Points to confirm (reviewer)

- **Mode** (Self / Bank / Collector) and **Type** (Normal / Margin / Risk) are stored but never acted on by the software. What do they mean to the business, and should staff keep filling them in?
- **Group** — the groups are A, B, C, D, DD and 006 DOCTOR SB., and no screen can add or change them. The software only filters on them. What does each group stand for in practice?
- Is the guarantor section compulsory as a matter of policy, even though the software does not force it?
- Should this screen be described as "Installment Customers" so it is not confused with cash sale customers?
- **SMS** is stored for every customer but nothing outside this form reads it. Should it control SMS sending, or be dropped from the form?
- 77 live customers have no account in the chart of accounts. Saving an edit on one of them saves the customer but then shows an error. Should these accounts be created?
- 133 of the 2,975 customers added in the 90 days before 6 Dec 2026 have no required documents attached at all. Should the software be checked for why the automatic attach on first save sometimes misses?
- The Installment Console's Group filter is hidden, but it still uses the group last picked on another installment report in the same session. Should this be fixed in the software?
