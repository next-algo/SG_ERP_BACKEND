# Check: 01-item-maintenance (Item Maintenance, Files menu)

Checker pass on en/01-item-maintenance.md and ur/01-item-maintenance.md, done 27-28 Nov 2026.

Paths used below (short forms):
- FE-LIST = LC_Frontend/src/app/views/files/item-maintenance/item-maintenance.component.ts / .html
- FE-FORM = LC_Frontend/src/app/views/files/item-maintenance/add-edit-item-popup/add-edit-item-popup.component.ts / .html
- ITEMREPO = STM_ERP_BACKEND/ERP.Repository/Repository/Basic/Item/ItemRepo.cs
- ITEMSVC = STM_ERP_BACKEND/ERP.Service/Services/Basic/Item/ItemService.cs
- ITEMCTRL = STM_ERP_BACKEND/ERP/Controllers/Files/ItemController.cs
- PCREPO = STM_ERP_BACKEND/ERP.Repository/Repository/PriceChange/PriceChangeRepo.cs
- PCCTRL = STM_ERP_BACKEND/ERP/Controllers/Transactions/HeadOffice/PriceChangeController.cs
- TXREPO = STM_ERP_BACKEND/ERP.Repository/Repository/Transaction/TransactionRepo.cs
- HDREPO = STM_ERP_BACKEND/ERP.Repository/Repository/Header/HeaderRepo.cs
- CASHSALE = LC_Frontend/src/app/views/transactions/item-sale/branch-item-sale/br-cash-sale/br-cash-sale-popup/br-cash-sale-popup.component.ts (the routed one: transactions-routing.ts:40)
- DB = read-only queries on stm_prod (b01-menu*.sql, b01-globals.sql, b01-company.sql, b01-priv.sql, b01-roles.sql in this folder)

## 1. Statement audit (English doc)

