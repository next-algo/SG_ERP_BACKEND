# Check: 12-account-code-maintenance (menu "A/C Maintenance", prod MCode 01-004-000)

Path legend
- FE = D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app
- BE = D:/ERP/STM ERP/STM_ERP_BACKEND
- ACL = FE views/files/account-code-maintenance/account-code-maintenance.component.(ts|html)
- ACP = FE views/files/account-code-maintenance/add-edit-ac-popup/add-edit-ac-popup.component.(ts|html)
- MC = BE ERP/Controllers/Files/MasterController.cs
- MR = BE ERP.Repository/Repository/Master/MasterRepo.cs
- VM = BE ERP.Common/ViewModel/Basic/MasterVM.cs ; ENT = BE ERP.Repository/Model/Domain/Master.cs
- AFP = FE views/reports/apply-filters-popup/apply-filters-popup.component.(ts|html)
- SQL helpers (read-only, stm_prod): b03-acm.sql … b03-acm7.sql in this folder

Trace: form ACP.ts:160-180 → `api/Master/Insert` / `api/Master/Update` (FE shared/services/maintenance/master/master.service.ts:70-79) → MC.cs:152-240 → MasterService.cs:40-56 (AutoMapper) → MR.cs:192-285 → table `Masters` (ENT). List: `api/Master/GetAllData` (MC.cs:246-280, CheckBranches) → MR.cs:343-403. Typed-code check: `api/Master/CheckCodeAvailability` (MC.cs:133-144) → MR.cs:287-341.

Prod facts re-checked (b03-acm.sql, b03-acm2.sql, 6 Dec 2026):
- Menu: `01-004-000 A/C Maintenance files/acc-code-maintenance` Status 1 (only live row). Also live: `01-008-000 Chart of Acounts files/chart-of-account` (another screen that adds/edits the same accounts) and `03-001-009 Chart of A/C /chart-of-account` (the report).
- `Masters`: 149,761 rows (146,490 Active, 3,271 In-Active, 0 deleted). No `CreditPercentage` column exists (information_schema).
- No control: 81,665; no company: 149,557; under control 300: 66,553; Tax % ≠ 0: 115,781 (115,724 of them = 18); Card % ≠ 0: 37; Credit Limit ≠ 0: 109; Credit Days ≠ 0: 17,028; Debit ≠ 0: 7,351, Credit ≠ 0: 1,135 (b03-acm4.sql); malformed codes: 3.
- Credit-card accounts (12-03-xxx "… CREDIT CARD …") carry Tax % 0.174 / 0.928 — i.e. card-charge rates, not 18 (b03-acm2.sql).
- 14-xx-xxx detail accounts: 100,779; 34,371 of them are NOT under control 300 (legacy rows).
- Control 300 = INSTALLMENT CONTROL LEDGER, Active, no company.
- Global setting `TRANSACTION_CHECKS` row does not exist → `installmentFromCustomerOnly` = default **false** (FE shared/config/transaction-checks.config.ts:324; b03-acm3.sql).

## 1. Statement audit

