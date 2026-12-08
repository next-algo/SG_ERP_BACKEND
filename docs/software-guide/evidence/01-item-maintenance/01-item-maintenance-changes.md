# Changes: 01-item-maintenance (Writer pass on the Checker FIX LIST)

Short paths as in the check file (FE-LIST, FE-FORM, ITEMREPO, ITEMSVC, ITEMCTRL, PCREPO, PCCTRL, TXREPO, HDREPO, CASHSALE). Extra:
- WEBSHEET = LC_Frontend/src/app/views/transactions/web-sheet/add-edit-web-sheet/add-edit-web-sheet.component.ts
- SO = LC_Frontend/src/app/views/transactions/item-sale/branch-sale-order/sale-order-maintenance/add-edit-sale-order-popup/add-edit-sale-order-popup.component.ts
- MPSO = LC_Frontend/src/app/views/transactions/item-sale/branch-sale-order/multi-payment-sale-order-maintenance/add-edit-multi-payment-so-popup/add-edit-multi-payment-so-popup.component.ts
- GDS = LC_Frontend/src/app/shared/services/data-store/globally-data-storage.service.ts
- DB = read-only on stm_prod: w01-menu.sql, w01-taxrate.sql (new, this folder), b01-priv.sql, b01-roles.sql, b01-menu3.sql (re-run)

Totals: 74 items. APPLIED 59, APPLIED-MODIFIED 15, REJECTED 0. Modified: F2, F8, F12, F18, F21, F25, F36, F40, F42, F50, F54, F57, F60, F63, F71.

## English

