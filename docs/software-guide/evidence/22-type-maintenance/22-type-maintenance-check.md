# Check — 22-type-maintenance (Type Maintenance)

Path legend
- FE = D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app
- BE = D:/ERP/STM ERP/STM_ERP_BACKEND
- TL = FE views/files/basic-maintenance/type-maintenance/type-maintenance.component.(ts|html)
- TP = FE views/files/basic-maintenance/type-maintenance/add-edit-type-popup/add-edit-type-popup.component.(ts|html)
- TR = BE ERP.Repository/Repository/Basic/Type/TypeRepo.cs
- IP = FE views/files/item-maintenance/add-edit-item-popup/add-edit-item-popup.component.(ts|html)
- SQL helpers: menu.sql, ctl3.sql, ctl4.sql, ctl5.sql, typ.sql, typ2.sql, rel.sql, um.sql

Table saved to: `Types` (BE ERP.Repository/Model/Domain/Type.cs: Code[4], Description[40]). FE `api/Type/*` (FE shared/services/maintenance/basic-maintenance/type/type.service.ts:17-43) → TypeController (BE ERP/Controllers/Files/Basic/TypeController.cs:34-143) → TypeService → TR. Readers: `Item.TypeCode` FK (Domain/Item.cs:38-39), `Category.TypeCode` FK (Domain/Category.cs:25-27), report filter "Select a Product Type" (FE views/reports/apply-filters-popup/apply-filters-popup.component.html:595-597).

Prod facts (ctl4.sql, typ.sql, typ2.sql): 9 types, all Active, none deleted: 001 GEYSER APPLIANCES, 002 AIR CONDITION APPLIANCES, 003 KITCHEN APPLIANCES, 004 SMALL APPLIANCES, 005 REF & DF APPLIANCES, 009 OTHERS APPLIANCES, 010 DISCONTINUED APPLIANCES, 011 WASHER & DRYER APPLIANCES, 012 AUDIO & VIDEO  APPLIANCES (two spaces in DB). Highest code 012 → next 013. Items: 1 of 18,494 has no type; all 417 categories have a type.

## 1. Statement audit

| # | Sentence (short) | Verdict | Evidence | Note |
|---|---|---|---|---|
| 1 | "This is the top level of the product structure" | OVER-GENERAL | Item.cs:20-39 (Company, Category, Capacity, Type, Series are separate FKs); Company.cs / Capacity.cs have no TypeCode | only Category points to a Type; there is no single tree |
| 2 | "Every item has a Type" | OK | IP.ts:485 `typeCode` required; typ.sql (1 legacy item of 18,494 has none) | |
| 3 | "every category also belongs to a type" | OK | Category.cs:25-27; typ.sql (417/417) | |
| 4 | "The product structure runs: Type → Company → Category → Capacity → Item" | WRONG | Company.cs (no type), Category.cs (no company), Capacity.cs (only Code, Description); IP.ts:1245-1262 category list is not narrowed by type or company | the chain does not exist in code |
| 5 | "Head Office staff who look after the product master." | n/a | — | role |
| 6 | "Add New, chips with counts, refresh and search" | WRONG | TL.html:51-55 refresh commented out; TL.html:8 Insert right | |
| 7 | "Columns: Sr#, Code, Type Description, Status, Action" | WRONG | TL.html:88 header `Description` | |
| 8 | Code "Required: —" | OK | TP.ts:110 (no validator) | |
| 9 | "Three digits, filled in by the system when adding (highest used + 1)" | OK | TP.html:35 mask; Enum.cs:310; TR:105-120 (deleted rows included) | next = 013 |
| 10 | "Read-only when editing" | OVER-GENERAL | TP.html:29 (box hidden in Edit/View), TP.html:12; TR:150-155 (Code not updated) | |
| 11 | Type Description required, max 40 | OK | TP.ts:111; TP.html:58 | |
| 12 | "Status — Active or In-Active" | OK | TP.html:78-90 | new saved Active (form default) |
| 13 | "The list loads up to 1000 types" | OK | TL.ts:239 | |
| 14 | "Delete is shown only to a Super Admin" | OK | TL.html:126,195 | |
| 15 | *Mandatory Fields Required!* = "The description is empty" | OVER-GENERAL | TP.ts:111,120-123 | also when > 40 characters |
| 16 | *The Code Already Exist!!* = "That code is already used" / "Use the code the system suggests" | OK | TP.ts:228-238; TR:123-128 | Save is NOT blocked by it (TP.html:108) → server error follows (missed §3) |
| 17 | *Type (code) Deleted Successfully!* = "marked deleted", "Super Admin only" | OK | TL.ts:278; TL.html:126 | |
| 18 | "As a required field on every item" | OK | IP.ts:485; IP.html:110-123 | |
| 19 | "as a filter in most item reports — stock, sale, margin and so on" | OK | grep `FilterPermissionsEnum.ProductType` → 20 of 23 item-report components, 63 report components overall (item-stock-report, item-sale-summary, item-margin-summary …) | filter label "Select a Product Type" |
| 20 | "The item form has a + button next to the Type field that opens this screen's form" | OK | IP.html:121 (add_circle icon, title "Add New Type"); IP.ts:1038-1053 opens AddEditTypePopupComponent | |
| 21 | "Make it In-Active so it stops appearing for new items" | OK | IP.ts:830 `filterDescription = null` → TR:37-40 Active only | |
| 22 | "Existing items keep it" | OK | TR:150-155 only the Types row changes | |
| 23 | Related: Company, Category and Capacity Maintenance / Item Maintenance / Item reports | OK | Menu 01-012-002/003/004, 01-005-000 (rel.sql) | wording "the rest of the product structure" rests on #4; fix with it |
| 24 | "The types in use are: Geyser Appliances, … Discontinued Appliances" (9 names) | OK | ctl4.sql | all 9 match prod (case differs only; DB has 2 spaces in "AUDIO & VIDEO  APPLIANCES") |

