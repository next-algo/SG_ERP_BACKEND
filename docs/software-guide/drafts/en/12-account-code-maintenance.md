---
screen: A/C Maintenance
area: Files
route: /files/acc-code-maintenance
mcode: 01-004-000
status: draft
reviewed: no
---

# A/C Maintenance (Account Code Maintenance)

## 1. What is this screen?

This is the chart of accounts. Cash, bank, supplier, credit-customer and expense accounts are created and maintained here (the **Chart of Acounts** screen in Files can add and edit them too). An account can sit under a control account, but the control is optional.

Accounts are kept **per branch**: the same code can exist in two branches as two separate accounts.

## 2. How an account code is built

A code is always **two digits – two digits – three digits**, for example `12-01-001`, and it works in three levels:

| Level | Shape | Example | What it is |
|---|---|---|---|
| Level 1 | `xx-00-000` | `12-00-000` | The main head |
| Level 2 | `xx-yy-000` | `12-01-000` | The sub head |
| Level 3 | `xx-yy-zzz` | `12-01-001` | The account that entries are actually posted to |

The software will not let a level be created before its parent: a Level 3 account needs its Level 1 and Level 2 to exist **in that branch** first, and a Level 2 account needs its Level 1.

## 3. Who uses it

Accounts staff with rights to this screen. Adding needs the **Insert** right, editing the **Edit** right. There is **no delete button** on this screen — an account that is no longer needed is made In-Active.

Installment customer accounts (detail codes **14-xx-xxx**) are **not** created here. Customer Maintenance creates one automatically when a new customer is saved, with the customer's name, under control **300 – INSTALLMENT CONTROL LEDGER**. The 14 heads themselves (`14-00-000`, `14-xx-000`) can still be made here.

## 4. The list page

| Control | What it does |
|---|---|
| Add New | Opens a blank account form. |
| Filters | Branch, Level, Control, Company and A/C Status. The chips next to it show what is applied. The screen opens on **Level 3** — the posting accounts — in Head Office if you have it, otherwise in your first branch. |
| List / Tree | Tree view groups the accounts by code: Level 1 folder → Level 2 folder → the accounts inside. Folder names come from the Level 1 and Level 2 account descriptions. Clicking an account in the tree opens it for editing, or for viewing if you have no Edit right. |
| Insights | A strip showing the share of active accounts, how many have no control, how many have no company, and the three controls with the most accounts. |
| Health | Finds four kinds of problem: **duplicate descriptions**, **missing control**, **missing company** and **malformed codes** (codes not in the 00-00-000 shape). Clicking one shows only those accounts. Refresh brings the list back; typing in the search box or a column filter also ends it. |
| Column filters | The filter icon opens a row of boxes above the list for Code, Description, Control and Company (list view only). |
| Refresh, Search | Reload; search across code, description, control and company. |
| Download | Shows only when the list has rows and you have the **Print** or the **Excel** right. **PDF** needs the Print right; **Excel** is offered whenever Download shows. Both files hold the accounts now in the list (after search and filters), with code, description, control code and control name; the Excel file also has the company. |

**Columns:** Sr#, A/C Code, Account Description, Control Name, Company Name, Status, Action (View, Edit).

Users who do not have both the Print and the Excel right cannot copy from this screen: Ctrl + C shows *You are Not Allowed to Copy the Content!* and right-click does not work.

## 5. Fields — what each one means

**Alt + S** saves, **Alt + C** closes.

### Account

| Field | Required | Notes |
|---|---|---|
| Branch | Yes | Fixed to the branch in the filter — it cannot be changed on the form. |
| A/C Code | Yes | Typed as `00-00-000`. Checked for duplicates as you type, once all nine characters are in. When editing, the code is read-only. |
| Account Description | Yes | Maximum 60 characters. Typed in capitals automatically. |
| NTN Number | No | Up to 15 characters, typed in capitals. A longer number is refused on Save (the error box that opens shows no message). |
| STRN Number | No | Up to 20 characters, typed in capitals. A longer number is refused on Save (the error box that opens shows no message). |

### Financials

| Field | Notes |
|---|---|
| Debit Amount / Credit Amount | Saved with the account. No report, voucher or balance reads them. Apart from this form, they show only on the Chart of Acounts screen (its form and its Excel download). |
| Credit Limit | Shown, never enforced: the Credit Sale screen displays it next to the customer and the Chart of A/C report lists it, but no sale is blocked because of it. |
| Credit Days | When this account is picked on a Credit Sale (and on some Head Office sale and purchase screens), its credit days are copied onto the invoice. The Invoice Payment Report then uses the invoice's credit days to work out how many days it is overdue (invoice date + credit days). The Chart of A/C report also lists it. |
| Credit % | **This box is not saved.** The form sends it, but the API has no such field, so the value is dropped. |
| Tax % | Saved with the account. On the account that the sale screens use as the default **credit card** payment account, this number is used as the **card-charges percentage**: when a card payment is taken in Item Sale Transaction, Sale Order (MPM), Installment Sale (I-) (MPM) or a Cash Receipt Voucher invoice, the card-charges % starts from this value (if it is still 0). Nothing else reads it. (The percentages in the tax registers are worked out from the voucher entries, not from this field.) |

