---
screen: Employee Maintenance
area: Files
route: /files/employee-maintenance-list (add/edit at /files/employee-maintenance)
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Employee Maintenance

## 1. What is this screen?

This is where a branch's employees are kept — who they are, what they are paid, what commission they earn, and which accounts their salary, advance, loan and incentive post to.

Almost everything about an employee elsewhere in the software comes from here: the salesman list on the sale screens, the salary sheet, the commission reports and the employee ledgers.

## 2. Who uses it

HR and accounts staff at Head Office, and branch managers where they are allowed.

## 3. Before you start

- The Department and Designation must already exist.
- The employee's account codes (advance, loan, incentive and so on) must exist in Account Code Maintenance.
- If the employee already has an application in the HR module, keep the **Emp No** ready — it pulls their details in automatically.

## 4. The list page

Add New, Filters (branch), the All / Active / In-Active chips with counts, refresh and search. The per-column filter row covers Code, Employee Name, U.Code, Phone, Department and Designation.

Actions: View with the View right, Edit with the Edit right, and Delete for a Super Admin who also has the Edit right. A user without the Edit right sees **No Access** in that column.

**Columns:** Sr#, Code, Employee Name, U.Code, Phone, Department, Designation, Status, Action.

**U.Code** is the employee's number in the HR module — the same person across branches is tied together by it.

## 5. Fields — what each one means

### Who the employee is

| Field | Required | Notes |
|---|---|---|
| Emp No | — | The person's number in the HR module. The **Verify** (link) button looks that number up in the HR employee application: **while adding**, it fills in name, father name, address, phone, CNIC, bank account, account title, department, designation and date of joining; **while editing or viewing**, it only confirms the number exists and changes nothing, so saved details are never overwritten. |
| Code | Yes | The employee code inside the branch. Maximum 3 characters. It must be free in that branch, and it is not re-checked against other branches. |
| Select Department / Select Designation | Yes | From their own maintenance screens. |
| Employee Name / Father Name | Yes | Maximum 40 characters each. |
| Phone # / CNIC # | Yes | Must be complete. |
| Abbreviation | No | Short form, maximum 10 characters. |
| Address | Yes | Maximum 100 characters. |
| A/C # and A/C Title (and a second pair) | Yes | Bank account details for salary. |
| DOJ | Yes | Date of joining. |
| Leaving Date and Remarks | No | Filled when the employee leaves. |

### Pay and deductions

Salary, Incentive, Auto Inc (Yes/No), Loan Ded, Auto Tax (Yes/No), TAX Ded, EOBI No., EOBI Amt, Welfare (Yes/No), Extra Wlf Amt, Insurance.

These are what the **Salary Sheet** reads when it fills in an employee's line. The switches decide where each figure comes from:

| Field | What the Salary Sheet does with it |
|---|---|
| **Auto Inc** | **No** → the fixed **Incentive** amount typed here is used. **Yes** → at a branch, for employees whose code is **200 to 299**, the incentive is taken from the balance of the employee's **Incentive Code** account, less the **Hold Commission %**. For any other branch employee code, Auto Inc = Yes gives an incentive of zero. At Head Office the fixed Incentive amount is always used. |
| **Auto Tax** | **No** → the fixed **TAX Ded** amount is used. **Yes** → the tax is worked out by the software's monthly tax calculation for the financial year (July to June). |
| **Welfare** | **Yes** → the employee is listed on the **Welfare Sheet**. Head Office and branch 001 are listed together; all other branches are listed separately. |
| **Loan Ded** | Deducted each month **only while the employee's Loan Code account still has a balance**. |
| Advance | Not a field here, but worth knowing: if the employee's **Advance Code** account has a balance, the Salary Sheet deducts **10% of (Salary + Incentive)**, never more than the balance left. |

### Commission

These fields fall into two groups, and it helps to know which is which:

**The percentages** — each is a percentage of the employee's **margin** on that kind of sale. The margin is the sale amount minus the cost, and the cost is taken at the Actual, Purchase or Saleman rate — whichever is chosen when the automated Employee Commission JV is run.