| # | Sentence (short) | Verdict | Evidence | Note |
|---|---|---|---|---|
| 1 | L14 every product created here: code, name, company, category, tax, serial | OK | FE-FORM.html:37-325 | |
| 2 | L16 nothing can be purchased/sold/issued/reported until it exists here | OK | Item is the master all pickers read (ITEMREPO:703-720, 1138-1145) | |
| 3 | L16 missing on sale screen = not created / In-Active / not visible to branch | OK | ITEMREPO:706-708, 1141, 1367 (Active + BranchVisibility null or contains branch) | |
| 4 | L18 rates not entered here, read-only, set from price/cost screens | OK | FE-FORM.html:254-284 readonly; PCREPO:702-870 write them | Installment fields handled later in doc |
| 5 | L22 HO purchase/pricing dept use it; branch users only view | UNPROVEN | DB b01-priv.sql: only 22 Admin-role accounts hold rights on 01-005-000, no User-role account has any; department is business info | move to Points to confirm |
| 6 | L26 Type/Company/Category/Capacity must exist, + button creates on the spot | OK | FE-FORM.html:121,139,158,176,195 | Series also has + |
| 7 | L35 100 per page, next page loaded as you move | OK | FE-LIST.ts:62, 530-579 | |
| 8 | L41 Add New only with Add right | OK | FE-LIST.html:10 PermissionArray[2] | missed: opens a new browser tab (FE-LIST.ts:496-499) |
| 9 | L42 All/Active/In-Active chips filter + counts | OK | FE-LIST.html:18-38; ITEMREPO:4180-4253 | missed: Dormant chip |
| 10 | L43 Regular/Local chips with counts | OK | FE-LIST.html:50-65 | |
| 11 | L44 List/Tree, tree groups under Company or Category | OK | FE-LIST.ts:274-298, html:458-466 | |
| 12 | L45 Insights summary, click company/category filters | OK | FE-LIST.ts:381-426, html:122-176 | top 3 only |
| 13 | L46 Health: duplicate codes, blank description, click shows them | OK | FE-LIST.ts:400-425, html:189-202 | |
| 14 | L47 Filter box under Code and Description | OK | FE-LIST.html:231-252 | |
| 15 | L48 Refresh reloads list and counts | OK | FE-LIST.ts:696-701 | |
| 16 | L49 Search code + description as you type | OK | FE-LIST.ts:735-760; ITEMREPO:95-101 | |
| 17 | L51 columns and their values | OK | FE-LIST.html:266-325 | |
| 18 | L53 Edit (pencil); Delete only Super Admin, with confirmation | OVER-GENERAL | FE-LIST.html:328-337: Edit needs Edit right; Delete needs Edit right AND roleName 'Super Admin'; without Edit right row shows "No Access" | |
| 19 | L57 five sections, chips jump + turn green, counter of fields left | OK | FE-FORM.ts:152-173, 207-215; html:17-31 | counter counts invalid controls |
| 20 | L63 Model Number required, max 15, spaces removed, capitals | OK | FE-FORM.ts:478, 591-612; html:47-50 | |
| 21 | L63 checked while you type, green tick or *Model Number already exist* | WRONG | FE-FORM.html:49 check runs on blur; FE-FORM.ts:622-660 popup text *The Code Already Exist!!*; `checkCodeAlreadyExist` is never set true (ts:231,607,621) so html:57 *Model Number already exist** never shows | |
| 22 | L63 code cannot be changed after save | OK | FE-FORM.html:47 readonly in EDIT | |
| 23 | L64 PCT max 8; carried onto Daily FBR Sale Report per line | OVER-GENERAL | max 8 FE-FORM.ts:481. Menu name is "FBR Sale Report" (DB 03-003-024, 04-013-000). Report reads the item's CURRENT PCT (HDREPO:5053), not a copy. Also sent to FBR per line (HDREPO:5224), shown as HS Code in Sale Tax Register (TXREPO:6425), auto-filled from Category (FE-FORM.ts:961-971) and overwritten on all items when the Category's PCT changes (CategoryRepo.cs:198-205) | |
| 24 | L65 Warranty free text max 40 | OK | FE-FORM.ts:480 | uppercased (html:81) |
| 25 | L66 Description required, max 50, unique | OK | FE-FORM.ts:479; ITEMREPO:117-121,130-133,177-180 | case/space-insensitive; uppercased html:94 |
| 26 | L73 Company = brand/manufacturer | OK | DB b01-company.sql: ACSON, ADMIRAL, AIWA, AKAI ... | |
| 27 | L76 Series optional, can be cleared | OK | FE-FORM.ts:489; html:191 "Clear" option | |
| 28 | L77 Visible On Branches Required = Yes | WRONG | FE-FORM.ts:484 no validator; empty list -> ItemFullVM.cs:82-93 saves null -> null = visible on every branch (ITEMREPO:706,1141); FE-FORM.ts:707-711 "All" also saved as empty | |
| 29 | L83 Tax: "This decides whether a sale reaches FBR"; no Tax=Yes item -> not sent | OVER-GENERAL | rule part OK HDREPO:524-531,5186-5189; but FBR_STATUS, branch POSId and FBRToken are also required (HDREPO:5163-5184) | |
| 30 | L84 Tax Rate starts at 18; written on FBR invoice line with PCT | OK | default transaction-checks.config.ts:318 (not overridden on prod: TRANSACTION_CHECKS key absent, DB b01-menu3.sql); HDREPO:5224-5229 | missed: drives GST on sale lines |
| 31 | L86 note on section | OK | FE-FORM.html:243 | paraphrase |
| 32 | L88 Warranty, Order Qty, Re-order Level, Installment %, Installment Rate, Web Index: nothing reads them | OVER-GENERAL | own grep (below). Installment % IS read: ITEMREPO:2177 `NoOfInstallment = x.InstallmentPercentage` (screen ignores it, installment-item-list.component.ts:378-393). Order Qty, Re-order Level, Web Index have no control on the form at all (FE-FORM.ts:490-491,507; not in html) | |
| 33 | L90 Re-order Level report works from sales quantities | OK | ITEMREPO:2429-2525 (primary/secondary sale + stock) | name is "Item Reorder Level" |
| 34 | L91 Install. list does not use item Installment Rate | OK | ITEMSVC:100-121 computes its own | |
| 35 | L95 list of read-only rates | OK | FE-FORM.html:254-284 | |
| 36 | L95 they change when a price list or cost sheet is posted | OVER-GENERAL | PCREPO:242-299 (Cost/Price/Commission/Local/Turnover/Web sheets, Price List Updation); CommissionRepo.cs:21-44 | |
| 37 | L97 only Installment % and Installment Rate can be typed | OK | FE-FORM.html:271-272 | |
| 38 | L99 "Four of these rates do more than sit on the item" | OVER-GENERAL | Saleman Rate is also a sale floor (CASHSALE:2088-2090,2163-2175); MRP+Tax Rate give the GST (CASHSALE:2546); turnover % and Cash/Fix commission feed the Auto JV (TXREPO:7770-7771, 7816-7834) | |
| 39 | L103 Lock Rate floor unless branch/user exempt | OK | CASHSALE:2123-2160 | |
| 40 | L104 GTF: cash+credit lines above Fix, margin x %, 9% default | OK | TXREPO:7592-7631; default globally-data-storage.service.ts:402, report-settings.config.ts:191 (REPORTS_SETTINGS not saved on prod) | sale returns subtract |
| 41 | L104 only employees with Greater Than Fix = Yes | OK | TXREPO:7724-7727 | |
| 42 | L104 Fix Rate Report / Summary / "sale with Fix and Lock rate" reports | OK | Extension.cs:160-215; reports-routing.ts:687,692,747 | names wrong (sec 2) |
| 43 | L105 Halaf copied onto every sale line | OK | CASHSALE:2320 | |
| 44 | L105 only later use is Fix Rate Report/Summary | WRONG | sale screens show it as "Star Fix" in the rate panel (CASHSALE:2488); Install. Item List SM Rate column = higher of SM and Halaf (ITEMSVC:108); Item Price Updation report exports it as Star_Fix (daily-price-updation-report.component.ts:609) | |
| 45 | L105 does not stop a sale, no automatic commission | OK | GTF hardcodes "FIX,GREATER" TXREPO:7600 | |
| 46 | L106 Web Rate/Discount written by the Web Sheet | OK | PCREPO:290-293, 721-733 | menu name "Web Price Sheet" |
| 47 | L106 push job skips item with Web Rate <= 0 | OVER-GENERAL | PCREPO:425-470: job reads the Web Price Sheet LINE's web rate, not the item | |
| 48 | L107 Star Rate also called SG SM Rate / Star Group Rate | OK | add-edit-cost-sheet.html:458; price-list.component.html:85 | |
| 49 | L107 only set through Price Sheet upload | WRONG | typed in grids: add-edit-cost-sheet.html:1066, price-list-updation-popup.html:367, add-edit-local-price-sheet.html:525; uploads PCCTRL:606 (Price List Updation), 1768 (Pricing Hub, Price Sheet only), 2601 (Local); posting PCREPO:717,756,868 | |
| 50 | L107 Star Group highlight lists, Star Group = Yes in status report | OK | price-list.html:431, price-list-ho.html:349, cost-sheet-list.html:314, bm-turnover-list.html:396, item-price-and-comm-history.html:29, item-status-ho-with-comm-report.ts:1250 | |
| 51 | L107 not on sale lines, feeds no calculation | OK | Transaction.cs / Detail.cs have no GroupRate (grep) | |
| 52 | L109 Lock/Fix/Halaf copied on sale line | OK | CASHSALE:2318-2321 | |
| 53 | L109 GTF reads line Fix, so later item change does not change earlier commission | OVER-GENERAL | a Command-type Cost Sheet rewrites Fix/Lock/Halaf on saved sale lines in its date range (PCREPO:250-255, 2091-2160) | |
| 54 | L111 new item turnover from company-wide default | OK | FE-FORM.ts:512-515,557-569; DB value ["0.3","1"] | missed: drives turnover commission |
| 55 | L117 normal price/cost sheets only pick Regular items | OVER-GENERAL | Cost/Price/Web sheet = Regular (add-edit-cost-sheet.ts:1909-1910, PCCTRL:717); Commission Sheet = All (same line), Turnover Sheet = All (add-edit-turn-over-sheet.ts:1433), Price List Updation = all items (PCCTRL:277) | |
| 56 | L118 MRP Print Yes -> customer copy in older layout without discount | OK | CASHSALE:3476-3487, 3880-3906 | |
| 57 | L119 serial required for sale or issue | OVER-GENERAL | HDREPO:5888-6045: purchase, purchase return, issue, receive, movement, sale, sale return; at branches only for the Showroom store; only while IS_SERIAL_NO_ALLOWED/RESTRICTED = Y (DB: both Y) | |
| 58 | L120 Active Item only when editing | OK | FE-FORM.html:330 | |
| 59 | L124 Save / Alt+S | OK | FE-FORM.ts:82-85 | |
| 60 | L125 Return | OK | FE-FORM.html:339 | |
| 61 | L126 History for Admin/Super Admin | OVER-GENERAL | FE-FORM.html:333 also needs edit mode and at least one change log | |
| 62 | L127 right panel shows preview, completion bar and main rates | WRONG | rate strip and sale-rate block are commented out (FE-FORM.html:373-376, 499-503); panel shows card, stock/activity/rate changes (edit), completion, classification, tip (html:351-528) | |
| 63 | L133 *Mandatory Fields Required!* | OK | FE-FORM.ts:664 | |
| 64 | L134 *The Code Already Exist!!* / *Model Number already exist* | WRONG | second text never shown (see #21); save error is *Code Already Exist!* (ITEMREPO:127) | |
| 65 | L135 *Item Description Already Exist!* | OK | ITEMREPO:132,179 | |
| 66 | L136 branch stock message | OK | ITEMREPO:225-240 | all branches summed together |
| 67 | L137 HO stock message | OK | ITEMREPO:242-257 | |
| 68 | L138 *Item (code) Deleted Successfully!* | WRONG | FE-LIST.ts:719 uses `product.code`; ItemFullVM has no `code` property (ItemFullVM.cs) so it shows *Item (undefined) Deleted Successfully!* | |
| 69 | L142 screen does not calculate anything | OK | | |
| 70 | L142 stock check = confirmed current-FY transactions, INV/PRN/ISS minus | OK | ITEMREPO:222-257; Extension.cs:218-235 | branches summed, HO separately, PENDING left out |
| 71 | L144 Install. Item List does not use item Installment Rate / % | OK | ITEMSVC:100-121; installment-item-list.component.ts:378-393 | |
| 72 | L146-148 formula higher of SM/Halaf + 150%, /1000, advance /12 | WRONG | the grid shows the 6/9-month quote: base = Fix Rate (else MRP) x 1.168 (6 m) or 1.252 (9 m), rounded to nearest 500; advance = 30% of base; per month = (price - advance)/months (ITEMREPO:2186-2210; installment-item-list.component.ts:396-421). The SM/Halaf figure is max(SM,Halaf) x 1.5 (not +150%), nearest 1,000, /12, and is used only as a fallback when the quote is missing (ITEMSVC:108-117; .ts:410-413) | |
| 73 | L150 150% is fixed | WRONG | ITEMSVC:104,111 = x1.5; the multipliers that drive the grid are 1.168 / 1.252 / 30% / 500 (ITEMREPO:2188-2205), all fixed | |
| 74 | L155 Q1 three things | OK | #3 | |
| 75 | L158 "so that every branch works from the same approved price" | UNPROVEN | business reason, not in code | |
| 76 | L161 Q3 Regular vs Local | OVER-GENERAL | same as #55 | |
| 77 | L164 Q4 changing code would break history | UNPROVEN | code is the key (Item.cs:9-12) and read-only on edit; "would break" is inference | |
| 78 | L167 Q5 Health | OK | #13 | |
| 79 | L171-174 related screens | OK | content | names wrong (sec 2) |
| 80 | L178 point says software only uses Halaf in Fix Rate reports | WRONG | see #44 | |

Totals: OK 55, WRONG 10, OVER-GENERAL 12, UNPROVEN 3.

Whole-solution greps run (backend .cs incl. Hangfire jobs and raw SQL strings, frontend .ts and .html, excluding obj/bin/Migrations/DataMigration/ExternalDatabase):
- `\bInstallmentPercentage\b|\binstallmentPercentage\b` -> only Item, ItemFullVM, InstallmentSaleVM (own field), ItemRepo:195,531,2177.
- `\bItemWarranty\b|\bitemWarranty\b` and case-insensitive `warranty` -> only Item, ItemFullVM, ItemRepo:213, item form (complaint "Warranty" is a different field).
- `\bOrderQuantity\b|\borderQuantity\b` -> Item fields only at Item.cs:106, ItemFullVM:64, ItemRepo:215; other hits are PO/GRN report quantities.
- `\bReOrderLevel\b|\breOrderLevel\b` -> Item.cs:107, ItemFullVM:65, ItemRepo:216 only.
- `\bWebIndex\b|\bwebIndex\b` -> Item fields at Item.cs:91, ItemRepo:212,532; all other hits are Menu.WebIndex.
- `\bInstallmentRate\b|\binstallmentRate\b` -> item column written only by Item Maintenance; InstallmentItemVM.InstallmentRate is computed (ItemService:110-114).
- `GroupRate` writers, `HalafRate`, `LockRate`, `PCTCode`, `BranchVisibility`, `IsSerialNumberRequired`, `isRequiredMRPInSaleInvoicePrint`, `taxStatus` (none in branch sale screens) - results cited in the table.

## 2. Exact strings

| # | Doc text | Code / Menu | Verdict |
|---|---|---|---|
| S1 | en L5 `mcode: TBD — take from the Menu table in production`; ur L5 `mcode: TBD` | Menu 01-005-000 "Item Maintenance", State files/item-maintenance, Status 1 (only live row) | MISMATCH |
| S2 | route en L4 | Menu State files/item-maintenance; files-routing.ts:103,108,113 | OK (ur L4 drops add/edit part: parity) |
| S3 | area Files | parent 01-000-000 "Files" | OK |
| S4 | *Model Number already exist* | never displayed (FE-FORM.ts:621 never set true) | MISMATCH |
| S5 | missing save message | *Code Already Exist!* ITEMREPO:127 | MISSING |
| S6 | *Item (code) Deleted Successfully!* | shows *Item (undefined) Deleted Successfully!* FE-LIST.ts:719 | MISMATCH |
| S7 | Daily FBR Sale Report | Menu "FBR Sale Report" | MISMATCH |
| S8 | Fix Rate Report / Fix Rate Summary | Menu "Fix/Halaf Rate Report" / "Fix/Halaf Rate Summary" | MISMATCH (x2) |
| S9 | "sale with Fix and Lock rate" reports | Menu "Fix & Lock Rate Comparison" | MISMATCH |
| S10 | Web Sheet | Menu "Web Price Sheet" (02-023-005) | MISMATCH |
| S11 | Item Re-order Level report | Menu "Item Reorder Level" | MISMATCH |
| S12 | Head Office Price List | Menu "Price List HO" | MISMATCH |
| S13 | Item Status (HO) with Commission report | Menu "Item Status HO With Comm" | MISMATCH |
| S14 | Installment Item List | Menu "Install. Item List" (page title "Installment Item List") | MISMATCH |
| S15 | Item Stock Report | Menu "Item Stock Report (QNT)" / "Item Stock Report (AMT)" | MISMATCH |
| S16 | Price List / Cost Sheet screens | Menu "Price List Updation", "Pricing Hub" (Cost / Price / Commission Sheet types) | MISMATCH |
| S17 | automated Employee Commission JV | Menu "Emp Commission Auto JV" | MISMATCH |
| - | *Mandatory Fields Required!*, *The Code Already Exist!!*, *Item Description Already Exist!*, both stock messages | exact | OK |
| - | Add New, All, Active, In-Active, Regular, Local, columns Sr#, Item Code, Item Description, Item Type, Serial No., MRP Print, Status, Action | exact (FE-LIST.html) | OK |
| - | Model Number, PCT Code, Warranty, Description, Type, Company, Category, Capacity, Series, Visible On Branches, Tax, Tax Rate (%), Item Type, Regular Item, Local Item, Required Without Discount Amount Invoice Print, Serial Number Required, Active Item, Return, Save, Tax & Stock | exact (FE-FORM.html) | OK |
| - | Bulk Item Visibility, Item Ledger, Type/Company/Category/Capacity/Series Maintenance | Menu exact | OK |

Note: every save error popup actually reads the message followed by " - " (ITEMCTRL:134,180 `ex.Message + " - " + InnerException`). Quotes above use the code literal.

String mismatches: 17 (S1, S4, S5, S6, S7, S8 x2, S9-S17).

## 3. Missed behaviour

M1 Add New and Edit open the form in a new browser tab (FE-LIST.ts:496-499, 513-516).
M2 Dormant chip, tooltip *Active items with no transaction in 12 months and no stock anywhere*; count loads separately (FE-LIST.html:39-46; ITEMREPO:4257-4325). Edit panel shows *Not used for over a year and no stock anywhere — consider deactivating.* (FE-FORM.html:396-399).
M3 Copy blocked: without Print or Excel right, Ctrl+C shows *You are Not Allowed to Copy the Content!* and right-click is blocked (FE-LIST.ts:26-39).
M4 Edit and Delete need Edit right; Delete also Super Admin; rows show *No Access* without Edit right (FE-LIST.html:328-337).
M5 Delete does not run the stock check (status 5 is sent; check only fires for status 2, ITEMREPO:219).
M6 Choosing a Category fills PCT Code and Type from that category (FE-FORM.ts:961-971). Changing a Category's PCT Code or Type in Category Maintenance overwrites them on all items of that category (CategoryRepo.cs:189-205).
M7 Description, Warranty and PCT Code are turned into capital letters as you type (FE-FORM.html:68,81,94).
M8 Visible On Branches starts with All; only Active branches listed; empty = visible everywhere (FE-FORM.ts:844-865, 707-711; ItemFullVM.cs:82-93). Message *Atleast 1 Branch is required** can never show (no validator).
M9 New item: Tax starts at No, Tax Rate 18; both defaults come from Global Settings (transaction-checks.config.ts:317-318; global-settings.component.html:3796-3815). Tax Rate is copied to the sale line and gives the GST inside the MRP: MRP x qty - MRP x qty / (1 + rate/100), whether Tax is Yes or No (CASHSALE:2329,2546; no taxStatus in branch sale screens).
M10 Saleman Rate is a sale floor: *Sale Rate cannot be less than Saleman Rate!!* unless the user is exempt (CASHSALE:2088-2090, 2163-2175).
M11 Saleman Turnover / Branch Manager Turnover and Cash / Fix Commission are copied onto sale lines and paid by Emp Commission Auto JV (CASHSALE:2324-2325, 2350-2351; TXREPO:7770-7771, 7816-7834).
M12 Web Discount: when it is non-zero and below Web Rate, the website shows it as the price with Web Rate struck through (Helper.cs:741-749).
M13 Deactivation warning: when the edit panel shows stock, Save asks *Item still has stock* / *This item still has N in stock at N location(s). Deactivate it anyway?* with Deactivate / Cancel; the server may still refuse (FE-FORM.ts:670-689).
M14 Save toasts *New Item Added Successfully!* / *Item Updated Successfully!*; form stays open in edit mode (FE-FORM.ts:718, 742-750). New items are always saved Active (ITEMREPO:140).
M15 Code check counts In-Active items too (IgnoreQueryFilters, ITEMREPO:111-116); a red icon does not block Save - the server refuses with *Code Already Exist!*.
M16 Field messages *Model Number is required**, *Description is required**, *Type is required**, *Company is required**, *Category is required**, *Capacity is required** (FE-FORM.html:56,98,123,141,160,178).
M17 Edit-mode panel: stock per Head Office godown and branch (current financial year), pending in-transit lines, last sale / last purchase with badge *In use* / *Slow* / *Not sold in 12+ months* / *Never sold*, year-wise Sale / Purch. / Ret. / Moves, rate changes with *View history (n)* (FE-FORM.html:394-495, ts:311-321).
M18 Bug: after adding a Series with +, the Series list is filled with companies (FE-FORM.ts:1182 `filteredSeries.next(this.companies.slice())`).
M19 Bug: the search box inside the Type dropdown checks `globalStoreService.dropDownAllTypes`, not the loaded list, so it may do nothing (FE-FORM.ts:1208).
M20 Halaf Rate is labelled *Star Fix* in the sale screens' rate panel (CASHSALE:2488).
M21 Description length: form allows 50, database 60 (Item.cs:15) - no user impact, skip.
M22 Insights / Health / Tree count only the items matching the selected status / type chips (FE-LIST.ts:586-597).

## 4. Points to confirm

- P1 (Halaf name): partly answerable. Code: sale screens call it *Star Fix* (CASHSALE:2488) and Item Price Updation exports it as Star_Fix. The doc's reason "since the software itself only uses it as a comparison rate in the Fix Rate reports" is wrong (see #44). Keep the question, fix the text (F35).
- P2 (roles with Add/Edit): answerable from DB. On stm_prod, 22 accounts have rights on 01-005-000, all role Admin: View 22, Add 22, Edit 20; no User-role account has any; one Super Admin account exists (b01-priv.sql, b01-roles.sql). Doc text: replace the question with this fact in section 2 wording (F3) and keep only "which departments" as the open point.
- New points to add: Delete toast shows *undefined* (M6/S6); Series + list bug (M18); empty Visible On Branches = all branches - intended?; Installment % is read into the Install. Item List data but never shown - intended?

## 5. English-Urdu parity

| # | Urdu line | Issue |
|---|---|---|
| U1 | L4 `route: /files/item-maintenance` | drops add/edit routes in EN L4 |
| U2 | L5 `mcode: TBD` | differs from EN (both wrong) |
| U3 | L41 `آئٹم کی قسم کے حساب سے چھانٹتا ہے۔` | drops "with counts" |
| U4 | L43 Insights row | drops "clicking a company or category filters the list" |
| U5 | L44 Health row | drops "clicking a problem shows only those items" |
| U6 | L46 `لسٹ دوبارہ لوڈ کرتا ہے۔` | drops "and the counts" |
| U7 | L49 columns | drops the values (Regular / Local, Required / Optional, Yes / No, Active / In-Active) |
| U8 | L51 `Edit کا بٹن سب کو دکھتا ہے جن کے پاس Edit کا حق ہو۔` | adds a fact EN does not state (true, and EN must add it: F5) |
| U9 | L55 | drops the "counter of fields still empty" sentence |
| U10 | L61 | drops green tick and message |
| U11 | Tax & Stock (L77-82) | drops the section note sentence (EN L86); "stored but not used" block moved to L123 under the calculation heading |
| U12 | L95 Fix Rate row | drops "and it appears in the 'sale with Fix and Lock rate' reports" |
| U13 | after L100 | drops EN L111 (turnover default) |
| U14 | after L100 | whole Settings table (Item Type, MRP Print, Serial Number Required, Active Item) missing |
| U15 | L145-146 FAQ `MRP Print والا خانہ کیا کرتا ہے؟` | not in EN (added) |
| U16 | L114 rules | drops *Model Number already exist*; delete toast row missing |
| U17 | end of file | section 11 Points to confirm missing |

Style otherwise plain spoken Urdu, software terms in English, messages in English: OK. Parity mismatches: 17.

## 6. Safety

No secrets, tokens, connection strings or code paths in either guide file. OK.

## 7. VERDICT

**FAIL** - 10 WRONG, 12 OVER-GENERAL, 3 UNPROVEN, 17 string mismatches, 17 parity mismatches.

### FIX LIST

English (en/01-item-maintenance.md):

F1 en L5. Current: `mcode: TBD — take from the Menu table in production` -> `mcode: 01-005-000`. Proof: DB Menu 01-005-000 Status 1.

F2 en L22. Current: `Head Office staff who look after the product master — usually the purchase or pricing department. Branch users normally only need to view it.` -> `Users who have been given rights on this screen (View, Add, Edit). On the live system these are Admin-level accounts; ordinary User-level accounts have no rights here. Deleting an item is possible only for the Super Admin.` Proof: b01-priv.sql, b01-roles.sql; FE-LIST.html:333.

F3 en L41. Current: `| Add New | Opens a blank item form. Only visible with Add right. |` -> `| Add New | Opens a blank item form in a new browser tab. Only visible with Add right. |` Proof FE-LIST.ts:496-499.

F4 en after L42, insert row: `| Dormant chip | Shows Active items that have had no transaction for 12 months and have no stock anywhere, with their count. |` Proof FE-LIST.html:39-46; ITEMREPO:4257-4290.

F5 en L53. Current: `**Actions:** Edit (pencil). Delete (bin) is only shown to a Super Admin and asks for confirmation first.` -> `**Actions:** Edit (pencil) opens the item in a new browser tab; it is shown only to users with Edit right (others see *No Access*). Delete (bin) is shown only to a Super Admin who also has Edit right, and asks for confirmation first. Delete does not check stock.` Proof FE-LIST.html:328-337; ITEMREPO:219.

F6 en L63. Current: `It must be unique — the system checks while you type and shows a green tick if it is free, or *"Model Number already exist"*.` -> `It must be unique, also against In-Active items. When you leave the field the system checks it: a green tick means it is free; if it is taken a popup shows *The Code Already Exist!!*.` Proof FE-FORM.html:49,52-53; ts:622-660; ITEMREPO:111-116.

F7 en L64. Current: `| PCT Code | No | Tax classification code, maximum 8 characters. It is carried onto the **Daily FBR Sale Report**, which prints this item's PCT code against each sale line. |` -> `| PCT Code | No | Tax classification code, maximum 8 characters. It is filled in from the Category when you choose one. If the Category's PCT Code is changed in Category Maintenance, it is changed on every item of that category. It is sent to FBR with each invoice line, shown as HS Code in the **Sale Tax Register**, and shown against each line in the invoice detail of the **FBR Sale Report** (always the item's current code). |` Proof FE-FORM.ts:961-971; CategoryRepo.cs:198-205; HDREPO:5224, 5053; TXREPO:6425.

F8 en L66. Current: `| Description | Yes | The item name shown everywhere else in the software. Maximum 50 characters. It must also be unique. |` -> `| Description | Yes | The item name shown everywhere else in the software. Maximum 50 characters, capital letters automatically. It must also be unique (capital/small letters and extra spaces do not count as a difference). |` Proof FE-FORM.html:94; ITEMREPO:117-121.

F9 en L72. Current: `| Type | Yes | |` -> `| Type | Yes | Filled in from the Category when you choose one; you can still change it. |` Proof FE-FORM.ts:965-968.

F10 en L77. Current: `| Visible On Branches | Yes | Choose which branches may use this item. Selecting **All** means every branch. If an item does not appear at a branch, check this field first. |` -> `| Visible On Branches | No | Starts with **All** selected. Choose which branches may use this item; only Active branches are listed. **All** means every branch, including branches added later. If you leave it empty, the item is also saved as visible on every branch. If an item does not appear at a branch, check this field first. |` Proof FE-FORM.ts:484, 707-711, 844-865; ItemFullVM.cs:82-93; ITEMREPO:706.

F11 en L83. Current: `| Tax | Yes | Yes or No. **This decides whether a sale reaches FBR.** When an invoice is uploaded, the software looks at its items: if not a single item has Tax = Yes, the invoice is not sent. |` -> `| Tax | Yes | Yes or No; a new item starts at No (default set in Global Settings). **It is one of the checks for whether a sale reaches FBR.** When an invoice is uploaded, the software looks at its items: if not a single item has Tax = Yes, the invoice is not sent. |` Proof HDREPO:524-531, 5163-5189; transaction-checks.config.ts:317.

F12 en L84. Current: `| Tax Rate (%) | Yes | Starts at 18 for a new item. It is written onto the invoice line that goes to FBR, together with the item's PCT code. |` -> `| Tax Rate (%) | Yes | Starts at 18 for a new item (default set in Global Settings). It is copied onto each sale line and used to work out the GST included in the MRP, whether Tax is Yes or No. It is also written onto the invoice line that goes to FBR, together with the item's PCT code. |` Proof CASHSALE:2329, 2546; HDREPO:5224-5229.

F13 en L88. Current: `**Fields that are stored but not used.** Searching the whole backend and every screen found nothing that reads these back: **Warranty**, **Order Quantity**, **Re-order Level**, **Installment %**, **Installment Rate** and **Web Index**. Two of them are easy to mistake:` -> `**Fields that are stored but do nothing.** **Warranty**, **Installment %** and **Installment Rate** are saved, but no other screen uses them (Warranty only appears in this screen's preview; Installment % is passed to the Install. Item List but not shown or used there). The item record also has **Order Quantity**, **Re-order Level** and **Web Index**, which this form does not show and nothing reads. Two of them are easy to mistake:` Proof greps sec 1; ITEMREPO:2177; installment-item-list.component.ts:378-393; FE-FORM.ts:490-491,507.

F14 en L90. Current: `- The **Item Re-order Level report** does not read` -> `- The **Item Reorder Level** report does not read`. Proof Menu 03-007-007.

F15 en L91. Current: `- The **Installment Item List** does not use` -> `- The **Install. Item List** does not use`. Proof Menu 03-001-007.

F16 en L95. Current: `They change when a price list or cost sheet is posted.` -> `They are changed from the screens under **Pricing & Comm Sheets** (Price List Updation, Pricing Hub, Local Price Sheet, Turnover Sheet, Web Price Sheet), not here.` Proof PCREPO:242-299; Menu 02-023-*.

F17 en L99. Current: `Four of these rates do more than sit on the item, and it helps to know what each one drives:` -> `Several of these rates are used in other parts of the software. The main ones:` Proof #38.

F18 en insert row after L103: `| **Sale Man Rate** | Also a floor on the sale screens: a sale rate below it is refused with *Sale Rate cannot be less than Saleman Rate!!*, unless the user has been exempted centrally. |` Proof CASHSALE:2088-2090, 2163-2175.

F19 en L104. Current: `When the automated Employee Commission JV runs, it takes every cash and credit sale line sold *above* the Fix Rate,` -> `When the **Emp Commission Auto JV** runs, it takes every cash and credit sale line sold *above* the Fix Rate (sale returns are taken off),`; and current `It is also one of the rates the Fix Rate Report and Fix Rate Summary can compare sales against, and it appears in the "sale with Fix and Lock rate" reports.` -> `It is also one of the rates the **Fix/Halaf Rate Report** and **Fix/Halaf Rate Summary** can compare sales against, and it is used in the **Fix & Lock Rate Comparison** reports.` Proof TXREPO:7592-7631; Menu 02-015-001, 03-004-007/008, 03-006-021.

F20 en L105. Current: `| **Halaf Rate** | Copied onto every sale line when the sale is made. The only place the software uses it afterwards is the **Fix Rate Report** and **Fix Rate Summary**, where it can be chosen as the rate to compare sales against (above / equal / below it). It does not stop a sale and does not feed any automatic commission. |` -> `| **Halaf Rate** | Copied onto every sale line when the sale is made. The sale screens show it in the item's rate panel under the name **Star Fix**. The **Fix/Halaf Rate Report** and **Fix/Halaf Rate Summary** can use it as the rate to compare sales against (above / equal / below it). In the **Install. Item List** the SM Rate column shows the higher of the Saleman Rate and the Halaf Rate. It does not stop a sale and does not feed any automatic commission. |` Proof CASHSALE:2488; Extension.cs:174-187; ITEMSVC:108.

F21 en L106. Current: `| **Web Rate** and **Web Discount** | Written by the **Web Sheet**. The job that pushes prices to the website **skips any item whose Web Rate is zero or less**, so an item with no web rate never reaches the website. |` -> `| **Web Rate** and **Web Discount** | Written by the **Web Price Sheet**. The job that pushes Web Price Sheet prices to the website **skips any line whose Web Rate is zero or less**. When Web Discount is above zero and below Web Rate, the website shows Web Discount as the price with Web Rate struck through. |` Proof PCREPO:290-293, 425-470; Helper.cs:741-749.

F22 en L107. Current: `It can only be set through a **Price Sheet** upload; other sheet types leave it unchanged.` -> `It is set on the **Price Sheet** in Pricing Hub, on **Price List Updation** and on the **Local Price Sheet** (typed in the sheet or uploaded); the Cost Sheet and Commission Sheet types leave it unchanged.`; and current `the Price List, the Head Office Price List, the Cost Sheet List, the BM Turnover List and the Item Price & Commission History, and shows **Star Group = Yes** in the Item Status (HO) with Commission report.` -> `the Price List, the Price List HO, the Cost Sheet List, the BM Turnover List and the Item Price & Commission History, and shows **Star Group = Yes** in the Item Status HO With Comm report.` Proof #49; Menu 03-001-013, 03-003-025.

F23 en L109. Current: `so changing an item's Fix Rate later does not change commission already worked out on earlier sales.` -> `so changing an item's Fix Rate later does not change earlier sales. The exception is a Command-type Cost Sheet, which rewrites these rates on sale lines inside its date range.` Proof PCREPO:250-255, 2091-2160.

F24 en L111. Current: `For a new item, Saleman Turnover and Branch Manager Turnover start from a company-wide default setting.` -> `For a new item, Saleman Turnover and Branch Manager Turnover start from a company-wide default setting. Both, and the Cash and Fix Commission, are copied onto each sale line and used by the Emp Commission Auto JV.` Proof FE-FORM.ts:512-515; CASHSALE:2324-2325, 2350-2351; TXREPO:7770-7771, 7816-7834.

F25 en L117. Current: `This decides which price sheet the item is priced from: the normal price and cost sheets only pick up Regular items, while Local items are priced on the **Local Price Sheet** screen.` -> `The Cost Sheet, Price Sheet and Web Price Sheet only pick up Regular items, and Local items are priced on the **Local Price Sheet** screen. The Commission Sheet, Turnover Sheet and Price List Updation accept both types.` Proof #55.

F26 en L119. Current: `| Serial Number Required | When on, the person entering a sale or an issue must record a serial number for every piece of this item. |` -> `| Serial Number Required | When on, a serial number must be entered for every piece of this item in purchases, purchase returns, issues, receives, movements, sales and sale returns. At branches this applies to the Showroom store. |` Proof HDREPO:5888-6045.

F27 en L120. Current: `| Active Item | Only appears when editing. Turning it off makes the item In-Active. |` -> `| Active Item | Only appears when editing. Turning it off makes the item In-Active. If the side panel shows stock, Save first asks *Item still has stock* — Deactivate or Cancel. A new item is always saved as Active. |` Proof FE-FORM.ts:670-689; ITEMREPO:140.

F28 en L126. Current: `- **History** (clock icon) — change history, for Admin and Super Admin only.` -> `- **History** (clock icon) — change history, for Admin and Super Admin only, and only once the item has recorded changes.` Proof FE-FORM.html:333.

F29 en L127. Current: `- The right-hand panel shows a live preview of the item, a completion bar, and the main rates.` -> `- The right-hand panel shows a live preview of the item (type, status, code, description, warranty, serial, tax), a completion bar and the category, company and capacity. When editing it also shows the item's stock per Head Office godown and branch, its last sale and purchase with year-wise activity, and its rate changes.` Proof FE-FORM.html:351-528.

F30 en L134. Current: `| *The Code Already Exist!!* / *Model Number already exist* | Another item already uses this code. |` -> `| *The Code Already Exist!!* (when you leave Model Number) / *Code Already Exist!* (on Save) | Another item, active or not, already uses this code. |` Proof FE-FORM.ts:642; ITEMREPO:127.

F31 en after L137 insert row: `| *Item still has stock* | The side panel shows stock for this item and you turned Active Item off. | Choose Cancel, or Deactivate to try anyway (the stock messages above can still stop it). |` Proof FE-FORM.ts:674-688.

F32 en L138. Current: `| *Item (code) Deleted Successfully!* | The item was marked deleted. | Only a Super Admin can do this. |` -> `| *Item (undefined) Deleted Successfully!* | The item was marked deleted. The brackets currently show *undefined* instead of the code. | Only a Super Admin with Edit right can do this. |` Proof FE-LIST.ts:719; ItemFullVM.cs.

F33 en L142. Current: `adds up all confirmed transactions of the current financial year:` -> `adds up all transactions of the current financial year that are not pending — all branches together, and Head Office separately:`. Proof ITEMREPO:222-257.

F34 en L144-150. Replace whole block (from `**The Installment Item List works out its own figures**` to `it cannot be changed from any screen.`) with:
```
**The Install. Item List works out its own figures** — it does not use the Installment Rate or Installment % kept on this screen. For the tenure you pick (6 or 9 months):

> Base = the item's Fix Rate (if it is zero, the MRP)
> Installment Price = Base × 1.168 for 6 months, or × 1.252 for 9 months, rounded to the nearest 500
> Advance = 30% of the Base
> Per Month = (Installment Price − Advance) ÷ number of months

If a row comes back without this price, the list falls back to 1.5 × the higher of the Saleman Rate and the Halaf Rate, rounded to the nearest 1,000. These numbers are fixed in the software; they cannot be changed from any screen.
```
Proof ITEMREPO:2186-2210; ITEMSVC:104-117; installment-item-list.component.ts:396-421; report-settings.config.ts:98-101.

F35 en L158. Current: `Rates are controlled by the price list and cost sheet screens so that every branch works from the same approved price. Only Installment % and Installment Rate can be typed on this screen.` -> `Rates are set on the pricing and commission sheet screens, not here. Only Installment % and Installment Rate can be typed on this screen.` Proof #75.

F36 en L161. Current: `It decides where the item's rates come from. Regular items are priced through the normal price and cost sheets; Local items are priced on the Local Price Sheet screen and are skipped by the normal sheets.` -> `It decides which sheets pick the item up. The Cost Sheet, Price Sheet and Web Price Sheet take only Regular items; Local items are priced on the Local Price Sheet screen. The Commission Sheet, Turnover Sheet and Price List Updation take both.` Proof #55.

F37 en L164. Current: `The code is used by every past transaction of that item. Changing it would break that history, so it is fixed once saved.` -> `The item code is the item's key, and every transaction of the item stores it. The screen locks the field once the item is saved.` Proof Item.cs:9-12; FE-FORM.html:47.

F38 en L172. Current: `- Price List / Cost Sheet screens — where rates come from.` -> `- Price List Updation, Pricing Hub, Local Price Sheet, Turnover Sheet, Web Price Sheet — where rates come from.` Proof Menu 02-023-*.

F39 en L174. Current: `- Item Stock Report, Item Ledger — where item movement is checked.` -> `- Item Stock Report (QNT), Item Stock Report (AMT), Item Ledger — where item movement is checked.` Proof Menu 03-004-004/005, 03-002-003.

F40 en L178-179. Replace both bullets with:
```
- Why the rate is called **Halaf** Rate. In the software the sale screens label it **Star Fix**; the business meaning of both names is not in the code.
- Which departments should get Add and Edit rights here (on the live system only Admin-level accounts have rights).
- The delete message shows *undefined* instead of the item code — fix in code?
- After adding a new Series with the **+** button, the Series list shows company names until the page is reopened — fix in code?
- An empty **Visible On Branches** is saved as "all branches". Is that intended?
- **Installment %** is passed to the Install. Item List but never shown there. Is it still needed?
```
Proof #44, CASHSALE:2488; b01-priv.sql; FE-LIST.ts:719; FE-FORM.ts:1182; ItemFullVM.cs:82-93; ITEMREPO:2177.

Urdu (ur/01-item-maintenance.md) — apply after the English fixes, same content:

F41 ur L4-5. `route: /files/item-maintenance` -> `route: /files/item-maintenance (add/edit opens at /files/add-item and /files/edit-item)`; `mcode: TBD` -> `mcode: 01-005-000`.

F42 ur L22. Replace with: `وہ یوزر جنہیں اِس اسکرین کے حقوق (View، Add، Edit) دیے گئے ہوں۔ لائیو سسٹم پر یہ Admin لیول کے اکاؤنٹ ہیں؛ عام User لیول اکاؤنٹس کے پاس یہاں کوئی حق نہیں۔ آئٹم Delete صرف Super Admin کر سکتا ہے۔` (F2)

F43 ur L39. `| Add New | نیا آئٹم بنانے کا فارم کھولتا ہے۔ صرف اُنہیں دکھتا ہے جن کے پاس Add کا حق ہو۔ |` -> `| Add New | نیا آئٹم بنانے کا فارم براؤزر کی نئی ٹیب میں کھولتا ہے۔ صرف اُنہیں دکھتا ہے جن کے پاس Add کا حق ہو۔ |` and insert after L40: `| Dormant | وہ Active آئٹم دکھاتا ہے جن کی 12 مہینے سے کوئی ٹرانزیکشن نہیں ہوئی اور کہیں اسٹاک بھی نہیں، ساتھ گنتی بھی۔ |` (F3, F4)

F44 ur L41, L43, L44, L46 parity: L41 -> `| Regular / Local | آئٹم کی قسم کے حساب سے چھانٹتا ہے اور ساتھ گنتی بھی دکھاتا ہے۔ |`; L43 append ` کسی کمپنی یا کیٹیگری پر کلک کریں تو لسٹ صرف اُسی کے آئٹم دکھاتی ہے۔`; L44 append ` کسی غلطی پر کلک کریں تو صرف وہی آئٹم دکھتے ہیں۔`; L46 -> `| Refresh | لسٹ اور گنتی دوبارہ لوڈ کرتا ہے۔ |` (U3-U6)

F45 ur L49. -> `**کالم:** Sr#، Item Code، Item Description، Item Type (Regular / Local)، Serial No. (Required / Optional)، MRP Print (Yes / No)، Status (Active / In-Active)، Action۔` (U7)

F46 ur L51. -> `Edit (پنسل) آئٹم کو نئی ٹیب میں کھولتا ہے؛ یہ صرف Edit کا حق رکھنے والوں کو دکھتا ہے (باقیوں کو *No Access* دکھتا ہے)۔ Delete صرف اُس Super Admin کو دکھتا ہے جس کے پاس Edit کا حق بھی ہو، اور پہلے تصدیق پوچھتا ہے۔ Delete اسٹاک چیک نہیں کرتا۔` (F5)

F47 ur L55. append: ` کونے میں لکھا ہوتا ہے کہ ابھی کتنے ضروری خانے باقی ہیں۔` (U9)

F48 ur L61. Replace `کوڈ دوبارہ نہیں ہو سکتا — لکھتے ہی سسٹم بتا دیتا ہے کہ خالی ہے یا نہیں۔` with `کوڈ دوبارہ نہیں ہو سکتا، In-Active آئٹم کا کوڈ بھی نہیں۔ خانے سے باہر نکلتے ہی سسٹم چیک کرتا ہے: سبز نشان کا مطلب کوڈ خالی ہے؛ اگر لیا ہوا ہو تو *The Code Already Exist!!* کا پاپ اپ آتا ہے۔` (F6)

F49 ur L62. -> `| PCT Code | نہیں | ٹیکس والا کوڈ، زیادہ سے زیادہ 8 حروف۔ Category چننے پر خود اُسی Category سے آ جاتا ہے۔ Category Maintenance میں Category کا PCT Code بدلیں تو اُس Category کے سب آئٹم پر بدل جاتا ہے۔ یہ ہر انوائس کی سطر کے ساتھ FBR کو جاتا ہے، **Sale Tax Register** میں HS Code کے طور پر دکھتا ہے، اور **FBR Sale Report** میں انوائس کی تفصیل میں ہر سطر کے سامنے آتا ہے (ہمیشہ آئٹم کا موجودہ کوڈ)۔ |` (F7)

F50 ur L64. -> `| Description | ہاں | آئٹم کا نام، جو پورے سافٹ ویئر میں دکھتا ہے۔ 50 حروف تک، حروف خود بڑے ہو جاتے ہیں۔ یہ بھی دوبارہ نہیں ہو سکتا (چھوٹے بڑے حروف اور فالتو اسپیس سے فرق نہیں پڑتا)۔ |` (F8)

F51 ur L70. -> `| Type | ہاں | Category چننے پر خود آ جاتا ہے؛ چاہیں تو بدل سکتے ہیں۔ |` (F9)

F52 ur L75. -> `| Visible On Branches | نہیں | شروع میں **All** چنا ہوتا ہے۔ یہ آئٹم کن برانچوں میں چلے گا؛ لسٹ میں صرف Active برانچیں آتی ہیں۔ **All** کا مطلب سب برانچیں، بعد میں بننے والی بھی۔ خالی چھوڑ دیں تو بھی آئٹم سب برانچوں کے لیے Save ہوتا ہے۔ آئٹم کسی برانچ میں نظر نہ آئے تو سب سے پہلے یہی فیلڈ دیکھیں۔ |` (F10)

F53 ur L81. -> `| Tax | ہاں | Yes یا No؛ نیا آئٹم No سے شروع ہوتا ہے (یہ default Global Settings میں ہے)۔ **سیل FBR تک جائے گی یا نہیں، یہ اُس کی ایک شرط ہے۔** انوائس اپلوڈ ہوتے وقت سسٹم اُس کے آئٹم دیکھتا ہے: اگر ایک بھی آئٹم پر Tax = Yes نہ ہو تو انوائس بھیجی ہی نہیں جاتی۔ |` (F11)

F54 ur L82. -> `| Tax Rate (%) | ہاں | نئے آئٹم پر 18 آتا ہے (یہ default Global Settings میں ہے)۔ یہ ہر سیل کی سطر پر لکھا جاتا ہے اور MRP کے اندر شامل GST اِسی سے نکلتا ہے، چاہے Tax Yes ہو یا No۔ FBR کو جانے والی انوائس کی سطر پر بھی آئٹم کے PCT کوڈ کے ساتھ یہی شرح لکھی جاتی ہے۔ |` (F12)

F55 ur after L82 insert: `اِس حصے میں ایک نوٹ لکھا ہے کہ Order Quantity، Reorder Level اور Supplier کہیں اور سنبھالے جاتے ہیں، اور نیچے والی قیمتیں سسٹم خود نکالتا ہے۔` (U11)

F56 ur L86. Replace `یہ اُس وقت بدلتی ہیں جب Price List یا Cost Sheet لگتی ہے۔` with `یہ **Pricing & Comm Sheets** والی اسکرینوں (Price List Updation، Pricing Hub، Local Price Sheet، Turnover Sheet، Web Price Sheet) سے بدلتی ہیں، یہاں سے نہیں۔` (F16)

F57 ur L90. -> `اِن میں سے کئی ریٹ سافٹ ویئر کے دوسرے حصوں میں بھی کام آتے ہیں۔ اہم یہ ہیں:` and insert row after L94: `| **Sale Man Rate** | یہ بھی Sale کی اسکرین پر نچلی حد ہے: اِس سے کم ریٹ پر *Sale Rate cannot be less than Saleman Rate!!* آتا ہے، جب تک یوزر کو ہیڈ آفس سے چھوٹ نہ ملی ہو۔ |` (F17, F18)

F58 ur L95. Replace `خودکار Employee Commission JV چلتا ہے تو وہ کیش اور ادھار کی وہ ساری سیل لیتا ہے جو Fix Rate سے **اوپر** بِکی ہو،` with `**Emp Commission Auto JV** چلتا ہے تو وہ کیش اور ادھار کی وہ ساری سیل لیتا ہے جو Fix Rate سے **اوپر** بِکی ہو (سیل ریٹرن منفی ہو جاتی ہے)،`; and `Fix Rate Report اور Fix Rate Summary میں بھی سیل کو اِسی سے ملایا جا سکتا ہے۔` with `**Fix/Halaf Rate Report** اور **Fix/Halaf Rate Summary** میں بھی سیل کو اِسی سے ملایا جا سکتا ہے، اور **Fix & Lock Rate Comparison** رپورٹوں میں بھی یہ استعمال ہوتا ہے۔` (F19, U12)

F59 ur L96. -> `| **Halaf Rate** | سیل ہوتے وقت ہر سطر پر لکھ دیا جاتا ہے۔ Sale کی اسکرینوں پر آئٹم کے ریٹ والے حصے میں یہ **Star Fix** کے نام سے دکھتا ہے۔ **Fix/Halaf Rate Report** اور **Fix/Halaf Rate Summary** میں اِسے ملانے والا ریٹ چنا جا سکتا ہے (اِس سے اوپر / برابر / نیچے)۔ **Install. Item List** میں SM Rate والا خانہ Saleman Rate اور Halaf Rate میں سے بڑا دکھاتا ہے۔ نہ یہ سیل روکتا ہے، نہ کسی خودکار کمیشن میں جاتا ہے۔ |` (F20)

F60 ur L97. -> `| **Web Rate** اور **Web Discount** | **Web Price Sheet** سے لکھے جاتے ہیں۔ Web Price Sheet کی قیمتیں ویب سائٹ پر بھیجنے والا جاب **وہ سطر چھوڑ دیتا ہے جس کا Web Rate صفر یا اُس سے کم ہو**۔ اگر Web Discount صفر سے زیادہ اور Web Rate سے کم ہو تو ویب سائٹ پر Web Discount قیمت بن کر آتا ہے اور Web Rate کٹا ہوا دکھتا ہے۔ |` (F21)

F61 ur L98. Replace `یہ صرف **Price Sheet** اپلوڈ کرنے سے لگتا ہے؛ باقی شیٹیں اِسے نہیں بدلتیں۔` with `یہ Pricing Hub کی **Price Sheet**، **Price List Updation** اور **Local Price Sheet** سے لگتا ہے (شیٹ میں لکھ کر یا اپلوڈ کر کے)؛ Cost Sheet اور Commission Sheet اِسے نہیں بدلتیں۔`; and `Price List، HO Price List، Cost Sheet List` -> `Price List، Price List HO، Cost Sheet List`; `Item Status (HO) with Commission رپورٹ` -> `Item Status HO With Comm رپورٹ`. (F22)

F62 ur L100. Replace `اِس لیے بعد میں آئٹم کا Fix Rate بدلنے سے پچھلی سیل کا بنا ہوا کمیشن نہیں بدلتا۔` with `اِس لیے بعد میں آئٹم کا Fix Rate بدلنے سے پچھلی سیل نہیں بدلتی۔ صرف Command قسم کی Cost Sheet اپنی تاریخوں کے اندر کی سیل کی سطروں پر یہ ریٹ دوبارہ لکھ دیتی ہے۔` and insert after it: `نئے آئٹم پر Saleman Turnover اور Branch Manager Turnover کمپنی کی ایک default سیٹنگ سے آتے ہیں۔ یہ دونوں، اور Cash اور Fix Commission، ہر سیل کی سطر پر لکھے جاتے ہیں اور Emp Commission Auto JV میں استعمال ہوتے ہیں۔` (F23, F24, U13)

F63 ur after L100 insert the Settings table (U14):
```
### Settings

| فیلڈ | تفصیل |
|---|---|
| Item Type | **Regular Item** یا **Local Item**۔ Cost Sheet، Price Sheet اور Web Price Sheet صرف Regular آئٹم لیتی ہیں، اور Local آئٹم کی قیمت **Local Price Sheet** والی اسکرین سے لگتی ہے۔ Commission Sheet، Turnover Sheet اور Price List Updation دونوں قسمیں لیتی ہیں۔ |
| Required Without Discount Amount Invoice Print | Yes یا No۔ لسٹ میں **MRP Print** والے کالم میں دکھتا ہے۔ اگر انوائس کے کسی بھی آئٹم پر یہ Yes ہو، تو گاہک والی کاپی پرانے فارمیٹ میں چھپتی ہے، جس میں رقم بغیر ڈسکاؤنٹ کے آتی ہے۔ |
| Serial Number Required | یہ آن ہو تو اِس آئٹم کے ہر پیس کا Serial Number خریداری، پرچیز ریٹرن، Issue، Receive، Movement، Sale اور Sale Return میں ڈالنا پڑتا ہے۔ برانچ پر یہ Showroom اسٹور کے لیے ہے۔ |
| Active Item | صرف Edit کرتے وقت دکھتا ہے۔ اِسے بند کریں تو آئٹم In-Active ہو جاتا ہے۔ اگر دائیں طرف اسٹاک دکھ رہا ہو تو Save پر پہلے *Item still has stock* پوچھا جاتا ہے — Deactivate یا Cancel۔ نیا آئٹم ہمیشہ Active Save ہوتا ہے۔ |
```
(F25-F27)

F64 ur L145-146. Delete the FAQ `**MRP Print والا خانہ کیا کرتا ہے؟**` and its answer (now covered by the Settings table, as in EN). (U15)

F65 ur L106-107. L106 -> `- **History** (گھڑی کا نشان) — کیا کیا بدلا، یہ صرف Admin اور Super Admin کو دکھتا ہے، اور تب جب آئٹم میں کوئی تبدیلی ریکارڈ ہو چکی ہو۔`; L107 -> `- دائیں طرف آئٹم کی جھلک (قسم، Status، کوڈ، نام، Warranty، Serial، Tax)، مکمل ہونے کی پٹی اور Category، Company، Capacity دکھتی ہیں۔ Edit کرتے وقت آئٹم کا ہیڈ آفس کے ہر گودام اور ہر برانچ کا اسٹاک، آخری سیل اور خریداری، سال وار کام، اور ریٹ کی تبدیلیاں بھی دکھتی ہیں۔` (F28, F29)

F66 ur L114. -> `| *The Code Already Exist!!* (Model Number سے نکلتے وقت) / *Code Already Exist!* (Save پر) | یہ کوڈ پہلے سے کسی اور آئٹم کا ہے، چاہے وہ Active ہو یا نہیں۔ | دوسرا کوڈ ڈالیں، یا لسٹ میں تلاش کریں — شاید آئٹم پہلے سے بنا ہوا ہے۔ |`; insert after L117: `| *Item still has stock* | دائیں طرف اِس آئٹم کا اسٹاک دکھ رہا ہے اور آپ نے Active Item بند کیا۔ | Cancel کریں، یا Deactivate دبا کر کوشش کریں (اوپر والے اسٹاک میسج پھر بھی روک سکتے ہیں)۔ |` and `| *Item (undefined) Deleted Successfully!* | آئٹم Delete ہو گیا۔ بریکٹ میں ابھی کوڈ کی بجائے *undefined* آتا ہے۔ | یہ صرف Edit کا حق رکھنے والا Super Admin کر سکتا ہے۔ |` (F30-F32, U16)

F67 ur L121. Replace `وہ اِس سال کے سارے پکے ٹرانزیکشن جوڑ کر بنتا ہے:` with `وہ اِس مالی سال کی وہ ساری ٹرانزیکشن جوڑ کر بنتا ہے جو pending نہ ہوں — سب برانچیں اکٹھی، اور ہیڈ آفس الگ:` (F33)

F68 ur L123-126. Replace the block with: `**جو خانے محفوظ تو ہوتے ہیں مگر کچھ نہیں کرتے۔** **Warranty**، **Installment %** اور **Installment Rate** Save ہوتے ہیں مگر کوئی اور اسکرین اِنہیں استعمال نہیں کرتی (Warranty صرف اِسی اسکرین کی جھلک میں دکھتی ہے؛ Installment % آگے Install. Item List کو جاتا ہے مگر وہاں نہ دکھتا ہے نہ کام آتا ہے)۔ آئٹم کے ریکارڈ میں **Order Quantity**، **Re-order Level** اور **Web Index** بھی ہیں، جو یہ فارم دکھاتا ہی نہیں اور کوئی اِنہیں نہیں پڑھتا۔ اِن میں سے دو کا دھوکا آسانی سے ہو جاتا ہے:` + `- **Item Reorder Level** رپورٹ یہاں لکھا ہوا Re-order Level نہیں پڑھتی — وہ سیل کی مقدار سے چلتی ہے۔` + `- **Install. Item List** بھی یہاں والا Installment Rate یا Installment % استعمال نہیں کرتی؛ وہ اپنا حساب خود لگاتی ہے۔ آپ جو مدت چنیں (6 یا 9 مہینے):` (F13-F15)

F69 ur L128-132. Replace formula block with:
```
> Base = آئٹم کا Fix Rate (اگر صفر ہو تو MRP)
> Installment Price = Base × 1.168 (6 مہینے) یا × 1.252 (9 مہینے)، قریب ترین 500 پر گول
> Advance = Base کا 30%
> ماہانہ قسط = (Installment Price − Advance) ÷ مہینوں کی تعداد

اگر کسی سطر میں یہ قیمت نہ آئے تو لسٹ Saleman Rate اور Halaf Rate میں سے بڑے کا 1.5 گنا، قریب ترین 1,000 پر گول، استعمال کرتی ہے۔ یہ سارے نمبر سافٹ ویئر میں پکے لکھے ہیں؛ کسی اسکرین سے بدلے نہیں جا سکتے۔
```
(F34)

F70 ur L140. -> `قیمتیں قیمت اور کمیشن والی شیٹوں کی اسکرینوں سے لگتی ہیں، یہاں سے نہیں۔ یہاں صرف Installment % اور Installment Rate لکھے جا سکتے ہیں۔` (F35)

F71 ur L143. -> `فرق یہ ہے کہ کون سی شیٹ آئٹم کو اٹھاتی ہے۔ Cost Sheet، Price Sheet اور Web Price Sheet صرف Regular آئٹم لیتی ہیں؛ Local آئٹم کی قیمت **Local Price Sheet** والی اسکرین سے لگتی ہے۔ Commission Sheet، Turnover Sheet اور Price List Updation دونوں لیتی ہیں۔` (F36)

F72 ur L149. -> `Item Code آئٹم کی پہچان (key) ہے، اور آئٹم کی ہر ٹرانزیکشن میں یہی کوڈ لکھا ہوتا ہے۔ آئٹم Save ہونے کے بعد اسکرین یہ خانہ بند کر دیتی ہے۔` (F37)

F73 ur L157, L159. L157 -> `- Price List Updation، Pricing Hub، Local Price Sheet، Turnover Sheet، Web Price Sheet — قیمتیں یہاں سے آتی ہیں۔`; L159 -> `- Item Stock Report (QNT)، Item Stock Report (AMT)، Item Ledger — آئٹم کی آمد و رفت دیکھنے کے لیے۔` (F38, F39)

F74 ur end of file: add section `## جن باتوں کی تصدیق باقی ہے (reviewer)` with the six bullets of F40 in Urdu:
```
- اِسے **Halaf** Rate کیوں کہتے ہیں۔ سافٹ ویئر میں Sale کی اسکرینیں اِسے **Star Fix** لکھتی ہیں؛ دونوں ناموں کا مطلب کوڈ میں نہیں۔
- یہاں Add اور Edit کے حق کن ڈیپارٹمنٹس کو ملنے چاہئیں (لائیو سسٹم پر صرف Admin لیول اکاؤنٹس کے پاس ہیں)۔
- Delete کا میسج آئٹم کوڈ کی جگہ *undefined* دکھاتا ہے — کوڈ میں ٹھیک کرنا ہے؟
- **+** سے نیا Series بنانے کے بعد Series کی لسٹ میں کمپنیوں کے نام آ جاتے ہیں، جب تک صفحہ دوبارہ نہ کھولیں — کوڈ میں ٹھیک کرنا ہے؟
- خالی **Visible On Branches** "سب برانچیں" بن کر Save ہوتا ہے۔ کیا یہی چاہیے؟
- **Installment %** آگے Install. Item List کو جاتا ہے مگر وہاں کبھی دکھتا نہیں۔ کیا اِس کی ضرورت ہے؟
```
(U17)

## Round 2

Checker pass on the Writer's changes (01-item-maintenance-changes.md), done 6 Dec 2026. Line numbers below are the current files (the cash sale popup moved about +19 lines and TransactionRepo about +6 since round 1). Extra short paths: SO, MPSO, GDS, WEBSHEET as defined in the changes file; BRJV = LC_Frontend/.../automation/employee-commission-branch-auto-jv/employee-commission-branch-auto-jv.component.ts; HOJV = .../employee-commission-ho-auto-jv/employee-commission-ho-auto-jv.component.ts; PLHO = LC_Frontend/.../reports/list/price-list-ho/price-list-ho.component.ts. DB helpers this round: c2-menu.sql, c2-menu2.sql (read-only, stm_prod).

### R2.1 FIX LIST applied

All 74 items are in place in both files: F1-F40 in en, F41-F74 in ur, matching my text or the Writer's stated modification. F64 (Urdu MRP Print FAQ) is removed. F68's second bullet now points to the calculation section, as in English.

### R2.2 APPLIED-MODIFIED items (15)

| Item | Verdict | Proof |
|---|---|---|
| F2 / F42 Delete needs Super Admin and Edit right | OK | FE-LIST.html:333; the phone row menu is also inside `PermissionArray[1] == true` (html:402, 411) |
| F8 / F50 only case ignored | OK, better than my text | ITEMREPO:117-121, 182 |
| F12 / F54 "On the branch sale screens"; Tax Rate 0 sentence | OK | CASHSALE:2348, 2403 (copy), 2563-2565 (formula, NEW only); grep `taxStatus` under branch-item-sale = 0; FE-FORM.ts:493 (`item.taxRate ||` default), :527 (no refresh because 0 != undefined); ITEMREPO:217; DB c2-menu2.sql taxrate0 = 189 |
| F18 / F57 Sale Man Rate floor | OK | typing CASHSALE:2107-2110, 2182-2200; save CASHSALE:1879, 2202-2217; 7 branch popups + SO/MPSO hold the save message (grep); SO:780-810, 870 and MPSO:790-820, 880 use the same user list; HO Item Sale has no Saleman message (grep), only the Lock one; list = GDS:156, 1281-1302, edited in Global Settings (global-settings.component.html:935; add-edit-array-variables-popup.ts:151-157, 230-231) |
| F21 / F60 "not zero and below Web Rate" | OK, better than my text | Helper.cs:741-745 |
| F25 / F36 / F63 / F71 Web Price Sheet takes both types | OK, my round-1 text was wrong | WEBSHEET:1106, 1353 (`ItemTypesEnum.ALL`); PCCTRL:2892 UploadExcelForWebSheet -> :2928 `GetItemsDictionary()` (all types); Cost/Price upload PCCTRL:1864-1871 REGULAR unless COMMISSION_SHEET; Turnover upload PCCTRL:3404 ALLDATA, typed add-edit-turn-over-sheet.ts:1433 ALL |
| F40 / F74 seventh point (Tax Rate 0) | OK | as F12 |

F34 details (Ceiling(x/500 - 0.5) x 500, Math.Round(base) x 0.30, x1.5 to nearest 1,000): confirmed at ITEMREPO:2189-2206 and ITEMSVC:104-114. The doc's "rounded to the nearest 500" and "30% of the Base" are correct.

M19 rejection: upheld. GDS:166 `dropDownAllTypes:any[] = []`; every assignment is `response.body` (grep), so the guard at FE-FORM.ts:1208 does not return and the search filters `this.types`. My round-1 point was wrong.

### R2.3 New claims (43)

42 OK, 1 OVER-GENERAL.

- Claims 1-29 and 31-43: OK. Spot re-checks this round: 3 (FE-LIST.ts:499, 516), 5 (FE-LIST.ts:586-597, 620-627), 8 (FE-LIST.ts:26-38, Print OR Excel missing), 10 (FE-FORM.html:50, 68, 81, 94), 22 (see F18), 31 (see F25), 33 (FE-FORM.ts:670-688, buttons Deactivate / Cancel), 35 (FE-FORM.ts:715-729, 739-750), 39 (FE-LIST.ts:719), 41 (see F34), 43 (FE-FORM.ts:1182).
- **Claim 30 OVER-GENERAL** (en L117, ur L115; this was my own F24 wording). "Both [SM and BM Turnover], and the Cash and Fix Commission, are copied onto each sale line and used by the Emp Commission Auto JV."
  - Menu 02-015-001 "Emp Commission Auto JV" = route emp-commission-auto-jv = BRJV (transactions-routing.ts:488-489). It calls GetEmployeeCommissionSummaryForAutomatedJV (BRJV:1315 -> employee.service.ts:163 -> TXREPO:7420).
  - That method reads the line's Fix Commission (TXREPO:7593, output 7725-7728) and SM Turnover % (TXREPO:7673, output 7735-7738).
  - It computes the line's Cash Commission (TXREPO:7594) but never puts it in the result (7700-7740); its Cash Commission uses the employee's % (7696).
  - It never reads the BM Turnover.
  - Menu 02-015-002 "Emp Comm HO Auto JV" = HOJV -> GetEmployeeCommissionSummaryForAutomatedJV_BranchWise (HOJV:1430; TXREPO:7746). This one uses all four: Fix 7776, Cash 7777, SM Turnover 7833, BM Turnover 7839; output 7859-7880.

### R2.4 Exact strings (whole doc)

All messages re-checked against code: FE-LIST.ts:29, 719; html:337; FE-FORM.ts:642, 664, 676, 683-684, 718, 742; ITEMREPO:127, 132, 242, 258; CASHSALE:2190, 2208.

I also checked every screen name against Menu (c2-menu.sql, w01-menu.sql re-run). All are live except one:

- **S-R2-1** en L113 / ur L111: "Item Price & Commission History". There is no Menu row with this name, and the string appears nowhere in the code. The window that highlights Star Group items is the Price List HO popup titled *Item Price and Commissions Change History* (PLHO:454-455). Its only opener is PLHO. This came from my own F22 text.

On Save errors, the popup shows the server message plus " - " (ITEMCTRL:134), for example "Code Already Exist! - ". The quoted core text is kept, as in round 1. Not counted.

### R2.5 EN-UR parity (full read of both files)

| # | Urdu line | Issue |
|---|---|---|
| P1 | L14 | drops "and kept up to date" (EN L14) |
| P2 | L43 List / Tree | drops "so you can open one group at a time" (EN L45) |
| P3 | L44 Insights | "کتنے Active ہیں" (how many) vs EN "percentage active"; the panel shows the % (html donut-pct) |
| P4 | L44-46 | drop the icon names (chart, shield, funnel) given in EN L46-48 |
| P5 | L68 Warranty | drops "Free text" |
| P6 | L162 FAQ | drops "here" ("Check three things here") |

The new Urdu sections were read in full: Settings table, toasts row, Tax Rate 0, Sale Man row, formula block and points to confirm. They match the English otherwise. Parity mismatches: 6.

### R2.6 Safety

No person names, secrets or code paths in either guide file. The route in the front matter is allowed. OK.

### R2.7 Missed behaviour (not blocking)

- M23: on a phone (768px or narrower) the list shows compact rows instead of the table. Tapping a row edits it (Edit right needed). The three-dot menu has Edit and Delete (FE-LIST.html:362-415). Optional.

### R2.8 VERDICT

**FAIL**: 0 WRONG, 1 OVER-GENERAL, 0 UNPROVEN, 1 string mismatch, 6 parity mismatches.

#### FIX LIST (round 2)

R1 en L117. Current: `Both, and the Cash and Fix Commission, are copied onto each sale line and used by the Emp Commission Auto JV.` -> `Both, and the Cash and Fix Commission, are copied onto each sale line. The **Emp Comm HO Auto JV** works its commission out from all four on the sale lines; the **Emp Commission Auto JV** takes only the Saleman Turnover and the Fix Commission from the sale lines.` Proof R2.3 claim 30.

R2 ur L115. Current: `یہ دونوں، اور Cash اور Fix Commission، ہر سیل کی سطر پر لکھے جاتے ہیں اور Emp Commission Auto JV میں استعمال ہوتے ہیں۔` -> `یہ دونوں، اور Cash اور Fix Commission، ہر سیل کی سطر پر لکھے جاتے ہیں۔ **Emp Comm HO Auto JV** کمیشن سیل کی سطروں پر لکھے اِن چاروں سے نکالتا ہے؛ **Emp Commission Auto JV** سیل کی سطروں سے صرف Saleman Turnover اور Fix Commission لیتا ہے۔` Proof as R1.

R3 en L113. Current: `the BM Turnover List and the Item Price & Commission History, and shows` -> `the BM Turnover List and the **Item Price and Commissions Change History** window of Price List HO, and shows`. Proof PLHO:454-455; no Menu row.

R4 ur L111. Current: `BM Turnover List اور Item Price & Commission History میں` -> `BM Turnover List اور Price List HO کی **Item Price and Commissions Change History** والی ونڈو میں`. Proof as R3.

R5 ur L14. Current: `یہاں کمپنی کی ہر پروڈکٹ بنائی جاتی ہے —` -> `یہاں کمپنی کی ہر پروڈکٹ بنائی جاتی ہے اور اُس کی معلومات تازہ رکھی جاتی ہیں —`. (P1)

R6 ur L43. Current: `Tree میں آئٹم Company یا Category کے نیچے گروپ ہو جاتے ہیں۔` -> `Tree میں آئٹم Company یا Category کے نیچے گروپ ہو جاتے ہیں، تاکہ ایک وقت میں ایک گروپ کھولا جا سکے۔`. (P2)

R7 ur L44. Current: `کتنے Active ہیں` -> `کتنے فیصد Active ہیں`. (P3)

R8 ur L44, L45, L46. `| Insights |` -> `| Insights (چارٹ کا نشان) |`; `| Health |` -> `| Health (ڈھال کا نشان) |`; `| Filter |` -> `| Filter (قیف کا نشان) |`. (P4)

R9 ur L68. Current: `| Warranty | نہیں | جیسے *1 YEAR / 10 YEARS COMPRESSOR*۔` -> `| Warranty | نہیں | کچھ بھی لکھ سکتے ہیں، جیسے *1 YEAR / 10 YEARS COMPRESSOR*۔`. (P5)

R10 ur L162. Current: `تین چیزیں دیکھیں:` -> `یہاں تین چیزیں دیکھیں:`. (P6)

## Round 3 (orchestrator)

The orchestrator applied R1-R10 word for word after re-verifying R1: the Emp Commission Auto JV route goes to EmployeeCommissionBranchAutoJVComponent → employee.service getEmployeeCommissionSummaryForAutoJV → GetEmployeeCommissionSummaryForAutomatedJV, which has no BMTurnover read; Emp Comm HO Auto JV goes to the _BranchWise method, which reads all four. It also verified R3 (price-list-ho.component.ts:455). M23 (phone layout) was left out because it is optional. The drafts were published after that.
