# Check: 16-verified-by-maintenance (Verified By Maintenance, prod MCode 01-012-013)

Path keys:
- FE = `D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app`; BE = `D:/ERP/STM ERP/STM_ERP_BACKEND`
- LIST = `FE views/files/basic-maintenance/verfied-by-maintenance/verified-by-maintenance.component` (.ts / .html)
- POP = `FE views/files/basic-maintenance/verfied-by-maintenance/add-edit-verified-by-popup/add-edit-verified-by-popup.component` (.ts / .html)
- REPO = `BE ERP.Repository/Repository/Basic/Verification/VerificationRepo.cs` (table `Verifications`, API `api/Verification/*`)
- CUST = `FE views/files/customer-maintenance/add-edit-customer-popup/add-edit-customer-popup.component.ts`
- BOOK = `FE views/files/customer-booking/add-edit-customer-booking-popup/add-edit-customer-booking-popup.component.ts`
- SQL helpers in this folder: `menu*.sql`, `cust.sql`, `gv.sql`, `gv2.sql`

Verified By has its own component and table. Its list and popup were diffed against Regional Manager. They match except labels, the service and the toasts, and its toasts **are** correctly named (POP.ts:145,163).

## 1. Statement audit

| # | Sentence (short) | Result | Evidence | Note |
|---|---|---|---|---|
| 1 | "the people who verify installment customers before a sale is booked." | UNPROVEN | `BE ERP.Repository/Model/Domain/Verification.cs` (Code, Name only); 001 = "001= NEW ACCOUNT" (gv.sql) | Business meaning, including "before a sale is booked". |
| 2 | "Every installment customer record has a Verified By field that is filled from this list" | OK | CUST:447 (required), CUST:915 (list from this table, Active only); customer popup .html:281-288 | Customer Booking has one too (BOOK:410). 285 old live customers are blank (cust.sql). |
| 3 | "recovery can then be reported by who verified the customer." | OK | HeaderRepo.cs:4226; ReportService.cs:1671-1696 | |
| 4 | "Head Office staff who look after the installment process." | UNPROVEN | LIST.ts:127-139 (View right only) | |
| 5 | "Add New, … chips with counts, refresh and search." | WRONG | LIST.html:51-54 refresh commented out | |
| 6 | "Columns: Sr#, Code, Verified By Name, Status, Action." | WRONG | LIST.html:83-93 heading is `Name` | `Verified By Name` only in unused `Cols` (LIST.ts:145). |
| 7 | Code "Three digits." | OK | POP.ts:47; `BE ERP.Common/Enum/Enum.cs:331` `VERIFICATION_LENGTH = 3` | |
| 8 | "fills in the highest code already used plus one" | OK | REPO:56-75 (`IgnoreQueryFilters`) | |
| 9 | "The code is read-only when editing." | WRONG | POP.html:29, 11-13 | |
| 10 | Verified By Name required, max 40 | OK | POP.ts:112; POP.html:58 | |
| 11 | Status "Active or In-Active." | OVER-GENERAL | POP.html:78 (Edit/View only); POP.ts:113-114,126-137 (new form = Active) | REPO:76-90 does not force it. The form sends Active for a new record. |
| 12 | "loads up to 1000 records. Delete … Super Admin." | OK | LIST.ts:222; LIST.html:126,195 | |
| 13 | *Mandatory Fields Required!* = "Code or name is empty." | OVER-GENERAL | POP.ts:120-123; POP.html:26,107 | Only on Enter; also name > 40. |
| 14 | *The Code Already Exist!!* = "Another record uses this code." | OVER-GENERAL | POP.ts:233; REPO:21-26 | Includes deleted. |
| 15 | *Verified By (code) Deleted Successfully!* — Super Admin only | OK | LIST.ts:261; LIST.html:126 | |
| 16 | "Because recovery performance is measured against it." | OK | ReportService.cs:1671-1696 | |
| 17 | "The Installment Recovery Report, and the "Verify By Performance Summary" report, group customers by who verified them" | OVER-GENERAL | Recovery report only has a *Verify By:* filter and no verifier column (`installment-recovery-report.component.html:256-275`; HeaderRepo.cs:4226). Grouping is only in Verify By Perf Summary (ReportService.cs:1676-1693). Also a filter on Installment Sale Report (`daily-installment-sale-report.component.html:209`; HeaderRepo.cs:956-958) | |
| 18 | "so a verifier whose customers do not pay can be identified." | OK | ReportService.cs:1684-1691 (TotalAccounts, CollectedAccounts, Outstanding) | |
| 19 | "New customers get code 001 by default." | OVER-GENERAL | `transaction-checks.config.ts:313,316`; gv.sql: no `TRANSACTION_CHECKS` row in prod, so 001 applies today; Global Settings *Customer — Verified By* / *Booking — Verified By* (`global-settings.component.html:3740-3750,3775-3785`, Admin/Super Admin only) | Default is a setting. |
| 20 | "Code 001 … the record named "NEW ACCOUNT"" | OK (fact) | gv.sql: Code 001 Name `001= NEW ACCOUNT` | Exact name, see §2. |
| 21 | "Both the Customer Maintenance and the Customer Booking form start on it" | OK | CUST:447,459-461; BOOK:410,418-420 | Also filled in when editing an old record with none. |
| 22 | Related list | OK (facts) | menu4.sql | Names, see §2. |
| 23 | POC "(Code 001 is confirmed as the NEW ACCOUNT holding record, not a person.)" | OK | gv.sql | |

