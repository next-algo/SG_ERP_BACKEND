# Check — 21-control-code-maintenance (Control Code Maintenance)

Path legend
- FE = D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app
- BE = D:/ERP/STM ERP/STM_ERP_BACKEND
- CL = FE views/files/basic-maintenance/control-code-maintenance/control-code-maintenance.component.(ts|html)
- CP = FE views/files/basic-maintenance/control-code-maintenance/add-edit-control-code-popup/add-edit-control-code-popup.component.(ts|html)
- CR = BE ERP.Repository/Repository/Basic/Control/ControlRepo.cs
- ACL = FE views/files/account-code-maintenance/account-code-maintenance.component.(ts|html)
- ACP = FE views/files/account-code-maintenance/add-edit-ac-popup/add-edit-ac-popup.component.(ts|html)
- SVP = BE ERP.Repository/Sql/StockVsPayable.sql
- SQL helpers: menu.sql, ctl.sql, ctl2.sql, ctl3.sql, ctl4.sql, ctl5.sql, rel.sql, bs.sql, um.sql

Table saved to: `Controls` (BE ERP.Repository/Model/Domain/Control.cs: Code[4], Name[40], CompanyCode[4] FK → Companies). FE `api/Control/*` (FE shared/services/maintenance/basic-maintenance/control/control.service.ts:18-45) → ControlController (BE ERP/Controllers/Files/Basic/ControlController.cs:39-144) → ControlService → CR. Readers of `Controls` / `ControlCode` (whole-solution grep `\.ControlCode\b`, `"Controls"`, `Control\??\.Company`, `INSTALLMENT_CONTROL_LEDGER`, `--include=*.cs --include=*.sql`, FE `ControlCode` / `'300'`): `Masters.ControlCode` (Domain/Master.cs:37-40), `Companies.ControlCode` (Domain/Company.cs:22-24), CustomerRepo.cs:178, LedgerRepo.cs:327-336,1163-1171,1622-1665 (control ledger / balance reports), SVP:139-153 (Stock Vs Payable Report, via ItemRepo.cs:4083-4115), AccountCodeUpdationRepo.cs:450,480.

Prod facts re-checked (ctl.sql, ctl2.sql, ctl3.sql, ctl4.sql, ctl5.sql):
- 196 controls: 195 Active, 1 In-Active (002 PEL COMPANY), none deleted; all codes numeric; lowest 001, **highest 999**.
- 99 controls have a company.
- Names: 001–138 are mostly supplier/brand names (DAWLANCE COMPANY, PEL COMPANY, WAVES SINGER PAKISTAN LTD, LG CO. MOMIN, HAIER PAKISTAN (PVT) LTD., …); also bank groups (275 LAHORE CENTRE BANKS, 276 LAHORE LEASING CENTRE BANKS), 136 STM EMPLOYEES, customer groups 510–519 (TM CUSTOMER A/C …), plus person names 201–232 and several "." rows. "Mostly suppliers and brands" holds.
- 300 = INSTALLMENT CONTROL LEDGER, Active, no company, 66,249 accounts under it.
- Accounts (Masters, not deleted): 81,558 of 149,350 have **no control**; current year 2026-2027: 1,498 of 6,321.
- 183 controls created in 2023, 7 in 2024, 6 in 2026.
- Menu: no "Balance Sheet" row at all (bs.sql); "Control Detail Ledger" is the menu name (ctl.sql).

## 1. Statement audit