| # | Sentence (short) | Result | Evidence | Note |
|---|---|---|---|---|
| 1 | "Every account a branch posts to … is created and maintained here, under its control account." | OVER-GENERAL | FE views/files/chart-of-account/add-edit-coa-popup/add-edit-coa-popup.component.ts:571-572 (Chart of Acounts 01-008-000 also inserts/updates via same API); BE CustomerRepo.cs:173-185 (installment accounts); b03-acm.sql 81,665 with no control | not only "here", and control is optional |
| 2 | "Accounts are kept per branch; same code in two branches = two accounts" | OK | MR.cs:194-201, 335-340 | |
| 3 | "A code is always two–two–three digits, three levels" | OK | ACP.html:67 `mask="00-00-000"`; VM.cs:9 | |
| 4 | Level table (xx-00-000 / xx-yy-000 / xx-yy-zzz; Level 3 is what entries post to) | OK | MR.cs:389-391, 292-333; voucher account lists load level 3: FE transactions/accounting/bank-payment-voucher-maintenance/bank-payment-voucher-maintenance.component.ts:330 `"3,"+BRANCH` | |
| 5 | "Level can't be created before its parent, in that branch" | OK | MR.cs:300-333 | |
| 6 | "Adding needs Insert, editing needs Edit" | OK | ACL.html:10, 308 | |
| 7 | "No delete button — made In-Active" | OK | ACL.html:303-313, 443-454 | |
| 8 | "Installment customer accounts (codes starting with 14) are not created here; created automatically when the customer is saved" | OVER-GENERAL | MR.cs:203, 289 block only codes starting `14` that do not end `-000` (14-00-000 and 14-xx-000 heads are allowed); CustomerRepo.cs:151-185 creates the account on **new** customer insert, name = customer name, ControlCode = `300` (Enum.cs:343) | |
| 9 | "Add New opens a blank form" | OK | ACL.html:10-14; ACP.ts:96-99 | |
| 10 | "Filters: Branch, Level, Control, Company, A/C Status; chips show what is applied" | OK | ACL.ts:526-528; AFP.html:195-205, 282-301, 512-530, 751-772, 775-793; ACL.html:24-50 | Branch + Level chips always shown; others only when not All |
| 11 | "The screen opens on Level 3" | OK | ACL.ts:522-523 | |
| 12 | "All / Active / In-Active — filters the loaded list by status, with counts" | WRONG | ACL.html:55-71 whole block commented out | the control does not exist on screen |
| 13 | List / Tree: folders from L1/L2 descriptions; click opens Edit, else View | OK | ACL.ts:230-316; ACL.html:457-512 | |
| 14 | Insights: active share, no control, no company, top 3 controls | OK | ACL.ts:181-201; ACL.html:120-161 | strip is off until toggled (ACL.ts:169) |
| 15 | "Health finds four kinds of problem" | OK | ACL.ts:132-164 | |
| 16 | "Clicking one shows only those accounts; a status chip or Refresh clears it." | WRONG | ACL.html:55-71 (no status chips); Refresh → ACL.ts:663-669 → applyFilters ACL.ts:400-402 clears | search box / column filters also clear it (ACL.ts:402) |
| 17 | "Per-column filters: filter boxes under Code, Description, Control and Company" | OVER-GENERAL | ACL.html:97-100 toggle button; ACL.html:208 row is placed above the table, list view only | |
| 18 | "Refresh, Search — reload; search code, description, control, company" | OK | ACL.html:103-116; ACL.ts:391-398 | Refresh is live (not commented) on this screen |
| 19 | "Download: PDF needs Print; Excel is available to anyone who can open the screen" | WRONG | ACL.html:523 Download button needs `PermissionArray[3] \|\| PermissionArray[4]` and `TableCount != 0`; ACL.html:530 PDF needs [3]; ACL.html:533 Excel item has no own check | |
| 20 | Columns Sr#, A/C Code, Account Description, Control Name, Company Name, Status, Action (View, Edit) | OK | ACL.html:247-263, 304-311 | |
| 21 | "Alt + S saves, Alt + C closes" | OK | ACP.ts:23-36 | Alt+S does nothing in View |
| 22 | Branch: required; fixed to filter branch; cannot be changed | OK | ACP.html:48 `[disabled]`; ACP.ts:166, 183-188 | on Edit it is the account's own branch |
| 23 | A/C Code: typed 00-00-000; checked once nine characters are in; read-only when editing | OK | ACP.html:66-69; ACP.ts:311-377 | the same call also raises the shape/parent/14 messages (MC.cs:133-144 → MR.cs:287-333) |
| 24 | Account Description: required, max 60 | OK | ACP.ts:163; ACP.html:94; VM.cs:12 | missed: forced to capitals (ACP.html:95) |
| 25 | NTN / STRN not required | OK | ACP.ts:173-174 | missed: max 15 / 20 (VM.cs:31-35), forced capitals (ACP.html:117,126) |
| 26 | "Debit / Credit Amount — opening figures for the account" | UNPROVEN | written MR.cs:247-248; whole-solution grep of Master DebitAmount/CreditAmount: read only by Extension.cs:611-612 (list select) and FE views/files/chart-of-account/chart-of-account.component.ts:1202-1203 (Excel export); StockVsPayable.sql:143 uses ledger amounts | nothing treats them as an opening balance |
| 27 | Credit Limit: shown, never enforced (Credit Sale shows it; Chart of Account report lists it) | OK | FE transactions/item-sale/branch-item-sale/br-credit-sale/br-credit-sale-popup/*.html:185-195 (readonly), *.ts:2474, 3207; FE reports/list/chart-of-account/chart-of-account.component.ts:135; MR.cs:183; grep `CreditLimit` (BE+FE): no comparison anywhere | HO Item Sale patch lines are commented out |
| 28 | Credit Days: "Used by the Invoice Payment report … (invoice date + credit days)" | OVER-GENERAL | report reads the **invoice's** `Header.CreditDay` (HeaderRepo.cs:1326, 1395-1396); account Credit Days is copied (read-only) onto the invoice on Credit Sale (br-credit-sale-popup.ts:2473, 3206; html:173-180) and on HO Item Sale / HO Sale Return / GRN / HO Purchase / HO Purchase Return (grep `creditDay: item.creditDays`) | also listed on Chart of A/C report (chart-of-account.component.ts:134) |
| 29 | Credit %: not saved, API has no such field | OK | VM.cs (no CreditPercentage); Program.cs:64 Newtonsoft ignores unknown members; b03-acm.sql: no DB column | box always reopens as 0 (ACP.ts:171) |
| 30 | Tax %: "saved … nothing reads it back" | WRONG | read as card-charges %: FE transactions/item-sale/branch-item-sale/branch-item-sale/payment-methods-popup/payment-methods-popup.component.ts:689-705 (Item Sale Transaction), …/branch-sale-order/multi-payment-sale-order-maintenance/multi-payment-so-popup/multi-payment-so-popup.component.ts:693-708 (Sale Order (MPM)), …/br-instal-sale-mpm/installment-payment-methods-popup/installment-payment-methods-popup.component.ts:710-725 (Installment Sale (I-) (MPM)), transactions/accounting/cash-receipt-voucher-maintenance/add-invoice-crv-popup/add-invoice-crv-popup.component.ts:1015-1030 (Cash Receipt Voucher); also br-credit-card-sale-popup.ts:1127 (menu 02-021-003 deleted). Data: 12-03-xxx card accounts hold 0.174 / 0.928 (b03-acm2.sql) | the parenthesis about tax registers is OK (tax-deduction-register.component.ts:1072) |
| 31 | Control A/C: not required; + adds a control | OK | ACP.ts:176; ACP.html:216-220; ACP.ts:254-287 | + hidden in View |
| 32 | "The screen shows a 'Control A/C is required' message, but nothing enforces it" | WRONG | ACP.ts:176 no validator → ACP.html:222 `hasError('required')` is never true | the line exists in the template but never appears |
| 33 | Company: "the message exists, but it is not enforced" | OK | ACP.ts:178; ACP.html:246-249 | |
| 34 | "Status (Active / In-Active) appears only when editing" | OVER-GENERAL | ACP.html:254 shown in Edit **and View**; label "Account Status", toggle "Active"/"Inactive" ACP.html:257-264 | new accounts always Active (ACP.ts:147, 201-212) |
| 35 | History icon; Admin and Super Admin | OK | ACP.html:21-26 | only when change log is not empty |
| 36 | *Mandatory Fields Required!!* — code or description empty | OK | ACP.ts:194-198 | |
| 37 | *The Account Code Already Exist!!* / *Account … Already Exist!* | OK | ACP.ts:358; MR.cs:201 | on Save the API adds " - " at the end (MC.cs:238) |
| 38 | *Invalid Code!* rule | OK | MR.cs:294-297 | |
| 39 | *First Level is not created…* | OK | MR.cs:308-309, 331-332 | |
| 40 | *Second Level is not created…* | OK | MR.cs:318-319 | |
| 41 | *Please Open Installment Account From Customer Maintenance!* — starts with 14, detail | OK | MR.cs:203-204, 289-290 | |
| 42 | *Not Found!* | OK | MR.cs:235-236 | |
| 43 | *N account(s) match this issue…* — "use a status chip or Refresh to clear" | WRONG | ACL.ts:351 (text is the code's), but chips do not exist ACL.html:55-71 | advice must say Refresh |
| 44 | *Access Denied* — "Ask for the right in User Rights" | WRONG | menu 06-001-000 "User Maintenance" (b03-acm4.sql); sibling fact: Privileges | also shown when opened without `?m=` (ACL.ts:480-483) |
| 45 | "No automatic next code … the software only checks its shape, its parents and that it is not already used" | OVER-GENERAL | MR.cs:192-206 also blocks 14-xx-xxx (MR.cs:203) | |
| 46 | New account stamped with current financial year | OK | MR.cs:209 | |
| 47 | Update changes description … status; code and branch never | OK | MR.cs:230-263 | Card % is also resent unchanged (ACP.ts:175) |
| 48 | FAQ: installment accounts come from Customer Maintenance; blocked here | OK | CustomerRepo.cs:173-185; MR.cs:203 | |
| 49 | FAQ: "Such accounts do not group properly in the control reports, so the check lists them for cleaning up" | UNPROVEN | intent not in code; what code shows: control reports filter by `Master.ControlCode` (LedgerRepo.cs:341, 1176, 1211, 1675, 1692) so an account without control is simply not in them; 81,665 of 149,761 have no control (normal) | |
| 50 | FAQ: Credit % disappeared — no API field | OK | as #29 | |
| 51 | FAQ: no delete | OK | as #7 | |
| 52 | FAQ: cannot change code; read-only; entries point at it | OK | ACP.html:66; Ledger rows hold AccountCode (AccountCodeUpdationRepo.cs:304-363 rewrites Ledgers only; not in menu, b03-acm4.sql) | |
| 53 | Related screens list | OK | menu names checked (b03-acm5.sql) | name mismatch in §2; Chart of Acounts missing (§3) |
| 54 | Point 1: "no branch restriction … anyone with Insert right can create one in a branch they have access to" | OK | branch comes from the Filters list of the user's branches (AFP.html:282-301; ACP.ts:183-188); MC.cs:200-240 Insert has no CheckBranches and no other branch rule | policy question stays |
| 55 | Point 2: "Tax % is saved but nothing reads it" | WRONG | as #30 | |
| 56 | Point 3: "Card % exists in the database but no box on this screen" | OK | ENT.cs:31; ACP.ts:175 (form control, no input in ACP.html) | |

Greps run (BE: `--include=*.cs --include=*.sql`, excluding obj/ and Migrations; FE: `--include=*.ts --include=*.html`):
`TaxPercentage|taxPercentage`, `\bCardPercentage\b|\bcardPercentage\b`, `CreditLimit|creditLimit`, `CreditDays|creditDays`, `creditPercentage|CreditPercentage`, `Masters.Add|Masters.AddAsync|new Master`, `insert into … masters`, `"Masters"` in .sql, `ControlCode` in LedgerRepo, `installmentFromCustomerOnly`, `UnmappedMemberHandling|MissingMemberHandling|InvalidModelStateResponseFactory`.

Totals: OK 40 · WRONG 8 (#12, 16, 19, 30, 32, 43, 44, 55) · OVER-GENERAL 6 (#1, 8, 17, 28, 34, 45) · UNPROVEN 2 (#26, 49).

## 2. Exact strings

| Item | Doc | Code / Menu | Result |
|---|---|---|---|
| front matter `screen` (+ H1) | Account Code Maintenance | Menu 01-004-000 Name `A/C Maintenance`; route title files-routing.ts:44 | MISMATCH |
| front matter `mcode` | TBD — take from the Menu table in production (UR: TBD) | `01-004-000` (only live row) | MISMATCH |
| front matter `route` | /files/acc-code-maintenance | Menu State `files/acc-code-maintenance` | OK |
| front matter `area` | Files | menu 01-xxx (Files) | OK |
| "User Rights" | User Rights | User Maintenance → Privileges (06-001-000) | MISMATCH |
| "Chart of Account report" | Chart of Account report | Menu 03-001-009 `Chart of A/C` | MISMATCH |
| Status field | Status (Active / In-Active) | label `Account Status`, toggle `Active` / `Inactive` (ACP.html:257, 263) | MISMATCH |
| Health issue names | duplicate descriptions / no control / no company / not in 00-00-000 shape | `duplicate descriptions`, `missing control`, `missing company`, `malformed codes` (ACL.html:177-195) | MISMATCH |
| "Control A/C is required" | quoted | ACP.html:224 | OK |
| All messages in §6 | — | ACP.ts:196, 358; MR.cs:201, 204, 236, 297, 309, 319; ACL.ts:351, 481 | OK |
| Form labels / sections | Account, Financials, Classification, Branch, A/C Code, … Company | ACP.html:39-248 | OK |
| Columns | — | ACL.html:247-263 | OK |
| Related: Control Code Maintenance, Customer Maintenance, General Ledger, Trial Balance | — | Menu 01-012-006, 01-013-000, 03-002-001, 03-012-001 | OK |

String mismatches: 6.

## 3. Missed behaviour

1. Copy block: Ctrl + C shows *You are Not Allowed to Copy the Content!* and right-click is blocked unless the user has both Print and Excel rights (ACL.ts:39-53).
2. Opening branch: Head Office if the user has it, otherwise the user's first branch (ACL.ts:534-550).
3. Account Description, NTN and STRN are turned into capitals as you type (ACP.html:95, 117, 126).
4. NTN max 15, STRN max 20 characters; longer is refused by the server (VM.cs:31-35; `[ApiController]` model check MC.cs:19) and the error box shows no text (ACP.ts:242-249 reads `error.error.message`).
5. Control A/C list = Active controls only; Company list = Active companies only; both have a **Clear** option (ControlRepo.cs:23-25; CompanyRepo.cs:65 with ACL.ts:684; ACP.html:209, 239).
6. A new account is always saved Active (ACP.ts:147, 201-212).
7. Success toasts: *New Account Code Added Successfully!* and *Account Code (code) Updated Successfully!* (ACP.ts:221, 239).
8. Global Settings → Transaction Checks → "Installment A/C only from Customer Maintenance": when On, typing a 14-xx-xxx code clears it with *Open Installment A/C from Customer Maintenance!!* (ACP.ts:332-342; global-settings.component.html:3837-3846). Off in prod.
9. Chart of Acounts (Files, 01-008-000) adds and edits the same accounts (add-edit-coa-popup.component.ts:571-572) — not in Related screens.
10. Auto-created accounts: only Customer Maintenance creates accounts (new customer → code = customer code, name = customer name, control 300) (CustomerRepo.cs:173-185). Whole-solution grep: `Masters.Add*` only in CustomerRepo.cs:185 and MR.cs:214/429 (429 = data import). Employees and branches do **not** create accounts; Branch only stores an existing account code (Branch.cs:26, BranchRepo.cs:239). The doc makes no wrong claim here, but should name control 300 (fix 5).
11. Download/print defects (report only, see §4 new point): PDF rows push an extra `type` cell, so the PDF "Company Name" column is blank and company names fall in an unlabelled 7th column (ACL.ts:795-808); Excel footer reads "Count: undefined" (ACL.ts:753). There is no Print option.

## 4. Points to confirm

| Point | Answerable now? | Answer / doc change |
|---|---|---|
| 1. No branch restriction | Partly | Statement verified (#54). Policy stays open. Keep. |
| 2. Tax % read nowhere / Credit % not saved | Yes for Tax %, yes for Credit % facts | Tax % is the card-charges % of credit-card accounts (#30); prod card accounts hold 0.174/0.928. Credit %: no API field and no DB column. Reword to ask only about Credit % and about the misleading "Tax %" label (fix 26). |
| 3. Card % no box | Yes (facts) | No screen writes it (only update pass-through MR.cs:250 and data import MR.cs:416); nothing reads it; 37 accounts have a value. Intent stays open (fix 27). |
| new | — | PDF Company Name column blank / Excel "Count: undefined" (§3 item 11) — add as a reviewer point (fix 28). |

## 5. English-Urdu parity

| # | Mismatch | Urdu line |
|---|---|---|
| P1 | front matter `mcode: TBD` (EN has longer TBD text) — both wrong | ur:5 |
| P2 | Whole section "Points to confirm (reviewer)" missing in Urdu (EN lines 131-135); reference ur/22 has `## ریویو کرنے والے سے تصدیق` | after ur:129 |

All other sections carry the same facts and the same English messages (checked line by line ur:12-129 vs en:12-129). Urdu is plain and keeps software terms in English. (ur:61 "کوڈ خالی ہے یا نہیں" = "code is free" — acceptable.)

## 6. Safety
No secrets, tokens, connection strings or code paths in either guide file. OK.

## 7. VERDICT: FAIL

FIX LIST (EN line → exact current text → exact replacement; UR same line unless stated)

1. en:2 `screen: Account Code Maintenance` → `screen: A/C Maintenance`. ur:2 same. Proof: Menu 01-004-000 (b03-acm.sql); files-routing.ts:44.
2. en:5 `mcode: TBD — take from the Menu table in production` → `mcode: 01-004-000`. ur:5 `mcode: TBD` → `mcode: 01-004-000`. Proof: b03-acm.sql.
3. en:10 `# Account Code Maintenance` → `# A/C Maintenance (Account Code Maintenance)`. ur:10 `# Account Code Maintenance (اکاؤنٹ کوڈ مینٹیننس)` → `# A/C Maintenance (اکاؤنٹ کوڈ مینٹیننس)`.
4. en:14 `This is the chart of accounts. Every account a branch posts to — cash, bank, suppliers, credit customers, expenses — is created and maintained here, under its control account.` → `This is the chart of accounts. Cash, bank, supplier, credit-customer and expense accounts are created and maintained here (the **Chart of Acounts** screen in Files can add and edit them too). An account can sit under a control account, but the control is optional.` ur:14 → `یہ کھاتوں کی پوری فہرست ہے۔ کیش، بینک، سپلائر، ادھار والے گاہک اور خرچوں کے کھاتے یہیں بنتے اور سنبھالے جاتے ہیں (Files میں **Chart of Acounts** والی اسکرین سے بھی یہ بن اور بدل سکتے ہیں)۔ کھاتہ کسی Control کے نیچے رکھا جا سکتا ہے، مگر Control لازمی نہیں۔` Proof: add-edit-coa-popup.component.ts:571-572; ACP.ts:176; b03-acm.sql.
5. en:34 `Installment customer accounts (codes starting with **14**) are **not** created here; they are created automatically when the customer is saved in Customer Maintenance.` → `Installment customer accounts (detail codes **14-xx-xxx**) are **not** created here. Customer Maintenance creates one automatically when a new customer is saved, with the customer's name, under control **300 – INSTALLMENT CONTROL LEDGER**. The 14 heads themselves (\`14-00-000\`, \`14-xx-000\`) can still be made here.` ur:34 → `قسطوں والے گاہک کے تفصیلی کھاتے (کوڈ **14-xx-xxx**) یہاں **نہیں** بنتے۔ Customer Maintenance میں نیا گاہک Save ہوتے ہی اُس کا کھاتہ خود بن جاتا ہے — گاہک کے نام سے، Control **300 – INSTALLMENT CONTROL LEDGER** کے نیچے۔ 14 والے اوپر کے درجے (\`14-00-000\`، \`14-xx-000\`) یہاں بن سکتے ہیں۔` Proof: MR.cs:203, 289; CustomerRepo.cs:173-185; Enum.cs:343.
6. en:41 `| Filters | Branch, Level, Control, Company and A/C Status. The chips next to it show what is applied. The screen opens on **Level 3** — the posting accounts. |` → `| Filters | Branch, Level, Control, Company and A/C Status. The chips next to it show what is applied. The screen opens on **Level 3** — the posting accounts — in Head Office if you have it, otherwise in your first branch. |` ur:41 → `| Filters | برانچ، Level، Control، Company اور A/C Status۔ ساتھ والے chips بتاتے ہیں کیا لگا ہوا ہے۔ اسکرین **Level 3** پر کھلتی ہے — یعنی وہ کھاتے جن میں انٹری جاتی ہے — اور Head Office پر، اگر وہ آپ کے پاس ہو، ورنہ آپ کی پہلی برانچ پر۔ |` Proof: ACL.ts:522, 534-550.
7. en:42 `| All / Active / In-Active | Filters the loaded list by status, with counts. |` → delete the row. ur:42 delete the row. Proof: ACL.html:55-71 commented out.
8. en:45 `| Health | Finds four kinds of problem: **duplicate descriptions**, accounts with **no control**, accounts with **no company**, and codes that are **not in the 00-00-000 shape**. Clicking one shows only those accounts; a status chip or Refresh clears it. |` → `| Health | Finds four kinds of problem: **duplicate descriptions**, **missing control**, **missing company** and **malformed codes** (codes not in the 00-00-000 shape). Clicking one shows only those accounts; Refresh, the search box or a column filter brings the full list back. |` ur:45 → `| Health | چار قسم کی غلطیاں پکڑتا ہے: **duplicate descriptions** (ایک جیسے نام)، **missing control** (Control کے بغیر)، **missing company** (Company کے بغیر) اور **malformed codes** (وہ کوڈ جو 00-00-000 والی شکل میں نہیں)۔ کسی پر کلک کریں تو صرف وہی کھاتے دکھتے ہیں؛ Refresh، Search یا کالم کا فلٹر لگانے سے پوری لسٹ واپس آ جاتی ہے۔ |` Proof: ACL.html:177-195; ACL.ts:400-402.
9. en:46 `| Per-column filters | Filter boxes under Code, Description, Control and Company. |` → `| Column filters | The filter icon opens a row of boxes above the list for Code, Description, Control and Company (list view only). |` ur:46 `| کالم کے فلٹر | Code، Description، Control اور Company کے نیچے فلٹر باکس۔ |` → `| کالم کے فلٹر | فلٹر والا نشان دبانے سے لسٹ کے اوپر Code، Description، Control اور Company کے باکس آ جاتے ہیں (صرف List میں)۔ |` Proof: ACL.html:97-100, 208.
10. en:48 `| Download | **PDF** needs the Print right; **Excel** is available to anyone who can open the screen. |` → `| Download | Shows only when the list has rows and you have the **Print** or the **Excel** right. **PDF** needs the Print right; **Excel** is offered whenever Download shows. |` ur:48 → `| Download | یہ تب ہی دکھتا ہے جب لسٹ میں کھاتے ہوں اور آپ کے پاس **Print** یا **Excel** کا حق ہو۔ **PDF** کے لیے Print کا حق چاہیے؛ **Excel** ہر بار ملتا ہے جب Download دکھ رہا ہو۔ |` Proof: ACL.html:523-535.
11. en:50 after `**Columns:** Sr#, A/C Code, Account Description, Control Name, Company Name, Status, Action (View, Edit).` add new paragraph: `Users who do not have both the Print and the Excel right cannot copy from this screen: Ctrl + C shows *You are Not Allowed to Copy the Content!* and right-click does not work.` ur after line 50 add: `جس کے پاس Print اور Excel دونوں کے حق نہ ہوں وہ اِس اسکرین سے کاپی نہیں کر سکتا: Ctrl + C دبانے پر *You are Not Allowed to Copy the Content!* آتا ہے اور right-click کام نہیں کرتا۔` Proof: ACL.ts:39-53.
12. en:62 `| Account Description | Yes | Maximum 60 characters. |` → `| Account Description | Yes | Maximum 60 characters. Typed in capitals automatically. |` ur:62 `| Account Description | ہاں | 60 حروف تک۔ |` → `| Account Description | ہاں | 60 حروف تک۔ خود بخود بڑے حروف (capitals) میں لکھا جاتا ہے۔ |` Proof: ACP.html:94-95.
13. en:63 `| NTN Number | No | |` → `| NTN Number | No | Up to 15 characters, typed in capitals. A longer number is refused on Save. |`; en:64 `| STRN Number | No | |` → `| STRN Number | No | Up to 20 characters, typed in capitals. A longer number is refused on Save. |` ur:63 → `| NTN Number | نہیں | 15 حروف تک، بڑے حروف میں۔ اِس سے لمبا نمبر Save پر رد ہو جاتا ہے۔ |`; ur:64 → `| STRN Number | نہیں | 20 حروف تک، بڑے حروف میں۔ اِس سے لمبا نمبر Save پر رد ہو جاتا ہے۔ |` Proof: VM.cs:31-35; ACP.html:117, 126.
14. en:70 `| Debit Amount / Credit Amount | Opening figures for the account. |` → `| Debit Amount / Credit Amount | Saved with the account. No report, voucher or balance reads them; they only appear in the Excel download of the Chart of Acounts screen. |` ur:70 `| Debit Amount / Credit Amount | کھاتے کی شروعاتی رقم۔ |` → `| Debit Amount / Credit Amount | کھاتے کے ساتھ محفوظ ہوتی ہیں۔ کوئی رپورٹ، واؤچر یا بیلنس اِنہیں نہیں پڑھتا؛ یہ صرف Chart of Acounts اسکرین کی Excel میں نظر آتی ہیں۔ |` Proof: MR.cs:247-248; Extension.cs:611-612; chart-of-account.component.ts:1202-1203.
15. en:72 `| Credit Days | Used by the Invoice Payment report to work out how many days an invoice is overdue (invoice date + credit days). |` → `| Credit Days | When this account is picked on a Credit Sale (and on some Head Office sale and purchase screens), its credit days are copied onto the invoice. The Invoice Payment Report then uses the invoice's credit days to work out how many days it is overdue (invoice date + credit days). The Chart of A/C report also lists it. |` ur:72 → `| Credit Days | جب یہ کھاتہ Credit Sale (اور Head Office کی کچھ سیل اور پرچیز اسکرینوں) پر چُنا جاتا ہے تو اِس کے Credit Days انوائس پر آ جاتے ہیں۔ پھر Invoice Payment Report انوائس کے اِنہی دنوں سے گنتی ہے کہ انوائس کتنے دن overdue ہے (انوائس کی تاریخ + یہ دن)۔ Chart of A/C رپورٹ میں بھی یہ دکھتا ہے۔ |` Proof: br-credit-sale-popup.ts:2473, 3206; HeaderRepo.cs:1326, 1395-1396; chart-of-account.component.ts:134; Menu 03-007-013.
16. en:74 `| Tax % | Saved with the account. A search of the backend and of every screen found nothing that reads it back. (The percentages in the tax registers are worked out from the voucher entries, not from this field.) |` → `| Tax % | Saved with the account. On a **credit-card account** this number is used as the **card-charges percentage**: when a card payment is taken in Item Sale Transaction, Sale Order (MPM), Installment Sale (I-) (MPM) or a Cash Receipt Voucher invoice, the card-charges % starts from this value (if it is still 0). Nothing else reads it. (The percentages in the tax registers are worked out from the voucher entries, not from this field.) |` ur:74 → `| Tax % | کھاتے کے ساتھ محفوظ ہوتا ہے۔ **Credit card والے کھاتے** پر یہی نمبر **card charges کا فیصد** بنتا ہے: Item Sale Transaction، Sale Order (MPM)، Installment Sale (I-) (MPM) یا Cash Receipt Voucher کی انوائس میں جب کارڈ سے پیمنٹ لی جاتی ہے تو card charges کا فیصد اِسی سے شروع ہوتا ہے (اگر وہ ابھی 0 ہو)۔ اِس کے علاوہ اِسے کوئی نہیں پڑھتا۔ (ٹیکس رپورٹوں کا فیصد واؤچر کی انٹریوں سے نکلتا ہے، اِس خانے سے نہیں۔) |` Proof: payment-methods-popup.component.ts:689-705; multi-payment-so-popup.component.ts:693-708; installment-payment-methods-popup.component.ts:710-725; add-invoice-crv-popup.component.ts:1015-1030; Menu 02-021-007, 02-021-009, 02-021-010, 02-018-001; b03-acm2.sql.
17. en:80 `| Control A/C | No | The control this account sits under. A new control can be added with the **+** button. The screen shows a "Control A/C is required" message, but nothing enforces it — an account **can** be saved without a control, which is why the Health check looks for it. |` → `| Control A/C | No | The control this account sits under. Only **Active** controls are listed; **Clear** removes the control. A new control can be added with the **+** button. The form has a "Control A/C is required" line, but it never appears — the field is not checked, so an account **can** be saved without a control (about half of all accounts have none). The Health check lists them. |` ur:80 → `| Control A/C | نہیں | کھاتہ کس Control کے نیچے آئے گا۔ لسٹ میں صرف **Active** Control آتے ہیں؛ **Clear** سے Control ہٹ جاتا ہے۔ **+** سے نیا Control بھی بن سکتا ہے۔ فارم میں "Control A/C is required" کی لائن لکھی ہے مگر وہ کبھی نہیں آتی — یہ خانہ چیک ہی نہیں ہوتا، اِس لیے کھاتہ بغیر Control کے **محفوظ ہو جاتا ہے** (تقریباً آدھے کھاتوں کا Control نہیں)۔ Health اِنہیں دکھاتا ہے۔ |` Proof: ACP.ts:176; ACP.html:209, 222-225; ControlRepo.cs:23-25; b03-acm.sql (81,665 / 149,761).
18. en:81 `| Company | No | Same: the message exists, but it is not enforced. |` → `| Company | No | Only **Active** companies are listed; **Clear** removes it. Same as Control: a "Company is required" line exists but the field is never checked. |` ur:81 → `| Company | نہیں | لسٹ میں صرف **Active** Company آتی ہیں؛ **Clear** سے ہٹ جاتی ہے۔ Control کی طرح: "Company is required" کی لائن لکھی ہے مگر یہ خانہ کبھی چیک نہیں ہوتا۔ |` Proof: ACP.ts:178; ACP.html:239, 246-249; CompanyRepo.cs:65; ACL.ts:684.
19. en:83 `**Status** (Active / In-Active) appears only when editing. The **history** icon shows what was changed; it is for Admin and Super Admin.` → `**Account Status** (Active / Inactive) appears only when you edit or view an account. A new account is always saved as Active. The **history** icon (Change History) shows what was changed; it appears for Admin and Super Admin once the account has been changed.` ur:83 → `**Account Status** (Active / Inactive) صرف Edit یا View میں آتا ہے۔ نیا کھاتہ ہمیشہ Active محفوظ ہوتا ہے۔ **History** کا نشان (Change History) بتاتا ہے کیا بدلا؛ یہ Admin اور Super Admin کو تب دکھتا ہے جب کھاتے میں کوئی تبدیلی ہو چکی ہو۔` Proof: ACP.html:21-26, 254-264; ACP.ts:147, 201-212.
20. en:96 `| *N account(s) match this issue…* | A Health issue was clicked and the list now shows only those accounts. | Fix them, then use a status chip or Refresh to clear. |` → `| *N account(s) match this issue…* | A Health issue was clicked and the list now shows only those accounts. | Fix them, then press Refresh to see the full list again. |` ur:96 → `| *N account(s) match this issue…* | Health کی کوئی غلطی دبائی ہے، لسٹ اُنہی کھاتوں پر آ گئی ہے۔ | ٹھیک کر کے Refresh دبائیں، پوری لسٹ واپس آ جائے گی۔ |` Proof: ACL.html:55-71, 103-106; ACL.ts:400-402.
21. en:97 `| *Access Denied* | No View right for this screen. | Ask for the right in User Rights. |` → `| *Access Denied* | No View right for this screen. | Ask an administrator for the View right on this screen (User Maintenance → Privileges). |` ur:97 → `| *Access Denied* | اِس اسکرین کا View حق نہیں۔ | ایڈمن سے اِس اسکرین کا View حق دلوائیں (User Maintenance → Privileges)۔ |` Proof: ACL.ts:486-490; Menu 06-001-000.
22. en after line 97 add two rows: `| *Open Installment A/C from Customer Maintenance!!* | Shown only when Global Settings → Transaction Checks → "Installment A/C only from Customer Maintenance" is On: you typed a 14-xx-xxx code and the box was cleared. | Create the customer in Customer Maintenance. |` and `| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C without having both the Print and the Excel right. Right-click is blocked too. | — |` ur after line 97 add: `| *Open Installment A/C from Customer Maintenance!!* | یہ تب آتا ہے جب Global Settings → Transaction Checks میں "Installment A/C only from Customer Maintenance" On ہو: آپ نے 14-xx-xxx کوڈ لکھا اور خانہ خالی ہو گیا۔ | گاہک Customer Maintenance میں بنائیں۔ |` and `| *You are Not Allowed to Copy the Content!* | Print اور Excel دونوں حق نہیں اور Ctrl + C دبایا۔ right-click بھی بند ہے۔ | — |` Proof: ACP.ts:332-342; global-settings.component.html:3837-3846; ACL.ts:39-53.
23. en:98 (after the table) add: `On success the screen shows *New Account Code Added Successfully!* or *Account Code (12-01-001) Updated Successfully!*.` ur after the table add: `کامیابی پر *New Account Code Added Successfully!* یا *Account Code (12-01-001) Updated Successfully!* آتا ہے۔` Proof: ACP.ts:221, 239.
24. en:101 `the software only checks its shape, its parents and that it is not already used in that branch.` → `the software only checks its shape, its parents, the 14 rule above and that it is not already used in that branch.` ur:101 `اور سافٹ ویئر صرف اُس کی شکل، اُس کے اوپر والے درجے، اور یہ دیکھتا ہے کہ وہ اُس برانچ میں پہلے سے تو نہیں۔` → `اور سافٹ ویئر صرف اُس کی شکل، اُس کے اوپر والے درجے، اوپر والا 14 کا اصول، اور یہ دیکھتا ہے کہ وہ اُس برانچ میں پہلے سے تو نہیں۔` Proof: MR.cs:192-206.
25. en:113 `Because the control is not enforced when saving. Such accounts do not group properly in the control reports, so the check lists them for cleaning up.` → `Because Control is optional. About half of all accounts have none, and that is allowed. Such an account simply does not appear under any control in the control reports (Control Code Balance Report and the control ledgers).` ur:113 `کیونکہ Save کرتے وقت Control لازمی نہیں۔ ایسے کھاتے Control والی رپورٹوں میں صحیح گروپ میں نہیں آتے، اِس لیے صفائی کے لیے لسٹ ہو جاتے ہیں۔` → `کیونکہ Control لازمی نہیں۔ تقریباً آدھے کھاتوں کا Control نہیں، اور یہ جائز ہے۔ ایسا کھاتہ Control والی رپورٹوں (Control Code Balance Report اور Control ledgers) میں کسی Control کے نیچے نہیں آتا۔` Proof: LedgerRepo.cs:341, 1176, 1211, 1675, 1692; b03-acm.sql.
26. en:116 `That box is not saved — the API has no field for it.` → `That box is not saved — the API has no field for it, so it always shows 0 when you open the account again.` ur:116 `وہ خانہ محفوظ ہوتا ہی نہیں — API میں اُس کے لیے کوئی جگہ نہیں۔` → `وہ خانہ محفوظ ہوتا ہی نہیں — API میں اُس کے لیے کوئی جگہ نہیں، اِس لیے کھاتہ دوبارہ کھولیں تو یہ ہمیشہ 0 دکھاتا ہے۔` Proof: VM.cs; ACP.ts:171.
27. en:128 `- Chart of Account report, General Ledger, Trial Balance.` → `- Chart of A/C report, General Ledger, Trial Balance.` and add after line 127: `- Chart of Acounts (Files) — another screen that adds and edits these same accounts.` ur:128 `- Chart of Account رپورٹ، General Ledger، Trial Balance۔` → `- Chart of A/C رپورٹ، General Ledger، Trial Balance۔` and add after ur:127: `- Chart of Acounts (Files) — یہی کھاتے وہاں سے بھی بنتے اور بدلتے ہیں۔` Proof: Menu 03-001-009, 01-008-000.
28. en:134 `- **Tax %** is saved but nothing reads it, and **Credit %** is not even saved. Should both boxes be ignored, or is something expected to use them?` → `- **Credit %** is not saved (no API field and no database column). Should the box be removed, or is something expected to use it?` and add `- **Tax %** is used as the card-charges percentage of credit-card accounts (card accounts hold 0.174 or 0.928; most other accounts hold 18 from old data). Is "Tax %" the right label for this box?` Proof: #29, #30; b03-acm.sql, b03-acm2.sql.
29. en:135 `- **Card %** exists in the database for an account but there is no box for it on this screen. Is it meant to be set from somewhere else?` → `- **Card %** exists in the database (37 accounts have a value) but no screen sets it and nothing reads it; card charges use **Tax %** instead. Is it still needed?` Proof: grep `\bCardPercentage\b` (MR.cs:250, 416; Extension.cs:620 only); b03-acm.sql.
30. en add after line 135: `- The PDF download shows the **Company Name** column empty (company names land in an extra unlabelled column), and the Excel footer reads "Count: undefined". Fix in code?` Proof: ACL.ts:753, 795-808.
31. ur: add at end (after line 129) a new section matching EN §10 after fixes 28-30:
```
## ریویو کرنے والے سے تصدیق

- سافٹ ویئر کھاتہ بنانے پر **برانچ کی کوئی پابندی نہیں** لگاتا: جس کے پاس Insert کا حق ہو وہ اپنی کسی بھی برانچ میں کھاتہ بنا سکتا ہے۔ کیا یہی چاہیے، یا برانچوں کو کھاتے کھولنے سے روکنا ہے؟
- **Credit %** محفوظ نہیں ہوتا (API میں کوئی جگہ نہیں اور ڈیٹا بیس میں کالم بھی نہیں)۔ کیا یہ خانہ ہٹا دیا جائے، یا کسی چیز کو اِسے استعمال کرنا ہے؟
- **Tax %** credit card والے کھاتوں میں card charges کا فیصد بنتا ہے (کارڈ کے کھاتوں میں 0.174 یا 0.928 ہے؛ باقی زیادہ تر میں پرانے ڈیٹا سے 18)۔ کیا اِس خانے کا نام "Tax %" ٹھیک ہے؟
- **Card %** ڈیٹا بیس میں ہے (37 کھاتوں میں قدر ہے) مگر کوئی اسکرین اِسے نہیں بھرتی اور کوئی اِسے نہیں پڑھتا؛ card charges کے لیے **Tax %** استعمال ہوتا ہے۔ کیا اِس کی ضرورت ہے؟
- PDF میں **Company Name** کا کالم خالی آتا ہے (کمپنی کا نام ایک اضافی بغیر نام کے کالم میں چلا جاتا ہے)، اور Excel کے آخر میں "Count: undefined" لکھا آتا ہے۔ کیا code میں ٹھیک کرنا ہے؟
```
Proof: parity rule (CHECK-EXISTING.md §5); same proofs as fixes 28-30 and #54.

Counts: statements OK 40 / WRONG 8 / OVER-GENERAL 6 / UNPROVEN 2; string mismatches 6; missed behaviours 11; parity mismatches 2; Points to confirm answered from code 2 of 3 (Tax %/Credit % facts, Card % facts; branch policy stays open).

## Round 2

Checked 6 Dec 2026 against en/ and ur/ after the Writer pass (12-account-code-maintenance-changes.md).
Live = HEAD. Uncommitted diffs re-checked: FE only `ACL.ts` (Excel footer `Data.length`, PDF `type` push removed; HEAD copy = acl-head.ts); BE ControlRepo.cs / CompanyRepo.cs diffs touch only the next-code functions (lines 67-80 / 124-140), not the list queries cited (HEAD :20-25 / :55-67). All other cited files (ACP.*, ACL.html, MR.cs, MC.cs, VM.cs, CustomerRepo.cs, HeaderRepo.cs, LedgerRepo.cs, ReportService.cs, payment popups, global-settings.html, add-edit-coa-popup.*) have no working-tree diff.
New read-only SQL (this round): b03-acm-r2.sql (NULL vs '' ControlCode), b03-acm-r2b.sql (Masters.ChangeLogs column), b03-acm-r2c.sql (Tax % / Card % values), b03-acm-r2d.sql (BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE entries + Tax % of the CREDIT CARD account).

### Per-item status

| Fix | Writer | Round 2 | Note / proof |
|---|---|---|---|
| 1 | APPLIED | OK | en:2, ur:2 |
| 2 | APPLIED | OK | en:5, ur:5 |
| 3 | APPLIED | OK | en:10, ur:10 |
| 4 | APPLIED | OK | en:14, ur:14 |
| 5 | APPLIED | OK | en:34, ur:34; CustomerRepo.cs:171-186 (Master built on new-customer insert, ControlCode = INSTALLMENT_CONTROL_LEDGER = "300", Enum.cs:343); MR.cs:203, 289 |
| 6 | APPLIED | OK | en:41, ur:41; acl-head.ts:520-550 (loop ends on HO if present, else branches[0]) |
| 7 | APPLIED | OK | row removed in both |
| 8 | APPLIED-MODIFIED | OK | Writer's reason is right: acl-head.ts:366-409 rebuilds TableData from Temp by search/column filters and clears `healthIssue`; Refresh (ACL.html:103-104) → getAccountCodeData (acl-head.ts:636-668) → applyFilters. en:44 / ur:44 |
| 9 | APPLIED | OK | en:45, ur:45; ACL.html:97-100, 208 |
| 10 | APPLIED-MODIFIED | **WRONG (added sentence)** | Visibility text OK (ACL.html:523, 530, 533). The added sentence "Both files hold … control name and company" is false for the live PDF: HEAD `setPDFData` (acl-head.ts:795-808) pushes 7 cells per row (`type` before `companyName`) under a 6-column head; jspdf-autotable 3.5.31 builds columns from `head[0]` (node_modules/jspdf-autotable/dist/jspdf.plugin.autotable.js:980, 988-989) and reads body cells only by column index (same file :1459-1467), so cell 7 (`companyName`) is never drawn and the "Company Name" column prints `type` (undefined — no `Type` on MasterVM, ERP.Common/ViewModel/Basic/MasterVM.cs:5-42). Live PDF has **no** company names. → Fix R2-1 |
| 11 | APPLIED | OK | en:51, ur:51; acl-head.ts:39-53 |
| 12 | APPLIED | OK | en:63, ur:63; ACP.html:94-95 |
| 13 | APPLIED-MODIFIED | OK | No `maxlength` on NTN/STRN inputs (ACP.html:113-126); VM.cs:31-35; MC.cs:19 `[ApiController]`; BE grep `SuppressModelStateInvalidFilter|InvalidModelStateResponseFactory|ConfigureApiBehaviorOptions` = 0 hits; Swal `text: error.error.message` (ACP.ts:227-231, 245-249); token.interceptor.ts:62-76 handles only 401 |
| 14 | APPLIED-MODIFIED | OK | add-edit-coa-popup.component.html:224-236 (inside `*ngIf="isPostingLevel"`), .ts:274-275; chart-of-account.component.ts:1202-1203; BE Master Debit/Credit read only in Extension.cs:611-612 (projection). Other FE `debitAmount` templates are ledger-based report rows, not Master |
| 15 | APPLIED | OK | `creditDay: item.creditDays` in br-credit-sale-popup.ts:3206, ho-item-sale-popup:1843, ho-item-sale-return-popup:1829, GRN:761, HO purchase popup:528, HO purchase:765, HO purchase return:603; HeaderRepo.cs:1326, 1395-1396 |
| 16 | APPLIED-MODIFIED | OK | Narrowing is right: `getAccountCode('CREDIT CARD')` reads BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE (branch-item-sale-popup.component.ts:973-980; payment-methods-popup.component.ts:689-705, 1008-1018). FE grep `CREDIT_CARD_PERCENTAGE = `: 7 hits; the only other one, add-edit-cash-receipt-voucher-popup.component.ts:1005, is reached only from a commented-out call (:1048). Prod: default CREDIT CARD account = 12-03-001 (b03-acm-r2d.sql) |
| 17 | APPLIED | OK | en:81, ur:81; ControlRepo.cs HEAD :22-25; ACP.html:209, 222-225; prod NULL control 81,665 / 149,761, no '' values (b03-acm-r2.sql) |
| 18 | APPLIED | OK | en:82, ur:82; company-maintenance.service.ts:14-23 (`search=null` string); CompanyRepo.cs HEAD :59-67; ACP.html:239, 246-249 |
| 19 | APPLIED | OK | ACP.html:21-26, 254-264; ACP.ts:147, 199-212. ChangeLogs is a text column on Masters (b03-acm-r2b.sql) so list rows carry it without Include |
| 20 | APPLIED-MODIFIED | OK | "bring the list back" — Refresh re-applies search still in the box (acl-head.ts:660-662) |
| 21 | APPLIED | OK | acl-head.ts:478-490; Menu 06-001-000 User Maintenance |
| 22 | APPLIED | OK | ACP.ts:332-342 exact *Open Installment A/C from Customer Maintenance!!*; global-settings.component.html:38-41, 3832-3846 labels exact; transaction-checks.config.ts:324 false; Menu 04-004-002 / 07-002-000 "Global Settings" live (b03-acm-w2.sql) |
| 23 | APPLIED | OK | ACP.ts:221, 239 |
| 24 | APPLIED | OK | en:106, ur:106 |
| 25 | APPLIED-MODIFIED | OK | Writer's correction is right: LedgerRepo.cs:1675, 1692 are `WhereIf(ControlCode != ALL …)`; Control/Control Detail Ledger use `string[] ControlCodes.Contains(x.Master.ControlCode)` (LedgerRepo.cs:1176, 1211; ReportService.cs:453-493) → NULL control never matches. Menu 03-002-008, 03-002-009, 03-007-008 |
| 26 | APPLIED | OK | ACP.ts:171; MasterVM.cs has no CreditPercentage |
| 27 | APPLIED | OK | en:133-134, ur:133-134; also en:72/ur:72 "Chart of A/C report" — Menu 03-001-009 |
| 28 | APPLIED-MODIFIED | **OVER-GENERAL** | "card accounts hold 0.174 or 0.928" is not true of the very account the point is about: 12-03-001 (the default CREDIT CARD account) holds 0.174 in 42 branches, 18 in 12, 0.928 in 2 (b03-acm-r2d.sql); other card-named accounts also hold 18 (12-01-011 CREDIT CARD SLIP SALE ×22, b03-acm-r2c.sql). Dropping "from old data" is right. → Fix R2-2 |
| 29 | APPLIED | OK | whole-solution grep `\bCardPercentage\b` / `cardPercentage`: MR.cs:250 (pass-through), 416 (import), Extension.cs:620, MasterVM.cs:17, MasterDVM.cs:77, two form controls with no input; 37 non-zero (b03-acm-r2c.sql) |
| 30 | APPLIED-MODIFIED | OK | en:143 / ur:143 neither states the bug nor says it is fixed; true per `git diff` of ACL.ts. (Correction to my round-1 §3 item 11: at HEAD the company names are not in an extra column — they are dropped entirely; see fix 10.) |
| 31 | APPLIED-MODIFIED | OK except ur:141 | section present; ur:141 carries the same over-general data as en:141 → Fix R2-2 |

### New-claims audit

All "New claims" lines were re-checked against the cited code. All hold except:
- "§4 Download: both files hold current list rows with code, description, control code, control name, company" — WRONG for the live PDF (see fix 10 row above).
- "§10 Tax %: card accounts 0.174 / 0.928, most others 18" — OVER-GENERAL (see fix 28 row above).

### End-to-end re-read

- EN/UR parity: same facts and messages section by section (ur:12-143 vs en:12-143). Messages are quoted in English in both. Urdu is plain spoken and keeps software terms in English.
- Message strings: all quoted strings match the code exactly (ACP.ts:196, 221, 239, 340, 358; MR.cs:201, 204, 236, 297, 309, 319; acl-head.ts:44, 351 (quoted as a shortened prefix), 481, 488; ACP.html:224, 248; global-settings.component.html:40, 3834, 3838).
- Safety: no secrets, connection strings or code paths in either guide.
- No other unproven statements found.

VERDICT: FAIL

FIX LIST

R2-1. en:47, inside the Download row. Exact current text: `Both files hold the accounts now in the list (after search and filters): code, description, control code, control name and company.` → replacement: `Both files hold the accounts now in the list (after search and filters), with code, description, control code and control name; the Excel file also has the company.`
ur:47, inside the Download row. Exact current text: `دونوں فائلوں میں وہی کھاتے آتے ہیں جو اِس وقت لسٹ میں ہیں (Search اور فلٹر کے بعد): کوڈ، نام، Control کوڈ، Control کا نام اور Company۔` → replacement: `دونوں فائلوں میں وہی کھاتے آتے ہیں جو اِس وقت لسٹ میں ہیں (Search اور فلٹر کے بعد)، کوڈ، نام، Control کوڈ اور Control کے نام کے ساتھ؛ Excel میں Company بھی آتی ہے۔`
Proof: acl-head.ts:735-743, 765 (Excel has Company_Name); acl-head.ts:795-808, 836 (PDF: 6 headers, 7 cells, `type` before `companyName`); jspdf-autotable 3.5.31 dist/jspdf.plugin.autotable.js:980, 988-989 (columns from head[0]), 1459-1467 (body cell read by column index only → 7th cell dropped). The replacement is true at HEAD and after the pending ACL.ts fix. en:143 / ur:143 already cover the PDF check after deploy.

R2-2. en:141. Exact current text: `- **Tax %** is used as the card-charges percentage of the default credit-card account (card accounts hold 0.174 or 0.928; most other accounts hold 18). Is "Tax %" the right label for this box?` → replacement: `- **Tax %** is used as the card-charges percentage of the default credit-card account, 12-03-001 (it holds 0.174 in 42 branches, 0.928 in 2 and 18 in 12; most other accounts hold 18). Is "Tax %" the right label for this box, and should card charges in those 12 branches really start at 18?`
ur:141. Exact current text: `- **Tax %** پہلے سے لگے credit card والے کھاتے میں card charges کا فیصد بنتا ہے (کارڈ کے کھاتوں میں 0.174 یا 0.928 ہے؛ باقی زیادہ تر کھاتوں میں 18)۔ کیا اِس خانے کا نام "Tax %" ٹھیک ہے؟` → replacement: `- **Tax %** پہلے سے لگے credit card والے کھاتے، 12-03-001، میں card charges کا فیصد بنتا ہے (یہ 42 برانچوں میں 0.174، 2 میں 0.928 اور 12 میں 18 ہے؛ باقی زیادہ تر کھاتوں میں 18)۔ کیا اِس خانے کا نام "Tax %" ٹھیک ہے، اور کیا اُن 12 برانچوں میں card charges واقعی 18 سے شروع ہونے چاہئیں؟`
Proof: b03-acm-r2d.sql (GlobalVariables BY_DEFAULT_PAYMENT_ACCOUNTS_FOR_SALE: CREDIT CARD = 12-03-001; Masters 12-03-001 Tax %: 0.174 ×42, 18 ×12, 0.928 ×2); b03-acm-r2c.sql (Tax % = 18 on 115,724 of 149,761); payment-methods-popup.component.ts:689-705, 1008-1018; branch-item-sale-popup.component.ts:973-980.

Counts (round 2): 31 items → OK 29, WRONG 1 (fix 10 added sentence), OVER-GENERAL 1 (fix 28 data, also ur via 31); new fixes 2 (each EN + UR).
