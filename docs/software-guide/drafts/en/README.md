# Software Guide — Drafts (English)

Status: **DRAFT — waiting for business review.** Urdu versions will be written only after these are approved.
After approval, this content is loaded into the database (Software Guide tables), keyed by each screen's menu code (`Menu.MCode`), so each user only sees guides for the screens they have access to.

To preview the guides inside the software, run the frontend and open **Software Guide** from the book icon in the header, or go to `#/software-guide`.

## How each guide is organised

Every guide uses the same sections, in the same order:

1. What is this screen?
2. Who uses it
3. Before you start
4. The list page
5. Fields — what each one means
6. Buttons and shortcuts
7. Rules the system checks (message → meaning → what to do)
8. How the numbers are calculated
9. Common questions
10. Related screens
11. Points to confirm *(for the reviewer only — removed before publishing)*

Short screens leave out the sections that do not apply to them.

## Files — complete (24 screens)

| # | Screen | Route | File |
|---|---|---|---|
| 1 | Item Maintenance | `/files/item-maintenance` | [01-item-maintenance.md](01-item-maintenance.md) |
| 2 | Customer Maintenance | `/files/customer-maintenance` | [02-customer-maintenance.md](02-customer-maintenance.md) |
| 11 | Store Maintenance | `/files/store-maintenance` | [11-store-maintenance.md](11-store-maintenance.md) |
| 12 | Account Code Maintenance | `/files/acc-code-maintenance` | [12-account-code-maintenance.md](12-account-code-maintenance.md) |
| 13 | Regional Manager Maintenance | `/files/regional-manager-mainten` | [13-regional-manager-maintenance.md](13-regional-manager-maintenance.md) |
| 14 | Area Maintenance | `/files/area-maintenance` | [14-area-maintenance.md](14-area-maintenance.md) |
| 15 | Collector Maintenance | `/files/collector-maintenance` | [15-collector-maintenance.md](15-collector-maintenance.md) |
| 16 | Verified By Maintenance | `/files/verified-by-maintenance` | [16-verified-by-maintenance.md](16-verified-by-maintenance.md) |
| 17 | Franchise Item Maintenance | `/files/frn-item-maintenance` | [17-franchise-item-maintenance.md](17-franchise-item-maintenance.md) |
| 18 | Employee Maintenance | `/files/employee-maintenance-list` | [18-employee-maintenance.md](18-employee-maintenance.md) |
| 19 | Department Maintenance | `/files/department-maintenance` | [19-department-maintenance.md](19-department-maintenance.md) |
| 20 | Designation Maintenance | `/files/designation-maintenance` | [20-designation-maintenance.md](20-designation-maintenance.md) |
| 21 | Control Code Maintenance | `/files/control-code-maintenance` | [21-control-code-maintenance.md](21-control-code-maintenance.md) |
| 22 | Type Maintenance | `/files/type-maintenance` | [22-type-maintenance.md](22-type-maintenance.md) |
| 23 | Company Maintenance | `/files/company-maintenance` | [23-company-maintenance.md](23-company-maintenance.md) |
| 24 | Category Maintenance | `/files/category-maintenance` | [24-category-maintenance.md](24-category-maintenance.md) |
| 25 | Capacity Maintenance | `/files/capacity-maintenance` | [25-capacity-maintenance.md](25-capacity-maintenance.md) |
| 26 | Complaint Type Maintenance | `/files/complaint-type-maintenance` | [26-complaint-type-maintenance.md](26-complaint-type-maintenance.md) |
| 27 | Technician Maintenance | `/files/technician-maintenance` | [27-technician-maintenance.md](27-technician-maintenance.md) |
| 28 | Installer Maintenance | `/files/installer-maintenance` | [28-installer-maintenance.md](28-installer-maintenance.md) |
| 29 | Series Maintenance | `/files/series-maintenance` | [29-series-maintenance.md](29-series-maintenance.md) |
| 30 | Customer Booking | `/files/customer-booking` | [30-customer-booking.md](30-customer-booking.md) |
| 31 | Black List Mobile Number | `/files/black-list-mobile-number` | [31-black-list-mobile-number.md](31-black-list-mobile-number.md) |
| 32 | Bank Maintenance | `/files/bank-maintenance` | [32-bank-maintenance.md](32-bank-maintenance.md) |
| 33 | Installment Document Maintenance | `/files/installment-document-maint` | [33-installment-document-maintenance.md](33-installment-document-maintenance.md) |
| 34 | Installment Store Maintenance | `/files/installment-store-maint` | [34-installment-store-maintenance.md](34-installment-store-maintenance.md) |

## Transactions — sample only

