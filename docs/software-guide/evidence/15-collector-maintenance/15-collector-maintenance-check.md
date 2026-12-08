# Check: 15-collector-maintenance (Collector Maintenance, prod MCode 01-012-008)

Path keys:
- FE = `D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app`; BE = `D:/ERP/STM ERP/STM_ERP_BACKEND`
- LIST = `FE views/files/basic-maintenance/collector-maintenance/collector-maintenance.component` (.ts / .html)
- POP = `FE views/files/basic-maintenance/collector-maintenance/add-edit-collector-popup/add-edit-collector-popup.component` (.ts / .html)
- REPO = `BE ERP.Repository/Repository/Basic/Collector/CollectorRepo.cs`
- CUST = `FE views/files/customer-maintenance/add-edit-customer-popup/add-edit-customer-popup.component.ts`
- SQL helpers in this folder: `menu*.sql`, `cust.sql`, `gv.sql`, `gv2.sql`

Collector has its own component and table (`Collectors`). Its list and popup were diffed against Regional Manager. They match line for line except labels, service names and the delete texts. **The popup's save toasts were never renamed, so they still say "Regional Manager"** (POP.ts:146,164).

## 1. Statement audit

| # | Sentence (short) | Result | Evidence | Note |
|---|---|---|---|---|
| 1 | "This is the list of collectors — the people who collect installments from customers." | UNPROVEN | Code only stores Code + Name (`BE ERP.Repository/Model/Domain/Collector.cs`); code 013 is "013= NEW ACCOUNTS" (gv.sql), not a person | Business meaning. |
| 2 | "Every installment customer is linked to one collector" | OVER-GENERAL | CUST:434 (required); cust.sql: 563 live customers have no collector | It is required on Customer Maintenance. Older records may lack it. |
| 3 | "and recovery is then reported collector by collector." | OK | `BE ERP.Service/Services/Report/ReportService.cs:1567-1592`; `BE ERP.Repository/Repository/Ledger/LedgerRepo.cs:2572-2600` | |
| 4 | "Head Office or branch staff who look after recovery." | UNPROVEN | LIST.ts:146-158 (View right only) | |
| 5 | "Add New, … chips with counts, refresh and search." | WRONG | LIST.html:51-54 refresh commented out | |
| 6 | "Columns: Sr#, Code, Collector Name, Status, Action." | WRONG | LIST.html:83-93 heading is `Name` | `Collector Name` only in the unused `Cols` array (LIST.ts:165). |
| 7 | Code "Three digits." | OK | POP.ts:47; `BE ERP.Common/Enum/Enum.cs:328` | |
| 8 | "fills in the highest code already used plus one" | OK | REPO:59-78 (`IgnoreQueryFilters`) | Deleted codes count. |
| 9 | "The code is read-only when editing." | WRONG | POP.html:29 (box new only), 11-13 | |
| 10 | Collector Name required, max 40 | OK | POP.ts:113; POP.html:58 | |
| 11 | Status "Active or In-Active." | OVER-GENERAL | POP.html:78 (Edit/View only); REPO:90 | New = always Active. |
| 12 | "loads up to 1000 collectors. Delete … Super Admin." | OK | LIST.ts:242; LIST.html:126,195 | |
| 13 | *Mandatory Fields Required!* = "Code or name is empty." | OVER-GENERAL | POP.ts:121-124; POP.html:26,107 | Only on Enter; also when name > 40 (no `maxlength` attribute). |
| 14 | *The Code Already Exist!!* = "Another collector uses this code." | OVER-GENERAL | POP.ts:234; REPO:52-57 `IgnoreQueryFilters` | Includes deleted. |
| 15 | *Collector (code) Deleted Successfully!* = "marked deleted … Super Admin only." | OK | LIST.ts:281; LIST.html:126 | |
| 16 | "Where is the collector used? On the customer's record in Customer Maintenance." | OK | CUST:434; customer popup .html:251-258 | |
| 17 | "The Installment Recovery Report and the collector reports then group recovery by that collector." | OVER-GENERAL | Recovery report only filters and shows a collector column (`installment-recovery-report.component.html:379-398,498-499`; HeaderRepo.cs:4223). It does not group. Collector Perf Summary groups (ReportService.cs:1574-1590). Collector Collection Report lists receipts by the customer's collector (LedgerRepo.cs:2584-2597). Also a filter on Installment Sale Report (`daily-installment-sale-report.component.html:184`; HeaderRepo.cs:953-955) and a table on Instal. Performance Comparison | |
| 18 | "A collector has left the company. Make him In-Active." | OK (advice) | — | Effect not stated: an In-Active collector is not offered on Customer Maintenance (CUST:895 `filterDescription = null` → REPO:23-26 Active only). He stays in report filters (`installment-recovery-report.component.ts:593` `"All"`). |
| 19 | "Customers already linked to him keep their history; move those customers to another collector by editing each customer." | OVER-GENERAL | Reports read the customer's **current** collector: LedgerRepo.cs:2586,2595-2596; HeaderRepo.cs:4223; ReportService.cs:1574 | Moving a customer moves **all** of that customer's collections, past ones too, to the new collector in every report. The edit is logged in the customer's change log (`CustomerRepo.cs:222`), but the reports do not use that log. "Editing each customer" is OK: the only code paths that write CollectorCode are `CustomerRepo.cs:52` (data import) and `:222` (customer edit). |
| 20 | "Is the collector the same thing as the Inspector status? Not in the software. The collector is a field on the customer." | OK | CUST:434 | |
| 21 | "The I (Inspector) status is set per receipt on the Cash Receipt Voucher" | OK | `add-edit-cash-receipt-voucher-popup.component.ts:360`; `add-invoice-crv-popup.component.html:193` | |
| 22 | "it is what the Installment Recovery Report counts as Inspector collection" | OK | HeaderRepo.cs:4321,4334; ReportService.cs:1560 | |
| 23 | "Nothing links the two, so a receipt marked I is not checked against the customer's collector." | OK | Whole-solution grep `inspector` (BE *.cs, FE *.ts/*.html): no check against CollectorCode | The Collector Collection Report shows both side by side (Inspector column, `CollectorCollectionReportVM.cs:15`) but does not check them. |
| 24 | "New customers get collector 013 by default." | OVER-GENERAL | `FE shared/config/transaction-checks.config.ts:312`; gv.sql/gv2.sql: prod has **no** `TRANSACTION_CHECKS` row, so 013 applies today; `global-settings.component.html:3728-3738` lets an Admin/Super Admin change it | True now, but the default is a setting. |
| 25 | "Collector 013 … the record named "NEW ACCOUNTS"" | OK (fact) | gv.sql: Code 013, Name `013= NEW ACCOUNTS`, Active | Exact name, see §2. |
| 26 | "The Customer Maintenance form starts on it, so change it…" | OK | CUST:434,456-458 | It is also filled in when you edit an old customer that has no collector (CUST:434 `item.collectorCode \|\| default`). |
| 27 | Related screens list | OK (facts) | menu4.sql | Names, see §2. |
| 28 | POC: "(Collector 013 is confirmed as the NEW ACCOUNTS holding record, not a person.)" | OK | gv.sql | |

Totals: OK 16, WRONG 3 (#5, #6, #9), OVER-GENERAL 7 (#2, #11, #13, #14, #17, #19, #24), UNPROVEN 2 (#1, #4).

## 2. Exact strings

| Item | Doc | Code / Menu / Data | Result |
|---|---|---|---|
| `screen` | Collector Maintenance | Menu 01-012-008 `Collector Maintenance` | OK |
| `area` | Files | Files → Basic Maintenance | OK |
| `route` | /files/collector-maintenance | `/files/basic-maintenance/collector-maintenance` (sidenav.template.html:79; Menu 01-012-000 + 01-012-008 State `/collector-maintenance`) | MISMATCH |
| `mcode` | TBD … | `01-012-008` | MISMATCH |
| Column `Collector Name` | | `Name` (LIST.html:88) | MISMATCH |
| Field `Collector Name` | | POP.html:58 | OK |
| *Mandatory Fields Required!*, *The Code Already Exist!!*, *Collector (code) Deleted Successfully!* | | POP.ts:123,234; LIST.ts:281 | OK |
| "NEW ACCOUNTS" | | record name `013= NEW ACCOUNTS` | MISMATCH (data value as shown in drop-downs) |
| "Installment Recovery Report" (lines 47, 53, 61) | | Menu 03-011-004 `Installment Recovery` | MISMATCH |
| "Collector Performance Summary" (line 62) | | Menu 03-011-007 `Collector Perf Summary` | MISMATCH |
| "Collector Collection Report", "Customer Maintenance", "Cash Receipt Voucher" | | Menu 03-011-006, 01-013-000, 02-018-001 | OK |

String mismatches: 6 (route, mcode, column, record name, Installment Recovery Report, Collector Performance Summary).

## 3. Missed behaviour

1. **Save toasts say "Regional Manager"**: *New Regional Manager Added Successfully!* after adding a collector, *Regional Manager (code) Updated Successfully!* after editing (POP.ts:146,164). The Area doc warns about the same thing; this doc does not.
2. Rights: View/Edit/Insert buttons (LIST.html:8,118,122). *Access Denied* (LIST.ts:146-158) and *You are Not Allowed to Copy the Content!* (LIST.ts:28-34) are not in the table.
3. Search *Search code, name…* (LIST.html:57). Footer Total (LIST.html:241).
4. Delete confirm *You want to delete this Collector* + **Confirm** (LIST.ts:267).
5. Name in capitals as you type (POP.html:62-63).
6. Inline messages *Code is required*, *Code already exists* (also while incomplete), *Code is available*, *Collector Name is required*, *Maximum length (40 characters) exceeded* (POP.html:43-52,67-74; POP.ts:212-220).
7. Save greyed until a change. Enter saves, Esc closes (POP.html:26,107; POP.ts:30-34).
8. Backend *Code Already Exist!* (REPO:84).
9. Deleted codes can never be reused (REPO:55,62).
10. The default collector for new customers is set in Global Settings → *Customer & Booking — New Record Defaults* → *Customer — Collector* (Admin/Super Admin only) (global-settings.component.html:3720-3738).
11. In-Active effect (#18).

## 4. Points to confirm

| Doc item | Answer | Doc change |
|---|---|---|
| "(Collector 013 is confirmed as the NEW ACCOUNTS holding record, not a person.)" | Already closed. Data agrees (gv.sql). | none |
| "The software does not link a collector to the Inspector (I) receipt status. In practice, is the person who collects the same as the inspector?" | Cannot be answered from code. This is business practice. | leave |

Answered from code: 0.

## 5. English-Urdu parity
Section by section the Urdu carries the same facts and messages (the errors too, fixed in pairs below). Software terms are in English and the Urdu is spoken style. POC is absent in Urdu, as in reference ur/22. **Parity mismatches: 0.**

## 6. Safety
Clean.

## 7. VERDICT: FAIL

FIX LIST
1. en/15 line 4: `route: /files/collector-maintenance` → `route: /files/basic-maintenance/collector-maintenance`. ur/15 line 4 same. (sidenav.template.html:79; Menu 01-012-000/008)
2. en/15 line 5: `mcode: TBD — take from the Menu table in production` → `mcode: 01-012-008`. ur/15 line 5: `mcode: TBD` → `mcode: 01-012-008`.
3. en/15 line 14: `This is the list of collectors — the people who collect installments from customers. Every installment customer is linked to one collector, and recovery is then reported collector by collector.` → `This is the list of collectors. Every customer saved in Customer Maintenance must have one collector, and recovery is then reported collector by collector.` (CUST:434; ReportService.cs:1567-1592). ur/15 line 14 → `یہ کلکٹروں کی لسٹ ہے۔ Customer Maintenance میں ہر گاہک کے ساتھ ایک کلکٹر لگانا لازمی ہے، اور پھر وصولی کلکٹر کے حساب سے دیکھی جاتی ہے۔`
4. en/15 line 18: `Head Office or branch staff who look after recovery.` → `Anyone given the View right on this screen. Adding needs the Insert right and editing needs the Edit right. Only a **Super Admin** sees Delete.` (LIST.ts:153-158; LIST.html:8,118-129). ur/15 line 18 → `جس کو اِس اسکرین کا View کا حق ملا ہو۔ نیا بنانے کے لیے Insert کا حق اور Edit کے لیے Edit کا حق چاہیے۔ Delete صرف **Super Admin** کو دکھتا ہے۔`
5. en/15 line 22: `Add New, the All / Active / In-Active chips with counts, refresh and search.` → `Add New, the All / Active / In-Active chips with counts, and a search box (*Search code, name…*) that filters the loaded list. Each row has View, Edit and (Super Admin only) Delete buttons. The footer shows the total.` (LIST.html:8-61,118-129,241). ur/15 line 22 → `Add New، All / Active / In-Active والے chips (گنتی کے ساتھ)، اور Search کا خانہ (*Search code, name…*) جو لوڈ ہوئی لسٹ میں ڈھونڈتا ہے۔ ہر لائن پر View، Edit اور (صرف Super Admin کے لیے) Delete بٹن ہیں۔ نیچے Total لکھا آتا ہے۔`
6. en/15 line 24: `**Columns:** Sr#, Code, Collector Name, Status, Action.` → `**Columns:** Sr#, Code, Name, Status, Action.` (LIST.html:83-93). ur/15 line 24: `**کالم:** Sr#، Code، Collector Name، Status، Action۔` → `**کالم:** Sr#، Code، Name، Status، Action۔`
7. en/15 line 30: `| Code | Yes | Three digits. When adding, the system fills in the highest code already used plus one. The code is read-only when editing. |` → `| Code | Yes | Three digits. When adding, the system fills in the highest code already used plus one (deleted codes count too). When you leave the box it checks the code. When editing, the Code box is not shown — the code appears under the heading and cannot be changed. |` (POP.ts:47,180-254; POP.html:11-13,29; REPO:62). ur/15 line 30 → `| Code | ہاں | تین ہندسے۔ نیا بناتے وقت سسٹم سب سے بڑے استعمال شدہ کوڈ کے بعد والا نمبر ڈال دیتا ہے (ڈیلیٹ ہوئے کوڈ بھی گنے جاتے ہیں)۔ خانے سے باہر نکلتے ہی کوڈ چیک ہوتا ہے۔ Edit میں Code کا خانہ نظر نہیں آتا — کوڈ اوپر عنوان کے نیچے لکھا آتا ہے اور بدلا نہیں جا سکتا۔ |`
8. en/15 line 31: `| Collector Name | Yes | Maximum 40 characters. |` → `| Collector Name | Yes | Maximum 40 characters. Turned into capital letters as you type. |` (POP.html:62-63). ur/15 line 31 → `| Collector Name | ہاں | 40 حروف تک۔ لکھتے ہوئے بڑے حروف (capital) میں بدل جاتا ہے۔ |`
9. en/15 line 32: `| Status | — | Active or In-Active. |` → `| Status | — | Shown only when editing: Active or In-Active. A new collector is always saved as Active. An In-Active collector is no longer offered on Customer Maintenance, but still appears in the report filters. |` (POP.html:78; REPO:90; CUST:895; installment-recovery-report.component.ts:593). ur/15 line 32 → `| Status | — | صرف Edit میں نظر آتا ہے: Active یا In-Active۔ نیا کلکٹر ہمیشہ Active محفوظ ہوتا ہے۔ In-Active کلکٹر Customer Maintenance کی لسٹ میں نہیں آتا، لیکن رپورٹوں کے فلٹر میں آتا رہتا ہے۔ |`
10. en/15 line 34: `The list loads up to 1000 collectors. Delete is shown only to a **Super Admin**.` → `The list loads up to 1000 collectors. Delete is shown only to a **Super Admin**; it asks *You want to delete this Collector* and needs **Confirm**. A deleted code cannot be used again. Save stays greyed until you change something; **Enter** saves and **Esc** closes the form.` followed by a new paragraph: `> **Note:** the save messages name a regional manager even though a **collector** was saved: *"New Regional Manager Added Successfully!"* after adding, and *"Regional Manager (…) Updated Successfully!"* after editing. It is only the wording of the message; the collector is saved correctly.` (LIST.ts:242,267; REPO:55,62; POP.html:26,107; POP.ts:30-34,146,164). ur/15 line 34 → `لسٹ زیادہ سے زیادہ 1000 کلکٹر لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے؛ یہ پوچھتا ہے *You want to delete this Collector* اور **Confirm** مانگتا ہے۔ ڈیلیٹ ہوا کوڈ دوبارہ استعمال نہیں ہو سکتا۔ جب تک کچھ بدلیں نہیں Save کا بٹن بند رہتا ہے؛ **Enter** سے Save اور **Esc** سے فارم بند ہوتا ہے۔` plus `> **دھیان رہے:** Save کے میسج میں ریجنل مینیجر کا نام آتا ہے حالانکہ **کلکٹر** محفوظ ہوا ہے: نیا بنانے پر *"New Regional Manager Added Successfully!"* اور Edit کے بعد *"Regional Manager (…) Updated Successfully!"*۔ یہ صرف میسج کی لکھائی کی بات ہے؛ کلکٹر ٹھیک محفوظ ہوتا ہے۔`
11. en/15 line 40: `| *Mandatory Fields Required!* | Code or name is empty. | Fill the highlighted fields. |` → `| *Mandatory Fields Required!* | You pressed Enter while the code or name is empty, or the name is longer than 40 characters. | Fix the field marked in red. |` (POP.ts:121-124,113). ur/15 line 40 → `| *Mandatory Fields Required!* | آپ نے Enter دبایا جبکہ کوڈ یا نام خالی ہے، یا نام 40 حروف سے لمبا ہے۔ | سرخ والا خانہ ٹھیک کریں۔ |`
12. en/15 line 41: `| *The Code Already Exist!!* | Another collector uses this code. | Use the code the system suggests. |` → `| *The Code Already Exist!!* / *Code Already Exist!* | Another collector — including a deleted one — uses this code. | Use the code the system suggests. |` (POP.ts:234; REPO:52-57,84). ur/15 line 41 → `| *The Code Already Exist!!* / *Code Already Exist!* | یہ کوڈ پہلے سے کسی کلکٹر کا ہے — ڈیلیٹ ہوئے کا بھی ہو سکتا ہے۔ | سسٹم والا کوڈ لے لیں۔ |`
13. en/15 add rows after line 42: `| *Access Denied* | You have no View right on this screen, or opened it without using the menu. | Ask for the View right. |` and `| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C without the Print and Excel rights. | — |` (LIST.ts:28-34,146-158). ur/15 add after line 42: `| *Access Denied* | اِس اسکرین کا View کا حق نہیں، یا اسکرین مینیو کے بغیر کھولی گئی۔ | View کا حق دلوائیں۔ |` and `| *You are Not Allowed to Copy the Content!* | Print اور Excel کے حق کے بغیر Ctrl + C دبایا۔ | — |`
14. en/15 line 47: `On the customer's record in Customer Maintenance. The Installment Recovery Report and the collector reports then group recovery by that collector.` → `On the customer's record in Customer Maintenance. **Collector Perf Summary** totals recovery per collector, **Collector Collection Report** lists each receipt under the customer's collector, and **Installment Recovery** and **Installment Sale Report** can be filtered by collector.` (ReportService.cs:1567-1592; LedgerRepo.cs:2584-2597; installment-recovery-report.component.html:379-398; daily-installment-sale-report.component.html:184). ur/15 line 47 → `گاہک کے ریکارڈ میں، Customer Maintenance کے اندر۔ **Collector Perf Summary** ہر کلکٹر کی وصولی کا ٹوٹل دکھاتی ہے، **Collector Collection Report** ہر رسید کو گاہک کے کلکٹر کے نیچے دکھاتی ہے، اور **Installment Recovery** اور **Installment Sale Report** میں کلکٹر کا فلٹر لگتا ہے۔`
15. en/15 line 50: `Make him In-Active. Customers already linked to him keep their history; move those customers to another collector by editing each customer.` → `Make him In-Active; he is then no longer offered for customers. Customers already linked to him stay linked until you move them, one by one, by editing each customer. Note: the reports always use the customer's current collector, so once a customer is moved, all of that customer's collections — old ones too — show under the new collector.` (CUST:895; CustomerRepo.cs:222; LedgerRepo.cs:2586,2595-2596; HeaderRepo.cs:4223). ur/15 line 50 → `اُسے In-Active کر دیں؛ پھر وہ گاہکوں کے لیے لسٹ میں نہیں آتا۔ جو گاہک اُس سے جڑے ہیں وہ تب تک اُسی کے رہتے ہیں جب تک آپ ایک ایک گاہک Edit کر کے دوسرے کلکٹر پر منتقل نہ کریں۔ دھیان رہے: رپورٹیں ہمیشہ گاہک کا موجودہ کلکٹر لیتی ہیں، اِس لیے منتقل کرنے کے بعد اُس گاہک کی ساری وصولی — پرانی بھی — نئے کلکٹر کے نیچے دکھتی ہے۔`
16. en/15 line 53: replace `it is what the Installment Recovery Report counts as "Inspector" collection` with `it is what the Installment Recovery report counts as "Inspector" collection` (Menu 03-011-004 `Installment Recovery`). ur/15 line 53: replace `Installment Recovery Report "Inspector" والی وصولی` with `Installment Recovery رپورٹ "Inspector" والی وصولی`.
17. en/15 line 55: `**New customers get collector 013 by default. Why?**` → `**New customers get collector 013. Why?**` and line 56: `Collector **013 is not a person — it is the record named "NEW ACCOUNTS"**, used as a holding place until a real collector is given to the customer. The Customer Maintenance form starts on it, so change it to the actual collector once one is assigned.` → `Collector **013 is not a person — it is the record named "013= NEW ACCOUNTS"**, used as a holding place until a real collector is given to the customer. The Customer Maintenance form starts on it (also when you edit an old customer that has no collector), so change it to the actual collector once one is assigned. This default is set in Global Settings (*Customer — Collector*); only an Admin or Super Admin can change it.` (transaction-checks.config.ts:312; gv.sql; CUST:434,456-458; global-settings.component.html:3728-3738). ur/15 line 55: `**نئے گاہک پر 013 کیوں آ جاتا ہے؟**` (unchanged). ur/15 line 56 → `کلکٹر **013 کوئی بندہ نہیں — یہ "013= NEW ACCOUNTS" نام کا ریکارڈ ہے**، یعنی جب تک اصل کلکٹر نہ لگے تب تک کی جگہ۔ Customer Maintenance کا فارم اِسی پر کھلتا ہے (اُس پرانے گاہک کو Edit کرتے وقت بھی جس کا کلکٹر نہیں لگا)، اِس لیے کلکٹر طے ہوتے ہی اُس کا کوڈ لگا دیں۔ یہ default، Global Settings میں (*Customer — Collector*) لگتا ہے؛ اِسے صرف Admin یا Super Admin بدل سکتا ہے۔`
18. en/15 line 61: `- Installment Recovery Report — recovery by collector.` → `- Installment Recovery, Installment Sale Report — filter by collector.` (Menu 03-011-004, 03-011-001). ur/15 line 61: `- Installment Recovery Report — کلکٹر کے حساب سے وصولی۔` → `- Installment Recovery، Installment Sale Report — کلکٹر کا فلٹر۔`
19. en/15 line 62: `- Collector Collection Report, Collector Performance Summary.` → `- Collector Collection Report, Collector Perf Summary.` (Menu 03-011-006/007). ur/15 line 62: `- Collector Collection Report، Collector Performance Summary۔` → `- Collector Collection Report، Collector Perf Summary۔`

## Round 2

Inputs: en/ and ur/15 (modified 2026-11-28 00:38), 15-collector-maintenance-changes.md. The Writer rejected nothing.

### R2.1 Round-1 fixes applied
All 19 fixes are present in en/ and ur/: front matter, text lines 14, 18, 22, 24, 30-32, 34, 36 (note), 42-43, 45-46 (new rows), 51, 54, 57, 59-60, 65, 66. POC line 70 was also updated to the exact record name.

### R2.2 APPLIED-MODIFIED items and New claims
| Fix | Writer's change | Result | Evidence |
|---|---|---|---|
| 3 | "(some older customers have none)" | OK | CUST:434 required; cust.sql (563 live customers without collector) |
| 12 | incomplete-code note + "Type all three digits" | OK | collector POP.ts:212-221; POP.html:47-49 |
| 13 | copy row wording + right-click | OK (EN) | LIST.ts:30, 36-42 |
| 17 (path) | "Global Settings → Files Settings (*Customer — Collector*)" | OK | global-settings.component.html:47-52 nav item *Files Settings*; :3730 label *Customer — Collector*; select disabled unless Admin/Super Admin (:3734-3735); save bar Admin/Super Admin only (:3692-3693) |

New claims: all re-checked. OK.

### R2.3 Sentence and exact-string pass
- Front matter `Collector Maintenance` / `Files` / `/files/basic-maintenance/collector-maintenance` / `01-012-008`. OK.
- Messages: POP.ts:123,146,164,234; REPO:84; LIST.ts:32,149,267,281; record name `013= NEW ACCOUNTS` (gv.sql). All OK.
- Screen names: Customer Maintenance, Cash Receipt Voucher, Installment Recovery, Installment Sale Report, Collector Collection Report, Collector Perf Summary, Global Settings. All match Menu.
- Every changed sentence is OK.

### R2.4 EN–UR parity
| # | Mismatch | Urdu line |
|---|---|---|
| R2-P1 | Copy-block meaning. Writer's copy-block wording is correct in EN: LIST.ts:30 blocks when `PermissionArray[3] == false || PermissionArray[4] == false` (missing either right), and LIST.ts:36-42 blocks right-click under the same condition. **The Urdu row does not match.** "Print اور Excel دونوں کے حق نہیں تھے" means *neither* right was held, but the block also fires when only one right is missing. Parity and meaning mismatch. | ur:46 `| *You are Not Allowed to Copy the Content!* | Print اور Excel دونوں کے حق نہیں تھے اور Ctrl + C دبایا۔ Right-click بھی بند ہوتا ہے۔ | — |` |
Every other section matches.

### R2.5 Safety
Clean.

### Round 2 counts
Round-1 fixes applied 19/19. APPLIED-MODIFIED audited 4: OK 4. New claims: all OK. New WRONG 0, OVER-GENERAL 0, UNPROVEN 0. String mismatches 0. Parity mismatches 1.

### VERDICT: FAIL
FIX LIST
1. ur/15 line 46: `| *You are Not Allowed to Copy the Content!* | Print اور Excel دونوں کے حق نہیں تھے اور Ctrl + C دبایا۔ Right-click بھی بند ہوتا ہے۔ | — |` → `| *You are Not Allowed to Copy the Content!* | آپ نے Ctrl + C دبایا جبکہ Print اور Excel میں سے کوئی ایک حق (یا دونوں) نہیں تھا۔ Right-click بھی بند ہوتا ہے۔ | — |` (LIST.ts:30).

## Round 3 (orchestrator)

The round-2 FIX LIST was applied word for word by the orchestrator, after it re-checked list .ts:30 (`[3] == false || [4] == false`) and, for doc 14, AreaRepo.cs:131-134 plus the commented-out refresh button. The drafts were published after that.