Totals: OK 17, WRONG 3 (#4, #6, #7), OVER-GENERAL 3 (#1, #10, #15), UNPROVEN 0 (#5 n/a).

## 2. Exact strings

| Item | Doc | Code / Menu | Result |
|---|---|---|---|
| `screen` | Type Maintenance | Menu 01-012-001 | OK |
| `mcode` (en L5 / ur L5) | TBD … / TBD | 01-012-001, only live row | MISMATCH |
| `route` | /files/type-maintenance | FE app.routing.ts:58 + files-routing.ts:118 | OK (sidebar link /files/basic-maintenance/type-maintenance also works) |
| `area` | Files | Menu 01-000-000 → 01-012-000 | OK |
| column "Type Description" | | TL.html:88 "Description" | MISMATCH |
| label "Type Description" | | TP.html:58 | OK |
| *Mandatory Fields Required!* / *The Code Already Exist!!* / *Type (code) Deleted Successfully!* | | TP.ts:122, TP.ts:234, TL.ts:278 | OK |
| "Company, Category and Capacity Maintenance", "Item Maintenance" | | Menu rel.sql | OK |
| 9 type names | | ctl4.sql | OK |

String mismatches: 2.

## 3. Missed behaviour
1. No *Access Denied* row: the screen shows *Access Denied* without the View right or menu code (TL.ts:145-157).
2. Save is not blocked when the code is taken (TP.html:108 has no codeAvailability check); Save then returns *Code Already Exist!* in an Error popup (TR:132-135; TP.ts:167-175).
3. The suggested code can be typed over; checked on leaving the box ("Code is available" / "Code already exists") (TP.html:29-50).
4. Description turns to capitals while typing (TP.html:62-64).
5. Save off until something changes; Enter saves (TP.html:24,108).
6. Texts: *New Type Added Successfully!* (TP.ts:164), *Type (code) Updated Successfully!* (TP.ts:146), confirm *You want to delete this Type* (TL.ts:264).
7. Delete has no in-use check (TL delete → TR:144-157 sets Status 5).
8. View / Edit / Add New need View / Edit / Insert rights (TL.html:8,118-126).
9. Ctrl+C blocked *You are Not Allowed to Copy the Content!* without both Print and Excel rights (TL.ts:28-34).
10. In the item form the Category list is not narrowed by the chosen Type (IP.ts:1245-1262).

## 4. Points to confirm
- "Discontinued Appliances is a type rather than a status. Is an item moved to it when it is discontinued, instead of being made In-Active?" — Code: no rule anywhere treats type 010 specially (grep `"010"|DISCONTINUED` BE → none). Data (typ2.sql): 747 items in type 010 (137 Active, 610 In-Active); 11,982 In-Active items sit in other types. So both practices exist; the business rule cannot be read from code. Keep the question, and the doc may add: "Today 137 Active items are under Discontinued Appliances, and most In-Active items are under other types."

## 5. English–Urdu parity

| # | EN | UR line | Mismatch |
|---|---|---|---|
| P1 | L5 mcode | ur L5 `mcode: TBD` | wrong in both |
| P2 | Section order: "7. Related screens" then "8. The types in use" | ur L57-59 types list before ur L61-65 related screens | order differs |
| P3 | L67-69 Points to confirm (Discontinued question) | — | section dropped in Urdu |

Parity mismatches: 3.

## 6. Safety
No secrets, tokens, connection strings or code paths. Clean.

## 7. VERDICT: FAIL

FIX LIST
1. en L5 `mcode: TBD — take from the Menu table in production` → `mcode: 01-012-001`; ur L5 `mcode: TBD` → `mcode: 01-012-001` (menu.sql).
2. en L14 — "This is the top level of the product structure. Every item has a **Type**, and every category also belongs to a type." → "This is the list of product types. Every item has a **Type**, and every category is linked to a type." (IP.ts:485; Category.cs:25-27). ur L14 — "یہ پروڈکٹ کے ڈھانچے کا سب سے اوپر والا درجہ ہے۔ ہر آئٹم کا ایک **Type** ہوتا ہے، اور ہر Category بھی کسی Type کے نیچے آتی ہے۔" → "یہ پروڈکٹ کی Type کی لسٹ ہے۔ ہر آئٹم کا ایک **Type** ہوتا ہے، اور ہر Category کسی Type سے جُڑی ہوتی ہے۔"
3. en L16 — "The product structure runs: **Type → Company → Category → Capacity → Item**." → "On an item, Type, Company, Category and Capacity are chosen separately. Only Category is itself linked to a Type, and the item form does not narrow the Category list by Type." (Item.cs:20-39; Company.cs; Capacity.cs; IP.ts:1245-1262). ur L16 — "ڈھانچہ ایسے چلتا ہے: **Type → Company → Category → Capacity → Item**۔" → "آئٹم پر Type، Company، Category اور Capacity الگ الگ چنی جاتی ہیں۔ صرف Category خود کسی Type سے جُڑی ہوتی ہے، اور آئٹم کے فارم میں Category کی لسٹ Type کے حساب سے چھوٹی نہیں ہوتی۔"
4. en L24 — "Add New, the All / Active / In-Active chips with counts, refresh and search." → "Add New (needs the Insert right), the All / Active / In-Active chips with counts, and search." (TL.html:8,51-55). ur L24 — "Add New، All / Active / In-Active والے chips، Refresh اور Search۔" → "Add New (Insert کا حق چاہیے)، All / Active / In-Active والے chips گنتی کے ساتھ، اور Search۔"
5. en L26 — "**Columns:** Sr#, Code, Type Description, Status, Action." → "**Columns:** Sr#, Code, Description, Status, Action. In Action: View (needs the View right), Edit (needs the Edit right) and Delete." (TL.html:88,118-126). ur L26 — "**کالم:** Sr#، Code، Type Description، Status، Action۔" → "**کالم:** Sr#، Code، Description، Status، Action۔ Action میں: View (View کا حق)، Edit (Edit کا حق) اور Delete۔"
6. en L32 — "| Code | — | Three digits, filled in by the system when adding (highest used + 1). Read-only when editing. |" → "| Code | — | Three digits, filled in by the system when adding (highest used + 1). You can type another code; it is checked when you leave the box. When editing, the Code box is not shown and the code cannot be changed. |" (TP.html:12,29-50; TR:105-120,150-155). ur L32 — "| Code | — | تین ہندسے، نیا بناتے وقت سسٹم خود ڈالتا ہے (سب سے بڑے کوڈ کے بعد والا)۔ Edit میں صرف پڑھنے کے لیے۔ |" → "| Code | — | تین ہندسے، نیا بناتے وقت سسٹم خود ڈالتا ہے (سب سے بڑے کوڈ کے بعد والا)۔ آپ دوسرا کوڈ بھی لکھ سکتے ہیں؛ خانے سے نکلتے ہی چیک ہوتا ہے۔ Edit میں Code کا خانہ نہیں آتا اور کوڈ بدلا نہیں جا سکتا۔ |"
7. en L33 — "| Type Description | Yes | Maximum 40 characters. |" → "| Type Description | Yes | Maximum 40 characters. Letters change to capitals as you type. |" (TP.html:62-64). ur L33 — "40 حروف تک۔" → "40 حروف تک۔ لکھتے ہوئے حروف خود بڑے (capital) ہو جاتے ہیں۔"
8. en L42 — "| *Mandatory Fields Required!* | The description is empty. | Fill it in. |" → "| *Mandatory Fields Required!* | The description is empty or longer than 40 characters. | Fix it. |" (TP.ts:111,120-123). ur L42 — "| *Mandatory Fields Required!* | نام خالی ہے۔ | بھر دیں۔ |" → "| *Mandatory Fields Required!* | نام خالی ہے یا 40 حروف سے لمبا ہے۔ | ٹھیک کر دیں۔ |"
9. en after L43 — add "| *Code Already Exist!* | Save was pressed although the code is taken (the form does not stop it). | Type a different code. |" and "| *Access Denied* | No right to view this screen. | Ask an administrator for the View right on this screen (User Maintenance → Privileges). |" (TP.html:108; TR:132-135; TL.ts:145-157). ur after L43 — add "| *Code Already Exist!* | کوڈ پہلے سے لیا ہوا تھا پھر بھی Save دبایا گیا (فارم نہیں روکتا)۔ | دوسرا کوڈ لکھیں۔ |" and "| *Access Denied* | اسکرین کا حق نہیں۔ | ایڈمن سے اِس اسکرین کا View حق دلوائیں (User Maintenance → Privileges)۔ |"
10. en L59 — "- Company, Category and Capacity Maintenance — the rest of the product structure." → "- Company, Category and Capacity Maintenance — the other boxes chosen on an item." (Item.cs:20-33). ur L63 — "- Company، Category اور Capacity Maintenance — ڈھانچے کا باقی حصہ۔" → "- Company، Category اور Capacity Maintenance — آئٹم پر چنے جانے والے باقی خانے۔"
11. ur — move the section "## جو Type اِس وقت استعمال میں ہیں" (ur L57-59) to after "## متعلقہ اسکرینیں" (ur L61-65), to match EN order (parity P2).
12. ur end — add "## ریویو کرنے والے سے تصدیق\n\n- **Discontinued Appliances** ایک Type ہے، Status نہیں۔ کیا کوئی آئٹم بند ہونے پر In-Active کرنے کے بجائے اِس Type میں ڈالا جاتا ہے؟" (parity P3). Optionally add to both EN L69 and the Urdu point the data line from §4: "Today 137 Active items are under Discontinued Appliances, and most In-Active items are under other types." / "ابھی Discontinued Appliances کے نیچے 137 Active آئٹم ہیں، اور زیادہ تر In-Active آئٹم دوسری Type میں ہیں۔"

## Round 2

Inputs: en/22-type-maintenance.md, ur/22-type-maintenance.md, 22-type-maintenance-changes.md (12 items: 11 APPLIED, 1 APPLIED-MODIFIED, 0 REJECTED).

### R2.1 Round-1 FIX LIST applied?
Fixes 1-11 are applied exactly in en and ur: mcode L5/L5; L14; L16; L24; L26; L32; L33; L44; L46-47; L64; ur section order (types list now ur L68-70, after related screens at L62-66).
Fix 12 (MODIFIED) adds the data line to both files, dated "November 2026" (L74 / ur L74). Re-checked with typ2.sql: 137 Active + 610 In-Active in 010, and 11,982 In-Active items in other types. Accepted.

### R2.2 New claims audited
| Claim | Verdict | Evidence |
|---|---|---|
| L36 "Save button stays off until you change something"; Enter saves | OK | TP.html:108 (`formChanges == false \|\| spinnerSave == true` only); TP.html:24 |
| L38 "Delete does not check whether items or categories still use the type" | OK | TL.ts:260-290 (status 5 via update); TypeRepo.cs:144-156 |
| L46 *Code Already Exist!* — form does not stop it | OK | TP.html:108 (no codeAvailability); TypeRepo.cs:132-135 |
| L47 Access Denied row | OK | TL.ts:145-157 |
| L48 Ctrl+C row | OK | TL.ts:28-34 |
| L16 "the item form does not narrow the Category list by Type" | OK | add-edit-item-popup.component.ts:973-988 (`reportType = '1'`, search null → CategoryRepo.cs:46-56 filter block skipped); :1245-1262 search text only |
| L16 "On an item, Type, Company, Category and Capacity are chosen separately. Only Category is itself linked to a Type" | **WRONG** | add-edit-item-popup.component.html:150 `(selectionChange)="onChangeCategory($event)"` → .ts:961-971 sets the item's `typeCode` (and pctCode) to the chosen category's type. Type is not chosen separately: picking a Category overwrites it. Also CategoryRepo.cs:190-196: changing a category's Type updates the Type of every item in that category. My round-1 fix 3 text introduced this error. |
| L60 "Make it In-Active so it stops appearing for new items" | **OVER-GENERAL** | The In-Active type leaves the item form's Type list (add-edit-item-popup.component.ts:830 → TypeRepo.cs:37-40, Active only). But choosing a category whose type is In-Active still puts that type on the new item (.ts:961-971). I passed this line in round 1; it is corrected now |

### R2.3 Sentence pass and exact strings
Changed/new sentences checked: 22 — OK 20, WRONG 1 (L16), OVER-GENERAL 1 (L60), UNPROVEN 0.
Exact strings, whole doc: front matter OK (Menu 01-012-001, files-routing.ts:118); "Description" TL.html:88; "Type Description" TP.html:58; *Mandatory Fields Required!* TP.ts:122; *The Code Already Exist!!* TP.ts:234; *Code Already Exist!* TypeRepo.cs:134; *Access Denied* TL.ts:149,156; Ctrl+C TL.ts:32; *Type (code) Deleted Successfully!* TL.ts:278; "User Maintenance → Privileges"; 9 type names (ctl4.sql). String mismatches: 0.

### R2.4 EN–UR parity
Section order now matches, the Points section is present, and all facts and messages match. Parity mismatches: 0. The fixes below change L16 and L60 in both files together.

### R2.5 Safety
Clean.

### VERDICT (Round 2): FAIL

FIX LIST
1. en L16 — current "On an item, Type, Company, Category and Capacity are chosen separately. Only Category is itself linked to a Type, and the item form does not narrow the Category list by Type." → "On an item, Type, Company, Category and Capacity each have their own box. Only Category is itself linked to a Type: when you choose a Category on the item form, its Type is filled in for you. The item form does not narrow the Category list by Type." (proof: add-edit-item-popup.component.html:150; add-edit-item-popup.component.ts:961-971, 973-988; Item.cs:20-39; Category.cs:25-27). ur L16 — current "آئٹم پر Type، Company، Category اور Capacity الگ الگ چنی جاتی ہیں۔ صرف Category خود کسی Type سے جُڑی ہوتی ہے، اور آئٹم کے فارم میں Category کی لسٹ Type کے حساب سے چھوٹی نہیں ہوتی۔" → "آئٹم پر Type، Company، Category اور Capacity کے الگ الگ خانے ہیں۔ صرف Category خود کسی Type سے جُڑی ہوتی ہے: آئٹم کے فارم میں Category چنیں تو اُس کی Type خود بھر جاتی ہے۔ آئٹم کے فارم میں Category کی لسٹ Type کے حساب سے چھوٹی نہیں ہوتی۔"
2. en L60 — current "Make it In-Active so it stops appearing for new items. Existing items keep it." → "Make it In-Active so it no longer appears in the Type list of the item form. Existing items keep it. Note: choosing a category whose type is In-Active still puts that type on the item." (proof: add-edit-item-popup.component.ts:824-832 → TypeRepo.cs:37-40; add-edit-item-popup.component.ts:961-971). ur L60 — current "In-Active کر دیں تاکہ نئے آئٹم کے لیے آنا بند ہو جائے۔ پرانے آئٹم پر وہی رہے گا۔" → "In-Active کر دیں تاکہ آئٹم کے فارم کی Type لسٹ میں نہ آئے۔ پرانے آئٹم پر وہی رہے گا۔ دھیان رہے: جس Category کی Type In-Active ہو، وہ Category چننے پر یہی Type آئٹم پر لگ جاتی ہے۔"
3. (optional, both files, Common questions) — add the Category link to the answer at L54 "Where does the type show up?" only if the reviewer wants it: "Changing a category's Type in Category Maintenance changes the Type of every item in that category." / "Category Maintenance میں کسی Category کی Type بدلیں تو اُس Category کے سارے آئٹموں کی Type بدل جاتی ہے۔" (proof: CategoryRepo.cs:190-196). Non-blocking.

## Round 3 (orchestrator)

The round-2 FIX LIST and the optional additions were applied word for word by the orchestrator, after it re-verified each proof: Privileges tab in add-edit-user-form html; item popup onChangeCategory patches typeCode; TypeRepo.GetAll active-only on null filter; CategoryRepo type cascade. The drafts were published after that.