| # | Sentence (short) | Verdict | Evidence | Note |
|---|---|---|---|---|
| 1 | "A control code is the heading that a group of accounts sits under" | OK | Master.cs:37-40; ACP.html:200-216 | |
| 2 | "Every account in Account Code Maintenance belongs to one control" | WRONG | ACP.ts:176 `controlCode` has no validator; ctl3.sql/ctl4.sql: 81,558 of 149,350 accounts (1,498 of 6,321 this year) have none | the doc itself later asks "What happens if an account has no control?" |
| 3 | "controls are mostly suppliers and brands (Dawlance, PEL, Waves Singer, LG, Haier…)" | OK | ctl2.sql | PEL COMPANY (002) is the one In-Active control |
| 4 | "along with headings such as bank groups, employees and customer groups" | OK | ctl2.sql (275, 276, 136, 510-519) | |
| 5 | "Control 300 — Installment Control Ledger is the one the software uses by name" | OVER-GENERAL | BE ERP.Common/Enum/Enum.cs:342 `INSTALLMENT_CONTROL_LEDGER = "300"`; only use CustomerRepo.cs:178 | used by its **code** "300", not by name; it is the only control code hard-coded (grep) |
| 6 | "every installment customer account created from Customer Maintenance is filed under it" | OK | CustomerRepo.cs:151-185 (new Master with ControlCode 300); FE shared/services/maintenance/customer/customer.service.ts:35 | |
| 7 | "Controls are what make the ledgers and the trial balance add up into meaningful groups" | WRONG | LedgerRepo.cs:1221-1550 (TrialBalance) never reads ControlCode (all 8 ControlCode hits are at 327-1665 in the control functions); balance-sheet.component.ts has no control filter | controls group only the Control Ledger / Control Detail Ledger / Control Code Balance Report |
| 8 | "Head Office accounts staff." | n/a | — | role |
| 9 | "Controls are set up once and changed rarely" | UNPROVEN | ctl5.sql: 186 of 196 rows have a ModificationDate | "added rarely" is supported (13 since the 2023 load); "changed rarely" is not |
| 10 | "Add New, chips with counts, refresh and search" | WRONG | CL.html:65-69 refresh commented out; CL.html:13-26 a **Filters** button exists and is not mentioned | |
| 11 | "Columns: Sr#, Code, Control Code Description, Company Name, Status, Action" | WRONG | CL.html:102 `Name`, CL.html:105 `Company` | names in CL.ts:169-173 (`Cols`) are not what the header shows |
| 12 | Code "Required: Yes", "Three digits" | OK | CP.ts:134; CP.ts:52; Enum.cs:311 | |
| 13 | "filled in by the system when adding — the highest code already used plus one" | WRONG (in prod) | CR:62-81: next code longer than 3 digits → `null` (CR:74-75); prod max code 999 (ctl.sql) → GetNextCode returns null; CP.ts:151-158 leaves Code empty and `codeAvailability=false`; Save disabled while `codeAvailability == false` (CP.html:126) | today the box is empty; the user must type a free code (e.g. 129, 139…) |
| 14 | "It is read-only when editing" | OVER-GENERAL | CP.html:29 (box hidden in Edit/View); CP.html:12; CR:109-130 (Code never updated) | |
| 15 | "Control Code Description — Required, Maximum 40 characters" | WRONG (label) | CP.html:54 label is `Name`; CP.ts:135 required + maxLength 40 is right | |
| 16 | "Company — No. The company this control belongs to" | OK | CP.ts:137 (no validator); CP.html:74-89 | |
| 17 | "It is stored and shown in the list, but no rule in the software depends on it" | WRONG | SVP:139-153: payable per company = ledgers of accounts whose control's `CompanyCode` is that company; controls with no company are excluded (`ctl."CompanyCode" IS NOT NULL`) | Stock Vs Payable Report (Menu 03-003-028 / 03-007-012) |
| 18 | "Status — Active or In-Active" | OK | CP.html:97-110; CP.ts:225-236 | new control saved Active (form sends 1) |
| 19 | "The list loads up to 10,000 controls" | OK | CL.ts:299 | |
| 20 | "Delete is shown only to a Super Admin" | OK | CL.html:147,221 | |
| 21 | *Mandatory Fields Required!* = "Code or description is empty" | OVER-GENERAL | CP.ts:134-135,219-222 | also when name > 40 chars; field is called Name |
| 22 | *The Code Already Exist!!* = "Another control uses this code" | OK | CP.ts:190-200; CR:83-88 | |
| 23 | What to do: "Use the code the system suggests" | WRONG | §1 #13 | the system suggests nothing now |
| 24 | *Access Denied* | OK | CL.ts:152-163 | |
| 24a | "Ask for the right in User Rights" | WRONG (name) | um.sql; add-edit-user-form.component.html:422-426 | |
| 25 | "Do I need to create a control often? No." | OK | ctl5.sql (13 added since 2023) | |
| 26 | "Controls are the backbone of the chart of accounts and are normally set up once. Day-to-day work is adding accounts under an existing control." | UNPROVEN | — | business statement; and "backbone" conflicts with 81,558 accounts having none |
| 27 | "If an account has no control … will not sit in the right group in the ledgers and the control reports" | OVER-GENERAL | LedgerRepo.cs:336,1171,1633,1650,1665 | only the control reports filter by control; normal ledgers are not affected |
| 28 | "Account Code Maintenance has a health check that finds accounts with no control" | OK | ACL.html:89-93,139; ACL.ts:319-338 | menu name is "A/C Maintenance" (rel.sql) |
| 29 | "Can I move a control to another company? Yes, by editing it" | OK | CR:122 | |
| 30 | "… because every account under it moves with it" | WRONG | Master.cs:25 accounts have their own `CompanyCode`, untouched by CR:109-130 | only effect: Stock Vs Payable Report moves that control's payable to the new company (SVP:141,153) |
| 31 | Related: "Account Code Maintenance — accounts sit under these controls" | OK (name: see §2) | ACP.html:200-216 | its "Add Control Code" button opens this screen's form (ACP.html:216; ACP.ts:13) |
| 32 | Related: "Control Ledger, Control Detailed Ledger, Control Code Balance Report" | OK (name: see §2) | LedgerRepo.cs:327-1665 | |
| 33 | Related: "Trial Balance and Balance Sheet" | WRONG | #7; bs.sql (no Balance Sheet menu row) | not related; Customer Maintenance and Stock Vs Payable Report are |
| 34 | Points to confirm: "Should the guide list the main controls by name…?" | — | editorial | see §4 |