| # | Screen | Route | File |
|---|---|---|---|
| 3 | Cash Sale | `/transactions/br-cash-sale` | [03-cash-sale.md](03-cash-sale.md) |
| 4 | Installment Sale (I-) | `/transactions/br-separate-instal-sale` | [04-installment-sale.md](04-installment-sale.md) |
| 5 | Sale Return | `/transactions/br-sale-return` | [05-sale-return.md](05-sale-return.md) |
| 6 | Branch Item Issue | `/transactions/item-issue` | [06-branch-item-issue.md](06-branch-item-issue.md) |
| 7 | Cash Receipt Voucher | `/transactions/crv-maintenance` | [07-cash-receipt-voucher.md](07-cash-receipt-voucher.md) |

## Reports — sample only

| # | Screen | Route | File |
|---|---|---|---|
| 8 | Customer Ledger | `/reports/customer-ledger` | [08-customer-ledger.md](08-customer-ledger.md) |
| 9 | Item Stock Report | `/reports/item-stock-report` | [09-item-stock-report.md](09-item-stock-report.md) |
| 10 | Installment Recovery Report | `/reports/install-recovery-report` | [10-installment-recovery-report.md](10-installment-recovery-report.md) |

## Things that are the same on every screen

These are explained once here and referred to from each guide.

**Access rights.** Each screen carries **six** rights, given per user in User Rights:

| # | Right | What it controls |
|---|---|---|
| 1 | **View** | Open the screen and see records. Without it the screen refuses to open ("Access Denied"). |
| 2 | **Edit** | The edit (pencil) button. Without it the action column says **No Access** on the screens that show it. |
| 3 | **Insert** | The **Add New** button. |
| 4 | **Print** | The PDF download. |
| 5 | **Excel** | The Excel download. |
| 6 | **Disable** | Used with View: a menu the user may see listed but not open. |

**Copying is blocked only for some users.** Ctrl + C and the right-click menu are blocked on a list **when the user does not have the Print right or the Excel right**: *"You are Not Allowed to Copy the Content!"*. A user who has both can copy normally.

**Delete.** Deleting never erases a record — it marks it deleted, and a deleted record is then hidden everywhere in the software. Who sees the delete button differs by screen:

- **Super Admin only:** Store, Regional Manager, Area, Collector, Verified By, Department, Designation, Control Code, Type, Company, Category, Capacity, Complaint Type, Technician, Series, Bank, Installment Document, Installment Store.
- **Super Admin *and* the Edit right:** Item, Customer, Customer Booking, Employee, Black List.
- **No delete button at all:** Account Code, Franchise Item.

**How much a list loads.** Most Files lists load everything in one go, up to a limit: 5000 (Department, Designation), 1000 (most others), 100 (Store, Technician, Black List, Installment Store), 10,000 (Control Code, Franchise Item). Item, Customer and Customer Booking are different — they are paged on the server (100, 100 and 200 rows a page), so their search and chips are applied by the server, not to a loaded page.

**The maintenance screens all work the same way.** Most Files screens are simple lists:
- **Add New** opens a small window. The **Code** is filled with the next free number, and cannot be changed once saved.
- The form tells you straight away whether a code is free.
- **Enter** saves; **Close** leaves without saving.
- A **Status** toggle sets the record Active or In-Active. Making a record In-Active is the normal way to stop using it — old records keep their history.
- The list has **All / Active / In-Active** chips with counts, a refresh button, a search box and a total at the bottom.

**Branch and financial year filter.** Transaction screens show a branch chip and a year chip at the top. Click either one (or the **Filters** button) to change them. The year chip turns **red** when you are looking at a year that is not the current financial year.

**Previous financial year.** Normal users cannot add or edit transactions in a previous financial year. Only **Admin** and **Super Admin** can.

**Posted documents.** When a transaction has been posted (from the Document Posting utility), it shows **DOCUMENT IS POSTED** and the Save button disappears. A posted document cannot be changed.

**Change history.** Admin and Super Admin see a history (clock) icon on records that have been changed. It shows what was changed, from what value, to what value, and by whom.

**Unsaved changes.** If you try to leave a transaction screen with unsaved work, the system asks *"You have unsaved changes!!! Are you sure you want to leave?"*.

**Dropdown search.** Most dropdowns have a search box at the top — type part of the name to narrow the list.

**Codes.** Most maintenance screens fill the code in for you: the highest code already used **plus one**, padded to a fixed length — three digits on most screens, two on Store, Area and Installment Document. The code is read-only once saved, and deleted records keep their codes, so a deleted code is never offered again. Account Code and Franchise Item are the exceptions: their codes are typed by hand.
