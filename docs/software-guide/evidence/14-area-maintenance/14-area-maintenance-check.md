# Check: 14-area-maintenance (Area Manager Maintenance, prod MCode 01-012-012)

Path keys:
- FE = `D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app`; BE = `D:/ERP/STM ERP/STM_ERP_BACKEND`
- LIST = `FE views/files/basic-maintenance/area-maintenance/area-maintenance.component` (.ts / .html)
- POP = `FE views/files/basic-maintenance/area-maintenance/add-edit-area-popup/add-edit-area-popup.component` (.ts / .html)
- REPO = `BE ERP.Repository/Repository/Basic/Area/AreaRepo.cs`
- CUST = `FE views/files/customer-maintenance/add-edit-customer-popup/add-edit-customer-popup.component.ts`
- SQL helpers in this folder: `menu*.sql`, `cust.sql`, `names.sql`

This screen has its own component and table (`Areas`). Its list .ts/.html were diffed against Regional Manager: same structure, plus the Manager column, other texts and widths. Its popup adds the Regional Manager field and the **+** button (opens the Regional Manager popup).

## 1. Statement audit

| # | Sentence (short) | Result | Evidence | Note |
|---|---|---|---|---|
| 1 | "This is where areas (area managers) are created." | OK | LIST.ts:185; names.sql | All 26 records are named after a person or a group of accounts, not a place. |
| 2 | "Every installment customer is linked to an area" | OVER-GENERAL | CUST:431 (no validator); cust.sql 24,836 / 100,563 live customers have no area | |
| 3 | "and every area is linked to a regional manager." | OVER-GENERAL | `BE ERP.Repository/Model/Domain/Area.cs:15` nullable; cust.sql 7 live areas without one | Required on this screen now (POP.ts:165). |
| 4 | "This is what lets recovery be seen area by area and manager by manager." | OK | `BE ERP.Repository/Repository/Header/HeaderRepo.cs:4224-4225,4274-4278` | |
| 5 | "The screen is titled Area Manager Maintenance inside the software." | OK | Menu 01-012-012 Name; `FE views/files/files-routing.ts:56-58` | |
| 6 | "Head Office staff who look after the recovery structure." | UNPROVEN | LIST.ts:146-160 (View right only) | |
| 7 | "The regional manager must already exist — it is a required field here." | OVER-GENERAL | POP.ts:165 (required); POP.ts:111-131 with `filterDescription = null` → REPO-RM `RegionalManagerRepo.cs:31-33` Active only | Required: yes. "Must already exist" clashes with the next sentence; and only **Active** managers are listed. |
| 8 | "A new one can be added with the + button next to the field." | OK | POP.html:99-102; POP.ts:306-337 (new one is selected) | Hidden in View mode. |
| 9 | "Add New, the All / Active / In-Active chips with counts, refresh and search." | WRONG | LIST.html:52-55 refresh commented out | No Refresh button. |
| 10 | "Columns: Sr#, Code, Description, Manager, Status, Action." | OK | LIST.html:90-103 | Manager shows `—` when none (LIST.html:118-126). |
| 11 | Code "Two digits." | OK | POP.ts:58; `BE ERP.Common/Enum/Enum.cs:327` | |
| 12 | "When adding, the system fills in the highest code already used plus one" | OK | POP.ts:86,230-258; REPO:61-80 (`IgnoreQueryFilters`) | Includes deleted codes. |
| 13 | "and says straight away whether a typed code is free." | OVER-GENERAL | POP.html:35 `(blur)`; POP.ts:260-304; POP.html:44-49 | Checked when you leave the box. *Code already exists* also shows while the code is incomplete (one digit typed → underscore → POP.ts:262-270). |
| 14 | "The code is read-only when editing." | WRONG | POP.html:30 (box only for new), POP.html:12-14 (`Code: …` under heading) | Box not shown in Edit/View. |
| 15 | Area Manager Name required, "Maximum 40 characters." | OK | POP.ts:162; POP.html:63 `maxlength="40"`, counter 57-60 | |
| 16 | Regional Manager required, "Who this area reports to." | OK | POP.ts:165; POP.html:79-108 | "reports to" is the plain meaning of the link; acceptable. |
| 17 | Status "Active or In-Active." | OVER-GENERAL | POP.html:112 (Edit/View only); REPO:92 (insert forces Active) | |
| 18 | "The list loads up to 1000 areas. Delete is shown only to a Super Admin." | OK | LIST.ts:245; LIST.html:145,219 | |
| 19 | Note: "after saving, the message reads *Regional Manager (…) Updated Successfully!*" | OVER-GENERAL | POP.ts:196 (Edit), POP.ts:214 (Add: *New Regional Manager Added Successfully!*) | Only on Edit. On Add the wrong-wording toast is a different one. |
| 20 | "the area is saved correctly" | OK | REPO:82-102,129-149 | |
| 21 | *Code is required* / *Area name is required* / *Regional Manager is required* | OK | POP.html:42,70,107 | |
| 22 | *Code already exists* / *The Code Already Exist!!* = "Another area — including a deleted one — uses this code." | OVER-GENERAL | POP.ts:284; REPO:22-27 (`IgnoreQueryFilters`); POP.html:44-46 | The inline *Code already exists* also shows while the code is incomplete. |
| 23 | *Maximum length (40 characters) exceeded* = "The name is too long." | OVER-GENERAL | POP.html:63 `maxlength="40"` stops typing/paste at 40; message POP.html:72-75 | The box will not take a 41st character, so this message does not normally appear. The 40-counter is what the user sees. |
| 24 | *Not Found!* = "The area being updated no longer exists." | OK | REPO:131-134 (query filter hides deleted) | e.g. deleted by someone else meanwhile. |
| 25 | "An area is the smaller unit and belongs to one regional manager." | OK | Area.cs:15 (one code) | |
| 26 | "A customer is linked to an area, and the manager is known through that area." | OVER-GENERAL | CUST:431 optional; HeaderRepo.cs:4277 (manager via area) | First half: "can be". |
| 27 | "Yes — edit the area and change the Regional Manager." | OK | REPO:140 | |
| 28 | "Recovery reports will follow the new manager from then on." | WRONG | HeaderRepo.cs:4225 (filter on `customer.Area.RegionalManagerCode`), 4277-4278, 950-952; `ReportService.cs:1601-1614` | Reports read the area's **current** manager every time they run. No history is kept, so after the change **old periods also** show under the new manager. |
| 29 | Related: "Regional Manager Maintenance — the managers this screen links to." | OK (fact) | | Name vs Menu, see §2. |
| 30 | Related: "Customer Maintenance — where the customer's area is set." | OK | CUST:431; customer popup .html:211 | |
| 31 | Related: "Installment Recovery Report — filters by area manager and regional manager." | OK (fact) | `installment-recovery-report.component.html:325-370` (`Reg Mng:`, `Area Mng:`) | Name vs Menu, see §2. |