Totals: WRONG 11 (#2, #7, #10, #11, #13, #15, #17, #23, #24a, #30, #33); OVER-GENERAL 4 (#5, #14, #21, #27); UNPROVEN 2 (#9, #26); OK 16 (#1, #3, #4, #6, #12, #16, #18, #19, #20, #22, #24, #25, #28, #29, #31, #32).

## 2. Exact strings

| Item | Doc | Code / Menu | Result |
|---|---|---|---|
| `screen` | Control Code Maintenance | Menu 01-012-006 | OK |
| `mcode` (en L5 / ur L5) | TBD … / TBD | 01-012-006, only live row | MISMATCH |
| `route` | /files/control-code-maintenance | FE app.routing.ts:58 + files-routing.ts:97 | OK (sidebar link /files/basic-maintenance/control-code-maintenance also works) |
| `area` | Files | Menu 01-000-000 → 01-012-000 | OK |
| columns "Control Code Description", "Company Name" | | CL.html:102 "Name", CL.html:105 "Company" | MISMATCH (2) |
| field "Control Code Description" | | CP.html:54 "Name" | MISMATCH |
| field "Company" | | CP.html:74 | OK |
| messages *Mandatory Fields Required!*, *The Code Already Exist!!*, *Access Denied* | | CP.ts:221, CP.ts:196, CL.ts:155,162 | OK |
| "User Rights" | | no such screen | MISMATCH |
| "Account Code Maintenance" (L14, L55, L62) | | Menu 01-004-000 "A/C Maintenance" | MISMATCH |
| "Control Detailed Ledger" | | Menu 03-002-009 "Control Detail Ledger" | MISMATCH |
| "Control Ledger", "Control Code Balance Report", "Customer Maintenance", "Trial Balance" | | Menu 03-002-008, 03-007-008, 01-013-000, 03-012-001 | OK |
| "Balance Sheet" | | no Menu row (bs.sql) | MISMATCH |
| "Installment Control Ledger" | | DB name "INSTALLMENT CONTROL LEDGER" | OK (case only) |

String mismatches: 8 (mcode, 2 columns, field label, User Rights, A/C Maintenance, Control Detail Ledger, Balance Sheet).

## 3. Missed behaviour
1. **Filters** button: Status All / Active / Non-Active, reloads the list from the server; a chip shows the chosen status (CL.html:13-26; CL.ts:187-191; apply-filters-popup.component.html:874-883; CR:56-57).
2. After Add / Edit the list is not reloaded; the row is put in place on screen (CL.ts:220-242). Bug: after editing while a chip or search is active, `Temp[index]` (CL.ts:241) replaces the wrong row of the unfiltered list until the page is reloaded — reviewer point.
3. Name turns to capitals while typing (CP.html:57-58).
4. Save is off until a change is made and while the code is not free (CP.html:126); Enter saves (CP.html:24).
5. Company box has a search and a "Clear" option (CP.html:74-89).
6. Texts: *New Control Code Added Successfully!* (CP.ts:263), *Control Code (code) Updated Successfully!* (CP.ts:245), confirm *You want to delete this Control Code* (CL.ts:324), *Control Code (code) Deleted Successfully!* (CL.ts:338, leading space in code).
7. Server duplicate on Save: *Code Already Exist!* (CR:92-95).
8. Delete has no in-use check (CL delete → CR:109-130 sets Status 5) — e.g. 300 has 66,249 accounts.
9. An In-Active control is not offered in the Control A/C list of A/C Maintenance (ACL.ts:698 `filterDescription = ''` → CR:23-25 Active only).
10. A/C Maintenance has an "Add Control Code" button next to Control A/C that opens this form (ACP.html:216).
11. Companies also point to a control (Company.cs:22-24, CompanyRepo.cs:181) — Company Maintenance has its own Control field.
12. Ctrl+C blocked *You are Not Allowed to Copy the Content!* without both Print and Excel rights (CL.ts:33-39).
13. View / Edit / Add New need View / Edit / Insert rights (CL.html:8,139-147).

## 4. Points to confirm
- "Should the guide list the main controls by name…?" — editorial, code cannot answer. Data for the reviewer: 196 controls, 001–138 mostly supplier/brand names; listing all is not practical. Leave open.
- Suggested new points: (a) code 999 is used, so no code is ever suggested again — is 999 (IZONE AR TRADING, 411 accounts) meant to be the last code? (b) Delete has no in-use check. (c) Edit-while-filtered list bug (§3.2).

## 5. English–Urdu parity

| # | EN | UR line | Mismatch |
|---|---|---|---|
| P1 | L5 mcode | ur L5 `mcode: TBD` | wrong in both |
| P2 | L36 Company "…It is stored and shown in the list, but no rule in the software depends on it." | ur L36 `یہ Control کس کمپنی کا ہے۔` | second sentence dropped (EN is wrong anyway; align after fix) |
| P3 | L39 "The list loads up to 10,000 controls. Delete is shown only to a **Super Admin**." | — | dropped in Urdu |
| P4 | L66-68 Points to confirm | — | section dropped |
| P5 | L55 "Account Code Maintenance has a health check" | ur L53 `Account Code Maintenance کا Health بٹن` | adds "button" name "Health" — the button has no text, tooltip is "Data health check" (ACL.html:91) |

Parity mismatches: 5.

## 6. Safety
No secrets, tokens, connection strings or code paths. Clean.

## 7. VERDICT: FAIL

FIX LIST
1. en L5 `mcode: TBD — take from the Menu table in production` → `mcode: 01-012-006`; ur L5 `mcode: TBD` → `mcode: 01-012-006` (menu.sql).
2. en L14 — "A control code is the heading that a group of accounts sits under. Every account in Account Code Maintenance belongs to one control." → "A control code is the heading that a group of accounts sits under. In A/C Maintenance each account can be put under one control (the Control A/C box, which can also be left empty)." (ACP.ts:176; ACP.html:200; ctl3.sql). ur L14 — "Control وہ عنوان ہے جس کے نیچے کھاتوں کا ایک گروپ آتا ہے۔ Account Code Maintenance میں بننے والا ہر کھاتہ کسی نہ کسی Control کے نیچے آتا ہے۔" → "Control وہ عنوان ہے جس کے نیچے کھاتوں کا ایک گروپ آتا ہے۔ A/C Maintenance میں ہر کھاتے کو ایک Control کے نیچے رکھا جا سکتا ہے (Control A/C کا خانہ، جو خالی بھی چھوڑا جا سکتا ہے)۔"
3. en L16 — "Control **300 — Installment Control Ledger** is the one the software uses by name: every installment customer account created from Customer Maintenance is filed under it." → "Control **300 — INSTALLMENT CONTROL LEDGER** is the only control the software uses by its code: every installment customer account created from Customer Maintenance is put under it." (Enum.cs:342; CustomerRepo.cs:178). ur L16 — "Control **300 — Installment Control Ledger** وہ ہے جسے سافٹ ویئر نام سے پہچانتا ہے:" → "Control **300 — INSTALLMENT CONTROL LEDGER** واحد Control ہے جسے سافٹ ویئر اُس کے کوڈ سے پہچانتا ہے:" (rest of the line unchanged).
4. en L18 — "Controls are what make the ledgers and the trial balance add up into meaningful groups." → "Controls group accounts in the Control Ledger, Control Detail Ledger and Control Code Balance Report. The company set on a control is used by the Stock Vs Payable Report." (LedgerRepo.cs:327-1665; SVP:139-153; LedgerRepo.cs:1221-1550 has no control). ur L18 — "Control ہی کی وجہ سے Ledger اور Trial Balance میں چیزیں صحیح گروپ میں جمع ہوتی ہیں۔" → "Control کے حساب سے کھاتے Control Ledger، Control Detail Ledger اور Control Code Balance Report میں گروپ ہوتے ہیں۔ Control پر لگی Company کو Stock Vs Payable Report استعمال کرتی ہے۔"
5. en L22 — "Head Office accounts staff. Controls are set up once and changed rarely." → "Head Office accounts staff. New controls are added rarely." (ctl5.sql). ur L22 — "ہیڈ آفس کا اکاؤنٹس عملہ۔ Control ایک بار بنتے ہیں اور کم ہی بدلتے ہیں۔" → "ہیڈ آفس کا اکاؤنٹس عملہ۔ نئے Control کم ہی بنتے ہیں۔"
6. en L26 — "Add New, the All / Active / In-Active chips with counts, refresh and search." → "Add New (needs the Insert right), Filters (Status: All, Active or Non-Active — reloads the list), the All / Active / In-Active chips with counts, and search by code, name or company." (CL.html:8,13-26,65-71). ur L26 — "Add New، All / Active / In-Active والے chips، Refresh اور Search۔" → "Add New (Insert کا حق چاہیے)، Filters (Status: All، Active یا Non-Active — لسٹ دوبارہ لوڈ کرتا ہے)، All / Active / In-Active والے chips گنتی کے ساتھ، اور code، name یا company سے Search۔"
7. en L28 — "**Columns:** Sr#, Code, Control Code Description, Company Name, Status, Action." → "**Columns:** Sr#, Code, Name, Company, Status, Action. In Action: View (needs the View right), Edit (needs the Edit right) and Delete." (CL.html:102,105,139-147). ur L28 — "**کالم:** Sr#، Code، Control Code Description، Company Name، Status، Action۔" → "**کالم:** Sr#، Code، Name، Company، Status، Action۔ Action میں: View (View کا حق)، Edit (Edit کا حق) اور Delete۔"
8. en L34 — "| Code | Yes | Three digits, filled in by the system when adding — the highest code already used plus one. It is read-only when editing. |" → "| Code | Yes | Three digits. The system fills in the highest code used plus one, but only up to 999 — and 999 is already used, so today the box stays empty: type a free three-digit code yourself. It is checked when you leave the box, and Save stays off until the code is free. When editing, the Code box is not shown and the code cannot be changed. |" (CR:62-81; ctl.sql; CP.ts:151-158; CP.html:29,126). ur L34 — "| Code | ہاں | تین ہندسے، نیا بناتے وقت سسٹم خود ڈالتا ہے — سب سے بڑے استعمال شدہ کوڈ کے بعد والا نمبر۔ Edit میں صرف پڑھنے کے لیے۔ |" → "| Code | ہاں | تین ہندسے۔ سسٹم سب سے بڑے کوڈ کے بعد والا نمبر ڈالتا ہے، مگر صرف 999 تک — اور 999 پہلے سے استعمال میں ہے، اِس لیے ابھی یہ خانہ خالی آتا ہے: کوئی خالی تین ہندسوں والا کوڈ خود لکھیں۔ خانے سے نکلتے ہی چیک ہوتا ہے، اور جب تک کوڈ خالی (available) نہ ہو Save بند رہتا ہے۔ Edit میں Code کا خانہ نہیں آتا اور کوڈ بدلا نہیں جا سکتا۔ |"
9. en L35 — "| Control Code Description | Yes | Maximum 40 characters. |" → "| Name | Yes | Maximum 40 characters. Letters change to capitals as you type. |" (CP.html:54-58; CP.ts:135). ur L35 — "| Control Code Description | ہاں | 40 حروف تک۔ |" → "| Name | ہاں | 40 حروف تک۔ لکھتے ہوئے حروف خود بڑے (capital) ہو جاتے ہیں۔ |"
10. en L36 — "| Company | No | The company this control belongs to. It is stored and shown in the list, but no rule in the software depends on it. |" → "| Company | No | The company this control belongs to. It is shown in the list. The Stock Vs Payable Report uses it: the payable of the accounts under this control is counted for this company, and controls with no company are left out of that report's payable. |" (SVP:139-153). ur L36 — "| Company | نہیں | یہ Control کس کمپنی کا ہے۔ |" → "| Company | نہیں | یہ Control کس کمپنی کا ہے۔ لسٹ میں دکھتی ہے۔ Stock Vs Payable Report اِسے استعمال کرتی ہے: اِس Control کے نیچے والے کھاتوں کا payable اِسی کمپنی میں گنا جاتا ہے، اور جس Control کی کمپنی نہ ہو وہ اُس رپورٹ کے payable میں نہیں آتا۔ |"
11. en L37 — "| Status | — | Active or In-Active. |" → "| Status | — | Active or In-Active. A new control is saved as Active; the switch appears when editing. An In-Active control is no longer offered in the Control A/C list of A/C Maintenance. |" (CP.html:97; CP.ts:225-236; ACL.ts:698; CR:23-25). ur L37 — "| Status | — | Active یا In-Active۔ |" → "| Status | — | Active یا In-Active۔ نیا Control Active محفوظ ہوتا ہے؛ بٹن Edit میں آتا ہے۔ In-Active Control، A/C Maintenance کی Control A/C لسٹ میں نہیں آتا۔ |"
12. ur after L37 — add the dropped line "لسٹ زیادہ سے زیادہ 10,000 Control لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے۔" (CL.ts:299; CL.html:147).
13. en L45 — "| *Mandatory Fields Required!* | Code or description is empty. |" → "| *Mandatory Fields Required!* | Code or name is empty, or the name is longer than 40 characters. |" (CP.ts:134-135,219-222). ur L43 — "کوڈ یا نام خالی ہے۔" → "کوڈ یا نام خالی ہے، یا نام 40 حروف سے لمبا ہے۔"
14. en L46 — "| *The Code Already Exist!!* | Another control uses this code. | Use the code the system suggests. |" → "| *The Code Already Exist!!* | Another control uses this code. | Type a different code. |" (§1 #13). ur L44 — "سسٹم والا کوڈ لے لیں۔" → "کوئی دوسرا کوڈ لکھیں۔"
15. en after L46 — add "| *Code Already Exist!* | On Save, the code was already taken. | Type a different code. |" (CR:92-95). ur after L44 — add "| *Code Already Exist!* | Save پر پتا چلا کہ یہ کوڈ پہلے سے لیا ہوا ہے۔ | دوسرا کوڈ لکھیں۔ |"
16. en L47 — "Ask for the right in User Rights." → "Ask an administrator for the View right on this screen (User Maintenance → Privileges)." ur L45 — "User Rights میں حق دلوائیں۔" → "ایڈمن سے اِس اسکرین کا View حق دلوائیں (User Maintenance → Privileges)۔"
17. en L52 — "No. Controls are the backbone of the chart of accounts and are normally set up once. Day-to-day work is adding accounts under an existing control." → "No. New controls are added rarely. Accounts are added in A/C Maintenance and put under an existing control." (ctl5.sql; ACP.html:200). ur L50 — "نہیں۔ Control کھاتوں کے ڈھانچے کی بنیاد ہیں اور عام طور پر ایک بار سیٹ ہو جاتے ہیں۔ روز کا کام یہ ہے کہ پہلے سے موجود Control کے نیچے کھاتے بنائے جائیں۔" → "نہیں۔ نئے Control کم ہی بنتے ہیں۔ کھاتے A/C Maintenance میں بنتے ہیں اور پہلے سے موجود Control کے نیچے رکھے جاتے ہیں۔"
18. en L55 — "It will not sit in the right group in the ledgers and the control reports. Account Code Maintenance has a health check that finds accounts with no control." → "It does not appear in the Control Ledger, Control Detail Ledger or Control Code Balance Report. A/C Maintenance has a data health check that finds accounts with no control." (LedgerRepo.cs:336,1171,1633-1665; ACL.html:89-93,139). ur L53 — "وہ کھاتہ Ledger اور Control والی رپورٹوں میں صحیح گروپ میں نہیں آئے گا۔ Account Code Maintenance کا Health بٹن ایسے کھاتے پکڑ لیتا ہے۔" → "وہ کھاتہ Control Ledger، Control Detail Ledger اور Control Code Balance Report میں نہیں آئے گا۔ A/C Maintenance کا data health check ایسے کھاتے ڈھونڈ لیتا ہے۔"
19. en L58 — "Yes, by editing it — but check with accounts first, because every account under it moves with it." → "Yes, by editing it. The accounts under it keep their own company; what changes is the Stock Vs Payable Report, where the payable of every account under this control moves to the new company. Check with accounts first." (CR:122; Master.cs:25; SVP:141,153). ur L56 — "ہاں، Edit کر کے — مگر پہلے اکاؤنٹس والوں سے پوچھ لیں، کیونکہ اُس کے نیچے کے سارے کھاتے ساتھ چلے جائیں گے۔" → "ہاں، Edit کر کے۔ نیچے والے کھاتوں کی اپنی کمپنی وہی رہتی ہے؛ فرق Stock Vs Payable Report میں آتا ہے، جہاں اِس Control کے سارے کھاتوں کا payable نئی کمپنی میں چلا جاتا ہے۔ پہلے اکاؤنٹس والوں سے پوچھ لیں۔"
20. en L62 — "- Account Code Maintenance — accounts sit under these controls." → "- A/C Maintenance — accounts are put under these controls; its Add Control Code button opens this screen's form." (rel.sql; ACP.html:216). ur L60 — "- Account Code Maintenance — کھاتے اِنہی Control کے نیچے آتے ہیں۔" → "- A/C Maintenance — کھاتے اِنہی Control کے نیچے رکھے جاتے ہیں؛ وہاں کا Add Control Code بٹن یہی فارم کھولتا ہے۔"
21. en L63 — "- Control Ledger, Control Detailed Ledger, Control Code Balance Report." → "- Control Ledger, Control Detail Ledger, Control Code Balance Report." (ctl.sql). ur L61 — "Control Detailed Ledger" → "Control Detail Ledger".
22. en L64 — "- Trial Balance and Balance Sheet." → "- Customer Maintenance — every new customer account is put under control 300.\n- Stock Vs Payable Report — uses the company set on each control." (CustomerRepo.cs:178; SVP:139-153; bs.sql). ur L62 — "- Trial Balance اور Balance Sheet۔" → "- Customer Maintenance — ہر نئے کسٹمر کا کھاتہ Control 300 کے نیچے جاتا ہے۔\n- Stock Vs Payable Report — ہر Control پر لگی Company استعمال کرتی ہے۔"
23. en L68 — keep the open question and add: "- Code 999 is already used, so the system can no longer suggest a code; is 999 (IZONE AR TRADING) meant to be the last code?\n- Delete does not check whether accounts are under the control (300 has 66,249 accounts). Should it be blocked?\n- After editing a row while a chip or search is active, another row of the full list is replaced on screen until the page is reloaded." (ctl.sql, ctl2.sql; CR:109-130; CL.ts:241). ur end — add "## ریویو کرنے والے سے تصدیق" with the same four points in Urdu: "- کیا گائیڈ میں اہم Control نام سے لکھے جائیں، اب جب پتا ہے کہ زیادہ تر سپلائر اور برانڈ کے نام ہیں؟\n- کوڈ 999 استعمال ہو چکا ہے، اِس لیے سسٹم اب کوئی کوڈ نہیں بتا سکتا؛ کیا 999 (IZONE AR TRADING) آخری کوڈ ہونا تھا؟\n- Delete یہ نہیں دیکھتا کہ Control کے نیچے کھاتے ہیں یا نہیں (300 کے نیچے 66,249 کھاتے ہیں)۔ کیا اِسے روکنا چاہیے؟\n- chip یا Search لگا ہو اور کوئی row Edit کریں، تو پوری لسٹ میں کوئی دوسری row بدل جاتی ہے جب تک صفحہ دوبارہ لوڈ نہ ہو۔"

## Round 2

Inputs: en/21-control-code-maintenance.md, ur/21-control-code-maintenance.md, 21-control-code-maintenance-changes.md (23 items: 19 APPLIED, 4 APPLIED-MODIFIED, 0 REJECTED), ctl6.sql, ctl7.sql.

### R2.1 Round-1 FIX LIST applied?
Fixes 1-7, 9-17 and 19-22 are applied exactly in en and ur: mcode L5/L5; L14; L16; L18; L22; L26; L28; L37; L38; L39; ur L41; L47; L48; L49; L50; L56; L62; L66; L67; L68-69.
APPLIED-MODIFIED, all re-checked:
- **#8 (L36)** — accepted, and it corrects my round-1 text. The Save button is off while `codeAvailability == false` (CP.html:126). But the form's `(keydown.enter)` calls onSaveClick directly (CP.html:24), and onSaveClick (CP.ts:218-276) only tests `itemForm.invalid`, not codeAvailability. So a taken code that is typed and saved with Enter goes to the server and is refused (ControlRepo.cs:92-95). My "Save stays off until the code is free" was over-general.
- **#18 (L59)** — accepted, and it corrects my round-1 text. In the Control Code Balance Report the control filter is only applied when a control is chosen: `WhereIf(ControlCode.ToUpper() != ALLDATA, …)` at LedgerRepo.cs:1633,1650,1665. With "All", accounts with no control are included. In the Control Ledger and Control Detail Ledger, `ControlCode.Contains(x.Master.ControlCode)` (LedgerRepo.cs:336,1171) never matches a NULL control, and ctl7.sql shows every no-control account is NULL, none ''. My round-1 "does not appear in the Control Code Balance Report" was over-general.
- **#23 (L73-76)** — accepted. ctl6.sql re-run: 300 has 66,290 accounts, so "more than 66,000" is correct. 999 = IZONE AR TRADING. The bug wording is exact: CL.ts:238-242 writes `TableData[index]` and `Temp[index]`, where index is the row in the filtered table (CL.html:144) and Temp is the unfiltered list. applyFilters rebuilds the table from Temp (CL.ts:102-125), so the wrong row appears when the chip or search changes. A page reload or Filters → onSearchClick (CL.ts:283) clears it.
- **#6 (L26), the chip disagreement — the Writer's reason is wrong.** This screen sets `PERMISSIONS_FOR_REPORT = FilterPermissionsEnum.Status`, which is `"AANStatus"` (CL.ts:187-191; FilterPermissions.ts:34). `findStringInString` is a substring test on that string (apply-filters-popup.component.ts:3109-3111):
  - The `ListStatus` branch the Writer cited (lines 721-733, which write `filteredAccountStatusName`) does **not** run here, because "aanstatus" does not contain "liststatus".
  - The branch that runs is the `Status` one at lines 896-907. It sets `globalStoreService.filteredStatusName` to "Active", "Non-Active" or "All".
  - The chip reads `filteredStatusName` and is shown when it is not 'All' (CL.html:20-25, tooltip "A/C Status: …").

  So after Active or Non-Active is chosen, a chip with that word does appear, and my round-1 §3.1 was right. Not adding it is an omission, not an error. My fix #6 text never asked for the chip, so fix #6 is applied as written. The addition is optional (item 1 below).

### R2.2 New claims audited
| Claim | Verdict | Evidence |
|---|---|---|
| L30 list not reloaded after Add/Edit; new control at top; edited row changed in place | OK | CL.ts:220-242 (`// this.onSearchClick()` commented; `Temp.unshift(res)`; `TableData[index] = res`); ControlVM keeps CompanyName (AutoMappingProfiles.cs:130-133) |
| L36 code empty today; Save button off until available; Enter still tries; taken code refused | OK | ControlRepo.cs:62-81; Enum.cs:311; ctl6.sql (max 999); CP.ts:148-158; CP.html:24,126; ControlRepo.cs:92-95 |
| L38 Company drives Stock Vs Payable; no-company controls left out | OK | StockVsPayable.sql:140-153 |
| L39 new control Active; switch in Edit; In-Active not in A/C Maintenance list | OK | CP.ts:136-138,225-236; CP.html:97; account-code-maintenance.component.ts:698 → ControlRepo.cs:23-25 |
| L41 Delete does not check accounts | OK | CL.ts:322-345 (status 5 via update); ControlRepo.cs:109-130 |
| L51 Ctrl+C row | OK | CL.ts:33-39 |
| L59 ledgers / Balance Report "for a chosen control"; health check | OK | as #18 above; account-code-maintenance.component.html:89-93,139 |
| L62 accounts keep own company | OK | ControlRepo.cs:121-123; Master.cs:25 |
| L66 Add Control Code button opens this form | OK | add-edit-ac-popup.component.html:216; .ts:13 |

### R2.3 Sentence pass and exact strings
Changed/new sentences checked: 34 — OK 34, WRONG 0, OVER-GENERAL 0, UNPROVEN 0.
Exact strings, whole doc: front matter OK (Menu 01-012-006, files-routing.ts:97). The following all match:
- Headers "Name" (CL.html:102) and "Company" (CL.html:105).
- Field labels "Name" (CP.html:54) and "Company" (CP.html:74).
- Filter options "All", "Active" and "Non-Active" (apply-filters-popup.component.html:880-882).
- Messages: *Mandatory Fields Required!* (CP.ts:221), *The Code Already Exist!!* (CP.ts:196), *Code Already Exist!* (ControlRepo.cs:94), *Access Denied* (CL.ts:155,162) and the Ctrl+C toast (CL.ts:36).
- Menu names: "A/C Maintenance", "Control Ledger", "Control Detail Ledger", "Control Code Balance Report", "Customer Maintenance", "Stock Vs Payable Report" and "User Maintenance". The "Add Control Code" tooltip matches (add-edit-ac-popup.component.html:216), and so does "INSTALLMENT CONTROL LEDGER" (DB).

String mismatches: 0.

### R2.4 EN–UR parity
Sections 1-8 match, including L30, L36 (the Enter caveat), L59 ("جب کوئی خاص Control چنا ہو") and the four reviewer points. Messages are in English, software terms in English, and the Urdu is spoken style. Parity mismatches: 0.

### R2.5 Safety
Clean.

### VERDICT (Round 2): PASS

Optional, non-blocking (missed behaviour, not an error):
1. en L26 — after "Filters (Status: All, Active or Non-Active — reloads the list)," add " and when Active or Non-Active is chosen a small chip with that word shows next to Filters" (proof: apply-filters-popup.component.ts:896-907; CL.html:20-25). ur L26 — after "لسٹ دوبارہ لوڈ کرتا ہے)" add "؛ Active یا Non-Active چننے پر Filters کے ساتھ اُسی نام کا چھوٹا chip نظر آتا ہے".

## Round 3 (orchestrator)

Round 2 was PASS. For 21, the orchestrator also added the optional status-chip detail, after verifying it (FilterPermissions.ts:34 AANStatus → apply-filters-popup.component.ts:897-907 → CL.html:20-25). The drafts were published after that.