1. F1 APPLIED. mcode 01-005-000. DB w01-menu.sql: 01-005-000 Item Maintenance, files/item-maintenance, Status 1.
2. F2 APPLIED-MODIFIED. Added "and only with Edit right" to the Super Admin delete sentence, so it matches F5. FE-LIST.html:333 (`PermissionArray[1] == true && USER?.roleName == 'Super Admin'`). DB re-run b01-priv.sql: 22 accounts hold rights, all role Admin (View 22, Add 22, Edit 20); b01-roles.sql: User role 71 accounts, none with rights. No people named.
3. F3 APPLIED. FE-LIST.ts:496-499 (`window.open(..., '_blank')`).
4. F4 APPLIED. FE-LIST.html:35-40 (tooltip *Active items with no transaction in 12 months and no stock anywhere*, count `cntDormant`).
5. F5 APPLIED. FE-LIST.html:328-337; ITEMREPO:219 (stock check only when Active -> NotActive; delete sends status 5, FE-LIST.ts:714-715).
6. F6 APPLIED. FE-FORM.html:49 `(blur)="checkCodeAvailability($event)"`, html:52-53 icons; FE-FORM.ts:622-660 popup *The Code Already Exist!!*; ITEMREPO:111-116 IgnoreQueryFilters (In-Active counted). `checkCodeAlreadyExist` is only ever set false (ts:607, 621), so html:57 never shows.
7. F7 APPLIED. FE-FORM.ts:961-971 (onChangeCategory patches pctCode, typeCode); CategoryRepo.cs:198-205 (ExecuteUpdateAsync PCTCode on all Items of the category); HDREPO:5224 (FBR line PCTCode from item); HDREPO:5053 (`ItemPCTCode = y.Item.PCTCode`, current item value); TXREPO:6425 (`HS_Code = x.Item.PCTCode`). Menu names "FBR Sale Report" 03-003-024 / 04-013-000, "Sale Tax Register" 03-003-021 (w01-menu.sql). Also added "capital letters automatically" (Checker M7): FE-FORM.html:68.
8. F8 APPLIED-MODIFIED. Checker text "extra spaces do not count" narrowed: the check is `x.ItemDescription.ToUpper() == description.Trim().ToUpper()` (ITEMREPO:117-121), so only case is ignored and only the new value is trimmed; stored descriptions are not trimmed. Wrote "capital and small letters count as the same". Uppercase as you type: FE-FORM.html:94.
9. F9 APPLIED. FE-FORM.ts:965-968.
10. F10 APPLIED. FE-FORM.ts:484 (no validator); ts:844-865 (NEW: All + all Active branch codes; branch list query `"All," + StatusEnum.ACTIVE` ts:844-848); ts:707-711 ("All" saved as []); ItemFullVM.cs:82-93 (empty -> null); ITEMREPO:706, 1141, 1367 (`BranchVisibility == null || Contains(branch)`). Message *Atleast 1 Branch is required** (FE-FORM.html:214) can never show.
11. F11 APPLIED. HDREPO:524-531 (CheckItemCodeLength: any item TaxStatus "Y"); HDREPO:5163-5184 (FBR_STATUS, POSId, FBRToken also required); transaction-checks.config.ts:317 `itemTaxStatus: 'N'`; FE-FORM.ts:492. TRANSACTION_CHECKS key absent on prod (b01-menu3.sql re-run: 0 rows), so code default applies.
12. F12 APPLIED-MODIFIED. Verified: CASHSALE:2329 copies item taxRate to the line; CASHSALE:2544-2546 `taxAmount = MRP×qty − MRP×qty/(1+taxRate/100)`; no `taxStatus` in any branch sale screen (grep `taxStatus` under views/transactions/item-sale/branch-item-sale: 0 files); same formula in all 7 branch sale popups (cash 2546, credit card 2772, credit 3221, MPM 3740, installment 3230, separate installment 3271, branch item sale 3206). HDREPO:5226-5229 FBR TaxRate from item. Changes: limited to "On the branch sale screens" (formula is in those screens only, and only for a new entry, `FORM_TYPE == "NEW"` CASHSALE:2545). Added missed behaviour: an item with Tax Rate 0 opens with the default and Save writes it: FE-FORM.ts:493 `taxRate: [item.taxRate || ...defaults.itemTaxRate]`; ITEMREPO:217 Update writes TaxRate. DB w01-taxrate.sql: 189 non-deleted items have TaxRate 0.
13. F13 APPLIED. Greps per check file sec. 1; ITEMREPO:2177 `NoOfInstallment = x.InstallmentPercentage`; installment-item-list.component.ts:378-393 (noOfInst = tenure, server echo ignored); FE-FORM.html has no orderQuantity / reOrderLevel / webIndex control (grep: only form group ts:490-491, 507); Warranty shown only in preview FE-FORM.html:379-380.
14. F14 APPLIED. Menu 03-007-007 "Item Reorder Level" (w01-menu.sql).
15. F15 APPLIED. Menu 03-001-007 "Install. Item List".
16. F16 APPLIED. PCREPO:242-299 (ApplySheet: Cost, Price, Commission, Local, Turnover, Web, Price List Updation); Menu 02-023-000..005 (w01-menu.sql).
17. F17 APPLIED. See F18, F24.
18. F18 APPLIED-MODIFIED. Confirmed a floor, and it blocks Save, not only warns. Typing: CASHSALE:2088-2090, 2163-2175 popup *Sale Rate cannot be less than Saleman Rate!!*. Save: CASHSALE:1860 + 2183-2197 *Sale Rate of Item (code) cannot be less than Saleman Rate!!*, returns true -> save stops. Present in all 7 branch sale popups (grep: each has the save message once). Sale orders: same check with slightly different text (SO:780-806, 870; MPSO:792-811, 880), so the doc says "Sale orders have the same check" without quoting their text. HO Item Sale has no such check (ho-item-sale-popup.component.ts: only the panel label at 1784). Exemption is per user only, not per branch: GDS:1273-1283 list ALLOWED_USERS_FOR_SALEMAN_RATE_IN_SALE, loaded GDS:1285-1295, edited in Global Settings (add-edit-array-variables-popup.component.ts:151-157). Wrote "Users on the exempt list in Global Settings are not stopped" in place of "exempted centrally".
19. F19 APPLIED. TXREPO:7593-7631 (INV + SRN, SRN negative; "FIX,GREATER"); method GetEmployeeCommissionSummaryForAutomatedJV TXREPO:7414, EmployeeCommissionController.cs:136; Menu 02-015-001, 03-004-007, 03-004-008, 03-006-021.
20. F20 APPLIED. CASHSALE:2488 `{ name: 'Star Fix', ..., total: itemData.halafRate }`; Extension.cs:174-187 (per check); ITEMSVC:108 `SalemanRate = max(SalemanRate, HalafRate)`.
21. F21 APPLIED-MODIFIED. Condition is `WebDiscountRate < WebRate && WebDiscountRate != 0` (Helper.cs:741-745), so wrote "is not zero and is below Web Rate" instead of "above zero". Job skip: PCREPO:445-469 reads `requiredItem.WebRate` from the sheet line (`priceChangeDictionary`), not the item. Menu "Web Price Sheet" 02-023-005.
22. F22 APPLIED. Writers of Item.GroupRate: PCREPO:717 (UpdatePriceList = Price List Updation), :756 (UpdateLocalCost_PriceList = Local Price Sheet), :868 (UpdatePricesInItems = Price Sheet); Cost Sheet writer has it commented out (:816); Commission writer (:833-855) has none. Typed: add-edit-cost-sheet.component.html:1060-1066 (editable only when sheetType PRICE_SHEET), price-list-updation-popup.component.html:367, add-edit-local-price-sheet.component.html:525. Upload: PCCTRL:606, 1768-1769 (only PRICE_SHEET), 2601. Menu names 03-001-013 "Price List HO", 03-003-025 "Item Status HO With Comm".
23. F23 APPLIED. PCREPO:250-255 (Command cost sheet -> UpdateAllTransactionsAccordingToApplicableDate_ForCostSheet); PCREPO:2091-2160 rewrites FixRate, LockRate, HalafRate on INV/SRN lines in range.
24. F24 APPLIED. FE-FORM.ts:512-515 (default from BY_DEFAULT_NEW_ITEM_SALESMAN_AND_BRANCH_MANAGER_TURNOVER, DB ["0.3","1"]); CASHSALE:2324-2325 (cash/fix commission), 2350-2351 (SM/BM turnover); TXREPO:7770-7771 (Fix/Cash commission from line), 7816-7834 (turnover from line).
25. F25 APPLIED-MODIFIED. Web Price Sheet is NOT Regular-only. Typed entry: WEBSHEET:1353 `getItemByCodeAndType(itemCode, ItemTypesEnum.ALL, ...)`; upload: PCCTRL:2928 `_itemService.GetItemsDictionary()` -> ITEMREPO:466-472 (all items, no ItemType filter). Cost/Price sheet Regular: add-edit-cost-sheet.component.ts:1909-1910 (COMMISSION_SHEET -> 'All', else REGULAR); PCCTRL:712-717. Turnover = All: add-edit-turn-over-sheet.component.ts:1433. Price List Updation = all: PCCTRL:277. Moved Web Price Sheet to the "accept both types" list and wrote "The Cost Sheet and Price Sheet in Pricing Hub" (both are types inside Pricing Hub, add-edit-cost-sheet.component.html:185-187).
26. F26 APPLIED. HDREPO:5888-6045 (HO: BIL, PRN, ISS, REC, MOV, INV, SRN; branch: StoreCode == SHOWROOM, e.g. :6025-6026); IS_SERIAL_NO_* both Y on prod (b01-globals.sql per check).
27. F27 APPLIED. FE-FORM.ts:670-689 (*Item still has stock*, Deactivate / Cancel, only when EDIT, toggle off, stockLoaded and stockTotal != 0); ITEMREPO:140 `entity.Status = Active` on insert.
28. F28 APPLIED. FE-FORM.html:333 (role Admin/Super Admin AND EDIT AND changeLogs length > 0).
29. F29 APPLIED. FE-FORM.html:351-528; rate strip / sale-rate block commented out html:373-376, 499-503; usage block (Edit only) html:393-495.
30. F30 APPLIED. FE-FORM.ts:642; ITEMREPO:127 `throw new Exception("Code Already Exist!")`. (Save popups read message + " - " + inner message, ITEMCTRL:134,180; quoted literal kept.)
31. F31 APPLIED. FE-FORM.ts:674-688.
32. F32 APPLIED. FE-LIST.ts:719 `"Item (" + product.code + ")..."`; list rows are ItemFullVM (ItemService.cs:23-25), which has ItemCode but no Code property (ItemFullVM.cs), and the list html only reads product.itemCode.
33. F33 APPLIED. ITEMREPO:222-257 (`TransactionStatus != PENDING`, branches `CompanyCode != HEADOFFICE` summed, HO separate).
34. F34 APPLIED. Verified exactly: ITEMREPO:2183-2210 — runs only when the 6th search segment is "6" or "9"; `_interestRate = 9 ? 1.252 : 1.168`; base `_mrp = Company_Fix (FixRate) if not 0, else MRP (RetailRate)` (:2195-2197, mapping :2173-2174); `Installment_Price = Math.Ceiling(price/500 − 0.5) × 500` = nearest 500 (an exact half goes down); `InstallmentAdvance = Math.Round(base) × 0.30`; `PerMonthInstallment = (Installment_Price − InstallmentAdvance) / months`. Screen: Install. Item List (Menu 03-001-007, route installment-item-list, reports-routing.ts:210-211); it always sends the tenure (installment-item-list.component.ts:272-273, 290-295, default 9) and shows those three fields (:396-406). Fallback only when the price is missing: :410-413 uses `installmentRate` = ITEMSVC:108-114 `max(SM, Halaf) × 150/100`, `Math.Round(/1000) × 1000`. Old doc's "+150%" was wrong (×1.5).
35. F35 APPLIED. Business reason removed (no code proof).
36. F36 APPLIED-MODIFIED. Same correction as F25 (Web Price Sheet takes both types). Proof as item 25.
37. F37 APPLIED. Item.cs:9-12 (ItemCode key); FE-FORM.html:47 readonly in EDIT.
38. F38 APPLIED. Menu 02-023-001..005.
39. F39 APPLIED. Menu 03-004-004, 03-004-005, 03-002-003.
40. F40 APPLIED-MODIFIED. Six bullets applied as given; added a seventh: Tax Rate 0 opens as 18 and Save writes 18 (FE-FORM.ts:493; ITEMREPO:217; DB w01-taxrate.sql 189 items). Series bug verified: FE-FORM.ts:1182 `this.filteredSeries.next(this.companies.slice())`.