### Classification

| Field | Required | Notes |
|---|---|---|
| Control A/C | No | The control this account sits under. Only **Active** controls are listed; **Clear** removes the control. A new control can be added with the **+** button. The form has a "Control A/C is required" line, but it never appears — the field is not checked, so an account **can** be saved without a control (about half of all accounts have none). The Health check lists them. |
| Company | No | Only **Active** companies are listed; **Clear** removes it. Same as Control: a "Company is required" line exists but the field is never checked. |

**Account Status** (Active / Inactive) appears only when you edit or view an account. A new account is always saved as Active. The **history** icon (Change History) shows what was changed; it appears for Admin and Super Admin once the account has been changed.

## 6. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!!* | Code or description is empty. | Fill the highlighted fields. |
| *The Account Code Already Exist!!* / *Account … Already Exist!* | That code already exists in this branch. | Use a different code. |
| *Invalid Code!* | The code breaks the shape rules — the first part is `00`, or the middle is `00` while the last part is not `000`. | Follow the level shapes in section 2. |
| *First Level is not created. Please create first level !* | You are creating a Level 2 or Level 3 account and its `xx-00-000` head does not exist in this branch. | Create the Level 1 account first. |
| *Second Level is not created. Please create second level !* | The Level 3 account's `xx-yy-000` sub head does not exist in this branch. | Create the Level 2 account first. |
| *Please Open Installment Account From Customer Maintenance!* | The code starts with 14 and is a detail account. | Create the customer in Customer Maintenance; the account is made automatically. |
| *Not Found!* | The account being updated no longer exists. | Refresh the list. |
| *N account(s) match this issue…* | A Health issue was clicked and the list now shows only those accounts. | Fix them, then press Refresh to bring the list back. |
| *Access Denied* | No View right for this screen. | Ask an administrator for the View right on this screen (User Maintenance → Privileges). |
| *Open Installment A/C from Customer Maintenance!!* | Shown only when Global Settings → Transaction Checks → "Installment A/C only from Customer Maintenance" is On: you typed a 14-xx-xxx code and the box was cleared. | Create the customer in Customer Maintenance. |
| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C without having both the Print and the Excel right. Right-click is blocked too. | — |

On success the screen shows *New Account Code Added Successfully!* or *Account Code (12-01-001) Updated Successfully!*.

## 7. How the numbers are calculated

There is **no automatic next code** on this screen — the code is typed by hand, and the software only checks its shape, its parents, the 14 rule above and that it is not already used in that branch.

A new account is stamped with the **current financial year** when it is created.

**What an update changes:** description, debit and credit amounts, credit limit, credit days, tax %, control, company, NTN, STRN and status. The code and the branch are never changed by an update.

## 8. Common questions

**Where do installment customer accounts come from?**
From Customer Maintenance. Creating them here is blocked.

**Why does the Health check find accounts without a control?**
Because Control is optional. About half of all accounts have none, and that is allowed. Such an account is left out of the Control Ledger and Control Detail Ledger, and out of the Control Code Balance Report whenever a control is picked there.

**I filled in Credit % and it disappeared.**
That box is not saved — the API has no field for it, so it always shows 0 when you open the account again.

**Can I delete an account?**
No. This screen has no delete button; make the account In-Active instead.

**Can I change a code?**
No. It is read-only when editing, and every posted entry points at it.

## 9. Related screens

- Control Code Maintenance — the controls these accounts sit under.
- Customer Maintenance — installment customer accounts.
- Chart of Acounts (Files) — another screen that adds and edits these same accounts.
- Chart of A/C report, General Ledger, Trial Balance.
- All voucher screens — they post to these accounts.

## 10. Points to confirm (reviewer)

- The software puts **no branch restriction** on creating accounts: anyone with the Insert right can create one in a branch they have access to. Is that the intention, or should branches be stopped from opening accounts?
- **Credit %** is not saved (no API field and no database column). Should the box be removed, or is something expected to use it?
- **Tax %** is used as the card-charges percentage of the default credit-card account, 12-03-001 (it holds 0.174 in 42 branches, 0.928 in 2 and 18 in 12; most other accounts hold 18). Is "Tax %" the right label for this box, and should card charges in those 12 branches really start at 18?
- **Card %** exists in the database (37 accounts have a value) but no screen sets it and nothing reads it; card charges use **Tax %** instead. Is it still needed?
- The code waiting for release changes the **PDF** download (the **Company Name** column) and the count line at the end of the **Excel** download. After the next deploy, check that the PDF shows company names under Company Name and that the Excel count is right.
