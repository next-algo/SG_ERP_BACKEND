# Check: 13-regional-manager-maintenance (Regional Manager, prod MCode 01-012-011)

Path keys used below:
- FE = `D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app`
- BE = `D:/ERP/STM ERP/STM_ERP_BACKEND`
- LIST = `FE views/files/basic-maintenance/regional-manager-maintenance/regional-manager-maintenance.component` (.ts / .html)
- POP = `FE views/files/basic-maintenance/regional-manager-maintenance/add-edit-regional-manager-popup/add-edit-regional-manager-popup.component` (.ts / .html)
- REPO = `BE ERP.Repository/Repository/Basic/RegionalManager/RegionalManagerRepo.cs`
- SQL helpers in this folder: `menu.sql`, `menu2.sql`, `menu3.sql`, `menu4.sql`, `menu5.sql`, `cust.sql`, `names.sql`, `gv.sql`, `gv2.sql`

Component sharing: Regional Manager, Collector and Verified By use three separate but almost identical components (diffs run: only names, labels, service and toast texts differ). Area Manager Maintenance has its own component that adds the Regional Manager field. Each screen has its own table (`RegionalManagers`, `Areas`, `Collectors`, `Verifications`).

## 1. Statement audit

| # | Sentence (short) | Result | Evidence | Note |
|---|---|---|---|---|
| 1 | "This is the list of regional managers." | OK | LIST.ts:242 (`getRegionalManagerList`), REPO:28-57 | |
| 2 | "Each area is linked to a regional manager" | OVER-GENERAL | `BE ERP.Repository/Model/Domain/Area.cs:15` (`RegionalManagerCode` is `string?`); cust.sql: **7 live areas have no regional manager** | The Area screen requires it now (`FE .../add-edit-area-popup.component.ts:165`), but old areas exist without one. |
| 3 | "each installment customer belongs to an area" | OVER-GENERAL | `FE views/files/customer-maintenance/add-edit-customer-popup/add-edit-customer-popup.component.ts:431` (`areaCode` has no validator); cust.sql: **24,836 of 100,563 live customers have no area** | Area is optional on Customer Maintenance. |
| 4 | "so recovery can be reported by regional manager" | OK | `BE ERP.Repository/Repository/Header/HeaderRepo.cs:4226,4277-4278` | |
| 5 | "Head Office staff who look after the recovery structure." | UNPROVEN | No role/branch check in LIST.ts:145-159; access = View right only | Business assumption. |
| 6 | "Add New, the All / Active / In-Active chips with counts, refresh and search." | WRONG | LIST.html:8-40 (Add New, chips), **LIST.html:51-54 refresh button is commented out**, LIST.html:55-61 search | There is no Refresh button. |
| 7 | "Columns: Sr#, Manager Code, Manager Name, Status, Action." | WRONG | LIST.html:83-93 headings are `Sr#`, `Code`, `Name`, `Status`, `Action` | `Manager Code`/`Manager Name` are only in the unused `Cols` array (LIST.ts:163-164); the header template is hard-coded. |
| 8 | Code "Three digits." | OK | POP.ts:47 mask `[/\d/,/\d/,/\d/]`; `BE ERP.Common/Enum/Enum.cs:326` `REGIONAL_MANAGER_LENGTH = 3` | |
| 9 | "When adding, the system fills in the highest code already used plus one." | OK | POP.ts:75,179-207; REPO:59-78 | Includes deleted codes (`IgnoreQueryFilters`, REPO:62). |
| 10 | "The code is read-only when editing." | WRONG | POP.html:29 (Code box `*ngIf` new only); POP.html:11-13 (`Code: …` under the heading) | In Edit/View the Code box is not shown at all; the code is shown under the heading and cannot be changed. |
| 11 | Manager Name "Yes" required, "Maximum 40 characters." | OK | POP.ts:112 | Label is **Regional Manager Name** (POP.html:58), not "Manager Name" — see §2. |
| 12 | Status "Active or In-Active." | OVER-GENERAL | POP.html:78 (toggle only in Edit/View); REPO:90 (insert forces Active) | A new record is always saved Active; the switch appears only when editing. |
| 13 | "The list loads up to 1000 managers." | OK | LIST.ts:239 | |
| 14 | "Delete is shown only to a Super Admin" | OK | LIST.html:126,195 (`USER?.roleName == 'Super Admin'`) | |
| 15 | "it marks the record deleted, after which it is hidden everywhere." | OK | LIST.ts:274-275 (status 5 via Update); `BE ERP.Repository/DbContext.cs:896-897` global filter | grep for raw SQL on `"RegionalManagers"` (`*.cs`, `*.sql`, BE whole solution) found none. Note: a deleted code still blocks reuse (REPO:24, 62). |
| 16 | *Mandatory Fields Required!* = "Code or name is empty." | OVER-GENERAL | POP.ts:120-123, 111-112; POP.html:26,107 | Save button is greyed while the form is invalid; the toast appears only when Enter is pressed. Also fires when the name is over 40 characters (no `maxlength` attribute on this input, POP.html:60-65). |
| 17 | *The Code Already Exist!!* = "Another manager uses this code." | OVER-GENERAL | POP.ts:209-235; REPO:21-26 (`IgnoreQueryFilters`) | Includes deleted managers. Shown when you leave the Code box. |
| 18 | *Access Denied* = "No right to view this screen." | OK | LIST.ts:146-158 | Also shown when the screen is opened without `?m=` (not from the menu). |
| 18a | "Ask for the right in User Rights." | WRONG (name) | menu5.sql: no live Menu row named "User Rights" | See §2. |
| 19 | "Where does the regional manager appear? In the Installment Recovery Report, as one of the filters — through the area the customer belongs to." | OVER-GENERAL | Recovery filter `FE views/reports/installments-reports/installment-recovery-report/installment-recovery-report.component.html:325-343`; also Installment Sale Report filter `.../daily-installment-sale-report/daily-installment-sale-report.component.html:155-170` + `HeaderRepo.cs:950-952`; Instal. Performance Comparison (route `instal-performance-comparison` → ManagerPerformanceSummaryComponent, `FE views/reports/reports-routing.ts:660-662`, menu 03-011-010 live) groups by regional manager (`ReportService.cs:1601-1614`); Area Manager Maintenance dropdown | It appears in more places than the one named. (Cust Booking Verify By Wise has the filter commented out: `.../customer-booking-summary-verifyBy-wise.component.html:96-`.) |
| 20 | "Does this give the manager a login? No. This record is only a name used for reporting." | OK | `BE ERP.Repository/Model/Domain/RegionalManager.cs:5-13` (Code, Name only) | |
| 21 | "A login is created separately in User Maintenance." | OK | menu5.sql: 06-001-000 "User Maintenance" live | |
| 22 | "Make it In-Active instead." | OK (advice) | — | Effect not stated: In-Active managers drop out of the Area screen's list (`add-edit-area-popup.component.ts:119`, filter `null` → Active only, REPO:31-33) but stay in report filters (`installment-recovery-report.component.ts:629` `'All'`). |
| 23 | "Deleting would break the link on the areas that still point to that manager." | OVER-GENERAL | LIST.ts:261-291 (no usage check); `AreaRepo.cs:32` Include + `DbContext.cs:896` filter → name null; area list shows `—` (`area-maintenance.component.html:118-126`) | Precise effect: no check is made; the areas keep the code but the manager's name no longer shows and the manager cannot be picked in filters. |
| 24 | Related: "Area Maintenance — each area is linked to a regional manager." | WRONG (name) | menu2.sql: 01-012-012 "Area Manager Maintenance" (01-002-000 "Area Maintenance" is Status 5) | |
| 25 | Related: "Customer Maintenance — the customer's area." | OK | menu: 01-013-000 | |
| 26 | Related: "Installment Recovery Report — filters by regional manager." | OK (fact) / name see §2 | installment-recovery-report.component.html:325-343 | |
| 27 | "All confirmed — nothing open on this screen." | OK | — | |