## Urdu

41. F41 APPLIED. Route and mcode match English.
42. F42 APPLIED-MODIFIED. Same addition as F2 ("اور وہ بھی تب جب اُس کے پاس Edit کا حق ہو").
43. F43 APPLIED. (F3, F4)
44. F44 APPLIED. (U3-U6)
45. F45 APPLIED. (U7)
46. F46 APPLIED. (F5)
47. F47 APPLIED. (U9) FE-FORM.html:17 `requiredRemaining`.
48. F48 APPLIED. (F6)
49. F49 APPLIED. (F7) plus uppercase note as in English.
50. F50 APPLIED-MODIFIED. Same narrowing as F8: "(چھوٹے اور بڑے حروف ایک ہی مانے جاتے ہیں)". Proof ITEMREPO:117-121.
51. F51 APPLIED. (F9)
52. F52 APPLIED. (F10)
53. F53 APPLIED. (F11)
54. F54 APPLIED-MODIFIED. Same as F12: limited to branch sale screens, plus the Tax Rate 0 sentence.
55. F55 APPLIED. FE-FORM.html:243.
56. F56 APPLIED. (F16)
57. F57 APPLIED-MODIFIED. Same as F18: Save message added, sale orders mentioned, exemption = user list in Global Settings.
58. F58 APPLIED. (F19, U12)
59. F59 APPLIED. (F20)
60. F60 APPLIED-MODIFIED. Same as F21: "صفر نہ ہو" in place of "صفر سے زیادہ".
61. F61 APPLIED. (F22)
62. F62 APPLIED. (F23, F24, U13)
63. F63 APPLIED-MODIFIED. Settings table added (U14) with the F25 correction: Web Price Sheet in the "both types" list. Proof as item 25.
64. F64 APPLIED. English has no MRP Print FAQ (en sec. 9 has five questions: not showing, sale rate, Regular/Local, item code, Health); the content lives in the Settings table, now present in Urdu. FAQ removed.
65. F65 APPLIED. (F28, F29)
66. F66 APPLIED. (F30-F32, U16)
67. F67 APPLIED. (F33)
68. F68 APPLIED. (F13-F15) The second bullet now points to the calculation section, and the formula moved there, matching the English layout (U11).
69. F69 APPLIED. (F34) Placed under "حساب کیسے لگتا ہے" with an intro line mirroring English sec. 8.
70. F70 APPLIED. (F35)
71. F71 APPLIED-MODIFIED. Same correction as F36 (Web Price Sheet takes both types). Proof as item 25.
72. F72 APPLIED. (F37)
73. F73 APPLIED. (F38, F39)
74. F74 APPLIED. (U17) Six bullets in Urdu, plus the Tax Rate 0 bullet to match English item 40.