Totals: OK 13 (#2, 3, 7, 8, 10, 12, 15, 16, 18, 20, 21, 22, 23), WRONG 3 (#5, #6, #9), OVER-GENERAL 5 (#11, #13, #14, #17, #19), UNPROVEN 2 (#1, #4).

## 2. Exact strings

| Item | Doc | Code / Menu / Data | Result |
|---|---|---|---|
| `screen` | Verified By Maintenance | Menu 01-012-013 | OK |
| `area` | Files | Files → Basic Maintenance | OK |
| `route` | /files/verified-by-maintenance | `/files/basic-maintenance/verified-by-maintenance` | MISMATCH |
| `mcode` | TBD … | `01-012-013` | MISMATCH |
| Column `Verified By Name` | | `Name` (LIST.html:88) | MISMATCH |
| Field `Verified By Name` | | POP.html:58 | OK |
| *Mandatory Fields Required!*, *The Code Already Exist!!*, *Verified By (code) Deleted Successfully!* | | POP.ts:122,233; LIST.ts:261 | OK |
| "NEW ACCOUNT" | | `001= NEW ACCOUNT` | MISMATCH |
| "Verify By Performance Summary" (lines 47, 56) | | Menu 03-011-008 `Verify By Perf Summary` | MISMATCH |
| "Customer Booking Summary (Verified By wise)" (line 56) | | Menu 03-011-011 `Cust Booking Verify By Wise` | MISMATCH |
| "Installment Recovery Report" (lines 47, 55) | | Menu 03-011-004 `Installment Recovery` | MISMATCH |
| "Customer Maintenance", "Customer Booking" | | Menu 01-013-000, 01-010-000 | OK |

String mismatches: 7.

## 3. Missed behaviour

1. Rights: View/Edit/Insert (LIST.html:8,118,122). *Access Denied* (LIST.ts:127-139) and *You are Not Allowed to Copy the Content!* (LIST.ts:28-34) are not in the table.
2. Search *Search code, name…*, footer Total (LIST.html:57,241).
3. Delete confirm *You want to delete this Verified By* + **Confirm** (LIST.ts:247).
4. Name in capitals as you type (POP.html:62-63).
5. Inline messages *Code is required*, *Code already exists* (also while incomplete), *Code is available*, *Verified By Name is required*, *Maximum length (40 characters) exceeded* (POP.html:43-52,67-74).
6. Toasts *New Verified By Added Successfully!* / *Verified By (code) Updated Successfully!* (POP.ts:163,145).
7. Save greyed until a change. Enter saves, Esc closes.
8. Backend *Code Already Exist!* (REPO:80).
9. Deleted codes are never reusable (REPO:24,59).
10. In-Active effect: not offered on Customer Maintenance (CUST:915) or Customer Booking (BOOK:630) (`filterDescription = null` → Active only, REPO:29-32). Still in report filters (`installment-recovery-report.component.ts:574` `"All"`). Prod has 0 In-Active records today (cust.sql).
11. Defaults are set in Global Settings, Admin/Super Admin only (see #19).
12. Customer Booking is a related screen (it has its own Verified By) but is missing from the Related list.

## 4. Points to confirm

| Doc item | Answer | Doc change |
|---|---|---|
| "What does verification involve in practice — a physical visit, document check, or a phone call?" | Cannot be answered from code (the table holds only code + name). | leave |
| "(Code 001 is confirmed as the NEW ACCOUNT holding record, not a person.)" | Closed. Data agrees. | none |

Answered from code: 0.

## 5. English-Urdu parity

| # | Mismatch | Urdu line |
|---|---|---|
| P1 | Drops "(Verified By wise)" from the report name | ur:56 `- Verify By Performance Summary، Customer Booking Summary۔` |

The rest matches. POC is absent in Urdu as in reference ur/22. Parity mismatches: 1.

## 6. Safety
Clean.

## 7. VERDICT: FAIL

FIX LIST
1. en/16 line 4: `route: /files/verified-by-maintenance` → `route: /files/basic-maintenance/verified-by-maintenance`. ur/16 line 4 same. (sidenav.template.html:79; Menu 01-012-000/013)
2. en/16 line 5: `mcode: TBD — take from the Menu table in production` → `mcode: 01-012-013`. ur/16 line 5: `mcode: TBD` → `mcode: 01-012-013`.
3. en/16 line 14: `This is the list of the people who verify installment customers before a sale is booked. Every installment customer record has a **Verified By** field that is filled from this list, and recovery can then be reported by who verified the customer.` → `This is the list of people who verify customers. Every customer in Customer Maintenance, and every booking in Customer Booking, has a **Verified By** field that is filled from this list, and recovery can then be reported by who verified the customer.` (CUST:447; BOOK:410; ReportService.cs:1671-1696). ur/16 line 14 → `یہ اُن لوگوں کی لسٹ ہے جو گاہک کی تصدیق کرتے ہیں۔ Customer Maintenance کے ہر گاہک اور Customer Booking کی ہر بکنگ میں **Verified By** کا خانہ اِسی لسٹ سے بھرتا ہے، اور پھر رپورٹ میں دیکھا جا سکتا ہے کہ کس کے تصدیق کیے ہوئے گاہک کیسے نکلے۔`
4. en/16 line 18: `Head Office staff who look after the installment process.` → `Anyone given the View right on this screen. Adding needs the Insert right and editing needs the Edit right. Only a **Super Admin** sees Delete.` (LIST.ts:134-139; LIST.html:8,118-129). ur/16 line 18 → `جس کو اِس اسکرین کا View کا حق ملا ہو۔ نیا بنانے کے لیے Insert کا حق اور Edit کے لیے Edit کا حق چاہیے۔ Delete صرف **Super Admin** کو دکھتا ہے۔`
5. en/16 line 22: `Add New, the All / Active / In-Active chips with counts, refresh and search.` → `Add New, the All / Active / In-Active chips with counts, and a search box (*Search code, name…*) that filters the loaded list. Each row has View, Edit and (Super Admin only) Delete buttons. The footer shows the total.` ur/16 line 22 → `Add New، All / Active / In-Active والے chips (گنتی کے ساتھ)، اور Search کا خانہ (*Search code, name…*) جو لوڈ ہوئی لسٹ میں ڈھونڈتا ہے۔ ہر لائن پر View، Edit اور (صرف Super Admin کے لیے) Delete بٹن ہیں۔ نیچے Total لکھا آتا ہے۔` (LIST.html:8-61,118-129,241)
6. en/16 line 24: `**Columns:** Sr#, Code, Verified By Name, Status, Action.` → `**Columns:** Sr#, Code, Name, Status, Action.` ur/16 line 24: `**کالم:** Sr#، Code، Verified By Name، Status، Action۔` → `**کالم:** Sr#، Code، Name، Status، Action۔` (LIST.html:83-93)
7. en/16 line 30: `| Code | Yes | Three digits. When adding, the system fills in the highest code already used plus one. The code is read-only when editing. |` → `| Code | Yes | Three digits. When adding, the system fills in the highest code already used plus one (deleted codes count too). When you leave the box it checks the code. When editing, the Code box is not shown — the code appears under the heading and cannot be changed. |` (POP.ts:47,179-253; POP.html:11-13,29; REPO:59). ur/16 line 30 → `| Code | ہاں | تین ہندسے۔ نیا بناتے وقت سسٹم سب سے بڑے استعمال شدہ کوڈ کے بعد والا نمبر ڈال دیتا ہے (ڈیلیٹ ہوئے کوڈ بھی گنے جاتے ہیں)۔ خانے سے باہر نکلتے ہی کوڈ چیک ہوتا ہے۔ Edit میں Code کا خانہ نظر نہیں آتا — کوڈ اوپر عنوان کے نیچے لکھا آتا ہے اور بدلا نہیں جا سکتا۔ |`
8. en/16 line 31: `| Verified By Name | Yes | Maximum 40 characters. |` → `| Verified By Name | Yes | Maximum 40 characters. Turned into capital letters as you type. |` ur/16 line 31 → `| Verified By Name | ہاں | 40 حروف تک۔ لکھتے ہوئے بڑے حروف (capital) میں بدل جاتا ہے۔ |` (POP.html:62-63)
9. en/16 line 32: `| Status | — | Active or In-Active. |` → `| Status | — | Shown only when editing: Active or In-Active. A new record is saved as Active. An In-Active record is no longer offered on Customer Maintenance or Customer Booking, but still appears in the report filters. |` (POP.html:78; POP.ts:113-137; CUST:915; BOOK:630; installment-recovery-report.component.ts:574). ur/16 line 32 → `| Status | — | صرف Edit میں نظر آتا ہے: Active یا In-Active۔ نیا ریکارڈ Active محفوظ ہوتا ہے۔ In-Active ریکارڈ Customer Maintenance اور Customer Booking کی لسٹ میں نہیں آتا، لیکن رپورٹوں کے فلٹر میں آتا رہتا ہے۔ |`
10. en/16 line 34: `The list loads up to 1000 records. Delete is shown only to a **Super Admin**.` → `The list loads up to 1000 records. Delete is shown only to a **Super Admin**; it asks *You want to delete this Verified By* and needs **Confirm**. A deleted code cannot be used again. Save stays greyed until you change something; **Enter** saves and **Esc** closes the form.` (LIST.ts:222,247; REPO:24,59; POP.html:26,107; POP.ts:30-34). ur/16 line 34 → `لسٹ زیادہ سے زیادہ 1000 ریکارڈ لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے؛ یہ پوچھتا ہے *You want to delete this Verified By* اور **Confirm** مانگتا ہے۔ ڈیلیٹ ہوا کوڈ دوبارہ استعمال نہیں ہو سکتا۔ جب تک کچھ بدلیں نہیں Save کا بٹن بند رہتا ہے؛ **Enter** سے Save اور **Esc** سے فارم بند ہوتا ہے۔`
11. en/16 line 40: `| *Mandatory Fields Required!* | Code or name is empty. | Fill the highlighted fields. |` → `| *Mandatory Fields Required!* | You pressed Enter while the code or name is empty, or the name is longer than 40 characters. | Fix the field marked in red. |` (POP.ts:120-123,112). ur/16 line 40 → `| *Mandatory Fields Required!* | آپ نے Enter دبایا جبکہ کوڈ یا نام خالی ہے، یا نام 40 حروف سے لمبا ہے۔ | سرخ والا خانہ ٹھیک کریں۔ |`
12. en/16 line 41: `| *The Code Already Exist!!* | Another record uses this code. | Use the code the system suggests. |` → `| *The Code Already Exist!!* / *Code Already Exist!* | Another record — including a deleted one — uses this code. | Use the code the system suggests. |` (POP.ts:233; REPO:21-26,80). ur/16 line 41 → `| *The Code Already Exist!!* / *Code Already Exist!* | یہ کوڈ پہلے سے استعمال میں ہے — ڈیلیٹ ہوئے ریکارڈ کا بھی ہو سکتا ہے۔ | سسٹم والا کوڈ لے لیں۔ |`
13. en/16 add rows after line 42: `| *Access Denied* | You have no View right on this screen, or opened it without using the menu. | Ask for the View right. |` and `| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C without the Print and Excel rights. | — |` (LIST.ts:28-34,127-139). ur/16 add after line 42: `| *Access Denied* | اِس اسکرین کا View کا حق نہیں، یا اسکرین مینیو کے بغیر کھولی گئی۔ | View کا حق دلوائیں۔ |` and `| *You are Not Allowed to Copy the Content!* | Print اور Excel کے حق کے بغیر Ctrl + C دبایا۔ | — |`
14. en/16 line 47: `Because recovery performance is measured against it. The Installment Recovery Report, and the "Verify By Performance Summary" report, group customers by who verified them — so a verifier whose customers do not pay can be identified.` → `Because recovery performance is measured against it. The **Verify By Perf Summary** report groups customers by who verified them — so a verifier whose customers do not pay can be identified. **Installment Recovery** and **Installment Sale Report** can also be filtered by Verify By.` (ReportService.cs:1671-1696; installment-recovery-report.component.html:256-275; daily-installment-sale-report.component.html:209). ur/16 line 47 → `کیونکہ وصولی کی کارکردگی اِسی سے ناپی جاتی ہے۔ **Verify By Perf Summary** رپورٹ گاہکوں کو تصدیق کرنے والے کے حساب سے گروپ کرتی ہے — تو پتا چل جاتا ہے کہ کس کے تصدیق کیے ہوئے گاہک پیسے نہیں دے رہے۔ **Installment Recovery** اور **Installment Sale Report** میں بھی Verify By کا فلٹر لگتا ہے۔`
15. en/16 line 49: `**New customers get code 001 by default.**` → `**New customers get code 001.**` and line 50: `Code **001 is not a person — it is the record named "NEW ACCOUNT"**, a holding place until the customer is actually verified. Both the Customer Maintenance and the Customer Booking form start on it, so change it to the person who really did the verification.` → `Code **001 is not a person — it is the record named "001= NEW ACCOUNT"**, a holding place until the customer is actually verified. Both the Customer Maintenance and the Customer Booking form start on it, so change it to the person who really did the verification. These defaults are set in Global Settings (*Customer — Verified By*, *Booking — Verified By*); only an Admin or Super Admin can change them.` (transaction-checks.config.ts:313,316; gv.sql; CUST:447; BOOK:410; global-settings.component.html:3740-3750,3775-3785). ur/16 line 49 unchanged; ur/16 line 50 → `کوڈ **001 کوئی بندہ نہیں — یہ "001= NEW ACCOUNT" نام کا ریکارڈ ہے**، یعنی تصدیق ہونے تک کی جگہ۔ Customer Maintenance اور Customer Booking دونوں کے فارم اِسی پر کھلتے ہیں، اِس لیے اُس بندے کا کوڈ لگائیں جس نے واقعی تصدیق کی ہو۔ یہ default، Global Settings میں (*Customer — Verified By*، *Booking — Verified By*) لگتے ہیں؛ اِنہیں صرف Admin یا Super Admin بدل سکتا ہے۔`
16. en/16 line 54: `- Customer Maintenance — where Verified By is set on the customer.` → keep it, and add after it: `- Customer Booking — where Verified By is set on the booking.` (BOOK:410). ur/16 after line 54 add: `- Customer Booking — بکنگ پر Verified By یہاں لگتا ہے۔`
17. en/16 line 55: `- Installment Recovery Report — filters by Verify By.` → `- Installment Recovery, Installment Sale Report — filter by Verify By.` ur/16 line 55: `- Installment Recovery Report — Verify By کا فلٹر۔` → `- Installment Recovery، Installment Sale Report — Verify By کا فلٹر۔` (Menu 03-011-004, 03-011-001)
18. en/16 line 56: `- Verify By Performance Summary, Customer Booking Summary (Verified By wise).` → `- Verify By Perf Summary, Cust Booking Verify By Wise.` ur/16 line 56: `- Verify By Performance Summary، Customer Booking Summary۔` → `- Verify By Perf Summary، Cust Booking Verify By Wise۔` (Menu 03-011-008, 03-011-011; also fixes parity P1)

## Round 2

Inputs: en/ and ur/16 (modified 2026-11-28 00:39), 16-verified-by-maintenance-changes.md. The Writer rejected nothing.

### R2.1 Round-1 fixes applied
All 18 fixes are present in en/ and ur/: front matter, text lines 14, 18, 22, 24, 30-32, 34, 40-41, 43-44 (new rows), 49, 51-52, 57 (Customer Booking), 58, 59. POC line 64 was also updated to the exact record name.

### R2.2 APPLIED-MODIFIED items and New claims
| Fix | Writer's change | Result | Evidence |
|---|---|---|---|
| 12 | incomplete-code note + "Type all three digits" | OK | verified-by POP.ts:211-219; POP.html:47-49 |
| 13 | copy row wording + right-click | OK (EN) | LIST.ts:30, 36-42 |
| 15 | "Global Settings → Files Settings (*Customer — Verified By*, *Booking — Verified By*)" | OK | global-settings.component.html:47-52, 3742, 3777; selects disabled unless Admin/Super Admin; transaction-checks.config.ts:313,316; gv.sql (no override row) |

New claims: all re-checked. OK. BOOK:630 `filterDescription = null` confirmed.

### R2.3 Sentence and exact-string pass
- Front matter `Verified By Maintenance` / `Files` / `/files/basic-maintenance/verified-by-maintenance` / `01-012-013`. OK.
- Messages: POP.ts:122,233; REPO:80; LIST.ts:32,130,247,261; record name `001= NEW ACCOUNT`. All OK.
- Screen names: Customer Maintenance, Customer Booking, Installment Recovery, Installment Sale Report, Verify By Perf Summary, Cust Booking Verify By Wise, Global Settings. All match Menu.
- Every changed sentence is OK.

### R2.4 EN–UR parity
| # | Mismatch | Urdu line |
|---|---|---|
| R2-P1 | Copy-block meaning. Writer's copy-block wording is correct in EN: LIST.ts:30 blocks when `PermissionArray[3] == false || PermissionArray[4] == false` (missing either right), and LIST.ts:36-42 blocks right-click under the same condition. **The Urdu row does not match.** "Print اور Excel دونوں کے حق نہیں تھے" means *neither* right was held, but the block also fires when only one right is missing. Parity and meaning mismatch. | ur:44 `| *You are Not Allowed to Copy the Content!* | Print اور Excel دونوں کے حق نہیں تھے اور Ctrl + C دبایا۔ Right-click بھی بند ہوتا ہے۔ | — |` |
Every other section matches.

### R2.5 Safety
Clean.

### Round 2 counts
Round-1 fixes applied 18/18. APPLIED-MODIFIED audited 3: OK 3. New claims: all OK. New WRONG 0, OVER-GENERAL 0, UNPROVEN 0. String mismatches 0. Parity mismatches 1.

### VERDICT: FAIL
FIX LIST
1. ur/16 line 44: `| *You are Not Allowed to Copy the Content!* | Print اور Excel دونوں کے حق نہیں تھے اور Ctrl + C دبایا۔ Right-click بھی بند ہوتا ہے۔ | — |` → `| *You are Not Allowed to Copy the Content!* | آپ نے Ctrl + C دبایا جبکہ Print اور Excel میں سے کوئی ایک حق (یا دونوں) نہیں تھا۔ Right-click بھی بند ہوتا ہے۔ | — |` (LIST.ts:30).

## Round 3 (orchestrator)

The round-2 FIX LIST was applied word for word by the orchestrator, after it re-checked list .ts:30 (`[3] == false || [4] == false`) and, for doc 14, AreaRepo.cs:131-134 plus the commented-out refresh button. The drafts were published after that.