Totals: OK 15, WRONG 3 (#6, #7, #10), OVER-GENERAL 7 (#2, #3, #12, #16, #17, #19, #23), UNPROVEN 1 (#5). Name-only problems #18a and #24 are counted under §2.

## 2. Exact strings

| Item | Doc | Code / Menu | Result |
|---|---|---|---|
| front matter `screen` | Regional Manager Maintenance | Menu 01-012-011 Name = `Regional Manager`; route title/breadcrumb = `Regional Manager Maintenance` (`FE views/files/files-routing.ts:51-53`) | MISMATCH vs Menu — keep the page title but name the menu entry |
| front matter `area` | Files | Menu 01-000-000 `Files` → 01-012-000 `Basic Maintenance` → 01-012-011 | OK (better: `Files > Basic Maintenance`) |
| front matter `route` | /files/regional-manager-mainten | sidebar link = `/files/basic-maintenance` + `/regional-manager-mainten` (`FE shared/components/sidenav/sidenav.template.html:79`; Menu 01-012-000 State `files/basic-maintenance`, 01-012-011 State `/regional-manager-mainten`; `FE app.routing.ts:62-66`) | MISMATCH → `/files/basic-maintenance/regional-manager-mainten` |
| front matter `mcode` | TBD — take from the Menu table in production | `01-012-011` (only live row; 01-003-000 is Status 5) | MISMATCH |
| Column `Manager Code` | — | `Code` (LIST.html:85) | MISMATCH |
| Column `Manager Name` | — | `Name` (LIST.html:88) | MISMATCH |
| Field `Manager Name` | — | `Regional Manager Name` (POP.html:58) | MISMATCH |
| *Mandatory Fields Required!* | | POP.ts:122 | OK |
| *The Code Already Exist!!* | | POP.ts:233 | OK |
| *Access Denied* | | LIST.ts:149,156 | OK |
| "User Rights" (screen) | | no Menu row | MISMATCH |
| "Area Maintenance" (screen) | | Menu `Area Manager Maintenance` | MISMATCH |
| "Installment Recovery Report" (screen) | | Menu 03-011-004 `Installment Recovery`; breadcrumb `Installment Recovery Report` (`reports-routing.ts:640-642`) | MISMATCH vs Menu (lines 47, 59) |
| "Customer Maintenance", "User Maintenance" | | Menu 01-013-000, 06-001-000 | OK |

String mismatches: 9 (front matter screen, route, mcode; 3 column/field labels; User Rights; Area Maintenance; Installment Recovery Report). Front matter `area` OK.

## 3. Missed behaviour

1. View button (eye icon) needs the View right; Edit needs the Edit right; Add New needs the Insert right (LIST.html:8, 118, 122). Only the delete rule is in the doc.
2. Search box placeholder *Search code, name…*; it filters the loaded list on code and name (LIST.html:57; LIST.ts:105-118).
3. Footer *Total:* count (LIST.html:241).
4. Delete asks *Are you sure?* / *You want to delete this Regional Manager* with **Confirm**, then *Regional Manager (code) Deleted Successfully!* (LIST.ts:262-278).
5. Name is turned into capital letters as you type (POP.html:62-63).
6. Status switch only in Edit/View; hint *Active and visible* / *Inactive and hidden* (POP.html:78-90). New records always Active (REPO:90).
7. Inline messages under the boxes: *Code is required*, *Code already exists*, *Code is available*, *Regional Manager Name is required*, *Maximum length (40 characters) exceeded* (POP.html:43-52, 67-74). *Code already exists* also shows while the code is incomplete (one or two digits typed: underscore → `codeAvailability=false`, POP.ts:211-219).
8. Save stays greyed until something is changed (POP.html:107 `formChanges == false`); **Enter** saves, **Esc** closes (POP.html:26, POP.ts:30-34, POP.html:97-99).
9. Success toasts: *New Regional Manager Added Successfully!* / *Regional Manager (code) Updated Successfully!* (POP.ts:163,145).
10. Backend error *Code Already Exist!* in an Error box, if a taken code is typed and Enter is pressed before leaving the box (REPO:82-85; POP.ts:166-175).
11. *You are Not Allowed to Copy the Content!* on Ctrl+C, and right-click blocked, when the Print or Excel right is missing (LIST.ts:28-42).
12. A deleted manager's code can never be used again (REPO:24, 62).
13. In-Active effect (see #22).

## 4. Points to confirm
The doc has none open ("All confirmed"). Nothing to answer.

## 5. English-Urdu parity

| # | Mismatch | Urdu line |
|---|---|---|
| P1 | Urdu drops the whole Q&A "Does this give the manager a login? No. … User Maintenance." (EN 49-50) | (missing between ur:47 and ur:49) |
| P2 | Related-screen line says "recovery by regional manager" instead of "filters by regional manager" (EN 59) | ur:56 `- Installment Recovery Report — ریجنل مینیجر کے حساب سے وصولی۔` |
| P3 | EN "would break the link on the areas" vs Urdu "the areas will break" (stronger) | ur:50 `ڈیلیٹ کرنے سے وہ Area ٹوٹ جائیں گے جو ابھی اُس سے جڑے ہیں۔` |
| P4 | front matter `mcode: TBD` (EN has the longer TBD text) — both wrong | ur:5 |

Points-to-confirm section is not in Urdu — same as the reference ur/22, so not counted. Parity mismatches: 3 (P1-P3) + front matter handled by fixes.

## 6. Safety
No secrets, tokens, connection strings or code paths in either file. Clean.

## 7. VERDICT: FAIL

FIX LIST
1. en/13 line 2: `screen: Regional Manager Maintenance` → `screen: Regional Manager` (Menu 01-012-011 Name). ur/13 line 2 same.
2. en/13 line 4: `route: /files/regional-manager-mainten` → `route: /files/basic-maintenance/regional-manager-mainten` (sidenav.template.html:79; Menu 01-012-000/011). ur/13 line 4 same.
3. en/13 line 5: `mcode: TBD — take from the Menu table in production` → `mcode: 01-012-011`. ur/13 line 5: `mcode: TBD` → `mcode: 01-012-011`.
4. en/13 line 14: `This is the list of regional managers. Each area is linked to a regional manager, and each installment customer belongs to an area — so recovery can be reported by regional manager.` → `This is the list of regional managers. In the menu it is called **Regional Manager** (Files → Basic Maintenance); the page title reads Regional Manager Maintenance. An area can be linked to one regional manager, and a customer can be linked to one area — so recovery can be reported by regional manager. Both links are optional on older records: some areas have no regional manager, and the Area field on Customer Maintenance is not required.` (Area.cs:15; customer popup .ts:431; cust.sql). ur/13 line 14 → `یہ ریجنل مینیجروں کی لسٹ ہے۔ مینیو میں اِس کا نام **Regional Manager** ہے (Files → Basic Maintenance)؛ صفحے کے اوپر Regional Manager Maintenance لکھا آتا ہے۔ ایک Area کسی ایک ریجنل مینیجر سے جڑ سکتا ہے، اور ایک گاہک کسی ایک Area سے — اِسی طرح وصولی ریجنل مینیجر کے حساب سے دیکھی جا سکتی ہے۔ پرانے ریکارڈ میں یہ دونوں لازمی نہیں: کچھ Area کسی ریجنل مینیجر سے جڑے نہیں، اور Customer Maintenance میں Area والا خانہ لازمی نہیں۔`
5. en/13 line 18: `Head Office staff who look after the recovery structure.` → `Anyone given the View right on this screen. Adding needs the Insert right and editing needs the Edit right. Only a **Super Admin** sees Delete.` (LIST.ts:153-158; LIST.html:8,118,122,126). ur/13 line 18 → `جس کو اِس اسکرین کا View کا حق ملا ہو۔ نیا بنانے کے لیے Insert کا حق اور Edit کے لیے Edit کا حق چاہیے۔ Delete صرف **Super Admin** کو دکھتا ہے۔`
6. en/13 line 22: `Add New, the All / Active / In-Active chips with counts, refresh and search.` → `Add New, the All / Active / In-Active chips with counts, and a search box (*Search code, name…*) that filters the loaded list. Each row has View, Edit and (Super Admin only) Delete buttons. The footer shows the total.` (LIST.html:8-61,118-129,241). ur/13 line 22 → `Add New، All / Active / In-Active والے chips (گنتی کے ساتھ)، اور Search کا خانہ (*Search code, name…*) جو لوڈ ہوئی لسٹ میں ڈھونڈتا ہے۔ ہر لائن پر View، Edit اور (صرف Super Admin کے لیے) Delete بٹن ہیں۔ نیچے Total لکھا آتا ہے۔`
7. en/13 line 24: `**Columns:** Sr#, Manager Code, Manager Name, Status, Action.` → `**Columns:** Sr#, Code, Name, Status, Action.` (LIST.html:83-93). ur/13 line 24: `**کالم:** Sr#، Manager Code، Manager Name، Status، Action۔` → `**کالم:** Sr#، Code، Name، Status، Action۔`
8. en/13 line 30: `| Code | Yes | Three digits. When adding, the system fills in the highest code already used plus one. The code is read-only when editing. |` → `| Code | Yes | Three digits. When adding, the system fills in the highest code already used plus one (deleted codes count too). When you leave the box it checks the code. When editing, the Code box is not shown — the code appears under the heading and cannot be changed. |` (POP.ts:47,179-253; POP.html:11-13,29; REPO:62). ur/13 line 30 → `| Code | ہاں | تین ہندسے۔ نیا بناتے وقت سسٹم سب سے بڑے استعمال شدہ کوڈ کے بعد والا نمبر ڈال دیتا ہے (ڈیلیٹ ہوئے کوڈ بھی گنے جاتے ہیں)۔ خانے سے باہر نکلتے ہی کوڈ چیک ہوتا ہے۔ Edit میں Code کا خانہ نظر نہیں آتا — کوڈ اوپر عنوان کے نیچے لکھا آتا ہے اور بدلا نہیں جا سکتا۔ |`
9. en/13 line 31: `| Manager Name | Yes | Maximum 40 characters. |` → `| Regional Manager Name | Yes | Maximum 40 characters. Turned into capital letters as you type. |` (POP.html:58-74). ur/13 line 31: `| Manager Name | ہاں | 40 حروف تک۔ |` → `| Regional Manager Name | ہاں | 40 حروف تک۔ لکھتے ہوئے بڑے حروف (capital) میں بدل جاتا ہے۔ |`
10. en/13 line 32: `| Status | — | Active or In-Active. |` → `| Status | — | Shown only when editing: Active or In-Active. A new record is always saved as Active. An In-Active manager is no longer offered on Area Manager Maintenance, but still appears in the report filters. |` (POP.html:78; REPO:90; area popup .ts:119 + REPO:31-33; recovery report .ts:629). ur/13 line 32 → `| Status | — | صرف Edit میں نظر آتا ہے: Active یا In-Active۔ نیا ریکارڈ ہمیشہ Active محفوظ ہوتا ہے۔ In-Active مینیجر Area Manager Maintenance کی لسٹ میں نہیں آتا، لیکن رپورٹوں کے فلٹر میں آتا رہتا ہے۔ |`
11. en/13 line 34: `The list loads up to 1000 managers. Delete is shown only to a **Super Admin**; it marks the record deleted, after which it is hidden everywhere.` → `The list loads up to 1000 managers. Delete is shown only to a **Super Admin**; it asks *You want to delete this Regional Manager* and, on **Confirm**, marks the record deleted, after which it is hidden everywhere. A deleted code cannot be used again. Save stays greyed until you change something; **Enter** saves and **Esc** closes the form.` (LIST.ts:239,262-278; REPO:24,62; POP.html:26,107; POP.ts:30-34). ur/13 line 34 → `لسٹ زیادہ سے زیادہ 1000 مینیجر لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے؛ یہ پوچھتا ہے *You want to delete this Regional Manager* اور **Confirm** پر ریکارڈ ڈیلیٹ نشان ہو جاتا ہے اور پھر ہر جگہ سے چھپ جاتا ہے۔ ڈیلیٹ ہوا کوڈ دوبارہ استعمال نہیں ہو سکتا۔ جب تک کچھ بدلیں نہیں Save کا بٹن بند رہتا ہے؛ **Enter** سے Save اور **Esc** سے فارم بند ہوتا ہے۔`
12. en/13 line 40: `| *Mandatory Fields Required!* | Code or name is empty. | Fill the highlighted fields. |` → `| *Mandatory Fields Required!* | You pressed Enter while the code or name is empty, or the name is longer than 40 characters. | Fix the field marked in red. |` (POP.ts:120-123,111-112; POP.html:26,107). ur/13 line 40 → `| *Mandatory Fields Required!* | آپ نے Enter دبایا جبکہ کوڈ یا نام خالی ہے، یا نام 40 حروف سے لمبا ہے۔ | سرخ والا خانہ ٹھیک کریں۔ |`
13. en/13 line 41: `| *The Code Already Exist!!* | Another manager uses this code. | Use the code the system suggests. |` → `| *The Code Already Exist!!* / *Code Already Exist!* | Another manager — including a deleted one — uses this code. | Use the code the system suggests. |` (POP.ts:233; REPO:21-26,82-85). ur/13 line 41 → `| *The Code Already Exist!!* / *Code Already Exist!* | یہ کوڈ پہلے سے کسی مینیجر کا ہے — ڈیلیٹ ہوئے کا بھی ہو سکتا ہے۔ | سسٹم والا کوڈ لے لیں۔ |`
14. en/13 line 42: `| *Access Denied* | No right to view this screen. | Ask for the right in User Rights. |` → `| *Access Denied* | You have no View right on this screen, or opened it without using the menu. | Ask for the View right. |` (LIST.ts:146-158; menu5.sql). ur/13 line 42: `| *Access Denied* | اسکرین کا حق نہیں۔ | User Rights میں حق دلوائیں۔ |` → `| *Access Denied* | اِس اسکرین کا View کا حق نہیں، یا اسکرین مینیو کے بغیر کھولی گئی۔ | View کا حق دلوائیں۔ |`
15. en/13 add row after line 42: `| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C without the Print and Excel rights. | — |` (LIST.ts:28-34). ur/13 add after line 42: `| *You are Not Allowed to Copy the Content!* | Print اور Excel کے حق کے بغیر Ctrl + C دبایا۔ | — |`
16. en/13 lines 46-47: `**Where does the regional manager appear?**` / `In the Installment Recovery Report, as one of the filters — through the area the customer belongs to.` → keep question; answer: `On Area Manager Maintenance (each area's manager). In the **Installment Recovery** and **Installment Sale Report** screens as a filter, and in **Instal. Performance Comparison** as its own summary table — always through the area the customer belongs to.` (area popup; recovery html:325-343; sale html:155-170, HeaderRepo.cs:950-952; reports-routing.ts:660-662, ReportService.cs:1601-1614; menu4.sql). ur/13 line 47 → `Area Manager Maintenance میں (ہر Area کا مینیجر)۔ **Installment Recovery** اور **Installment Sale Report** میں فلٹر کے طور پر، اور **Instal. Performance Comparison** میں الگ خلاصے کی ٹیبل کے طور پر — ہمیشہ گاہک کے Area کے ذریعے۔`
17. ur/13: insert the missing Q&A after line 47 (parity P1): `**کیا اِس سے مینیجر کو لاگ اِن ملتا ہے؟**` / `نہیں۔ یہ ریکارڈ صرف رپورٹ کے لیے ایک نام ہے۔ لاگ اِن الگ سے User Maintenance میں بنتا ہے۔`
18. en/13 line 53: `Make it In-Active instead. Deleting would break the link on the areas that still point to that manager.` → `Make it In-Active instead. Delete does not check whether any area still points to that manager: those areas keep the manager's code, but the name no longer shows on them and the manager can no longer be picked in report filters.` (LIST.ts:261-291; AreaRepo.cs:32; DbContext.cs:896; area-maintenance.component.html:118-126). ur/13 line 50 → `نہیں، In-Active کر دیں۔ Delete یہ چیک نہیں کرتا کہ کوئی Area ابھی اُس مینیجر سے جڑا ہے یا نہیں: اُن Area پر مینیجر کا کوڈ رہتا ہے، لیکن نام نظر آنا بند ہو جاتا ہے اور رپورٹ کے فلٹر میں وہ مینیجر چنا نہیں جا سکتا۔`
19. en/13 line 57: `- Area Maintenance — each area is linked to a regional manager.` → `- Area Manager Maintenance — each area is linked to a regional manager.` (Menu 01-012-012). ur/13 line 54: `- Area Maintenance — ہر Area ایک ریجنل مینیجر سے جڑا ہوتا ہے۔` → `- Area Manager Maintenance — ہر Area ایک ریجنل مینیجر سے جڑا ہوتا ہے۔`
20. en/13 line 59: `- Installment Recovery Report — filters by regional manager.` → `- Installment Recovery, Installment Sale Report — filter by regional manager; Instal. Performance Comparison — summary by regional manager.` (menu4.sql). ur/13 line 56: `- Installment Recovery Report — ریجنل مینیجر کے حساب سے وصولی۔` → `- Installment Recovery، Installment Sale Report — ریجنل مینیجر کا فلٹر؛ Instal. Performance Comparison — ریجنل مینیجر کے حساب سے خلاصہ۔`

## Round 2

Inputs: en/ and ur/13 (modified 2026-11-28 00:35), 13-regional-manager-maintenance-changes.md. The Writer rejected nothing.

### R2.1 Round-1 fixes applied
All 20 fixes are present in both en/ and ur/ (front matter lines 2/4/5; text lines 14, 18, 22, 24, 30-32, 34, 40-43, 47-48, 50-51 (ur Q&A restored), 53-54, 58, 60). The 15 marked APPLIED match my exact text.

### R2.2 APPLIED-MODIFIED items and New claims
| Fix | Writer's change | Result | Evidence |
|---|---|---|---|
| 11 | added *Regional Manager (code) Deleted Successfully!* | OK | LIST.ts:278 |
| 13 | *Code already exists* note when leaving the box before all 3 digits; "Type all three digits" | OK | POP.ts:211,216-219 (underscore → false); POP.html:37 (blur), 47-49 (note shows when !codeAvailability and no required error) |
| 15 | "without having both the Print and the Excel right"; "Right-click is blocked too" | OK (EN) | LIST.ts:30, 36-42 |
| 16 | menu name *Instal. Performance Comp*; sentence split | OK | menu4.sql 03-011-010; manager-performance-summary.component.ts:1254 → installment.service.ts:141-143 → ReportController.cs InstallmentPerformanceSummary → ReportService.cs:1595-1614 |
| 20 | same name change | OK | menu4.sql |

New-claims list: each line re-checked against the cited code. All OK. Report-filter lists use `'All'`: installment-recovery-report.component.ts:629 and daily-installment-sale-report.component.ts:568, both confirmed.

### R2.3 Sentence and exact-string pass (whole doc, front matter included)
- Front matter: screen `Regional Manager`, area `Files`, route `/files/basic-maintenance/regional-manager-mainten`, mcode `01-012-011`. All OK (menu2.sql; sidenav.template.html:79).
- Messages: *Mandatory Fields Required!* POP.ts:122; *The Code Already Exist!!* POP.ts:233; *Code Already Exist!* REPO:84; *Code already exists* POP.html:48; *Access Denied* LIST.ts:149; *You are Not Allowed to Copy the Content!* LIST.ts:32; *You want to delete this Regional Manager* LIST.ts:264; *Regional Manager (code) Deleted Successfully!* LIST.ts:278; placeholder *Search code, name…* LIST.html:57. All OK.
- Labels and screen names: Code, Name, Regional Manager Name, Status, Area Manager Maintenance, Customer Maintenance, User Maintenance, Installment Recovery, Installment Sale Report, Instal. Performance Comp. All match Menu or code.
- Every changed sentence is OK.

### R2.4 EN–UR parity (whole files)
| # | Mismatch | Urdu line |
|---|---|---|
| R2-P1 | Copy-block meaning. Writer's copy-block wording is correct in EN: LIST.ts:30 blocks when `PermissionArray[3] == false || PermissionArray[4] == false` (missing either right), and LIST.ts:36-42 blocks right-click under the same condition. **The Urdu row does not match.** "Print اور Excel دونوں کے حق نہیں تھے" means *neither* right was held, but the block also fires when only one right is missing. Parity and meaning mismatch. | ur:43 `| *You are Not Allowed to Copy the Content!* | Print اور Excel دونوں کے حق نہیں تھے اور Ctrl + C دبایا۔ Right-click بھی بند ہوتا ہے۔ | — |` |
Every other section matches. POC is not in Urdu, as in reference ur/22.

### R2.5 Safety
No person names, secrets, tokens or code paths in either guide file. Clean.

### Round 2 counts
Round-1 fixes applied 20/20. APPLIED-MODIFIED audited 5: OK 5. New claims: all OK. New WRONG 0, OVER-GENERAL 0, UNPROVEN 0. String mismatches 0. Parity mismatches 1.

### VERDICT: FAIL
FIX LIST
1. ur/13 line 43: `| *You are Not Allowed to Copy the Content!* | Print اور Excel دونوں کے حق نہیں تھے اور Ctrl + C دبایا۔ Right-click بھی بند ہوتا ہے۔ | — |` → `| *You are Not Allowed to Copy the Content!* | آپ نے Ctrl + C دبایا جبکہ Print اور Excel میں سے کوئی ایک حق (یا دونوں) نہیں تھا۔ Right-click بھی بند ہوتا ہے۔ | — |` (LIST.ts:30).

## Round 3 (orchestrator)

The round-2 FIX LIST was applied word for word by the orchestrator, after it re-checked list .ts:30 (`[3] == false || [4] == false`) and, for doc 14, AreaRepo.cs:131-134 plus the commented-out refresh button. The drafts were published after that.