Totals: OK 18, WRONG 3 (#9, #14, #28), OVER-GENERAL 9 (#2, #3, #7, #13, #17, #19, #22, #23, #26), UNPROVEN 1 (#6).

## 2. Exact strings

| Item | Doc | Code / Menu | Result |
|---|---|---|---|
| front matter `screen` | Area Maintenance | Menu 01-012-012 `Area Manager Maintenance` (01-002-000 "Area Maintenance" is Status 5) | MISMATCH |
| doc title line 10 | `# Area Maintenance` | same | MISMATCH |
| front matter `area` | Files | Files → Basic Maintenance | OK |
| front matter `route` | /files/area-maintenance | sidebar → `/files/basic-maintenance/area-maintenance` (`FE shared/components/sidenav/sidenav.template.html:79`; Menu 01-012-000 State `files/basic-maintenance`, 01-012-012 State `/area-maintenance`) | MISMATCH |
| front matter `mcode` | TBD … | `01-012-012` | MISMATCH |
| Columns | Sr#, Code, Description, Manager, Status, Action | LIST.html:90-103 | OK |
| Field labels | Code / Area Manager Name / Regional Manager / Status | POP.html:32,56,82,115 | OK |
| *Regional Manager (…) Updated Successfully!* | | POP.ts:196 | OK |
| *Code is required*, *Area name is required*, *Regional Manager is required*, *Code already exists*, *The Code Already Exist!!*, *Maximum length (40 characters) exceeded*, *Not Found!* | | POP.html:42,70,107,45; POP.ts:284; POP.html:74; REPO:134 | OK |
| "Regional Manager Maintenance" (line 64) | | Menu 01-012-011 `Regional Manager` | MISMATCH |
| "Installment Recovery Report" (line 66) | | Menu 03-011-004 `Installment Recovery` | MISMATCH |

String mismatches: 6 (screen, title, route, mcode, two screen names).

## 3. Missed behaviour

1. Rights: View (eye) needs View, Edit needs Edit, Add New needs Insert (LIST.html:9,137-144). *Access Denied* when no View right or opened without the menu (LIST.ts:148-160). *You are Not Allowed to Copy the Content!* on Ctrl+C without Print/Excel rights (LIST.ts:28-34).
2. Search placeholder *Search code, description, manager…* — filters the loaded list (LIST.html:59).
3. Delete: *Are you sure?* / *You want to delete this Area* → **Confirm** → *Area (code) Deleted Successfully!* (LIST.ts:267-283).
4. *Mandatory Fields Required!* when Enter is pressed with a required field empty (POP.ts:171-175; POP.html:27). Not in the doc's table.
5. Name: capital letters as you type, counter `n/40` (POP.html:57-65).
6. Only **Active** regional managers are listed in the drop-down (POP.ts:119 → `RegionalManagerRepo.cs:31-33`). Editing an area whose manager is In-Active shows the box empty.
7. BUG (for reviewer, not for the guide): the search box inside the Regional Manager drop-down filters on a `description` field that the manager list does not have (POP.ts:354 vs `BE ERP.Common/ViewModel/Basic/RegionalManagerVM.cs:5-8`), so typing in it throws and does not filter. Suggest a Points-to-confirm line.
8. Save greyed until a change; Enter saves; Esc closes (POP.html:27,139; POP.ts:35-39).
9. Backend *Code Already Exist!* if a taken code is typed and Enter is pressed before leaving the box (REPO:84-87).
10. In-Active effect: an In-Active area is not offered on Customer Maintenance (CUST:875 `filterDescription = null` → REPO:33-35 Active only) but stays in report filters (`installment-recovery-report.component.ts:611` `'All'`).
11. A deleted area code can never be reused (REPO:25, 64).

## 4. Points to confirm

| Doc item | Answer from code/data | Doc change |
|---|---|---|
| "Is an 'area' a geographic area, or the area manager himself? The screen mixes both wordings." | **Answerable.** Code calls it an area manager everywhere the user looks: menu and page title *Area Manager Maintenance* (menu2.sql; files-routing.ts:58), field *Area Manager Name* (POP.html:56), popup sub-title *Create a new area manager record* (POP.html:16), report filter *Area Mng:* (installment-recovery-report.component.html:356). The only "area" wording is the list column *Description*, the delete text *You want to delete this Area* and the toast *Area (code) Deleted Successfully!*. Data (names.sql, 26 rows): every name is a person (some with a phone number) or a group of accounts — *NEW ACCOUNT*, *ZERO COLLECTION GROUP*, *VEHICLE A/C BAD DEBITS*, *DOCTOR SB. LIST*. None is a place. | Line 14 states it (fix 4). Replace the question with the open business point: some records are groups, not people. |

## 5. English-Urdu parity

| # | Mismatch | Urdu line |
|---|---|---|
| P1 | Related line drops "— the managers this screen links to." | ur:64 `- Regional Manager Maintenance۔` |

All other Urdu lines carry the same facts (and the same errors, fixed below in pairs). POC section absent in Urdu as in reference ur/22 — not counted.

## 6. Safety
Clean. No secrets, tokens, connection strings or code paths. (Person names from names.sql were not copied into this check file.)

## 7. VERDICT: FAIL

FIX LIST
1. en/14 line 2: `screen: Area Maintenance` → `screen: Area Manager Maintenance`. ur/14 line 2 same. (Menu 01-012-012)
2. en/14 line 4: `route: /files/area-maintenance` → `route: /files/basic-maintenance/area-maintenance`. ur/14 line 4 same. (sidenav.template.html:79; Menu 01-012-000/012)
3. en/14 line 5: `mcode: TBD — take from the Menu table in production` → `mcode: 01-012-012`. ur/14 line 5: `mcode: TBD` → `mcode: 01-012-012`.
4. en/14 line 10: `# Area Maintenance` → `# Area Manager Maintenance`. ur/14 line 10: `# Area Maintenance (ایریا مینٹیننس)` → `# Area Manager Maintenance (ایریا مینیجر مینٹیننس)`.
5. en/14 line 14: `This is where areas (area managers) are created. Every installment customer is linked to an area, and every area is linked to a regional manager. This is what lets recovery be seen area by area and manager by manager.` → `This is where area managers are created. Each record is named after an area manager or a group of accounts (for example NEW ACCOUNT or ZERO COLLECTION GROUP), not after a place. A customer can be linked to one area, and an area to one regional manager. This is what lets recovery be seen area by area and manager by manager. Both links are optional on older records: some customers have no area and some areas have no regional manager.` (names.sql; CUST:431; Area.cs:15; cust.sql; HeaderRepo.cs:4224-4225). ur/14 line 14 → `یہاں ایریا مینیجر بنائے جاتے ہیں۔ ہر ریکارڈ کسی ایریا مینیجر یا کھاتوں کے کسی گروپ کے نام پر ہوتا ہے (جیسے NEW ACCOUNT یا ZERO COLLECTION GROUP)، کسی جگہ کے نام پر نہیں۔ ایک گاہک کسی ایک Area سے جڑ سکتا ہے، اور ایک Area کسی ایک ریجنل مینیجر سے۔ اِسی وجہ سے وصولی ایریا کے حساب سے اور مینیجر کے حساب سے دیکھی جا سکتی ہے۔ پرانے ریکارڈ میں یہ دونوں لازمی نہیں: کچھ گاہکوں کا Area نہیں اور کچھ Area کسی ریجنل مینیجر سے جڑے نہیں۔`
6. en/14 line 20: `Head Office staff who look after the recovery structure.` → `Anyone given the View right on this screen. Adding needs the Insert right and editing needs the Edit right. Only a **Super Admin** sees Delete.` (LIST.ts:155-160; LIST.html:9,137-148). ur/14 line 20 → `جس کو اِس اسکرین کا View کا حق ملا ہو۔ نیا بنانے کے لیے Insert کا حق اور Edit کے لیے Edit کا حق چاہیے۔ Delete صرف **Super Admin** کو دکھتا ہے۔`
7. en/14 line 24: `The regional manager must already exist — it is a required field here. A new one can be added with the **+** button next to the field.` → `Regional Manager is a required field here, and the list shows only **Active** regional managers. If the manager is not there yet, add one with the **+** button next to the field; the new manager is then selected for you.` (POP.ts:119,165,306-337; RegionalManagerRepo.cs:31-33). ur/14 line 24 → `یہاں Regional Manager والا خانہ لازمی ہے، اور لسٹ میں صرف **Active** ریجنل مینیجر آتے ہیں۔ اگر مینیجر ابھی نہیں بنا تو ساتھ والے **+** بٹن سے بنا لیں؛ نیا مینیجر خود ہی چن لیا جاتا ہے۔`
8. en/14 line 28: `Add New, the All / Active / In-Active chips with counts, refresh and search.` → `Add New, the All / Active / In-Active chips with counts, and a search box (*Search code, description, manager…*) that filters the loaded list. Each row has View, Edit and (Super Admin only) Delete buttons. The footer shows the total.` (LIST.html:9-62,137-148,272). ur/14 line 28 → `Add New، All / Active / In-Active والے chips (گنتی کے ساتھ)، اور Search کا خانہ (*Search code, description, manager…*) جو لوڈ ہوئی لسٹ میں ڈھونڈتا ہے۔ ہر لائن پر View، Edit اور (صرف Super Admin کے لیے) Delete بٹن ہیں۔ نیچے Total لکھا آتا ہے۔`
9. en/14 line 30: `**Columns:** Sr#, Code, Description, Manager, Status, Action.` → `**Columns:** Sr#, Code, Description, Manager, Status, Action. Manager shows — when the area has no regional manager.` (LIST.html:118-126). ur/14 line 30 → `**کالم:** Sr#، Code، Description، Manager، Status، Action۔ اگر Area کا کوئی ریجنل مینیجر نہ ہو تو Manager میں — آتا ہے۔`
10. en/14 line 36: `| Code | Yes | Two digits. When adding, the system fills in the highest code already used plus one, and says straight away whether a typed code is free. The code is read-only when editing. |` → `| Code | Yes | Two digits. When adding, the system fills in the highest code already used plus one (deleted codes count too). When you leave the box it says whether the code is free. When editing, the Code box is not shown — the code appears under the heading and cannot be changed. |` (POP.ts:58,230-304; POP.html:12-14,30,35; REPO:64). ur/14 line 36 → `| Code | ہاں | دو ہندسے۔ نیا بناتے وقت سسٹم سب سے بڑے استعمال شدہ کوڈ کے بعد والا نمبر ڈال دیتا ہے (ڈیلیٹ ہوئے کوڈ بھی گنے جاتے ہیں)۔ خانے سے باہر نکلتے ہی بتا دیتا ہے کہ کوڈ خالی ہے یا نہیں۔ Edit میں Code کا خانہ نظر نہیں آتا — کوڈ اوپر عنوان کے نیچے لکھا آتا ہے اور بدلا نہیں جا سکتا۔ |`
11. en/14 line 37: `| Area Manager Name | Yes | Maximum 40 characters. |` → `| Area Manager Name | Yes | Maximum 40 characters — a counter shows how many are used, and the box stops at 40. Turned into capital letters as you type. |` (POP.html:57-65). ur/14 line 37 → `| Area Manager Name | ہاں | 40 حروف تک — ساتھ گنتی نظر آتی ہے اور 40 کے بعد خانہ مزید نہیں لیتا۔ لکھتے ہوئے بڑے حروف (capital) میں بدل جاتا ہے۔ |`
12. en/14 line 38: `| Regional Manager | Yes | Who this area reports to. A new one can be added with the **+** button. |` → `| Regional Manager | Yes | Who this area reports to. Only Active regional managers are listed. A new one can be added with the **+** button. |` (POP.ts:119). ur/14 line 38 → `| Regional Manager | ہاں | یہ Area کس کے نیچے آتا ہے۔ لسٹ میں صرف Active ریجنل مینیجر آتے ہیں۔ **+** سے نیا بھی بن سکتا ہے۔ |`
13. en/14 line 39: `| Status | — | Active or In-Active. |` → `| Status | — | Shown only when editing: Active or In-Active. A new area is always saved as Active. An In-Active area is no longer offered on Customer Maintenance, but still appears in the report filters. |` (POP.html:112; REPO:92; CUST:875; installment-recovery-report.component.ts:611). ur/14 line 39 → `| Status | — | صرف Edit میں نظر آتا ہے: Active یا In-Active۔ نیا Area ہمیشہ Active محفوظ ہوتا ہے۔ In-Active Area، Customer Maintenance کی لسٹ میں نہیں آتا، لیکن رپورٹوں کے فلٹر میں آتا رہتا ہے۔ |`
14. en/14 line 41: `The list loads up to 1000 areas. Delete is shown only to a **Super Admin**.` → `The list loads up to 1000 areas. Delete is shown only to a **Super Admin**; it asks *You want to delete this Area* and, on **Confirm**, shows *Area (code) Deleted Successfully!*. A deleted code cannot be used again. Save stays greyed until you change something; **Enter** saves and **Esc** closes the form.` (LIST.ts:245,267-283; REPO:25,64; POP.html:27,139; POP.ts:35-39). ur/14 line 41 → `لسٹ زیادہ سے زیادہ 1000 ایریا لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے؛ یہ پوچھتا ہے *You want to delete this Area* اور **Confirm** پر *Area (code) Deleted Successfully!* آتا ہے۔ ڈیلیٹ ہوا کوڈ دوبارہ استعمال نہیں ہو سکتا۔ جب تک کچھ بدلیں نہیں Save کا بٹن بند رہتا ہے؛ **Enter** سے Save اور **Esc** سے فارم بند ہوتا ہے۔`
15. en/14 line 43: `> **Note:** after saving, the message reads *"Regional Manager (…) Updated Successfully!"* even though an **area** was saved. It is only the wording of the message; the area is saved correctly.` → `> **Note:** the save messages name a regional manager even though an **area** was saved: *"New Regional Manager Added Successfully!"* after adding, and *"Regional Manager (…) Updated Successfully!"* after editing. It is only the wording of the message; the area is saved correctly.` (POP.ts:196,214). ur/14 line 43 → `> **دھیان رہے:** Save کے میسج میں ریجنل مینیجر کا نام آتا ہے حالانکہ **ایریا** محفوظ ہوا ہے: نیا بنانے پر *"New Regional Manager Added Successfully!"* اور Edit کے بعد *"Regional Manager (…) Updated Successfully!"*۔ یہ صرف میسج کی لکھائی کی بات ہے؛ ایریا ٹھیک محفوظ ہوتا ہے۔`
16. en/14 add row above line 49: `| *Mandatory Fields Required!* | You pressed Enter while a required field is empty. | Fill the field marked in red. |` (POP.ts:171-175; POP.html:27). ur/14 add above line 49: `| *Mandatory Fields Required!* | آپ نے Enter دبایا جبکہ کوئی ضروری خانہ خالی ہے۔ | سرخ والا خانہ بھریں۔ |`
17. en/14 line 50: `| *Code already exists* / *The Code Already Exist!!* | Another area — including a deleted one — uses this code. | Use the code the system suggests. |` → `| *Code already exists* / *The Code Already Exist!!* / *Code Already Exist!* | Another area — including a deleted one — uses this code. *Code already exists* also shows while the code is not complete (only one digit typed). | Type both digits, or use the code the system suggests. |` (POP.ts:262-287; POP.html:44-46; REPO:22-27,84-87). ur/14 line 50 → `| *Code already exists* / *The Code Already Exist!!* / *Code Already Exist!* | یہ کوڈ پہلے سے کسی Area کا ہے — ڈیلیٹ ہوئے کا بھی ہو سکتا ہے۔ کوڈ ادھورا ہو (صرف ایک ہندسہ لکھا ہو) تب بھی *Code already exists* آتا ہے۔ | دونوں ہندسے لکھیں، یا سسٹم والا کوڈ لے لیں۔ |`
18. en/14 line 51: delete the row `| *Maximum length (40 characters) exceeded* | The name is too long. | Shorten it. |` (POP.html:63 `maxlength="40"` — the box cannot go past 40; covered by fix 11). ur/14 line 51: delete `| *Maximum length (40 characters) exceeded* | نام لمبا ہے۔ | چھوٹا کریں۔ |`
19. en/14 add rows after line 52: `| *Access Denied* | You have no View right on this screen, or opened it without using the menu. | Ask for the View right. |` and `| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C without the Print and Excel rights. | — |` (LIST.ts:28-34,148-160). ur/14 add after line 52: `| *Access Denied* | اِس اسکرین کا View کا حق نہیں، یا اسکرین مینیو کے بغیر کھولی گئی۔ | View کا حق دلوائیں۔ |` and `| *You are Not Allowed to Copy the Content!* | Print اور Excel کے حق کے بغیر Ctrl + C دبایا۔ | — |`
20. en/14 line 57: `An area is the smaller unit and belongs to one regional manager. A customer is linked to an area, and the manager is known through that area.` → `An area is the smaller unit and belongs to one regional manager. A customer can be linked to one area, and the regional manager is known through that area.` (Area.cs:15; CUST:431; HeaderRepo.cs:4277). ur/14 line 57 → `Area چھوٹی اکائی ہے اور کسی ایک ریجنل مینیجر کے نیچے آتا ہے۔ گاہک کسی ایک Area سے جڑ سکتا ہے، اور ریجنل مینیجر کا پتا اُسی Area سے چلتا ہے۔`
21. en/14 line 60: `Yes — edit the area and change the Regional Manager. Recovery reports will follow the new manager from then on.` → `Yes — edit the area and change the Regional Manager. The reports always use the area's current regional manager, so after the change all of the area's customers — old periods too — show under the new manager. The old link is not kept.` (HeaderRepo.cs:950-952,4225,4277-4278; ReportService.cs:1601-1614). ur/14 line 60 → `ہاں۔ Edit کر کے Regional Manager بدل دیں۔ رپورٹیں ہمیشہ Area کا موجودہ ریجنل مینیجر لیتی ہیں، اِس لیے بدلنے کے بعد اُس Area کے سب گاہک — پرانی تاریخوں سمیت — نئے مینیجر کے نیچے دکھتے ہیں۔ پرانا تعلق محفوظ نہیں رہتا۔`
22. en/14 line 64: `- Regional Manager Maintenance — the managers this screen links to.` → `- Regional Manager — the managers this screen links to.` (Menu 01-012-011). ur/14 line 64: `- Regional Manager Maintenance۔` → `- Regional Manager — وہ مینیجر جن سے یہ اسکرین جڑتی ہے۔` (also fixes parity P1)
23. en/14 line 66: `- Installment Recovery Report — filters by area manager and regional manager.` → `- Installment Recovery — filters by area manager and regional manager.` (Menu 03-011-004). ur/14 line 66: `- Installment Recovery Report — ایریا اور ریجنل مینیجر کے فلٹر۔` → `- Installment Recovery — ایریا اور ریجنل مینیجر کے فلٹر۔`
24. en/14 line 70: `- Is an "area" a geographic area, or the area manager himself? The screen mixes both wordings.` → `- Some area records are groups of accounts rather than people (NEW ACCOUNT, ZERO COLLECTION GROUP, VEHICLE A/C BAD DEBITS, DOCTOR SB. LIST). Is that the intended use of this screen?` and add `- The search box inside the Regional Manager list on this form does not filter (it looks for a field the list does not have). Fix in software?` (names.sql; POP.ts:354 vs RegionalManagerVM.cs:5-8). No Urdu change (POC not in Urdu).

## Round 2

Inputs: en/ and ur/14 (modified 2026-11-28 00:36-00:37), 14-area-maintenance-changes.md. The Writer rejected nothing.

### R2.1 Round-1 fixes applied
All 24 fixes are present in en/ and ur/: front matter, title line 10, text lines 14, 20, 24, 28, 30, 36-39, 41, 43, 49 (new row), 51, the *Maximum length* row removed, 53-54 (new rows), 59, 62, 66, 68, and POC lines 72-73 (en only).

### R2.2 APPLIED-MODIFIED items and New claims
| Fix | Writer's change | Result | Evidence |
|---|---|---|---|
| 5 | names described only as stored: person names (some with phone) or group names, quoted with code prefix ("13=NEW ACCOUNT", "19= VEHICLE A/C BAD DEBITS"); none is a place | OK | names.sql (26 rows; row 13 `13=NEW ACCOUNT`, row 19 `19= VEHICLE A/C BAD DEBITS`; exact spelling matches) |
| 17 | "if you leave the box with only one digit typed" | OK | POP.html:35 (blur only), POP.ts:262,267-270, POP.html:44-46; 2-digit mask POP.ts:58; an empty box shows *Code is required* instead (POP.html:40-44) |
| 19 | copy row wording + right-click | OK (EN) | LIST.ts:30, 36-42 |
| 24 | neutral group question; bug line | OK | names.sql; POP.ts:340-356 filters `bank.description`, RegionalManagerVM.cs:5-8 has no Description |

New claims: all re-checked. OK. Fix 21 proof re-verified: HeaderRepo.cs:4225, 4277-4278, 950-952; AreaRepo.cs:139-144 overwrites with no log.

### R2.3 Sentence and exact-string pass (whole doc, front matter included)
- Front matter: `Area Manager Maintenance` / `Files` / `/files/basic-maintenance/area-maintenance` / `01-012-012`. OK.
- Messages and labels: all match code (POP.html:42,45,70,107; POP.ts:171-175,196,214,284; REPO:86,134; LIST.ts:32,151,269,283; LIST.html:59 placeholder; columns LIST.html:90-103).
- **Unchanged line found wrong in this pass:** en:52 / ur:52 *Not Found!* row, What to do "Refresh the list." The doc now (correctly) lists no Refresh button (LIST.html:52-55 commented out). Closing the form after an error returns `false`, and the list does **not** reload (area-maintenance.component.ts afterClosed: `if(!res) return;`, same block as LIST.ts:203-206). So the user must reload the page. Result: OVER-GENERAL (points to a button that does not exist).

### R2.4 EN–UR parity (whole files)
| # | Mismatch | Urdu line |
|---|---|---|
| R2-P1 | Copy-block meaning. Writer's copy-block wording is correct in EN: LIST.ts:30 blocks when `PermissionArray[3] == false || PermissionArray[4] == false` (missing either right), and LIST.ts:36-42 blocks right-click under the same condition. **The Urdu row does not match.** "Print اور Excel دونوں کے حق نہیں تھے" means *neither* right was held, but the block also fires when only one right is missing. Parity and meaning mismatch. | ur:54 `| *You are Not Allowed to Copy the Content!* | Print اور Excel دونوں کے حق نہیں تھے اور Ctrl + C دبایا۔ Right-click بھی بند ہوتا ہے۔ | — |` |
Every other section matches.

### R2.5 Safety
No secrets, tokens or code paths. Names quoted are group names only. "11=DOCTOR SB. LIST" (POC, reviewer-only) is a title with no personal name. Clean.

### Round 2 counts
Round-1 fixes applied 24/24. APPLIED-MODIFIED audited 4: OK 4. New claims: all OK. New WRONG 0, OVER-GENERAL 1 (Not Found row), UNPROVEN 0. String mismatches 0. Parity mismatches 1.

### VERDICT: FAIL
FIX LIST
1. en/14 line 52: `| *Not Found!* | The area being updated no longer exists. | Refresh the list. |` → `| *Not Found!* | The area being updated no longer exists (for example, someone deleted it meanwhile). | Close the form and reload the page. |` (REPO:131-134; LIST.html:52-55 no Refresh button; LIST.ts afterClosed returns on `false`). ur/14 line 52: `| *Not Found!* | جو Area بدل رہے ہیں وہ موجود نہیں۔ | لسٹ Refresh کریں۔ |` → `| *Not Found!* | جو Area بدل رہے ہیں وہ موجود نہیں (مثلاً اِسی دوران کسی نے ڈیلیٹ کر دیا)۔ | فارم بند کر کے صفحہ دوبارہ لوڈ کریں۔ |`
2. ur/14 line 54: `| *You are Not Allowed to Copy the Content!* | Print اور Excel دونوں کے حق نہیں تھے اور Ctrl + C دبایا۔ Right-click بھی بند ہوتا ہے۔ | — |` → `| *You are Not Allowed to Copy the Content!* | آپ نے Ctrl + C دبایا جبکہ Print اور Excel میں سے کوئی ایک حق (یا دونوں) نہیں تھا۔ Right-click بھی بند ہوتا ہے۔ | — |` (LIST.ts:30).

## Round 3 (orchestrator)

The round-2 FIX LIST was applied word for word by the orchestrator, after it re-checked list .ts:30 (`[3] == false || [4] == false`) and, for doc 14, AreaRepo.cs:131-134 plus the commented-out refresh button. The drafts were published after that.
