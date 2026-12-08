# Check: 02-customer-maintenance (Customer Maintenance, prod MCode 01-013-000)

Path keys:
- FE = `D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app`; BE = `D:/ERP/STM ERP/STM_ERP_BACKEND`
- LIST = `FE views/files/customer-maintenance/customer-maintenance.component` (.ts / .html)
- POP = `FE views/files/customer-maintenance/add-edit-customer-popup/add-edit-customer-popup.component` (.ts / .html)
- CTRL = `BE ERP/Controllers/Files/Basic/CustomerController.cs`; REPO = `BE ERP.Repository/Repository/Customer/CustomerRepo.cs`
- DOCCTRL = `BE ERP/Controllers/Files/Basic/InstallmentCustomerRequiredDocController.cs`; DOCREPO = `BE ERP.Repository/Repository/InstallmentStore/InstallmentCustomerRequiredDoc/InstallmentCustomerRequiredDocRepo.cs`
- HR = `BE ERP.Repository/Repository/Header/HeaderRepo.cs`; LR = `BE ERP.Repository/Repository/Ledger/LedgerRepo.cs`; RS = `BE ERP.Service/Services/Report/ReportService.cs`
- TC = `FE shared/config/transaction-checks.config.ts`; GS = `FE views/utilities/global-settings/global-settings.component.html`
- ISALE = `FE views/transactions/item-sale/branch-item-sale/br-separate-installment-sale/br-separate-installment-sale-popup/br-separate-installment-sale-popup.component.ts`
- SQL helpers in this folder (read-only, stm_prod): `b02-menu.sql`, `b02-menu2.sql`, `b02-data.sql`, `b02-data2.sql`, `b02-docs.sql`