## Missed behaviour (Checker sec. 3)

- M1 added (F3, F5). M2 added (F4); the edit-panel dormant note not added (low value). M3 ADDED: copy block, EN sec. 4 and UR. M4 added (F5). M5 added (F5). M6 added (F7, F9). M7 ADDED: PCT Code and Warranty uppercase (Description already in F8). M8 added (F10). M9 added (F11, F12). M10 added (F18). M11 added (F24). M12 added (F21). M13 added (F27, F31). M14 ADDED: save toasts row in sec. 7 and "form stays open" in sec. 6; FE-FORM.ts:718, 727-729, 742, 749-750. M15 covered by F6/F30. M16 not added (field-level hints, obvious on screen). M17 added (F29). M18 added as point to confirm. M19 REJECTED, not a bug: `dropDownAllTypes` defaults to `[]` (GDS:160), which is truthy, so `filterTypes` continues and filters `this.types` (FE-FORM.ts:1207-1221). M20 added (F20). M21 skipped (Checker said skip). M22 ADDED: Insights/Health/Tree use the chip filter, FE-LIST.ts:580-597 (`fullQuery.reportType = this.buildChipFilter()`).

## New claims (one per new or changed behavioural sentence)

1. Access: rights on this screen are held only by Admin-role accounts; User-role accounts hold none. DB b01-priv.sql, b01-roles.sql.
2. Delete needs Super Admin AND Edit right. FE-LIST.html:333.
3. Add New / Edit open a new browser tab. FE-LIST.ts:496-499, 513-516.
4. Dormant chip = Active, no transaction 12 months, no stock anywhere, with count. FE-LIST.html:35-40; ITEMREPO:4257-4290.
5. Insights / Health / Tree count only items matching the chips. FE-LIST.ts:580-597.
6. Edit only with Edit right, others see *No Access*. FE-LIST.html:328-330, 336.
7. Delete does not check stock. ITEMREPO:219 (check only Active -> NotActive); FE-LIST.ts:714-715 (status DELETE).
8. No Print or Excel right -> Ctrl+C shows *You are Not Allowed to Copy the Content!*, right-click blocked. FE-LIST.ts:26-39.
9. Code checked on leaving the field, popup *The Code Already Exist!!*, green tick when free, In-Active codes count. FE-FORM.html:49, 52-53; FE-FORM.ts:622-660; ITEMREPO:111-116.
10. PCT Code, Warranty, Description uppercased as you type. FE-FORM.html:68, 81, 94.
11. PCT Code and Type filled from Category on choosing it. FE-FORM.ts:961-971.
12. Category PCT Code change overwrites PCT on all items of that category. CategoryRepo.cs:198-205.
13. PCT sent to FBR per line; HS Code in Sale Tax Register; FBR Sale Report invoice detail shows item's current PCT. HDREPO:5224; TXREPO:6425; HDREPO:5053.
14. Description uniqueness ignores case. ITEMREPO:117-121.
15. Visible On Branches: not required, starts All, only Active branches, All = every branch incl. later ones, empty saved as all. FE-FORM.ts:484, 707-711, 844-865; ItemFullVM.cs:82-93; ITEMREPO:706, 1141, 1367.
16. Tax default No from Global Settings; Tax = Yes is one of several FBR checks. transaction-checks.config.ts:317; FE-FORM.ts:492; HDREPO:524-531, 5163-5184.
17. Tax Rate default 18 from Global Settings. transaction-checks.config.ts:318; FE-FORM.ts:493.
18. Tax Rate 0 opens as default and Save writes it. FE-FORM.ts:493; ITEMREPO:217.
19. Branch sale screens copy Tax Rate to the line and compute GST inside MRP whatever Tax is. CASHSALE:2329, 2544-2546 (and the 6 other branch sale popups, see item 12).
20. Warranty / Installment % / Installment Rate saved but unused elsewhere; Order Quantity, Re-order Level, Web Index not on the form and unread. Greps in check sec. 1; ITEMREPO:2177; installment-item-list.component.ts:378-393; FE-FORM.html (no controls).
21. Rates changed from Pricing & Comm Sheets screens. PCREPO:242-299; Menu 02-023-*.
22. Sale Man Rate floor: typing popup, Save blocked with item-code message, sale orders same check, exempt user list in Global Settings. CASHSALE:2088-2090, 2163-2197, 1860; SO:780-806, 870; MPSO:792-811, 880; GDS:1273-1295.
23. Greater Than Fix takes sale returns off. TXREPO:7595, 7614-7621.
24. Halaf shown as Star Fix on sale screens' rate panel. CASHSALE:2488.
25. Install. Item List SM Rate column = higher of Saleman and Halaf. ITEMSVC:108.
26. Web push job skips sheet lines with Web Rate <= 0. PCREPO:445-469.
27. Web Discount (non-zero, below Web Rate) is the website price, Web Rate struck through. Helper.cs:741-749.
28. Star Rate set via Price Sheet (Pricing Hub), Price List Updation, Local Price Sheet; Cost/Commission sheets leave it. PCREPO:717, 756, 816, 833-855, 868; PCCTRL:606, 1768-1769, 2601; add-edit-cost-sheet.component.html:1060-1066.
29. Command-type Cost Sheet rewrites Fix/Lock/Halaf on sale lines in its date range. PCREPO:250-255, 2091-2160.
30. Turnovers and Cash/Fix Commission copied to sale lines and used by Emp Commission Auto JV. CASHSALE:2324-2325, 2350-2351; TXREPO:7770-7771, 7816-7834.
31. Cost/Price Sheet = Regular only; Commission, Turnover, Web Price Sheet, Price List Updation = both. add-edit-cost-sheet.component.ts:1909-1910; PCCTRL:712-717, 277, 2928; WEBSHEET:1353; add-edit-turn-over-sheet.component.ts:1433; ITEMREPO:466-472.
32. Serial required in purchase, purchase return, issue, receive, movement, sale, sale return; at branches for Showroom store. HDREPO:5888-6045.
33. Deactivate prompt *Item still has stock* with Deactivate / Cancel. FE-FORM.ts:670-689.
34. New item always saved Active. ITEMREPO:140.
35. After Save the form stays open with the saved item; toasts *New Item Added Successfully!* / *Item Updated Successfully!*. FE-FORM.ts:718-729, 742-750.
36. History button needs Admin/Super Admin, edit mode and at least one change log. FE-FORM.html:333.
37. Right panel content (preview fields, completion, classification; edit: stock per HO godown and branch, last sale/purchase, year-wise activity, rate changes). FE-FORM.html:351-528.
38. *Code Already Exist!* on Save. ITEMREPO:127.
39. Delete toast shows *Item (undefined) Deleted Successfully!*. FE-LIST.ts:719; ItemFullVM.cs (no Code property).
40. Stock check: non-pending, current FY, branches together, HO separately. ITEMREPO:222-257.
41. Install. Item List formula (6/9 months, ×1.168 / ×1.252, nearest 500, advance 30% of base, per month) and ×1.5 / nearest 1,000 fallback; all fixed. ITEMREPO:2183-2210; installment-item-list.component.ts:272-295, 396-413; ITEMSVC:104-114.
42. Item code is the item's key, locked after save. Item.cs:9-12; FE-FORM.html:47.
43. Series + bug (list refilled with companies). FE-FORM.ts:1182.