| Field | How the commission is worked out |
|---|---|
| Cash Commission | On **cash** sales: (margin + the employee's **Profit Code** account − the **Other Expense Code** and **Credit Card Code** accounts) × Cash Commission %, then minus the **Expense Code** account. |
| Credit Commission | On **credit** sales: margin × Credit Commission %. |
| Instal. Commission | On **installment** sales: (margin − the employee's **Discount Code** account) × Instal. Commission %. |

So the account codes further down are not only for posting — several of them change how much commission the employee receives.

**The switches** — each is a simple Yes / No, and each one has a definite effect:

| Switch | What it actually does |
|---|---|
| Salesman Status | Set to Yes, the employee appears in the **Salesman list** of their branch — this is what puts them in the Salesman dropdown on the sale screens. Set to No, they are not offered as a salesman at all. |
| Sales Comm | Turns on **both** the Cash Commission and the Credit Commission above, in the automated Employee Commission JV. |
| Instal. Comm | Turns on the Instal. Commission above. |
| Fix Comm | A **fixed amount per piece**: quantity × the item's **Fix Commission**, which the cost sheet writes onto the item and the sale copies onto its line. Nothing to do with the sale rate. |
| Greater Than Fix | A **share of what was sold above the benchmark**: on cash and credit sales priced above the item's Fix Rate, (sale amount − Fix Rate × quantity) × the Employee Commission % on the JV screen (9% unless changed). |
| Turnover Comm | A **percentage of turnover at saleman rate**: Saleman Rate × quantity × the item's **Saleman Turnover %** (set per item by the Turnover Sheet). The Employee Turnover Commission report shows this same figure in its **SM T/O** column. |
| Cash HO | A **fixed amount per piece**, like Fix Comm, but using the item's **Cash Commission** amount. It appears as **Csh Com HO** in the employee commission reports. |

So the four are two pairs: **Fix Comm and Cash HO** pay a set amount for every piece sold, while **Greater Than Fix and Turnover Comm** pay a percentage — one of the amount earned above the Fix Rate, the other of the turnover at saleman rate.

The branch manager's version of turnover works the same way but in two parts: **BM Turnover Part 1** is kept on the item and **Part 2** on the branch record. The BM Turnover comparison reports show the result as **T/O Amt**, with **T/O % = Turnover Amount ÷ SM Cost Amount**.

So the amount says *how much*, and the switch says *whether*. If an employee is not earning a commission that was expected, check the switch first and the amount second. And if a salesman is missing from a sale screen, check **Salesman Status** before anything else.

| Field | Notes |
|---|---|
| Hold Commission % | When **Auto Inc = Yes** (branch employees coded 200–299), this percentage of the incentive-account balance is kept back from this month's incentive. It is **not lost** — see below. |

**What happens to the held part.** The incentive an employee is paid is worked out from the balance of their **Incentive Code** account, less the Hold %. When the salary is posted, that account is debited **only by the amount actually paid**, so the held part stays behind as a balance. Next month the same calculation runs on the balance again, so the held amount rolls forward into the next incentive — less the hold % once more, for as long as the setting stays on.

To see what is being held, open the employee's **Incentive Code account in the General Ledger**: the balance left there after a salary is posted is the held amount. To release it in full, the Hold % has to be set to zero (the next salary then pays the whole balance), or the amount has to be paid out by a voucher — the software has no separate "release" button.

### Accounts

Credit Code, Credit Limit, Advance Code, Loan Code, Incentive Code, Expense Code, Other Expense Code, Discount Code, Profit Code, Credit Card Code, Delivery Code.

Each one tells the software which account to post that kind of entry to for this employee. Several are also **read back** by the software:

| Account | Read by |
|---|---|
| Advance Code | Salary Sheet — the 10% advance deduction. |
| Loan Code | Salary Sheet — whether Loan Ded still applies. |
| Incentive Code | Salary Sheet — the incentive when Auto Inc = Yes. |
| Profit Code | Cash commission — added to the margin. |
| Other Expense Code, Credit Card Code | Cash commission — taken off the margin. |
| Expense Code | Cash commission — taken off after the percentage. |
| Discount Code | Installment commission — taken off the margin. |

### Where the commission lands in the books

When the automated Employee Commission JV is generated, it does not post one lump sum — it writes a **separate journal voucher (JVR) for each kind of commission**, each one dated in the month being paid and named after it:

| Voucher remark | What it carries | Accounts used |
|---|---|---|
| **SALES COM – <month> <year>** | Cash + Credit commission together (line marked *CS+CR*), and the Installment commission separately (line marked *INS*) | Cash + credit → `71-03-<employee code>`; installment → `71-11-<employee code>`; both against the employee's `22-07-<employee code>` |
| **FIX COM – <month> <year>** | Fix commission | `22-01-001` against `22-07-<employee code>` |
| **GREATER THAN FIX COM – <month> <year>** | Greater Than Fix commission | `71-03-001` against `22-07-<employee code>` |
| **TURNOVER COM – <month> <year>** | Turnover commission | `22-01-001` against `22-07-<employee code>` |

So an employee's commission always ends up on their own **22-07-<code>** account, and the expense side differs by commission type. A negative figure is posted the other way round rather than being skipped.

The branch-wise JV works the same way for **BM TURNOVER COM** and **SM TURNOVER COM**, posting to `71-29-8xx` and `71-29-7xx` against the branch's own account.

### Bank accounts

The Salary Sheet has two Excel buttons, and the **only** difference between them is which account pair is written into the bank columns: **Excel 1** (Alt + E) uses **A/C #** and **A/C Title**, **Excel 2** (Alt + X) uses **A/C # 2** and **A/C Title 2**. Every other column, and the file name, is identical — so an employee with two bank accounts can be paid from either file.

## 6. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Please enter an Emp No first.* | You pressed Verify with the Emp No box empty. | Type the HR number first. |
| *No Employee Application found for this Emp Code.* | No HR application matches that number. | Check the number, or create the application in the HR module first. |
| *Emp No (…) verified.* / *Application data (…) fetched successfully!* | The HR record was found and the details were filled in. | Check them and complete the rest. |
| *Mandatory Fields Required!* | A required field is empty. | Fill the highlighted fields. |
| *Code … Already Exist!* | Another employee in this branch already has that code. | Use a free code. The same code may exist in another branch. |
| *This employee is already assigned to this branch.* | That Emp No is already on an employee record in this branch. | One HR person can be on one record per branch. Open the existing record instead. |
| *Employee (code) Deleted Successfully!* | The employee was marked deleted. | Needs the Edit right **and** Super Admin. |
| Missing account code errors when posting salary or commission | The employee has no advance, loan or incentive account set. | Come back here and fill the missing account code. |

## 7. Common questions

**What is the difference between Code and U.Code?**
**Code** is the employee's number inside one branch. **U.Code** is their number in the HR module, which stays the same even if they move branch.

**An employee has left. Should I delete them?**
No. Fill the Leaving Date and make them In-Active. Their salary and commission history stays intact.

**The salary sheet says an account code is missing.**
Open the employee here and fill the account code the message names — usually advance, loan or incentive.

**Why does a salesman not appear on the sale screen?**
Three things decide it: the employee must be **Active**, must belong to **that branch**, and must have **Salesman Status = Yes**. The salesman list is built from exactly those three conditions.

## 8. Related screens

- Department and Designation Maintenance.
- Account Code Maintenance — the accounts used here.
- Salary Sheet, Welfare Sheet, Commission screens.
- Employee Sale, Employee Commission and Employee Salary Ledger reports.
- HR module — where the employee application comes from.

## 9. Points to confirm (reviewer)

- **Hold Commission %** is now traced: the held part stays in the incentive account and rolls into the next month. Is that the intention — a rolling hold — or is it meant to be released at some point (year end, leaving the company)?
- **Auto Inc** only reads the incentive account for branch employee codes 200–299; any other code gets zero. Is that range still how salesmen are numbered?
- Excel 1 carries **A/C #** and Excel 2 carries **A/C # 2**; everything else in the two files is identical. Which bank does each account belong to in practice?