Key facts found in code that the doc does not reflect:
- The form is **not** two tabs any more. It is one scrolling page with sections Identity / Contact / Account Setup / Guarantor / Vehicle / Notes, plus a separate Documents pane (POP.ts:277-295; POP.html:26-47, 50, 449).
- `checkCodeAvailability` (POP.ts:551-589) is not bound anywhere in POP.html (grep: only defined in .ts). So *The Customer Code Already Exist!!* is never shown. The only duplicate-code message is the backend one, which the Insert controller sends as `ex.Message + " - " + InnerException?.Message` = *Code Already Exist! -* (REPO:154-157; CTRL:151-158).
- `SMSStatus` is read nowhere. A whole-solution grep (`smsstatus`, case-insensitive, BE *.cs/*.sql/*.json, FE *.ts/*.html) finds only CustomerRepo.cs:238 (update + change log), CustomerVM.cs:46, Customer.cs:64 and the customer form. SMSService / SMSTemplateRepo never touch Customers.
- There is **no Group maintenance screen**. GroupController has only `GetList` (`BE ERP/Controllers/Files/GroupController.cs:40`), and no FE route contains "group" except control-group (files-routing.ts:103). Prod Groups: 001 A, 002 B, 003 C, 004 D, 005 DD, 006 "006 DOCTOR SB." (b02-menu2.sql).
- Installment Sale (I-) finds the customer through the **chart-of-accounts** row (Masters), Active only: ISALE:1259 (`accountCodeIncludeL1 = '14'`), ISALE:1269 (`status = ACTIVE`) → `MasterRepo.cs:165`. The Customer status does not matter there. REPO:262-271 never changes the account status, and prod has 252 customers whose status differs from their account (b02-data.sql).
- Defaults: no `TRANSACTION_CHECKS` row in prod (b02-data.sql: 0 rows), so the code defaults apply: Collector 013, Verified By 001, Group 001, SMS Y (TC:312-315). They can be changed in Global Settings → *Files Settings* (GS:52, 3697): *Customer — Collector* (3741), *— Verified By* (3753), *— Group* (3765), *— SMS* (3777). Selects are disabled unless Admin/Super Admin (GS:3746 etc.), and the save bar is shown to Admin/Super Admin only (GS:3704). Records: 013 = `013= NEW ACCOUNTS`, 001 = `001= NEW ACCOUNT` (b02-data.sql).
- Reports read the customer's **current** links. HR:4233-4237 filters InstallmentRecovery_FromInstallmentTable on `customer.CollectorCode / AreaCode / Area.RegionalManagerCode / VerificationCode / GroupCode`, and LR:2627-2629 does the same in the Collector Collection Report. The doc says nothing that conflicts with this. But it never warns the user, and its Collector/Area/Verified By rows invite casual changes. A note is added (fix 23).

## 1. Statement audit

| # | Sentence (short) | Result | Evidence | Note |
|---|---|---|---|---|
| 1 | L14 "installment customer is registered: personal details, guarantor, who will collect, who verified, which documents" | OK | POP.html:53-440, 449-567 | |
| 2 | L16 "When saved, the system also opens an account … under the installment control" | OK | REPO:171-186; `BE ERP.Common/Enum/Enum.cs:343` (`INSTALLMENT_CONTROL_LEDGER = "300"`) | |
| 3 | L16 "That account is what Installment Sale, CRV and recovery reports work with" | OK | ISALE:1259-1269; LR:2620-2626 (CRV ledgers joined on customer code) | |
| 4 | L18 "Customer codes on this screen start with 14" | OK | REPO:73,116; Enum.cs:823 (`Installment = "14"`) | |
| 5 | L22 "Branch staff who book installment customers, and the office staff…" | UNPROVEN | LIST.ts:128-132 (View right only); LIST.html:10,188,193 | Business role. Code gates on rights. |
| 6 | L26 "Keep ready: CNIC, phone, guarantor, papers" | OK (advice) | POP.ts:424-425 | |
| 7 | L28 "Areas, Collectors, Verified By and Groups must already exist in their own maintenance screens" | WRONG | GroupController.cs:40 (GetList only); files-routing.ts (no group screen) | Groups have no screen. |
| 8 | L36 Add New "(Add right needed)" | OK | LIST.html:10 | |
| 9 | L37 Filters changes branch; chip shows branch | OK | LIST.html:17-30; LIST.ts:224-247 | |
| 10 | L38 chips filter and show counts | OK | LIST.html:33-55; LIST.ts:313-318, 525-556 | The counts come from REPO:282-289, which does **not** filter on code 14. Prod has 11 non-14 customers (b02-data.sql). Informational. |
| 11 | L39 funnel "Shows filter boxes under Code, Name, CNIC and Phone" | OVER-GENERAL | LIST.ts:341-369; LIST.html:101-127,132 | The boxes only narrow the page already loaded (client-side). |
| 12 | L40 Refresh "Reloads the list and counts" | OK | LIST.html:77-80; LIST.ts:559-562 | |
| 13 | L41 Search "code, name, phone number and CNIC as you type" | OVER-GENERAL | REPO:88-94 (also `MobileNumber`); LIST.ts:609-618 | Mobile also searched. |
| 14 | L43 Columns | OK | LIST.html:140-156 | |
| 15 | L45 "paged on the server, 100 at a time" | OK | LIST.ts:82; REPO:97-103 | |
| 16 | L45 "branch, status chip and search box applied by the server" | OK | LIST.ts:483-485; REPO:71-95 | |
| 17 | L45 "Delete needs Edit right and Super Admin" | OK | LIST.html:192-193 | |
| 18 | L47 Actions View/Edit/Delete | OK | LIST.html:184-197 | Missed: they open a new tab, see §3. |
| 19 | L51 "two tabs: Basic Info and Documents Info" | WRONG | POP.ts:277-295; POP.html:26-47,53,138,202,317,395,426,449 | Sections plus Documents pane. |
| 20 | L57 Select Branch fixed, cannot be typed | OK | POP.html:62; POP.ts:474-488 | |
| 21 | L58 Code "next free number … A green tick means the code is free" | WRONG | REPO:113-149 (max + 1, gaps not filled); POP.ts:521-536; POP.html:80-82 | The tick only means a code was filled in. No availability check runs (checkCodeAvailability is unbound). |
| 22 | L59 Name required, max 40 | OK | POP.ts:422 | |
| 23 | L60 Father Name max 40 | OK | POP.ts:423 | |
| 24 | L61 Phone required, complete | OK | POP.ts:425,1073-1079 | |
| 25 | L62 Mobile "No" (no note) | OVER-GENERAL | POP.ts:426; POP.html:160 | If typed, it must be complete (*Invalid Mobile #*). |
| 26 | L63 CNIC required, complete | OK | POP.ts:424 | |
| 27 | L64 Address max 100 | OK | POP.ts:427 | |
| 28 | L65 Email valid | OK | POP.ts:428 | Turned to capitals (POP.html:169). |
| 29 | L66 Profession max 40 | OK | POP.ts:430 | |
| 30 | L67 Area "Used later to group recovery by area manager" | OVER-GENERAL | HR:4234; Menu 03-011-005 *Manager Perform Summary* Status 5 (b02-menu.sql) | Live screens filter by it (Installment Recovery). The grouping report is deleted from the menu. |
| 31 | L68 Mode "how this customer is expected to pay" | UNPROVEN | POP.html:225-229 | Meaning from labels. The rest of the row (record only) is OK: whole-solution grep `\.Mode\b`, `"Mode"`, FE `.mode` / `'mode'` shows only change log REPO:220 and the preview card POP.ts:392-395 / POP.html:628. |
| 32 | L69 Type "Normal, Margin or Risk. Also a record only." | OK | grep `Type` on Customer: only REPO:219 and POP.ts:397-400 (preview badge) | |
| 33 | L70 Permanent Address "with its own phone and mobile fields" | WRONG | POP.html:188-197; `Customer.cs` (no permanent phone/mobile column) | |
| 34 | L71 Collector "Starts at code 013" | OVER-GENERAL | POP.ts:434,456-458; TC:312; GS:3741-3746; b02-data.sql | Default is a setting. 013 = "013= NEW ACCOUNTS", a holding record. Also filled when editing an old customer with no collector (563 live, b02-data2.sql). |
| 35 | L71 "This is who collects the installments" | UNPROVEN | — | Business meaning (013 is not a person). |
| 36 | L72 Employee "The salesman linked to this customer" | UNPROVEN | POP.ts:962-974 (branch employees); HR:4618 → Installment Ledger *C/O* (installment-ledger.component.html:390-397) | Only use: C/O name on the Installment Ledger. |
| 37 | L76 guarantor fields; "None are forced by the system" | OK | POP.ts:437-443 | Labels differ, §2. |
| 38 | L76 "but the business normally requires them" | UNPROVEN | — | Policy. It is already a POC. |
| 39 | L78 Engine/Chassis/Reg max 25, vehicle | OK | POP.ts:444-446; POP.html:396 "Vehicle (optional)" | |
| 40 | L84 Verified By "Starts at code 001" | OVER-GENERAL | POP.ts:447,459-461; TC:313; GS:3753; b02-data.sql | Setting. 001 = "001= NEW ACCOUNT". 285 live customers have none (b02-data2.sql). |
| 41 | L84 "Who verified this customer" | UNPROVEN | — | Business meaning. |
| 42 | L85 SMS "whether this customer gets SMS messages" | WRONG | grep `smsstatus` (see key facts) | Nothing reads it. |
| 43 | L86 "The form starts with group 001" | OVER-GENERAL | POP.ts:449,465-467; TC:314; GS:3765 | Setting. |
| 44 | L86 group filter list (IRR, Recovery Console, Customer Search, All Customer Search, CCR) | WRONG | HR:1060,4237,4420/4454,4758,4831; LR:2629; RS:1508-1511,1612-1615; filter controls: installment-recovery-report.html:218, collector-collection-report.html:116, collector-performance-summary.html:215, verify-by-performance-summary.html:186, customer-search.component.html:225, customer-search-popup.component.html:162 (opened from add-edit-cash-receipt-voucher-popup.component.ts); installment-console.component.html:137-154 **commented out** | The Console has no visible Group filter, and "All Customer Search" is not a screen. The doc misses Collector Perf Summary and Verify By Perf Summary. (Manager Perform Summary also has the filter, but its menu is deleted.) |
| 45 | L87 Remarks max 250 | OK | POP.ts:450 | |
| 46 | L88 Active toggle only editing; off = In-Active | OK | POP.html:576-577; POP.ts:603-614 | Label is *Active Customer*. |
| 47 | L92 "A list of the installment documents set up in the system, each with a Document Required tick box" | WRONG | POP.html:479-485 (NEW: message only), 492-563; POP.ts:754-765 (EDIT: only saved rows), 776-814 (Load New) | |
| 48 | L94 "Tick the documents this customer has to provide" | OVER-GENERAL | POP.html:493,508 | Edit only. On a new customer the defaults are attached automatically (POP.ts:648-651, 670-687, 780-797). |
| 49 | L95 upload lock; hover explains | OK | POP.html:507-510 | Tooltip text, §2. |
| 50 | L96 view (images) / download | OK | POP.html:532-543 | |
| 51 | L97 "A history icon shows what changed on each document row" | OVER-GENERAL | POP.html:545-550 | Admin/Super Admin only, and only on rows with changes. |
| 52 | L101 Save / Alt+S; customer then documents | OK | POP.ts:74-78, 616-667 | |
| 53 | L102 Return goes back to list | OK | POP.ts:257-264 | Alt+R also (POP.ts:69-72). |
| 54 | L103 History for Admin and Super Admin | OK | POP.html:579-582 | Only once changes exist. |
| 55 | L109 *Mandatory Fields Required!* = "required field empty or half-filled" | OVER-GENERAL | POP.ts:596-600, 416-453 | Also too-long text, bad email, half-typed optional numbers. |
| 56 | L110 *The Customer Code Already Exist!!* | WRONG | POP.ts:551-589 unbound (grep POP.html) | Never shown. |
| 57 | L110 "Let the system give the next code instead of forcing one" | WRONG | POP.html:80 (readonly) | The user cannot force a code. The real cause is another account with the same code saved in the branch after the form opened (REPO:106-111,154-157). |
| 58 | L111 LIMITE "the code range has to be extended" | UNPROVEN | REPO:139-142 (hard limit 14-99-999) | No range setting exists. Meaning part OK. Prod max middle part = 36 (b02-data.sql). |
| 59 | L112 *New Customer Added Successfully!* | OK | POP.ts:654,695; REPO:171-186 | |
| 60 | L116 code calculation | OK | REPO:113-149 | Source is the branch's chart of accounts (incl. deleted customers' accounts). The first code is 14-01-001. Gaps are never filled. Wording improved in fix 27. |
| 61 | L118 account same code+name, branch, installment control, current FY | OK | REPO:173-183 | |
| 62 | L120 rename writes the new name onto the account | OK | REPO:262-271 | |
| 63 | L120 account status not changed | OK | REPO:262-271 | |
| 64 | L125 FAQ "so two branches or two users never create the same code" | WRONG | REPO:106-111 (unique per branch); b02-data2.sql: 15,475 codes used in more than one branch | Two users at once → *Code Already Exist! -*. |
| 65 | L128 FAQ name change recorded in change history | OK | REPO:210,248-258 | |
| 66 | L131 FAQ "check same branch and that they are Active" | WRONG | ISALE:1259,1269; MasterRepo.cs:165; REPO:262-271 | The sale screen checks the **account** status, not the customer status. |
| 67 | L134 "Removing the tick would leave the uploaded file with nothing to attach to" | UNPROVEN | DOCREPO:145-154 | Invented reason. Code: an unticked row is set Deleted, and that row is what holds the file link. |
| 68 | L138 Related "Area, Collector, Verified By, Installment Group, Installment Document Maintenance" | WRONG | b02-menu2.sql | No Group screen. Names, §2. |
| 69 | L139 Installment Sale (I-) | OK | Menu 02-021-008 | |
| 70 | L140 CRV "where installments are received" | OK | LR:2620 (CRV in collector collection) | |
| 71 | L141 Installment Recovery Report, Installment Ledger | OK (fact) | Menu 03-011-004/002 | Name, §2. |
| 72 | POC L145 Mode/Type "stored but never acted on" | OK | greps in #31/#32 | |
| 73 | POC L146 "Group — the software only filters on it" | OK | grep GroupCode (BE): only filters plus CustomerRepo writes | |
| 74 | POC L147 "the software does not force" guarantor | OK | POP.ts:437-443 | |

Totals: **OK 44, WRONG 12** (#7, 19, 21, 33, 42, 44, 47, 56, 57, 64, 66, 68), **OVER-GENERAL 10** (#11, 13, 25, 30, 34, 40, 43, 48, 51, 55), **UNPROVEN 8** (#5, 31, 35, 36, 38, 41, 58, 67).

Greps run (whole solution, BE *.cs/*.sql/*.json excl. Migrations/obj; FE *.ts/*.html): `\.Mode\b`, `"Mode"`, `[cC]ustomer\??\.Type`, FE `.mode` / `'Risk'` / `=== 'M'`; `smsstatus` -i; `GroupCode`; FE `groupCode|RECOVERY_GROUP|recoveryGroup`; `Customer\??\.EmployeeCode`; `DocumentUrl`; `checkCodeAvailability` in POP.html.

## 2. Exact strings

| Item | Doc | Code / Menu / Data | Result |
|---|---|---|---|
| `screen` | Customer Maintenance | Menu 01-013-000 `Customer Maintenance` | OK |
| `area` | Files | 01-013-000 under 01-000-000 Files | OK |
| `route` | /files/customer-maintenance (+ add/edit) | Menu State `files/customer-maintenance`; files-routing.ts:165,170,175 | OK (UR drops the parenthesis, parity) |
| `mcode` | TBD … | `01-013-000` (only live row) | MISMATCH |
| Tabs *Basic Info*, *Documents Info* | | not in code; sections *Identity*, *Contact*, *Account Setup* (chip *Account*), *Guarantor*, *Vehicle (optional)*, *Notes*; chip *Documents*; pane *Required Documents* | MISMATCH |
| Guarantor labels "Guarantor Name / Father Name / Profession / CNIC / Address / Phone / Mobile" | | *Guranter Name*, *Guranter Father Name*, *Guranter Profession*, *CNIC #*, *Phone #*, *Mobile #*, *Address* (POP.html:323-383) | MISMATCH |
| *Chassis #* | | *Chasis #* (POP.html:408) | MISMATCH |
| SMS "Yes or No" | | options *YES* / *NO* (POP.html:297-298) | MISMATCH |
| "Active toggle" | | *Active Customer* (POP.html:577) | MISMATCH |
| "**Document Required** tick box" | | no such label in the card list. Tooltip *Mark as required* (POP.html:509); the `Cols` header (POP.ts:203) is not rendered | MISMATCH |
| *Code Already Exist!* | | shown as *Code Already Exist! -* (REPO:156 + CTRL:158) | MISMATCH |
| *Mandatory Fields Required!*, *LIMITE EXCEED!*, *New Customer Added Successfully!* | | POP.ts:599; REPO:141 via CTRL:109 (message only); POP.ts:654 | OK |
| Tooltip "Hovering … explains" | | *The document has already been uploaded, so unfortunately, it cannot be unchecked or reverted to a previous state at this point.* (POP.html:509) | OK (to quote) |
| Field labels Select Branch, Customer Code, Customer Name, Father Name, Phone #, Mobile #, CNIC #, Address, Email, Profession, Area, Mode (Self/Bank/Collector), Type (Normal/Margin/Risk), Permanent Address, Collector, Employee, Verified By, SMS, Group, Remarks, Engine #, Reg # | | POP.html | OK |
| Columns, *Add New*, *Filters*, chips *All / Active / In-Active* | | LIST.html | OK |
| "Installment Recovery Report" (L86, L141) | | Menu 03-011-004 `Installment Recovery` | MISMATCH |
| "Installment Recovery Console" | | Menu 04-007-000 `Installment Console` | MISMATCH |
| "All Customer Search" | | no such menu. `Customer Search` 04-010-000 is the screen; the other one is a popup on Cash Receipt Voucher | MISMATCH |
| "Installment Group" | | no menu / no screen | MISMATCH |
| "Installment Document Maintenance" | | Menu 01-012-015 `Lease Document Mainten` | MISMATCH |
| Related "Area, Collector, Verified By" | | `Area Manager Maintenance` 01-012-012, `Collector Maintenance` 01-012-008, `Verified By Maintenance` 01-012-013 | MISMATCH |
| Customer Search, Collector Collection Report, Installment Sale (I-), Cash Receipt Voucher, Installment Ledger | | Menu 04-010-000, 03-011-006, 02-021-008, 02-018-001, 03-011-002 | OK |

String mismatches: **14**.

## 3. Missed behaviour

1. Add New, View and Edit open the form in a **new browser tab**. View is read-only with no Save button (LIST.ts:249-287; POP.html:589; POP.ts:592-595).
2. Delete: confirm *You want to delete this Customer* + **Confirm**, then toast *Customer (code) Deleted Successfully!* (LIST.ts:577-606). The account in the chart of accounts is left as it was, and the code is never given out again (REPO:113-121 and 106-111 read Masters; REPO:262-271).
3. Column filter boxes are client-side over the loaded page (LIST.ts:341-369).
4. Search includes the mobile number (REPO:93).
5. Chip counts include every customer of the branch, not only 14- codes (REPO:284-289). 11 such rows in prod. Informational only, no fix.
6. *Access Denied* (LIST.ts:122-132); *You are Not Allowed to Copy the Content!*, also right-click blocked when the Print **or** the Excel right is missing (LIST.ts:37-51).
7. Section layout and chips. Most text boxes, Email included, turn input into capitals (POP.html:93,105,118,169,181,193,326,337,348,386,434).
8. Mobile # and the guarantor CNIC/Phone/Mobile must be complete if typed (POP.ts:426,440-443; POP.html:160,360,369,378).
9. Collector, Verified By, Group and SMS defaults come from Global Settings → Files Settings (Admin/Super Admin). Collector and Verified By are also filled in when editing an old customer that has none (POP.ts:434,447-449).
10. Collector and Verified By lists show Active records only (CollectorRepo.cs:23-26; VerificationRepo.cs:30-32).
11. Employee: branch employees, *Clear* option, shown as C/O on the Installment Ledger (POP.html:266-271; HR:4618).
12. **Current-link rule**: changing Area/Collector/Verified By/Group moves all of that customer's past recovery in reports (HR:4233-4237; LR:2627-2629). The old value lives only in the change log (REPO:213,222,237,239).
13. Documents pane:
    - On a new customer: the message *Please save the Customer first. You will be able to set Required Documents only after the Customer has been Saved.* (POP.html:479-485), and the Required-flagged types are attached on save (POP.ts:648-651,689-697,780-797). Today 6 active types are flagged: 01, 02, 03, 06, 14, 19 (b02-menu2.sql).
    - On Edit: *Load New* (POP.html:470-475).
    - Unticking removes the row (DOCREPO:145-154). Unticking all gives *No data found to update.* (DOCCTRL:194-197).
    - Status words *Uploaded / Pending upload / Not required*, and the *x / y uploaded* counter (POP.html:466-468,519-527).
    - Files are uploaded from Installment Sale / Installment Ledger (installment-document-upload-popup, installment-document-view-popup).
14. Alt + R = Return (POP.ts:69-72).
15. Toast *Customer (code) Updated Successfully!* (POP.ts:629,716).
16. In-Active customer still appears in Installment Sale if the account is Active (ISALE:1269; REPO:262-271).
17. Reviewer-level: 77 live 14- customers have no account (b02-data.sql). For them REPO:264-265 hits a null, so the edit is saved but an error is shown.
18. Reviewer-level: 133 of 3,007 customers created in the last 90 days have no required-document rows at all (b02-docs.sql). The auto-attach depends on the document list loaded by a separate async call (POP.ts:185-194 vs 731-765, 780-784).
19. Reviewer-level: Installment Console sends `RECOVERY_GROUP` (installment-console.component.ts:1300) although its Group filter is commented out, so a group picked on another report in the same session still filters it.
20. Header pill *N to fill*, Live Preview card and Completion % (POP.html:19-23, 598-656). Optional, no fix.

## 4. Points to confirm

| Doc item | Answer | Doc change |
|---|---|---|
| Mode / Type meaning | Code confirms they are only stored (#31/#32). Meaning is business. Prod: 70,023 customers have both blank (b02-data.sql). | leave |
| Group: what each stands for | **Partly answerable.** Groups are A, B, C, D, DD and "006 DOCTOR SB.", and no screen maintains them (GroupController.cs:40; b02-menu2.sql). Meaning is business. | Reword (fix 36) |
| Guarantor compulsory by policy | Not answerable from code. | leave |
| "Installment Customers" naming | Not answerable from code (Menu name is `Customer Maintenance`). | leave |

Answered from code: **1 (partial)**. New reviewer points to add: SMS unused, 77 customers without account, docs auto-attach gaps, Console hidden group (fix 36).

## 5. English-Urdu parity

| # | Mismatch | Urdu line |
|---|---|---|
| P1 | Front-matter route drops the add/edit part | ur:4 `route: /files/customer-maintenance` |
| P2 | Search drops "as you type" | ur:39 `| Search | Code، نام، فون اور شناختی کارڈ میں تلاش کرتا ہے۔ |` |
| P3 | Action line drops the icon names | ur:45 `Action میں View، Edit، اور Super Admin کے لیے Delete ہوتا ہے۔` |
| P4 | Customer Code drops "in the shape 00-00-000" | ur:56 |
| P5 | Area: "recovery report is made area-wise" vs EN "by area manager" | ur:65 `آگے وصولی کی رپورٹ ایریا کے حساب سے بنتی ہے۔` |
| P6 | Permanent Address drops "Maximum 100 characters" | ur:68 `ساتھ اپنا فون اور موبائل بھی۔` |
| P7 | SMS drops "Yes or No" | ur:83 |
| P8 | Group **adds** "A، B، C، D، DD وغیرہ" and "001 یعنی A" (not in EN) | ur:84 |
| P9 | Drops "Hovering over it explains this." | ur:93 |
| P10 | Drops the history-icon bullet (EN L97) | after ur:94 |
| P11 | Drops "/ *Code Already Exist!*" | ur:107 |
| P12 | Account paragraph drops "for the current financial year" | ur:115 |
| P13 | Related screens drops "— the lists this screen uses" | ur:135 |

Software terms are in English and the Urdu is spoken style. POC is absent in Urdu, as in reference ur/22, so it is not counted. **Parity mismatches: 13.** Every one of them is closed by the paired fixes below.

## 6. Safety
No secrets, tokens, connection strings or code paths in either guide file. Clean.

## 7. VERDICT: FAIL

FIX LIST (EN line numbers from en/02, UR from ur/02; apply both halves of each item)

1. en:5 `mcode: TBD — take from the Menu table in production` → `mcode: 01-013-000`. ur:4 `route: /files/customer-maintenance` → `route: /files/customer-maintenance (add/edit opens at /files/add-customer and /files/edit-customer)`; ur:5 `mcode: TBD` → `mcode: 01-013-000`. (b02-menu.sql; files-routing.ts:165-175)
2. en:22 `Branch staff who book installment customers, and the office staff who check their documents and verification.` → `Anyone given the View right on this screen. Adding needs the Insert right, editing needs the Edit right, and Delete is shown only to a **Super Admin** who also has the Edit right.` ur:22 `برانچ کا وہ عملہ جو قسطوں کے گاہک بناتا ہے، اور دفتر کے وہ لوگ جو کاغذ اور تصدیق دیکھتے ہیں۔` → `جس کو اِس اسکرین کا View کا حق ملا ہو۔ نیا گاہک بنانے کے لیے Insert کا حق اور Edit کے لیے Edit کا حق چاہیے، اور Delete صرف اُس **Super Admin** کو دکھتا ہے جس کے پاس Edit کا حق بھی ہو۔` (LIST.ts:128-132; LIST.html:10,188,193)
3. en:28 `Areas, Collectors, Verified By and Groups must already exist in their own maintenance screens.` → `Area managers, Collectors and Verified By records must already exist in their own maintenance screens. Groups have no maintenance screen; the form offers the groups that already exist (A, B, C, D, DD and 006 DOCTOR SB.).` ur:28 `Area، Collector، Verified By اور Group پہلے سے اپنی اپنی اسکرین میں بنے ہونے چاہئیں۔` → `Area Manager، Collector اور Verified By کے ریکارڈ پہلے سے اپنی اپنی اسکرین میں بنے ہونے چاہئیں۔ Group کی کوئی اسکرین نہیں؛ فارم میں وہی گروپ آتے ہیں جو پہلے سے موجود ہیں (A، B، C، D، DD اور 006 DOCTOR SB.)۔` (GroupController.cs:40; b02-menu2.sql)
4. en:39 `| Filter (funnel icon) | Shows filter boxes under the Code, Name, CNIC and Phone columns. |` → `| Filter (funnel icon) | Shows filter boxes under the Code, Name, CNIC and Phone columns. These boxes only narrow the 100 customers already loaded on the page; they do not search the whole list. |` ur:37 `| Filter (قمع کا نشان) | Code، Name، CNIC اور Phone کے نیچے فلٹر باکس کھولتا ہے۔ |` → `| Filter (قمع کا نشان) | Code، Name، CNIC اور Phone کے نیچے فلٹر باکس کھولتا ہے۔ یہ خانے صرف صفحے پر لوڈ ہوئے 100 گاہکوں میں سے چھانٹتے ہیں؛ پوری لسٹ میں نہیں ڈھونڈتے۔ |` (LIST.ts:341-369)
5. en:41 `| Search box | Searches code, name, phone number and CNIC as you type. |` → `| Search box | Searches code, name, phone number, mobile number and CNIC as you type. |` ur:39 `| Search | Code، نام، فون اور شناختی کارڈ میں تلاش کرتا ہے۔ |` → `| Search | لکھتے ہی Code، نام، فون، موبائل اور شناختی کارڈ میں تلاش کرتا ہے۔ |` (REPO:88-94; LIST.ts:609-618)
6. en:47 `**Actions:** View (eye), Edit (pencil), and Delete (bin) for a Super Admin only.` → `**Actions:** View (eye), Edit (pencil), and Delete (bin) for a Super Admin only. View, Edit and Add New open the customer form in a new browser tab; View is read-only and has no Save button. Delete asks *You want to delete this Customer* and needs **Confirm**. It removes only the customer: their account in the chart of accounts stays, and the code is not given out again.` ur:45 `Action میں View، Edit، اور Super Admin کے لیے Delete ہوتا ہے۔` → `Action میں View (آنکھ)، Edit (پنسل)، اور صرف Super Admin کے لیے Delete (کوڑے دان) ہوتا ہے۔ View، Edit اور Add New گاہک کا فارم نئے browser tab میں کھولتے ہیں؛ View میں صرف دیکھ سکتے ہیں، Save کا بٹن نہیں ہوتا۔ Delete پوچھتا ہے *You want to delete this Customer* اور **Confirm** مانگتا ہے۔ اِس سے صرف گاہک ہٹتا ہے: chart of accounts میں اُس کا Account ویسا ہی رہتا ہے، اور وہ کوڈ دوبارہ نہیں ملتا۔` (LIST.ts:249-287,577-606; POP.html:589; REPO:106-121,262-271)
7. en:51 `The form has two tabs: **Basic Info** and **Documents Info**.` → `The form is one scrolling page with the sections **Identity**, **Contact**, **Account Setup** (its chip says Account), **Guarantor**, **Vehicle** and **Notes**. The chips at the top jump to a section; the **Documents** chip opens the documents pane. Most text boxes, Email too, turn what you type into capital letters.` ur:49 `فارم کے دو حصے (ٹیب) ہیں: **Basic Info** اور **Documents Info**۔` → `فارم ایک ہی لمبا صفحہ ہے جس کے حصے یہ ہیں: **Identity**، **Contact**، **Account Setup** (chip پر Account لکھا ہے)، **Guarantor**، **Vehicle** اور **Notes**۔ اوپر والے chips سے کسی بھی حصے پر جا سکتے ہیں؛ **Documents** والا chip کاغذوں کا الگ پینل کھولتا ہے۔ زیادہ تر خانوں میں جو لکھیں وہ خود بڑے حروف (capital) میں بدل جاتا ہے، Email بھی۔` (POP.ts:277-295; POP.html:26-47,93-434)
8. Headings. en:53 `### Basic Info — customer` → `### Identity, Contact and Account Setup`; en:74 `### Basic Info — guarantor and vehicle` → `### Guarantor and Vehicle`; en:80 `### Basic Info — other` → `### Account Setup — the rest, and Notes`; en:90 `### Documents Info tab` → `### Documents`. ur:51 `### Basic Info — گاہک کی تفصیل` → `### Identity، Contact اور Account Setup`; ur:72 `### Basic Info — ضامن اور گاڑی` → `### Guarantor اور Vehicle`; ur:78 `### Basic Info — باقی` → `### Account Setup کا باقی حصہ، اور Notes`; ur:88 `### Documents Info والا ٹیب` → `### Documents`. (POP.html:54,139,203,318,396,427,460)
9. en:58 `| Customer Code | Yes | Filled by the system — the next free number for that branch, in the shape `00-00-000`. It cannot be typed. A green tick means the code is free. |` → `| Customer Code | Yes | Filled by the system when the form opens — the number after the highest one already used in that branch, in the shape `00-00-000`. It cannot be typed. A green tick means a code was filled in; a red mark means none could be given. |` ur:56 `| Customer Code | ہاں | سسٹم خود ڈالتا ہے — اُس برانچ کا اگلا خالی نمبر۔ ہاتھ سے نہیں لکھا جا سکتا۔ سبز نشان کا مطلب کوڈ خالی ہے۔ |` → `| Customer Code | ہاں | فارم کھلتے ہی سسٹم خود ڈالتا ہے — اُس برانچ میں سب سے بڑے استعمال شدہ نمبر کے بعد والا، `00-00-000` کی شکل میں۔ ہاتھ سے نہیں لکھا جا سکتا۔ سبز نشان کا مطلب کوڈ آ گیا؛ سرخ نشان کا مطلب کوڈ نہیں مل سکا۔ |` (POP.ts:521-549,958-961; POP.html:80-82; REPO:113-149)
10. en:62 `| Mobile # | No | |` → `| Mobile # | No | If typed, it must be complete. |` ur:60 `| Mobile # | نہیں | |` → `| Mobile # | نہیں | اگر لکھیں تو پورا لکھیں۔ |` (POP.ts:426; POP.html:160)
11. en:67 `| Area | No | Used later to group recovery by area manager. |` → `| Area | No | The area manager. **Installment Recovery** can be filtered by it. |` ur:65 `| Area | نہیں | آگے وصولی کی رپورٹ ایریا کے حساب سے بنتی ہے۔ |` → `| Area | نہیں | ایریا مینیجر۔ **Installment Recovery** میں اِس کا فلٹر لگتا ہے۔ |` (HR:4234; Menu 03-011-005 Status 5)
12. en:68 `| Mode | No | Self, Bank or Collector — how this customer is expected to pay. It is kept as a record; no part of the software behaves differently because of it. |` → `| Mode | No | Self, Bank or Collector. It is only stored (and shown on the preview card); no part of the software behaves differently because of it. |` ur:66 `| Mode | نہیں | Self، Bank یا Collector — گاہک سے پیسے کیسے آئیں گے۔ یہ صرف ریکارڈ کے لیے ہے؛ سافٹ ویئر میں اِس سے کچھ نہیں بدلتا۔ |` → `| Mode | نہیں | Self، Bank یا Collector۔ یہ صرف محفوظ ہوتا ہے (اور preview card پر دکھتا ہے)؛ سافٹ ویئر میں اِس سے کچھ نہیں بدلتا۔ |` (POP.html:225-229,628; REPO:220)
13. en:70 `| Permanent Address | No | Maximum 100 characters, with its own phone and mobile fields. |` → `| Permanent Address | No | Maximum 100 characters. |` ur:68 `| Permanent Address | نہیں | ساتھ اپنا فون اور موبائل بھی۔ |` → `| Permanent Address | نہیں | 100 حروف تک۔ |` (POP.html:188-197; POP.ts:429)
14. en:71 `| Collector | Yes | Starts at code 013. This is who collects the installments. |` → `| Collector | Yes | Only Active collectors are listed. The form starts on the default set in Global Settings → Files Settings (*Customer — Collector*), today 013 "013= NEW ACCOUNTS", a holding record rather than a person. An old customer saved without a collector also gets this default when opened for editing. |` ur:69 `| Collector | ہاں | 013 پہلے سے آتا ہے۔ یہی بندہ قسطیں وصول کرے گا۔ |` → `| Collector | ہاں | صرف Active کلکٹر لسٹ میں آتے ہیں۔ فارم اُس default پر کھلتا ہے جو Global Settings → Files Settings (*Customer — Collector*) میں لگا ہے، آج کل 013 "013= NEW ACCOUNTS" — یہ کوئی بندہ نہیں بلکہ عارضی ریکارڈ ہے۔ جس پرانے گاہک کا کلکٹر نہیں لگا، اُسے Edit کے لیے کھولیں تو یہی default آ جاتا ہے۔ |` (POP.ts:434,456-458,888-906; CollectorRepo.cs:23-26; TC:312; GS:3741-3746; b02-data.sql)
15. en:72 `| Employee | No | The salesman linked to this customer. |` → `| Employee | No | An employee of this branch. The name appears as **C/O** on the Installment Ledger. The *Clear* option removes it. |` ur:70 `| Employee | نہیں | گاہک سے جڑا سیلزمین۔ |` → `| Employee | نہیں | اِسی برانچ کا کوئی ملازم۔ اُس کا نام Installment Ledger پر **C/O** میں آتا ہے۔ *Clear* سے ہٹایا جا سکتا ہے۔ |` (POP.ts:962-974; POP.html:266-271; HR:4618; installment-ledger.component.html:390-397)
16. en:76 `Guarantor Name, Guarantor Father Name, Guarantor Profession, Guarantor CNIC, Guarantor Address, Guarantor Phone and Mobile. None are forced by the system, but the business normally requires them.` → `The boxes are labelled *Guranter Name*, *Guranter Father Name*, *Guranter Profession*, *CNIC #*, *Phone #*, *Mobile #* and *Address*. None is required by the system. Name, father name and profession take up to 40 characters, the address up to 100. CNIC, phone and mobile, if typed, must be complete.` ur:74 `ضامن کا نام، والد کا نام، کام، شناختی کارڈ، پتہ، فون اور موبائل۔ سسٹم اِنہیں لازمی نہیں کرتا، مگر کمپنی کا اصول عام طور پر لازمی رکھتا ہے۔` → `خانوں کے نام یہ ہیں: *Guranter Name*، *Guranter Father Name*، *Guranter Profession*، *CNIC #*، *Phone #*، *Mobile #* اور *Address*۔ سسٹم اِن میں سے کوئی لازمی نہیں کرتا۔ نام، والد کا نام اور کام 40 حروف تک، پتہ 100 حروف تک۔ شناختی کارڈ، فون اور موبائل اگر لکھیں تو پورے لکھیں۔` (POP.html:323-389; POP.ts:437-443)
17. en:78 `Engine #, Chassis # and Reg # (maximum 25 characters each) are for cases where a vehicle is involved.` → `The **Vehicle** section is marked optional: *Engine #*, *Chasis #* and *Reg #*, maximum 25 characters each.` ur:76 `گاڑی کے لیے: Engine #، Chassis # اور Reg # (ہر ایک 25 حروف تک)۔` → `**Vehicle** والا حصہ optional ہے: *Engine #*، *Chasis #* اور *Reg #*، ہر ایک 25 حروف تک۔` (POP.html:396-421)
18. en:84 `| Verified By | Yes | Starts at code 001. Who verified this customer. |` → `| Verified By | Yes | Only Active records are listed. The form starts on the default set in Global Settings → Files Settings (*Customer — Verified By*), today 001 "001= NEW ACCOUNT", a holding record rather than a person. An old customer saved without one also gets this default when opened for editing. |` ur:82 `| Verified By | ہاں | 001 پہلے سے آتا ہے۔ کس نے گاہک کی تصدیق کی۔ |` → `| Verified By | ہاں | صرف Active ریکارڈ لسٹ میں آتے ہیں۔ فارم اُس default پر کھلتا ہے جو Global Settings → Files Settings (*Customer — Verified By*) میں لگا ہے، آج کل 001 "001= NEW ACCOUNT" — یہ کوئی بندہ نہیں بلکہ عارضی ریکارڈ ہے۔ جس پرانے گاہک کا یہ خانہ خالی ہے، اُسے Edit کے لیے کھولیں تو یہی default آ جاتا ہے۔ |` (POP.ts:447,459-461; VerificationRepo.cs:30-32; TC:313; GS:3753; b02-data.sql)
19. en:85 `| SMS | No | Yes or No — whether this customer gets SMS messages. |` → `| SMS | No | YES or NO. The form starts on the Global Settings default (*Customer — SMS*), today YES. The choice is only stored: no part of the software reads it, so it does not decide whether any SMS is sent. |` ur:83 `| SMS | نہیں | گاہک کو SMS جائیں گے یا نہیں۔ |` → `| SMS | نہیں | YES یا NO۔ فارم Global Settings والے default (*Customer — SMS*) پر کھلتا ہے، آج کل YES۔ یہ صرف محفوظ ہوتا ہے: سافٹ ویئر میں کہیں نہیں پڑھا جاتا، اِس لیے SMS جانے یا نہ جانے کا فیصلہ اِس سے نہیں ہوتا۔ |` (POP.html:296-299; POP.ts:448; TC:315; GS:3777; grep smsstatus)
20. en:86 `| Group | No | The form starts with group **001**. The group is a filter in the **Installment Recovery Report**, the **Installment Recovery Console**, **Customer Search**, **All Customer Search** and the **Collector Collection Report**. |` → `| Group | No | Shown as code and name, for example *001 \| A*. The groups are A, B, C, D, DD and 006 DOCTOR SB. The form starts on the Global Settings default (*Customer — Group*), today 001 (A). The group is a filter in **Installment Recovery**, **Collector Collection Report**, **Collector Perf Summary**, **Verify By Perf Summary**, **Customer Search**, and the customer search window on **Cash Receipt Voucher**. |` ur:84 (whole row) → `| Group | نہیں | کوڈ اور نام کے ساتھ دکھتا ہے، جیسے *001 \| A*۔ گروپ یہ ہیں: A، B، C، D، DD اور 006 DOCTOR SB.۔ فارم Global Settings والے default (*Customer — Group*) پر کھلتا ہے، آج کل 001 (A)۔ گروپ کا فلٹر **Installment Recovery**، **Collector Collection Report**، **Collector Perf Summary**، **Verify By Perf Summary**، **Customer Search** اور **Cash Receipt Voucher** کی گاہک تلاش والی کھڑکی میں لگتا ہے۔ |` (POP.html:309; POP.ts:449,465-467; TC:314; GS:3765; HR:4237,4758,4831; LR:2629; RS:1508-1511,1612-1615; filter controls listed in #44; installment-console.component.html:137-154 commented; b02-menu.sql, b02-menu2.sql)
21. en:88 `| Active toggle | — | Only when editing. Turning it off makes the customer In-Active. |` → `| Active Customer (toggle) | — | Only when editing. Turning it off makes the customer In-Active. The customer's account in the chart of accounts is not changed. |` ur:86 `| Active | — | صرف Edit میں۔ بند کرنے سے گاہک In-Active ہو جاتا ہے۔ |` → `| Active Customer (toggle) | — | صرف Edit میں۔ بند کرنے سے گاہک In-Active ہو جاتا ہے۔ chart of accounts میں اُس کا Account نہیں بدلتا۔ |` (POP.html:576-577; REPO:262-271)
22. (paired with 21) none.
23. Insert a new paragraph after en:88 (blank line before and after): `> **Note:** reports always use the customer's **current** Area, Collector, Verified By and Group. If you change one of them, all of this customer's recovery — old periods too — moves to the new value in those reports. The old value is kept only in the change history.` Insert after ur:86: `> **دھیان رہے:** رپورٹیں ہمیشہ گاہک کا **موجودہ** Area، Collector، Verified By اور Group لیتی ہیں۔ اِن میں سے کوئی بدلیں تو اُس گاہک کی ساری وصولی — پرانی تاریخوں والی بھی — اُن رپورٹوں میں نئے والے کے نیچے چلی جاتی ہے۔ پرانا اندراج صرف History میں رہتا ہے۔` (HR:4233-4237; LR:2627-2629; REPO:213,222,237,239)
24. en:92-97 (the paragraph `A list of the installment documents set up in the system, each with a **Document Required** tick box.` and the four bullets under it) → replace the whole block with:
    ```
    The **Documents** chip opens the **Required Documents** pane. The document types come from **Lease Document Mainten**.

    - **New customer:** the pane only says *Please save the Customer first. You will be able to set Required Documents only after the Customer has been Saved.* On Save, the active document types marked Required in Lease Document Mainten are attached to the customer automatically. Today these are CUSTOMER CNIC, GUARANTER CNIC, CUSTOMER CHEQUE, WARRANTY CARD, REQUIRMENT PAPER and ORIGINAL FORM. Open the customer again after the first save to check the list.
    - **Edit:** the pane lists the documents already required for this customer, each with a tick box. **Load New** adds the other document types (those marked Required in Lease Document Mainten come ticked). Tick the documents this customer has to provide. A document you untick is removed from the customer when you save.
    - Each row shows *Uploaded*, *Pending upload* or *Not required*, and the header shows how many of the required documents are uploaded. The files themselves are uploaded from Installment Sale and Installment Ledger, not from this screen.
    - Once a file has been uploaded for a document, its tick can no longer be removed. Hovering over it shows: *The document has already been uploaded, so unfortunately, it cannot be unchecked or reverted to a previous state at this point.*
    - Each uploaded file can be viewed (for images) or downloaded.
    - Admin and Super Admin see a history icon on a document row that has changes.
    ```
    ur:90-94 (the paragraph `یہاں اُن کاغذوں کی لسٹ ہوتی ہے …` and its three bullets) → replace with:
    ```
    **Documents** والا chip **Required Documents** کا پینل کھولتا ہے۔ کاغذوں کی قسمیں **Lease Document Mainten** سے آتی ہیں۔

    - **نیا گاہک:** پینل میں صرف یہ لکھا آتا ہے: *Please save the Customer first. You will be able to set Required Documents only after the Customer has been Saved.* Save کرنے پر Lease Document Mainten میں جن active کاغذوں پر Required لگا ہے، وہ خود گاہک کے ساتھ لگ جاتے ہیں۔ آج کل یہ ہیں: CUSTOMER CNIC، GUARANTER CNIC، CUSTOMER CHEQUE، WARRANTY CARD، REQUIRMENT PAPER اور ORIGINAL FORM۔ پہلی بار Save کے بعد گاہک دوبارہ کھول کر یہ لسٹ دیکھ لیں۔
    - **Edit:** پینل میں وہ کاغذ آتے ہیں جو اِس گاہک کے لیے پہلے سے لازمی ہیں، ہر ایک کے ساتھ نشان کا خانہ۔ **Load New** باقی قسمیں بھی لے آتا ہے (Lease Document Mainten میں جن پر Required لگا ہے وہ نشان کے ساتھ آتی ہیں)۔ جو کاغذ اِس گاہک سے لینے ہیں اُن پر نشان لگائیں۔ جس کاغذ کا نشان ہٹائیں، Save پر وہ گاہک سے ہٹ جاتا ہے۔
    - ہر لائن پر *Uploaded*، *Pending upload* یا *Not required* لکھا آتا ہے، اور اوپر گنتی آتی ہے کہ لازمی کاغذوں میں سے کتنے اپلوڈ ہو چکے۔ فائلیں اِس اسکرین سے نہیں بلکہ Installment Sale اور Installment Ledger سے اپلوڈ ہوتی ہیں۔
    - جس کاغذ کی فائل اپلوڈ ہو جائے، اُس کا نشان پھر ہٹ نہیں سکتا۔ اُس پر ماؤس لے جائیں تو یہ لکھا آتا ہے: *The document has already been uploaded, so unfortunately, it cannot be unchecked or reverted to a previous state at this point.*
    - اپلوڈ شدہ فائل کو دیکھا (تصویر ہو تو) یا ڈاؤن لوڈ کیا جا سکتا ہے۔
    - Admin اور Super Admin کو اُس لائن پر History کا نشان دکھتا ہے جس میں کوئی تبدیلی ہوئی ہو۔
    ```
    (POP.html:40-46,460-563; POP.ts:648-651,670-697,731-814; DOCREPO:145-154; b02-menu2.sql; b02-menu.sql 01-012-015; upload popups under br-installment-sale / br-separate-installment-sale / installment-ledger)
25. en:102 `- **Return** — goes back to the list.` → `- **Return** — or press **Alt + R**. Goes back to the list.`; en:103 `- **History** (clock icon) — change history for Admin and Super Admin.` → `- **History** (clock icon) — change history, shown to Admin and Super Admin once the customer has been changed at least once.` ur:99 `- **Return** — لسٹ پر واپس۔` → `- **Return** — یا **Alt + R**۔ لسٹ پر واپس۔`; ur:100 `- **History** — کیا کیا بدلا (Admin اور Super Admin کے لیے)۔` → `- **History** (گھڑی کا نشان) — کیا کیا بدلا۔ Admin اور Super Admin کو دکھتا ہے، جب گاہک میں کم از کم ایک بار کوئی تبدیلی ہو چکی ہو۔` (POP.ts:69-72; POP.html:579-582)
26. Rules table.
    - en:109 → `| *Mandatory Fields Required!* | A required field is empty, a number or CNIC is half-typed (also an optional one), a text is too long, or the email is not valid. | Fix the fields with a red message under them. |`
    - en:110 → `| *Code Already Exist! -* | While you were filling the form, an account with the same code was created in this branch — for example another user saved a customer at the same time. | Close the form, click **Add New** again to get a fresh code, and enter the customer again. |`
    - en:111 → `| *LIMITE EXCEED!* | Shown when the form opens: the branch has used up all customer codes in the installment series (the last one is 14-99-999). | Report to Head Office. No new customer can be added in this branch until this is resolved. |`
    - Keep en:112. Add after it:
      - `| *Customer (…) Updated Successfully!* | Your changes were saved. | — |`
      - `| *No data found to update.* | You saved an existing customer with no document ticked. The customer details were saved; the document list was not changed. | Tick at least one document, or leave the list as it was. |`
      - `| *Access Denied* | You have no View right on this screen, or opened it without using the menu. | Ask for the View right. |`
      - `| *You are Not Allowed to Copy the Content!* | On the list page you pressed Ctrl + C while missing the Print or the Excel right (missing either one blocks it). Right-click is blocked too. | — |`
    - ur:106 → `| *Mandatory Fields Required!* | کوئی ضروری خانہ خالی ہے، کوئی نمبر یا شناختی کارڈ ادھورا ہے (optional والا بھی)، کوئی لکھائی حد سے لمبی ہے، یا ای میل صحیح نہیں۔ | جن خانوں کے نیچے سرخ میسج ہے اُنہیں ٹھیک کریں۔ |`
    - ur:107 → `| *Code Already Exist! -* | فارم بھرتے دوران اِسی برانچ میں اِسی کوڈ کا Account بن گیا — مثلاً کسی اور نے اُسی وقت گاہک Save کر دیا۔ | فارم بند کریں، دوبارہ **Add New** دبائیں تاکہ نیا کوڈ آئے، اور گاہک پھر سے ڈالیں۔ |`
    - ur:108 → `| *LIMITE EXCEED!* | فارم کھلتے ہی آتا ہے: برانچ کی قسطوں والی سیریز کے سارے کوڈ استعمال ہو چکے ہیں (آخری کوڈ 14-99-999 ہے)۔ | ہیڈ آفس کو بتائیں۔ جب تک یہ حل نہ ہو، اِس برانچ میں نیا گاہک نہیں بن سکتا۔ |`
    - Keep ur:109. Add after it:
      - `| *Customer (…) Updated Successfully!* | تبدیلی محفوظ ہو گئی۔ | — |`
      - `| *No data found to update.* | پرانے گاہک کو ایسے Save کیا کہ کسی کاغذ پر نشان نہیں تھا۔ گاہک کی تفصیل محفوظ ہو گئی، کاغذوں کی لسٹ نہیں بدلی۔ | کم از کم ایک کاغذ پر نشان لگائیں، یا لسٹ ویسی ہی رہنے دیں۔ |`
      - `| *Access Denied* | اِس اسکرین کا View کا حق نہیں، یا اسکرین مینیو کے بغیر کھولی گئی۔ | View کا حق دلوائیں۔ |`
      - `| *You are Not Allowed to Copy the Content!* | لسٹ والے صفحے پر Ctrl + C دبایا جبکہ Print یا Excel میں سے کوئی ایک حق نہیں تھا (ایک کا نہ ہونا بھی کافی ہے)۔ Right-click بھی بند ہوتا ہے۔ | — |`
    - Proof: POP.ts:416-453,596-600,629,716; REPO:106-111,134-157; CTRL:99-110,151-158; POP.html:80; DOCCTRL:194-197; LIST.ts:37-51,122-132.
27. en:116 `**The customer code.** The system looks at the highest installment code already used in that branch and adds one. Codes run as …` → `**The customer code.** The system looks at the highest account code starting with 14 in that branch's chart of accounts (deleted customers' accounts count too) and adds one. Codes run as `14-01-001`, `14-01-002` … and when `999` is reached the middle part moves up, for example `14-02-001`. A branch with no such account starts at `14-01-001`. Numbers skipped in between are never reused.` ur:113 → `**کوڈ کیسے بنتا ہے۔** سسٹم اُس برانچ کے chart of accounts میں 14 سے شروع ہونے والا سب سے بڑا کوڈ دیکھ کر ایک آگے بڑھا دیتا ہے (ڈیلیٹ ہوئے گاہکوں کے Account بھی گنے جاتے ہیں)۔ ترتیب ایسے چلتی ہے: `14-01-001`، `14-01-002` … اور `999` کے بعد درمیان والا حصہ آگے بڑھ جاتا ہے، یعنی `14-02-001`۔ جس برانچ میں ایسا کوئی Account نہ ہو وہاں `14-01-001` سے شروع ہوتا ہے۔ بیچ میں چھوٹے ہوئے نمبر دوبارہ استعمال نہیں ہوتے۔` (REPO:113-149)
28. ur:115 `**کھاتہ۔** Save کرتے ہی اُسی برانچ میں، اِسی کوڈ اور نام سے، Installment والے Control کے نیچے کھاتہ بن جاتا ہے۔` → `**کھاتہ۔** Save کرتے ہی اُسی برانچ میں، اِسی کوڈ اور نام سے، Installment والے Control کے نیچے، موجودہ financial year کے لیے کھاتہ بن جاتا ہے۔` (parity P12; REPO:173-183). EN unchanged.
29. en:120: append to the end of the paragraph ` Deleting a customer also leaves the account as it was.` ur:117: append ` گاہک Delete کرنے سے بھی کھاتہ ویسا ہی رہتا ہے۔` (REPO:262-271; LIST.ts:590-591)
30. en:125 `No. The system gives the next free number so two branches or two users never create the same code.` → `No. The system fills in the next number for the branch. Codes are unique only inside one branch: the same code (for example 14-01-001) is used in many branches, each for a different customer.` ur:122 `نہیں۔ سسٹم خود اگلا نمبر دیتا ہے تاکہ دو برانچیں یا دو بندے ایک ہی کوڈ نہ بنا دیں۔` → `نہیں۔ سسٹم برانچ کا اگلا نمبر خود ڈالتا ہے۔ کوڈ صرف ایک برانچ کے اندر الگ ہوتا ہے: ایک ہی کوڈ (جیسے 14-01-001) بہت سی برانچوں میں ہے، ہر برانچ میں الگ گاہک کا۔` (REPO:106-111; b02-data2.sql)
31. en:131 `Check that the customer was created in the same branch you are selling from, and that they are Active.` → `The sale screen finds the customer through their account in the chart of accounts of the branch you are selling from, and only if that **account** is Active. Check the branch. Making the customer In-Active on this screen does not change the account, so it does not hide the customer there.` ur:128 `دیکھیں کہ گاہک اُسی برانچ میں بنا ہے جہاں سے بیچ رہے ہیں، اور Active ہے۔` → `Sale والی اسکرین گاہک کو اُس برانچ کے chart of accounts میں اُس کے Account سے ڈھونڈتی ہے جہاں سے آپ بیچ رہے ہیں، اور صرف تب جب وہ **Account** Active ہو۔ برانچ چیک کریں۔ اِس اسکرین پر گاہک کو In-Active کرنے سے Account نہیں بدلتا، اِس لیے گاہک وہاں سے غائب نہیں ہوتا۔` (ISALE:1259,1269; MasterRepo.cs:165; REPO:262-271)
32. en:134 `Because a file has already been uploaded against it. Removing the tick would leave the uploaded file with nothing to attach to.` → `Because a file has already been uploaded for it, and the screen locks the tick from then on. Removing it would remove the document row that holds the uploaded file.` ur:131 `کیونکہ اُس کے خلاف فائل اپلوڈ ہو چکی ہے۔ نشان ہٹانے سے وہ فائل بے کار ہو جاتی۔` → `کیونکہ اُس کی فائل اپلوڈ ہو چکی ہے، اور اُس کے بعد اسکرین یہ نشان بند کر دیتی ہے۔ نشان ہٹانے سے وہ لائن ہی ہٹ جاتی جس میں اپلوڈ شدہ فائل جڑی ہے۔` (POP.html:507-510; DOCREPO:145-154)
33. en:138 `- Area, Collector, Verified By, Installment Group, Installment Document Maintenance — the lists this screen uses.` → `- Area Manager Maintenance, Collector Maintenance, Verified By Maintenance, Lease Document Mainten — the lists this screen uses. Global Settings → Files Settings — the starting Collector, Verified By, Group and SMS.` ur:135 `- Area، Collector، Verified By، Installment Group، Installment Document Maintenance۔` → `- Area Manager Maintenance، Collector Maintenance، Verified By Maintenance، Lease Document Mainten — وہ لسٹیں جو یہ اسکرین استعمال کرتی ہے۔ Global Settings → Files Settings — Collector، Verified By، Group اور SMS کی شروع والی قیمت۔` (b02-menu2.sql; GS:3697-3783)
34. en:141 `- Installment Recovery Report, Installment Ledger — where the customer's recovery is followed.` → `- Installment Recovery, Installment Ledger — where the customer's recovery is followed. Installment Sale and Installment Ledger are also where document files are uploaded.` ur:138 `- Installment Recovery Report، Installment Ledger — وصولی دیکھنے کے لیے۔` → `- Installment Recovery، Installment Ledger — وصولی دیکھنے کے لیے۔ کاغذوں کی فائلیں بھی Installment Sale اور Installment Ledger سے اپلوڈ ہوتی ہیں۔` (Menu 03-011-004, 03-011-002; upload popups)
35. (none; numbering kept for pairing)
36. POC, en only (Urdu has no POC, as in ur/22):
    - en:146 `- **Group** — the software only filters on it. What does each group stand for in practice?` → `- **Group** — the groups are A, B, C, D, DD and 006 DOCTOR SB., and no screen can add or change them. The software only filters on them. What does each group stand for in practice?`
    - Add after en:148:
      - `- **SMS** is stored for every customer but nothing in the software reads it. Should it control SMS sending, or be dropped from the form?`
      - `- 77 live customers have no account in the chart of accounts. Saving an edit on one of them saves the customer but then shows an error. Should these accounts be created?`
      - `- 133 of the 3,007 customers added in the last 90 days have no required documents attached at all. The automatic attach on first save seems to miss sometimes. Check in software?`
      - `- The Installment Console's Group filter is hidden, but it still uses the group last picked on another installment report in the same session. Fix in software?`
    - Proof: GroupController.cs:40; b02-menu2.sql; grep smsstatus; b02-data.sql; REPO:260-271; b02-docs.sql; POP.ts:185-194,731-784; installment-console.component.ts:1300 and .html:137-154.

Counts: statements OK 44 / WRONG 12 / OVER-GENERAL 10 / UNPROVEN 8; string mismatches 14; missed behaviours 20; parity mismatches 13; Points-to-confirm answered from code 1 (partial).

## Round 2

Checked on 6 Dec 2026 against HEAD. FE (branch Rana_Umer): no diff in any cited FE file. BE: of the cited files only InstallmentDocumentRepo.cs has an uncommitted diff (hunk @@ -128, GetNextCode only); HEAD GetAll (line 20, `ReportType == "1"` → Active) is unchanged. Collector/VerificationRepo HEAD GetAll: Active only when filterDescription is null/"NULL"; the FE sends the string `null` (collector.service.ts:22, verified-by.service.ts:21).
Prod re-run read-only today: b02-data.sql (TRANSACTION_CHECKS rows 0; 013 = "013= NEW ACCOUNTS", 001 = "001= NEW ACCOUNT", both Active; 77 customers without account; 252 status mismatches), b02-data2.sql (15,475 codes in several branches), b02-docs.sql (2,975 new in 90 days, 133 without docs), b02-menu.sql / b02-menu2.sql (menu names, Groups 001 A … 006 "006 DOCTOR SB.", required doc types 01, 02, 03, 06, 14, 19 = CUSTOMER CNIC, GUARANTER CNIC, CUSTOMER CHEQUE, WARRANTY CARD, REQUIRMENT PAPER, ORIGINAL FORM).

### Per-item status

| # | Writer | EN | UR | Round 2 |
|---|---|---|---|---|
| 1 | APPLIED | en:4-5 | ur:4-5 | OK |
| 2 | APPLIED | en:22 | ur:22 | OK (LIST.ts:128-132; LIST.html:10,188,193) |
| 3 | APPLIED | en:28 | ur:28 | OK (GroupController.cs:39-40 GetList only; FE calls only api/Group/GetList, installment-groups.service.ts:16) |
| 4 | APPLIED | en:39 | ur:37 | OK (LIST.ts:82, 345-369) |
| 5 | APPLIED | en:41 | ur:39 | OK (REPO:88-94; LIST.ts:609-618) |
| 6 | APPLIED-MODIFIED | en:47 | ur:45 | OK. Added toast is exact: `"Customer (" + product.code + ") Deleted Successfully!"` (LIST.ts:594); confirm text + Confirm (LIST.ts:580,585) |
| 7 | APPLIED | en:51 | ur:49 | OK (POP.ts:277-295; POP.html:26-47) |
| 8 | APPLIED | en:53,74,80,92 | ur:51,72,78,90 | OK |
| 9 | APPLIED | en:58 | ur:56 | OK (POP.ts:521-549, 958-961; POP.html:80-82) |
| 10 | APPLIED | en:62 | ur:60 | OK |
| 11 | APPLIED-MODIFIED | en:67 | ur:65 | OK. Verified: CPS Area Mng control live (collector-performance-summary.component.html:104-122, not inside a comment), CPS.ts:1267 sends areaManagerCode → RS:1508-1511 → HR:4234 `x.customer.AreaCode`. IRR Area control live (installment-recovery-report.component.html:360). |
| 12 | APPLIED | en:68 | ur:66 | OK (POP.html:225-229, 628) |
| 13 | APPLIED | en:70 | ur:68 | OK |
| 14 | APPLIED-MODIFIED | en:71 | ur:69 | OK. Dropping "holding record rather than a person" is correct: only the record name is provable. |
| 15 | APPLIED | en:72 | ur:70 | OK (POP.html:270; HR:4618; installment-ledger.component.html:390-397) |
| 16 | APPLIED | en:76 | ur:74 | OK (POP.html:323-389; POP.ts:437-443) |
| 17 | APPLIED | en:78 | ur:76 | OK (POP.html:396, 408) |
| 18 | APPLIED-MODIFIED | en:84 | ur:82 | OK (same reasoning as 14) |
| 19 | APPLIED | en:85 | ur:83 | Applied, but see R2-3: the form's own preview card reads SMS (POP.html:649) |
| 20 | APPLIED | en:86 | ur:84 | OK. Re-checked that each filter control is outside HTML comments (CCR.html:116, CPS.html:215, IRR.html:218, VBPS.html:186, customer-search.html:225, customer-search-popup.html:162 live; installment-console.html:145 commented). Popup opened only from add-edit-cash-receipt-voucher-popup.component.ts. Menu names match (03-011-004/006/007/008, 04-010-000, 02-018-001). |
| 21 | APPLIED-MODIFIED | en:88 | ur:86 | OK. Toggle `*ngIf="!isNewMode"` (POP.html:576) shows in VIEW too; VIEW has no Save (POP.html:589) and onSaveClick returns (POP.ts:592-595). |
| 22 | placeholder | — | — | — |
| 23 | APPLIED | en:90 | ur:88 | OK (HR:4233-4237; LR:2627-2629) |
| 24 | APPLIED | en:94-101 | ur:92-99 | OK. Untick → row left out of the update list (POP.ts:670-687) → DOCREPO:145-154 sets it Deleted; deleted rows hidden (DbContext.cs:1013). Upload only via installment-document-upload-popup (Installment Sale screens) and installment-document-view-popup (Installment Ledger); doc-store screens only read documentUrl. |
| 25 | APPLIED | en:106-107 | ur:104-105 | OK |
| 26 | APPLIED | en:113-120 | ur:111-118 | OK. *Code Already Exist! -* = REPO:156 + CTRL Insert `ex.Message + " - " + InnerException?.Message`; *No data found to update.* = DOCCTRL:194-197, reached only after the customer update succeeded (POP.ts:618-626, 710-713). |
| 27 | APPLIED | en:124 | ur:122 | OK (REPO:113-149) |
| 28 | APPLIED | — | ur:124 | OK |
| 29 | APPLIED | en:128 | ur:126 | OK |
| 30 | APPLIED | en:133 | ur:131 | OK |
| 31 | APPLIED | en:139 | ur:137 | OK. Same Active-account lookup in all three installment sale screens (br-installment-sale-popup.ts:1218/1228, br-separate-…:1259/1269, br-instal-sale-mpm-popup.ts:1318/1328) → MasterRepo.cs:165. |
| 32 | APPLIED | en:142 | ur:140 | OK |
| 33 | APPLIED | en:146 | ur:144 | OK |
| 34 | APPLIED | en:149 | ur:147 | OK |
| 35 | placeholder | — | — | — |
| 36 | APPLIED-MODIFIED | en:154,157-160 | (EN only) | OK, except the SMS line, see R2-3. Refreshed 133 / 2,975 matches today's re-run. Console: form starts from global RECOVERY_GROUP (installment-console.component.ts:287) and sends it (1300) with the control commented out. |

### New claims audit

All 39 "New claims" lines re-checked against the cited code or today's read-only data. All OK except the SMS claim ("nothing reads it"), which is over-general because the form's own Live Preview shows *SMS: Yes/No* (POP.html:649), the same way the Mode row already says "shown on the preview card".

### Findings (end-to-end re-read)

- R2-1 (parity + wording). EN list table "Add New … (Add right needed)" vs section 2 "Insert right"; the right is PermissionArray[2] = Insert (LIST.html:10; RULES.md §3). The Urdu row drops the right entirely (ur:34). Pre-existing, missed in round 1.
- R2-2 (parity). EN "Refresh | Reloads the list and counts." The Urdu row drops "and counts" (ur:38). Code: onSearchClick calls loadStatusCounts() and refreshList() (LIST.ts:559-562). Pre-existing, missed in round 1.
- R2-3 (over-general). SMS "The choice is only stored: no part of the software reads it" (en:85, ur:83) and POC "nothing in the software reads it" (en:157). The form's Live Preview reads it (POP.html:649). Nothing outside this form reads it (whole-solution grep `smsstatus` -i: BE only CustomerVM.cs:46, Customer.cs:64, CustomerRepo.cs:238; FE only this form, global-settings .ts/.html and transaction-checks.config.ts).
- No other WRONG / OVER-GENERAL / UNPROVEN statements found. Messages quoted exactly. Front matter correct (01-013-000 is the only live row). No secrets or code paths in either guide. Urdu is spoken style with software terms in English. The POC section is in EN only.

### VERDICT: FAIL

FIX LIST (round 2)

1. en:36 `| Add New | Opens a blank customer form (Add right needed). |` → `| Add New | Opens a blank customer form (Insert right needed). |`. ur:34 `| Add New | نیا گاہک بنانے کا فارم کھولتا ہے۔ |` → `| Add New | نیا گاہک بنانے کا فارم کھولتا ہے (Insert کا حق چاہیے)۔ |`. (LIST.html:10 `PermissionArray[2] == true`; RULES.md §3 [2] = Insert)
2. ur:38 `| Refresh | لسٹ دوبارہ لوڈ کرتا ہے۔ |` → `| Refresh | لسٹ اور گنتی دوبارہ لوڈ کرتا ہے۔ |`. EN unchanged. (LIST.ts:559-562)
3. en:85 `| SMS | No | YES or NO. The form starts on the Global Settings default (*Customer — SMS*), today YES. The choice is only stored: no part of the software reads it, so it does not decide whether any SMS is sent. |` → `| SMS | No | YES or NO. The form starts on the Global Settings default (*Customer — SMS*), today YES. The choice is only stored (and shown on the preview card); nothing else in the software reads it, so it does not decide whether any SMS is sent. |`. ur:83 `| SMS | نہیں | YES یا NO۔ فارم Global Settings والے default (*Customer — SMS*) پر کھلتا ہے، آج کل YES۔ یہ صرف محفوظ ہوتا ہے: سافٹ ویئر میں کہیں نہیں پڑھا جاتا، اِس لیے SMS جانے یا نہ جانے کا فیصلہ اِس سے نہیں ہوتا۔ |` → `| SMS | نہیں | YES یا NO۔ فارم Global Settings والے default (*Customer — SMS*) پر کھلتا ہے، آج کل YES۔ یہ صرف محفوظ ہوتا ہے (اور preview card پر دکھتا ہے)؛ سافٹ ویئر میں اور کہیں نہیں پڑھا جاتا، اِس لیے SMS جانے یا نہ جانے کا فیصلہ اِس سے نہیں ہوتا۔ |`. en:157 `- **SMS** is stored for every customer but nothing in the software reads it. Should it control SMS sending, or be dropped from the form?` → `- **SMS** is stored for every customer but nothing outside this form reads it. Should it control SMS sending, or be dropped from the form?` (POP.html:649; grep `smsstatus` -i as in R2-3)

Counts: items verified 34 (32 fully OK; items 19 and 36 applied as listed but their SMS text is corrected by R2-3; placeholders 22/35 skipped); new claims 39 (38 OK, 1 over-general); new fixes 3.
