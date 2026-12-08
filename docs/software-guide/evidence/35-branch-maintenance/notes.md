# Branch Maintenance — Agent 1 working notes

Path abbreviations used below:
- `FE` = `D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app/`
- `SEP` = `FE views/utilities/maintenances/separate-branch-maintenance/`
- `POP` = `SEP add-edit-separate-branch-popup/add-edit-separate-branch-popup.component`
- `BE` = `D:/ERP/STM ERP/STM_ERP_BACKEND/`
- `HR` = `BE ERP.Repository/Repository/Header/HeaderRepo.cs`
- `TR` = `BE ERP.Repository/Repository/Transaction/TransactionRepo.cs`
- `HS` = `BE ERP.Service/Services/Header/HeaderService.cs`
- `BR` = `BE ERP.Repository/Repository/Basic/Branch/BranchRepo.cs`
- DB queries (read-only, stm_prod, run 2026-11-21): `menu.sql`, `menu2.sql`, `m3.sql`, `br.sql`, `tok.sql`, `wf.sql` in this folder.

## Menu / routing facts (context)

- Production Menu rows that open this component (Status 1 = live): 01-011-000 `utilities/branch-mnt-user` (Files, no description), 01-014-000 `utilities/branch-mnt-user` (HEAD OFFICE), 01-012-020 `files/branch-mnt-user` (under 01-012-000 Basic Maintenance, HEAD OFFICE), **and 04-017-000 `utilities/branch-mnt-user` (Utilities, HEAD OFFICE)** — the 4th row was not in the brief. Source: menu.sql / menu2.sql output.
- Route `branch-mnt-user` → SeparateBranchMaintenanceComponent in `FE views/utilities/utilities-routing.module.ts:86-89` and `FE views/files/files-routing.ts:214-218`. `utilities` and `settings` both lazy-load UtilitiesModule: `FE app.routing.ts:193-201`.
- Level-2 sidebar link = `/{parent.state}/{child.state}?m=<mCode>`: `FE shared/components/sidenav/sidenav.template.html:40`. Files (01-000-000) has empty state, so 01-011-000 → `/utilities/branch-mnt-user?m=01-011-000`.
- The OTHER component BranchMaintenanceComponent: route `branch-maintenance` (`utilities-routing.module.ts:81-85`). Menu row 04-004-003 "Branch Maintenance" state `/branch-maintenance` under 04-004-000 Settings (state `settings`, description "ONLY FOR SUPER ADMIN") → `/settings/branch-maintenance`. Its only difference from the separate one is the **Add New** button (`FE views/utilities/maintenances/branch-maintenance/branch-maintenance.component.html` "Add (left)" block, `*ngIf="PermissionArray[2] == true"`); TS/popup files are otherwise identical (diff run: only class names, selector, activity-log strings, and a commented-out block differ). Comment in `SEP separate-branch-maintenance.component.html:2-3`: "Same as Branch Maintenance, but without the "Add New" action."

## Claims

1. The screen can edit an existing branch but has no Add New, Delete, Excel or Print button. — `SEP separate-branch-maintenance.component.html:8-52` (toolbar has only chips + search), `:160-170` (action column: Edit + History only); grep `export|refresh|onSearchClick|delete` in that html → no hits. `exportIEmployeeTableToExcel` exists in TS (`SEP ...component.ts:249`) but is not referenced in the html.
2. New branches are added from Settings → Branch Maintenance, which has the same form plus Add New. — Menu 04-004-003 `/branch-maintenance` under Settings (`settings`); `FE views/utilities/maintenances/branch-maintenance/branch-maintenance.component.html` Add New button (`openAddEditDialog(true, {})`, `PermissionArray[2]`); popup diff identical.
3. Anyone with the View right can open the list; others get *Access Denied*. — `SEP ...component.ts:142-155` (`?m=` missing or `PermissionArray[0] == false` → toastr 'Access Denied' + navigate access-denied).
4. Only Admin or Super Admin role can save. — `BE ERP/Controllers/Files/BranchController.cs:100-103` (updateBranch `[Authorize(Roles = Admin + "," + SuperAdmin)]`), `:147-150` (createBranch same); roles `BE ERP.Common/Enum/Enum.cs:501-504` ("Admin", "Super Admin").
5. The list loads via `getBranchList_A`, which needs only a signed-in user and returns every branch (no status filter), ordered by code. — `SEP ...component.ts:220`; `FE shared/services/maintenance/branch/branch-maintenance.service.ts:42-45`; `BranchController.cs:42-51` (`[Authorize]` only); `BR:57-119` (no Where; OrderBy Code).
6. The list response includes FBRToken, NTN, STRN and change logs for every branch. — `BR:65-81`, `:85-117`.
7. Chips All / Active / In-Active with counts; search scans every value of each row. — `SEP ...component.html:11-36`; `SEP ...component.ts:74-118` (applyFilters: status filter, then text filter over `Object.keys(rows[0])` minus the last key).
8. Columns: Sr#, Code, Name, Description, Abbre, A/C Code, Zone, POS Id, Group Code, BM T/O %, Status, Action. — `SEP ...component.html:66-100`.
9. Total shown at bottom. — `SEP ...component.html:196-201`.
10. Edit button shown only with Edit right. — `SEP ...component.html:161` (`PermissionArray[1] == true`).
11. Change History button only for Admin / Super Admin and only when change logs exist; shows who/when/old/new. — `SEP ...component.html:165-169`; ChangeLogVM fields DateTime, UpdatedBy, VariableName, OldValue, NewValue `BR:101-115`; also in popup header `POP.html:21-26`.
12. Name: required, max 40, uppercased. — `POP.ts:178`; `POP.html:48-53` (maxlength 40, input+blur toUpperCase into the control).
13. **Name is not saved on edit; success toast still shown.** — `BR:224-265`: UpdateBranch copies Abbreviation, Description, ZoneCode, POSId, GroupCode, BranchAccount, FBRToken, NTN, STRN, BMTurnoverPercentage_Part2, Status — **no Name line**. If only Name changed, `headerChangeLog.Details.Count == 0` so no Update call; `SaveChangesAsync` returns 0 and controller returns Ok (`BranchController.cs:119-128`); FE shows success on any 2xx `POP.ts:217-222` ('Branch (' + code + ') Updated Successfully!').
14. Name is set only when the branch is first added; no other code writes Branch rows. — Insert: `BR:213-222` (whole entity added). Grep `Branches\.Update|Branches\.AddAsync|Branches\.Add\(|ExecuteUpdate.*Branches|UPDATE "Branches"` over BE *.cs (excl bin/obj/Migrations) → only `BR:219` and `BR:261`.
15. Description: required, max 40, uppercased on blur. — `POP.ts:179`; `POP.html:77-83` (blur patches toUpperCase).
16. Abbreviation: optional, max 10, uppercased. — `POP.ts:180`; `POP.html:107-113`.
17. Branch Zone: optional; list = all zones (active or not); Clear option. — `POP.ts:181` (no validator), `POP.ts:111-118`; `FE shared/services/maintenance/zone/location-zone.service.ts:26-29` → `BE ERP/Controllers/Files/ZoneController.cs:173-178` → `BE ERP.Repository/Repository/Basic/Zone/ZoneRepo.cs:83-89` (no status filter); `POP.html:131-134`. Prod Zones include Status 2 zone "ABDULLAH TRADERS" (br.sql).
18. Zone list endpoint is Admin/Super Admin only → empty for other roles. — `ZoneController.cs:173` `[Authorize(Roles = Admin,SuperAdmin)]`; FE subscribe has no error handler `POP.ts:112-117`.
19. Branch Account: optional; options = Head Office (029), Active, level-3 accounts between 13-50-000 and 13-50-999 (13-50-000 itself excluded as it ends in 000); shows description; search by description; Clear option. — `POP.ts:120-148` (search `'3,' + HEAD_OFFICE + ",All,All,null,13-50-000_13-50-999"`, filterDescription '1'); `FE shared/enum/GlobalConstants.ts:2` (HEAD_OFFICE = "029"); `BE ERP.Repository/Repository/Master/MasterRepo.cs:47-104` (level 3 = not ending 000; branch filter; Status Active when FilterDescription "1"; range compare); `POP.html:149-166`; filter `POP.ts:256-272` (accountDescription).
20. POS Id: required, number, default 0, 0 passes. — `POP.ts:183` (`item.posId || 0`, Validators.required); `POP.html:180-185` type=number.
21. FBR Token / NTN / STRN: optional, free text. — `POP.ts:184-186`; `POP.html:197-229`.
22. Group Code: optional, uppercased. — `POP.ts:187`; `POP.html:239-243`.
23. BM Turnover %: number, default 0. — `POP.ts:190`; `POP.html:251-256`.
24. Status switch only when editing; Active/Inactive saved as 1/2. — `POP.html:262`; `POP.ts:202-213`; StatusEnum `FE shared/enum/Status.ts`.
25. Code shown at top of form, not a field. — `POP.html:11-13`; `POP.ts:177` (control exists but no input).
26. Every changed setting (except Name) is recorded in change history with user. — `BR:233-257` (IsUpdatedValue logs to headerChangeLog; UpdatedBy = ModifiedBy); `BE ERP.Repository/Audit/ChangeLogUtil.cs:236-290`.
27. Clear in Zone/Account empties the saved value. — `POP.html:131,161` (`<mat-option>Clear</mat-option>` no value); IsUpdatedValue returns newVariable when different, null included `ChangeLogUtil.cs:247-264`.
28. **FBR upload uses this branch's POS Id and FBR Token, read at save time.** — `HR:5154-5184` (reads `Branches` AsNoTracking by `header.BranchCode`, `POSId`, `FBRToken`); token sent as Bearer `HR:5312` (comment "Token comes from the selling branch" just above); POSID into payload `HR:5194`.
29. Upload happens on insert of INV or SRN, branch ≠ Head Office "029", SubType ≠ "NIS", production flag. — `HR:6724-6731` inside `Insert` (`HR:5807`); `BE ERP.Common/Enum/Enum.cs:259` (HEADOFFICE "029"), `:936` (NEW_INSTALLMENT_SALE "NIS"), `:242/244` (IS_PRODUCTION_ENVIROMENT true).
30. (Checked only after the global FBR_STATUS switch is on — off gives E_FSO, `HR:5162-5165`.) POS Id null/0 → code E_PE "POS Id Empty"; token empty → E_TE "FBR Token Empty"; not sent. — `HR:5176-5184`; `Enum.cs:54-55`; stored in UniqueCode `HR:6731-6740`.
31. FBR Sale Report status filter has "POS Id Empty" / "FBR Token Empty"; failed invoices have a Resend link. — `FE views/reports/daily-reports/tax-related-reports/daily-fbr-sale-report/daily-fbr-sale-report.component.html:115-116`, `:213`, `:216`; backend filter `HR:4997-4998`; resend `HR:5112-5117` (SendInvoiceAgainToFBR → UploadInvoiceToFBR). Menu 03-003-024 / 04-013-000 "FBR Sale Report" (m3.sql).
32. Printed branch sale + sale return invoices show POS ID, NTN, STRN at top right, each only when filled. — e.g. `FE views/transactions/item-sale/branch-item-sale/br-cash-sale/br-cash-sale-popup/br-cash-sale-popup.component.ts:3268-3290`; `.../branch-item-sale-return/br-sale-return-popup/br-sale-return-popup.component.ts:3576-3599`. Same pattern (equal counts of posId/ntn/strn prints) in credit, credit-card, installment, separate-installment, instal-MPM, branch-item-sale popups (grep counts run; 15 files incl. `item-sale/item-sale/...` duplicates).
33. NTN/STRN of the branch are not sent to FBR (only POS Id). — FBR payload uses `header.NTN` (buyer) `HR:5196-5197`; grep `\bSTRN\b` over BE *.cs/cshtml/html → only Branch.cs, BranchVM, BranchRepo, UserRepo:559/606, AccountService:751 (login list). No FBR use.
34. **Printed invoice takes POS ID/NTN/STRN from branch details loaded at sign-in.** — `br-cash-sale-popup.component.ts:3066-3074` (`getBranchDetail` loops `this.USER.branches`), `:3191`; branches built at login `BE ERP.Service/Services/Account/AccountService.cs:123-125` (IssueLogin) via `ConvertICollectionToList` `:743-753` (includes POSId, NTN, STRN) from `BE ERP.Repository/Repository/User/UserRepo.cs:553-561` / `:603-609`; FE stores user on sign-in `FE shared/services/auth/jwt-auth.service.ts:261` and `:317` (OTP sign-in). → Advice "sign out and sign in again" — see Q3.
35. **Group Code drives the mobile-number customer look-up across branches.** — `BE ERP.Repository/Repository/BlackList/BlackListRepo.cs:113-141` (branch's GroupCode; all branches with same GroupCode added to list; latest CustomerMobileDirectories record by Date); controller `BE ERP/Controllers/Files/Basic/BlackListController.cs:105-110`; FE service `FE shared/services/maintenance/black-list-mobile-number/black-list-mobile-number.service.ts:47-51`; FE use `br-cash-sale-popup.component.ts:1449-1478` (fills address, cnic, ntn, customerName, employeeCode; 'REPEATED - ' + description; '** NEW **'); description = date (dd/MM/yyyy) + branch name `BlackListRepo.cs:184` (branch-wise method). Callers: all branch sale popups + sale-order popups (grep list: 17 FE files incl. `add-edit-sale-order-popup.component.ts:483`).
36. Black-listed number → warning *The Mobile # is in Black List!!* (not in guide, context only). — `br-cash-sale-popup.component.ts:1456-1462`.
37. **Branch Account on HO godown screens** (Item Receive Auto, Sale Status, Sale Return Status) shown as "Branch A/C" and used as reference/account code. — BE `HR:1604` (GetItemReceiveAuto_HeadOffice BranchHOCode), `HR:1700`, `HR:1763` (GetItemSaleStatus_HeadOffice), `HR:1913` (GetItemSaleReturnStatus_HeadOffice); FE `FE views/transactions/head-office-issue-receive/head-office-auto-receive/head-office-receive-auto.component.html:163`, `.ts:863,909,966`; `.../head-office-sale-status/head-office-sale-status.component.html:196`, `.ts:1013,1063`; `.../head-office-sale-return-status/head-office-sale-return-status.component.html:187`, `.ts:1007,1070`. Menu 02-020-003 Item Receive Auto (HO), 02-020-004 Sale Status.
38. **Shop Vs HO Balance Report** matches branch to HO account via BranchAccount; HO side reads only accounts starting 13-50-5; active branches only. — `BE ERP.Repository/Repository/Ledger/LedgerRepo.cs:1570-1617` (`:1577` StartsWith BRANCH_ACCOUNTS_IN_HEADOFFICE; `:1603-1611` active branches, AccountCode = BranchAccount); `Enum.cs:289` ("13-50-5"). Menu 03-005-005 / 03-008-011.
39. **Welfare Sheet** account per employee = branch account with "13-50"→"91-11"; HO uses HEAD_OFFICE_STAFF_WELFARE; active branches only. — `BE ERP.Repository/Repository/Employee/EmployeeRepo.cs:725-738` (method GetEmployeeHavingWelfare `:703`); FE `FE views/transactions/salary/welfare-maintenance/add-edit-welfare/add-edit-welfare.component.ts:573`; menu 02-010-002 Welfare Sheet.
40. **Emp Comm HO Auto JV** (branch-wise automated commission JV, menu 02-015-002, FE `FE views/transactions/automation/employee-commission-ho-auto-jv/employee-commission-ho-auto-jv.component.ts:1430,1492` → `FE shared/services/maintenance/transactions/accounts/accounts.service.ts:81-83` → `HS:623`): BM turnover → 71-29-8 + last two digits of branch account (`HS:653`); SM turnover → 71-29-7 + last two (`HS:700`); Fix and Cash HO → 71-29- + third part (`HS:743`, `:787`); each against the branch account (`HS:661`, `:708`, `:751`, `:795`). *Invalid A/C Code of Branch In Head Office!* only from the BM and SM parts when the account has fewer than 3 '-' parts (`HS:640-643`, `:687-688` `Length < 3`); Fix / Cash HO check `Length == 0` which never fires (`HS:736`, `:780`); a NULL account fails with a null-reference error on `.Split` (`HS:640`, `:687`, `:734`, `:778`). Branch account source `TR:7371`. [corrected after review]
41. Other comparison reports also read BranchAccount. — `HR:1474` (GetPaymentReceiveStatus, HeadOffice_Credit_AccountCode), `TR:6423` (GetShopWiseEmployeePerformanceComparison), `TR:9643,9696,9765,9853` (ItemIssueReceiveComparison / ByItemCode join on BranchAccount).
42. **Zone filter** in sale reports and dashboard filters. — e.g. `TR:583-600` (GetCCISaleWithAQ zoneCodes on `x.Company.ZoneCode`), `TR:699-717`; 43 Company.ZoneCode/Zone refs in TR across GetBranchWiseSale, CategoryWise, CompanyWise, ItemWise, EmployeeWise… (grep run); `BE ERP.Repository/Repository/Employee/EmployeeRepo.cs:178,223`; branch-by-zone picker `BR:38-56` used by `FE views/reports/apply-filters-popup/apply-filters-popup.component.ts:1621` and sale/margin/complain dashboard filter popups (4 FE callers).
43. **Abbreviation** shown as branch name in reports: FBR Sale Report `HR:5011` (FE shows branchName `daily-fbr-sale-report.component.html:220`), InstallmentRecovery `HR:1080`, InstallmentRecovery_FromInstallmentTable `HR:4258`, InstallmentRecoveryConsole `HR:4478`, CustomerSearch_FromInstallmentTable `HR:4782`, AllCustomerSearch `HR:4833`, CollectorCollectionReport `BE ERP.Repository/Repository/Ledger/LedgerRepo.cs:2592`, TopEmployees `HR:911`, ItemIssueReceiveComparison `TR:9771-9861`.
44. HO Item Receive Auto remark "REC AT HO, FROM {abbr} ISS# …". — `HR:1612`.
45. **BM Turnover %** copied to sale lines by the server on save: sale order insert (always overwrites) `HS:1444-1453`, MPM sale order insert (always) `HS:1602-1611`; sale order update `HS:1464-1474`, MPM SO update `HS:1663-1673`, InsertBranchItemSale `HS:3290-3300`, UpdateBranchItemSale `HS:3409-3419`, InsertInstallmentSale_MPM `HS:3824-3834`, Update `HS:3927-3937`, InsertBranchItemCashSale `HS:4230-4240`, Update `HS:4377-4387` — all these fill only lines whose Part2 is null/0. New lines arrive with 0: sale popups set `bmTurnoverPercentage_Part2 = 0` for a newly picked item (`FE views/transactions/item-sale/branch-item-sale/br-cash-sale/br-cash-sale-popup/br-cash-sale-popup.component.ts:2408`; existing lines keep theirs `:2351`), so the server fills the branch's **current** %. The ItemRepo value (`ItemRepo.cs:1370,1576`) is not used by the sale screens. Sale returns: no server copy (`HS:4820-4835`, InsertBranchItemSaleReturn/UpdateBranchItemSaleReturn contain no `BMTurnoverPercentage_Part2 = _branchDetails`); return lines from an invoice copy the invoice's Part1/Part2 (`FE .../branch-item-sale-return/br-sale-return-popup/br-sale-return-popup.component.ts:1733` patchValuesFromInvoiceNumber, `:1867-1868`), a hand-entered line gets Part2 = 0 (`:2684-2685` in patchCodeValues `:2571`). [corrected after review]
46. Formula: BM Turnover = SalemanRate × Qty (SRN negative) × (Part1 × Part2) / 100. — `TR:9071-9075` (BranchWiseBMTurnover), `TR:9123-9127`, `TR:9175-9179`, `TR:9230-9236` (SaleWise), `TR:7440-7444` (branch-wise JV BMTurnOverCommissionAmt).
47. BM T/O Comparison reports use these. — FE `FE views/reports/employee-reports/bm-turnover-comparison-report/bm-turnover-comparison-report.component.ts` and `.../bm-turnover-ho-comparison-report/...component.ts` call getBranchWiseBMTurnover / getSaleWiseBMTurnover (`FE shared/services/reports/reports.service.ts:142-180`); BE `ReportController.cs:770,878`. Menus 03-006-022 / 03-006-023.
48. Part 1 kept on item. — Transaction/Detail have BMTurnoverPercentage_Part1 (used in formula `TR:9075`); Employee Maintenance guide already states Part 1 on item (set by Turnover Sheet) — not re-traced here, see Q8.
49. Changing BM Turnover % affects new sale lines only; lines saved with a non-zero % keep it; lines saved with 0 % take the current % when that sale is edited and saved again. — claim 45 (update paths fill when Part2 null/0, `HS:3292-3299`, `:3411-3418`, `:4232-4239`, `:4379-4386`); reports read the line value `TR:9075` (`BE ERP.Repository/Model/Domain/Transaction.cs:131`). [corrected after review]
50. **In-Active branch drops out** of many reports/lists. — TR filters `x.Company.Status != NotActive` or `== Active` at e.g. `TR:2205, 4320, 4862, 6395, 7360, 7412, 8255, 9043, 9097, 9149, 9201, 9285, 9334` (≈45 hits; methods include SaleReport, SaleReturnReport, GetSaleWithMargin, GetMonthlyProfitReport, GetBranchProfitReportSummary, GetEmployeeCommissionSummaryForAutomatedJV(_BranchWise), BranchWise/CategoryWise/CompanyWise/SaleWise BMTurnover, PurchaseReport…); Transaction.Company is Branch `BE ERP.Repository/Model/Domain/Transaction.cs:24-26`; Shop balance `LedgerRepo.cs:1604`; Welfare `EmployeeRepo.cs:726`; active-only branch list `BR:121-143` (getBranchList_U) used by HR job application/posting forms and user-own privileges (`FE views/hr/transactions/job-application-form/...:1050`, `.../job-posting-form/...:908`, `FE views/user/user-ngx-table/user-own-perviligies/user-own-perviligies.component.ts:94`). Status enum Active 1 / NotActive 2 `Enum.cs:751-754`.
51. Past entries of an In-Active branch are not deleted. — Status change is only a column update `BR:245`; no cascade code.
52. Enter saves; Esc closes; Update disabled until a change; Close closes. — `POP.html:35` (keydown.enter → onSaveClick, even with no change), `POP.ts:36-40`, `POP.html:285-294` (`formChanges == false` disables), `POP.ts:90-92`.
53. Ctrl+C and right-click blocked unless both Print [3] and Excel [4] rights. — `SEP ...component.ts:27-41` (toast 'You are Not Allowed to Copy the Content!').
54. *Mandatory Fields Required!* when form invalid (Name, Description required; POS Id required). — `POP.ts:196-199`, validators `POP.ts:178-183`.
55. New branch gets next code = highest + 1, 3 digits; status Active on add. — `BR:201-222`; `POP.ts:163,189` (tempStatus default true) + `POP.ts:208-213`.
56. Prod data (context for Points to confirm): 79 branches (52 active / 27 in-active); 28 with no GroupCode; 37 with POS Id 0/null (11 of them active: 029, 031, 046, 059, 065, 067, 081, 084, 085, 089, 090 — 029 is HO, which is never uploaded anyway); 20 with empty BranchAccount (of active ones only 029 HO); 34 branches have FBRToken changes in their ChangeLogs. — br.sql, wf.sql, tok.sql outputs.
57. **Typing changes the case of FBR Token / NTN / STRN.** `POP.html:199,214,226` call `globalStoreService.onInputChange` (`FE shared/services/data-store/globally-data-storage.service.ts:689-704`) which upper-cases only `inputElement.value`. Angular Ivy registers directive host listeners (DefaultValueAccessor `(input)`) in `createDirectivesInstances` → `invokeDirectivesHostBindings` during `ɵɵelementStart` (`LC_Frontend/node_modules/@angular/core/fesm2015/core.mjs:11936-11942`), i.e. before the template `(input)` listener, so the control receives the box text *before* it is upper-cased on each keystroke → typed text is saved in capitals except the last typed character; a single paste keeps the original case. DB: 78/78 tokens contain lower-case (paste), 34 changed via this screen (tok.sql). [corrected after review]

58. Add New (Settings → Branch Maintenance) is shown with the Insert right; saving still needs Admin / Super Admin. — `FE views/utilities/maintenances/branch-maintenance/branch-maintenance.component.html:8-14` (`PermissionArray[2] == true`); `BE ERP/Controllers/Files/BranchController.cs:147-150`.
59. The menu entries for this screen are marked HEAD OFFICE (01-014-000, 01-012-020, 04-017-000; 01-011-000 has no description). — menu.sql / menu2.sql output.
60. Branch Account list is filled only if Head Office (029) is one of the user's branches. — `POP.ts:120-146` never sets `accountSearchQuery.security` (model field `FE shared/models/query-parameters.ts:13`), so `BE ERP/Controllers/Files/MasterController.cs:73-78` runs `CheckBranches("029")` (`BE ERP.Service/Services/SecurityLayer/SecurityLayerService.cs:18-37`, throws "User has no access to this branch!" → 400); subscribe has no error callback (`POP.ts:139-146`) → list stays empty.
61. Search covers hidden values (FBR Token, NTN, STRN). — `SEP ...component.ts:101-113` (all keys of row 0 except the last); row JSON order = BranchVM `BE ERP.Common/ViewModel/Branch/BranchVM.cs:5-23` (last key `users` dropped; fbrToken/ntn/strn included).
62. Sorting on column headings; empty value / 0 shows "—"; Zone column = zone name; A/C Code = account code. — `SEP ...component.html:69-98` (`pSortableColumn`), `:118-149` (`*ngIf="product.x"` else "—"; 0 is falsy for posId and bmTurnoverPercentage_Part2); zone name `BR:70` (`Zone = x.Zone.Description`); A/C Code `:123-126` (`branchAccount`).
63. Change history shows internal setting names. — `BR:234-245` (names passed as "Abbreviation", "ZoneCode", "POSId", "GroupCode", "BranchAccount", "FBRToken", "NTN", "STRN", "BMTurnoverPercentage_Part2", "Status").
64. Character counters n/40, n/40, n/10. — `POP.html:42-45`, `:71-74`, `:101-104`.
65. Saved zone shows blank for non-Admin (no options loaded). — claim 18; `POP.html:125-135` (options only from `allZonesList`).
66. Branch Account option text is the account name only. — `POP.html:162-165` (`account.accountDescription`).
67. FBR is not sent from Installment Sale (I-) and Installment Sale (I-) (MPM). — those screens save SubType NIS: `BE ERP/Controllers/Transactions/Branch/BranchItemSaleController.cs:488,581`, `BE ERP/Controllers/Transactions/Branch/BranchInstallmentSaleMPMController.cs:316,387`; upload skipped for NIS `HR:6727`; menu 02-021-008 "Installment Sale (I-)", 02-021-010 "Installment Sale (I-) (MPM)" (a1_verify.sql).
68. Only a newly saved invoice is sent; an edit does not re-send. — callers of `UploadInvoiceToFBR(` are only `HR:5076` (failed-invoice job), `HR:5117` (Resend) and `HR:6731` (inside `Insert`, `HR:5807`).
69. POS ID / NTN / STRN print only for branches in the user's own list. — `br-cash-sale-popup.component.ts:3066-3074` (null if not found), `:3268-3290` (`branchDetails?.` guards); list = Super Admin all (`AccountService.cs:123-125` → `UserRepo.cs:602-609`), others assigned only (`UserRepo.cs:553-561`).
70. Salesman is filled only if he is an Active employee of the current branch. — `BlackListRepo.cs:160-170`.
71. Branches with no Group Code are treated as one group. — `BlackListRepo.cs:118-131` (`x.GroupCode == _branchGroup`, captured local → SQL parameter); no `UseRelationalNulls` in BE (grep, 0 hits) → EF Core 9 default C# null semantics match NULL with NULL. Framework behaviour, not app code. DB: 28 NULL, 0 empty (a1_verify.sql).
72. A Group Code typed then deleted is saved as '' (not NULL). — `POP.html:241` patches `value.toUpperCase()`.
73. Customer history is updated on every newly saved sale invoice (INV) with a mobile number; one row per mobile per branch, overwritten with the latest. — `HR:6648-6664` (inside `Insert`; `Type == INV && MobileNumber not empty`), `HR:9144-9171` (lookup by MobileNumber + BranchCode).
74. Shop Vs HO Balance Report fails if two active branches share a Branch Account or two have none. — `BE ERP.Repository/Repository/Ledger/LedgerRepo.cs:1603-1611` (`ToDictionaryAsync(x => x.AccountCode + "")`; duplicate key throws; null + "" = "").
75. Item Receive Auto remark contains "REC AT HO, FROM {abbr} ISS# …" (it starts with the order number). — `HR:1612`.
76. Enter saves even when Update is greyed out, also on the Zone box (open or closed) and on the **closed** Branch Account box; with nothing changed it still shows success. Enter typed in the **open** Branch Account list's search box does NOT save. — `POP.html:35` (form keydown.enter → `onSaveClick`, no `formChanges` check in `POP.ts:195-253`); MatSelect only calls preventDefault on Enter (`LC_Frontend/node_modules/@angular/material/fesm2015/select.mjs:541-582`), so on the select trigger (inside the form) the event still reaches the form; no change → no DB update, `SaveChangesAsync` 0, controller Ok (`BR:251-264`, `BranchController.cs:119-128`) → success toast `POP.ts:221`. EXCEPTION: when the Branch Account list is open, ngx-mat-select-search moves focus to its search input inside the panel (`LC_Frontend/node_modules/ngx-mat-select-search/fesm2015/*.mjs:442` `setTimeout(() => this._focus())`, `:505-514` `searchSelectInput.nativeElement.focus()`); the panel lives in the CDK overlay outside the form element, so the keydown never bubbles to the form's `(keydown.enter)`. The Zone select has no search box (`POP.html:125-135`), so its focus stays on the trigger. [corrected after checker round 1]
77. Esc closes without asking; the ✕ button closes (tooltip "Close (Esc Key)"). — `POP.ts:36-40`; `POP.html:27-29`.
78. Ctrl+C blocked document-wide (also in the open form); right-click only on the list. — `SEP ...component.ts:27-33` (`document:keydown`), `:35-41` (`contextmenu` on the component host; the dialog renders in the overlay, outside the host).
79. Clicking outside the form does not close it. — `SEP ...component.ts:191` (`disableClose = true`).
80. Inline messages *Branch Name is required*, *Maximum length (40 characters) exceeded* (Name), *Description is required*, *Maximum length (40 characters) exceeded* (Description), *Maximum length (10 characters) exceeded* (Abbreviation), *POS Id is required*. — `POP.html:58`, `:62`, `:87`, `:91`, `:117`, `:189`.
81. Non-Admin pressing Update sees nothing; the form stays open. — 403 with empty body (`BranchController.cs:102`; JwtBearer without a forbid handler `BE ERP/Program.cs:430-452`); Angular turns the empty body into null (`LC_Frontend/node_modules/@angular/common/fesm2015/http.mjs:1797-1806`); interceptor handles only 401 (`FE shared/interceptors/token.interceptor.ts:62-76`); `POP.ts:224-232` reads `error.error.message` on null → TypeError before `Swal.fire`.
82. Part 1 is set by the Turnover Sheet. — `BE ERP.Repository/Repository/PriceChange/PriceChangeRepo.cs:661-672` (`UpdateTurnover_PriceList` writes `Item.BMTurnoverPercentage_Part1`), called at `:212`, `:3686`, `:4103` (call sites from review; `:661-672` re-read by me).
83. Sale returns: lines built from the invoice carry the invoice %; hand-entered lines carry 0 and take nothing off. — claim 45 (return part); formula subtracts SRN `TR:9071-9075`.
84. Br. T/O % column of BM T/O HO Comparison Report = the branch's current %. — `TR:9056` (GroupBy `bmTurnoverPart2 = v.Company.BMTurnoverPercentage_Part2`), `TR:9069` (`Margin2 = g.Key.bmTurnoverPart2`); FE `FE views/reports/employee-reports/bm-turnover-ho-comparison-report/bm-turnover-ho-comparison-report.component.ts:237` (`margin2` header 'Br. T/O %').
85. New branch code = highest existing code + 1, three digits (gaps not reused). — `BR:201-216` (MaxAsync on Code, PadLeft 3).
86. Menu 01-012-020 opens "page not found". — level-3 link `FE shared/components/sidenav/sidenav.template.html:79` → `/files/basic-maintenance/files/branch-mnt-user`; route `files/basic-maintenance` → FilesModule (`FE app.routing.ts:62-66`), whose routes have `branch-mnt-user` only (`FE views/files/files-routing.ts:214-218`) → `'**'` → `auth/404` (`FE app.routing.ts:214-217`).
87. Welfare Sheet throws if an active non-HO branch with welfare employees has a NULL Branch Account. — `BE ERP.Repository/Repository/Employee/EmployeeRepo.cs:703-745` (rows loaded with `ToListAsync`, then in-memory `Select` calls `x.Branch.BranchAccount.Replace` at `:738`).
88. Emp Comm HO Auto JV fails if a listed branch has no account. — claim 40 (`.Split` on null).
89. *Access Denied* also when the screen is opened without `?m=` (not from the menu). — `SEP ...component.ts:143-148`.
90. "Sign out and sign in again" refreshes the branch details. — APP_USER (with branches) is written at sign-in `FE shared/services/auth/jwt-auth.service.ts:261,317,654`; the only `setUser` callers (`FE views/user/user-ngx-table/user-profile/user-profile.component.ts:115-116,200-201`) re-save the same stored user object (`:38` `this.jwtService.getUser()`), so branches are not refreshed there; `checkTokenIsValid` does not reset the user (`jwt-auth.service.ts:400-410`).
91. The commission JV's BM turnover figure uses the same formula. — `TR:7440-7444` (GetEmployeeCommissionSummaryForAutomatedJV_BranchWise), loaded by the Emp Comm HO Auto JV screen (`employee-commission-ho-auto-jv.component.ts:1430`).
92. The mobile-number look-up runs only on a new entry, not when editing a saved one. — `FE views/transactions/item-sale/branch-item-sale/br-cash-sale/br-cash-sale-popup/br-cash-sale-popup.component.ts:1436-1438` (`if (this.transactionService.FORM_TYPE == 'EDIT') return;` at the top of `checkMobileNumberAvailability`); my grep: all 17 caller files have `FORM_TYPE == 'EDIT'` within 25 lines above their `checkMobileFromDirectoryBranchWise(` call (17 of 17).
93. A stored CNIC or NTN that starts with "-" is not filled (returned null). — `BE ERP.Repository/Repository/BlackList/BlackListRepo.cs:173-177` (`StartsWith("-") ? null : …`; same for STN at `:179-180`).
94. After the POS Id and token checks, an invoice is sent to FBR only if at least one of its items has Tax = Yes; otherwise it is marked "NS" (*Not Send*). — `HR:5186-5189` (`if (!CheckItemCodeLength(...)) return ERROR.ERR_NOT_SEND`); `HR:524-531` (`CheckItemCodeLength` returns true only if some item's `TaxStatus.Trim() == "Y"`; the item-code-length loop after `return false` is unreachable); `Enum.cs:59` (`ERR_NOT_SEND = "NS"`); FBR Sale Report option `daily-fbr-sale-report.component.html:120` (`value="NS">Not Send`); item field label "Tax" with Yes = "Y" / No = "N" `FE views/files/item-maintenance/add-edit-item-popup/add-edit-item-popup.component.html:225-230`; menu 01-005-000 "Item Maintenance" (a1_r2.sql). Check order POS Id → token → Tax: `HR:5176-5189`.
95. The FBR Sale Report "Not Send" filter also lists invoices never sent at all (UniqueCode null; an empty UniqueCode is listed under Failed, HR:4993), so the FAQ only says "check … Tax = Yes", not that Not Send always means no taxed item. — `HR:4995` (`Status == NS → UniqueCode == null || UniqueCode == "NS"`).
96. The Change History Info. button needs saved change logs; 37 of 79 branches have none. — `SEP ...component.html:166` (`product.changeLogs?.length > 0`); a1_r2.sql (no_history 37, total 79).
97. The history button's tooltip is "Change History Info." — `SEP ...component.html:165` (`matTooltip="Change History Info."`).
98. The Name / Description / Abbreviation boxes cannot exceed 40 / 40 / 10 characters (`maxlength` attribute), so the *Maximum length …* inline messages cannot appear by typing; they were removed from §7. — `POP.html:49` (`maxlength="40"`), `:78` (`maxlength="40"`), `:108` (`maxlength="10"`).
99. The "—" for empty values appears only in Abbre, A/C Code, Zone, POS Id, Group Code and BM T/O % (and for a POS Id / BM T/O % of 0); not in Code, Name, Description, Status. — `SEP ...component.html:118-149` (the `mgr-empty` "—" spans) vs `:106-116`, `:151-158` (no dash).
100. Only Code … Status headings sort (Sr# and Action do not). — `SEP ...component.html:68` (Sr# no `pSortableColumn`), `:69-98` (10 `pSortableColumn`, my grep count 10), `:99` (Action none).
101. The count at the bottom is the number of rows currently shown (after chip and search filters). — `SEP ...component.html:199` (`TableCount`); `SEP ...component.ts:116-117` (`TableCount = TableData.length` after filters).
102. The customer history row is overwritten by the last saved invoice (one row per mobile number and branch), not by the latest-dated one. — `HR:9146-9160` (find by MobileNumber + BranchCode, then overwrite fields, including Date).
103. Page text of the not-found page is "Page Not Found!". — `FE views/sessions/not-found/not-found.component.html:7`.
104. Menu names verified (all Status 1): Item Maintenance 01-005-000, BM T/O Comparison Report 03-006-023, BM T/O HO Comparison Report 03-006-022, Sale Return Status 02-020-005, Item Receive Auto 02-020-003, Sale Status 02-020-004, Welfare Sheet 02-010-002, Shop Vs HO Balance Report 03-005-005, FBR Sale Report 03-003-024, Turnover Sheet 02-023-004, Zone Maintenance 04-002-000 (a1_r2.sql); A/C Maintenance 01-004-000, Emp Comm HO Auto JV 02-015-002, Installment Sale (I-) 02-021-008, Installment Sale (I-) (MPM) 02-021-010 (a1_verify.sql); Settings 04-004-000 (menu2.sql).
105. The JV errors (Invalid A/C Code message and the null-account system error) happen only when the BM, SM or Fix part total is not 0 (`HS:636` BM `bMTurnOverCommissionJVR.Total`, `:683` SM `turnOverCommissionJVR.Total`, `:730` Fix `fixCommissionJVR.Total`); the Cash HO loop at `HS:774` is gated by `fixCommissionJVR.Total`, not by its own total (re-read by me). [corrected by checker round 2]
106. Sale-order popups do not print POS ID / NTN / STRN; sale-return popups have no mobile look-up. — the 15 print files (claim 32) contain no sale-order popup; the 17 look-up callers (claim 35) contain no sale-return popup (my grep lists).
107. §1 names the Head Office screens instead of "godown screens" (the word "godown" is not a screen name). — screens from claim 37; names from claim 104.
108. §4 search wording "the values of each row" (not "every value"): the last key of the row is dropped and the change-log array is matched as text "[object Object]". — `SEP ...component.ts:103-104`, `:108` (`toString()`).
109. §5 zone wording "the zone filter in sale reports" (not "the sale reports"): the zone filter exists in many but not proven in all sale reports. — claim 42 (`TR:583-600`, ~67 refs).
110. The *Not Send* filter also lists invoices the software never tried to send: the upload in `Insert` is skipped for Head Office (029) and for SubType NIS (Installment Sale (I-) / (I-) (MPM)) (`HR:6724-6728`), so no FBR result is written for them and they keep the UniqueCode they were saved with (normally null), and the NS filter includes null (`HR:4995`). NIS SubType set by `BranchItemSaleController.cs:488,581` and `BranchInstallmentSaleMPMController.cs:316,387` (claim 67). DB (a1_r3.sql, branch INV/SRN excluding 029): NIS 4,491 null of 4,494; non-NIS 227,125 null of 895,587 (mostly before April 2025, but some recent ones too — c3_r3b.sql; the FAQ therefore says only that the filter *also* lists never-tried invoices). Supports the §9 FAQ wording and the §10 Item Maintenance line (Tax is one condition among FBR on/off, POS Id, token, Head Office, NIS — claims 28-30, 67, 94).

## Field trace table

| UI label | Form control | Request property (JSON → C#) | Entity column | Readers found (path:line) | What it drives |
|---|---|---|---|---|---|
| Name | `name` | `name` → `Branch.Name` | Branches.Name (40) | Insert `BR:219`; NOT in UpdateBranch `BR:233-245`. Read as branch name in ~127 BE places (grep `Branch\.Name|Company\.Name`) | Branch name everywhere; cannot be changed on edit |
| Description | `description` | `description` → `Description` | Branches.Description (40) | `BR:235`; account look-up projection `BE ERP.Repository/QueryableExtension/Extension.cs:609,633` (Branch = m.Branch.Description) | Shown in list; label in account look-ups that request it |
| Abbreviation | `abbreviation` | `abbreviation` → `Abbreviation` | Branches.Abbreviation (10) | `BR:234`; `HR:911,1080,1310,1612,4258,4478,4782,4833,5011`; `LedgerRepo.cs:1396,1634,2592`; `TR:1709,3218,6020,9297,9771-9861`; login list `UserRepo.cs:559,606` | Short branch name in reports; HO receive-auto remark |
| Branch Zone | `zoneCode` | `zoneCode` → `ZoneCode` | Branches.ZoneCode (2, FK Zones) | `BR:236`; `BR:38-56`; `TR:583-600` + ~43 TR refs; `EmployeeRepo.cs:178,223`; `ItemRepo.cs:1878`; `UserRepo.cs:559,606`; `BE ERP.Service/Services/SecurityLayer/SecurityLayerService.cs:111` (zones) | Zone filters in reports, dashboard zone→branch picker |
| Branch Account in Head Office | `branchAccount` | `branchAccount` → `BranchAccount` | Branches.BranchAccount | `BR:239`; `HR:1474,1604,1700,1763,1913`; `LedgerRepo.cs:1608`; `EmployeeRepo.cs:738`; `TR:6423,7371,9643,9696,9765,9853`; `HS:640-795` | HO godown screens' Branch A/C; Shop Vs HO balance; welfare account; branch-wise commission JV accounts |
| POS Id | `posId` | `posId` → `POSId` (int?) | Branches.POSId | `BR:237`; `HR:5170-5179,5194`; login list `UserRepo.cs:559,606`, `AccountService.cs:751`; FE invoice prints (claim 32); FE `views/reports/list/branch-list/branch-list.component.ts:94-95` (Branch List report columns POS ID and POS Code both = posId) | FBR upload (required), printed on invoice |
| FBR Token (typing upper-cases all but the last character, claim 57) | `fbrToken` | `fbrToken` → `FBRToken` | Branches.FBRToken | `BR:240`; `HR:5173,5181,5312` | FBR upload Bearer token (required) |
| NTN | `ntn` | `ntn` → `NTN` | Branches.NTN | `BR:241`; `UserRepo.cs:559,606`; `AccountService.cs:751`; FE invoice prints (claim 32). grep `\bNTN\b` other hits are Header/Quotation/Customer NTN, not Branch | Printed on branch invoices only |
| STRN | `strn` | `strn` → `STRN` | Branches.STRN | `BR:242`; same as NTN; grep `\bSTRN\b` BE → no other reader | Printed on branch invoices only |
| Group Code (cleared box saves '' not NULL, claim 72) | `groupCode` | `groupCode` → `GroupCode` | Branches.GroupCode | `BR:238`; `BlackListRepo.cs:118-131`. Other `GroupCode` hits are Customer.GroupCode (customer groups), not Branch | Mobile-number customer look-up shared across same-group branches |
| BM Turnover % | `bmTurnoverPercentage_Part2` | same → `BMTurnoverPercentage_Part2` (double?) | Branches.BMTurnoverPercentage_Part2 | `BR:244`; `HS:1450,1472,1608,1671,3298,3417,3832,3935,4238,4385`; `ItemRepo.cs:1370,1576`; `TR:9056` (Margin2 display) | Copied onto sale lines → BM turnover reports and BM TURNOVER COM JV |
| Status (switch) | `tempStatus` → `status` | `status` → `Status` | Branches.Status | `BR:245`; claim 50 list | In-Active branch excluded from many reports/lists |
| (hidden) | `changeLogs` | `changeLogs` | Branches.ChangeLogs (json) | `BR:250-258` (server appends; client value not used — UpdateBranch never copies branch.ChangeLogs) | Change History |
| (hidden) | `code` | `code` | Branches.Code (PK) | `BR:233` (lookup key); insert overwrites `BR:216` | — |

## Questions for Agent 2

(All 12 answered in review.md; my decisions are in "Changes from review" at the end.)

Q1. Non-admin save: `updateBranch` returns 403 for roles other than Admin/Super Admin. The FE error handler does `Swal.fire({ text: error.error.message })` (`POP.ts:224-232`). With a 403 empty body, is `error.error` null so this throws a TypeError and nothing is shown? I wrote "Update does not save, with no success message" to stay safe — please confirm what the user actually sees and whether the token interceptor (`FE shared/interceptors/token.interceptor.ts:62-73`, only handles 401) changes anything.
Q2. Branches with **empty Group Code**: `BlackListRepo.cs:118-131` compares `x.GroupCode == _branchGroup` with `_branchGroup` = null. No `UseRelationalNulls` anywhere in BE (grep run). Under EF Core's default C# null semantics this becomes `GroupCode IS NULL`, so all 28 no-group branches would share each other's mobile directory. Please confirm the EF version/behaviour (I only put this in Points to confirm, not as fact).
Q3. Printed-invoice NTN/STRN/POS Id come from `USER.branches` (sign-in). Is there any other path that refreshes `USER.branches` during a session (e.g. a token re-validate, a SignalR push, a "refresh profile")? I found only `jwt-auth.service.ts:261` and `:317`; `checkTokenIsValid` (`:400-410`) does not reset the user. If there is none, the "sign out and sign in again" advice stands.
Q4. (Resolved by me: Bearer header is `HR:5312`.) Please only confirm `FBR_URL.Cloud_URL` is the live path (local URL call is commented out, `HR:5303-5305`).
Q5. (Resolved by me: `BlackListRepo.cs:184` builds date + branch name in the branch-wise method.) Please confirm the CustomerMobileDirectories rows are written by every branch sale save (so the shared history is complete) — I did not trace the writer.
Q6. FBR Token / NTN / STRN boxes use `globalStoreService.onInputChange($event)` which uppercases only the visible input text. I concluded the form control keeps the typed case (DB tokens with lower case that were changed via this screen support it). Please confirm the listener order (DefaultValueAccessor vs template `(input)`) so that the saved value is never uppercased.
Q7. Sidebar link for 01-012-020 (level 3 under Basic Maintenance, parent state `files/basic-maintenance`, child state `files/branch-mnt-user`): `sidenav.template.html:79` would build `/files/basic-maintenance/files/branch-mnt-user`. Does the menu API rewrite level-2 states, or is that link broken? (Other level-3 rows like `/type-maintenance` would give a double slash too, so I suspect the API reshapes it.) Only matters for the "also on the menu" note.
Q8. Part 1 of BM turnover: I relied on the Employee Maintenance guide for "Part 1 kept on the item". Please confirm where `BMTurnoverPercentage_Part1` is set on the item (Turnover Sheet?) and that the sale line copies it.
Q9. Welfare Sheet with an active branch whose BranchAccount is null: `EmployeeRepo.cs:738` calls `x.Branch.BranchAccount.Replace(...)` in memory after `ToListAsync` — would throw NullReferenceException. Today only HO (029, handled by the ternary) has an empty account among active branches (wf.sql). Please confirm this runs in memory (my reading of `:700-738`) so the Point to confirm is accurate.
Q10. The FBR retry job `Send All Failed Invoices Again To FBR` (hourly, `BE ERP/Controllers/Utilities/MigrationController.cs:566-578`, retries invoices created ≥ 29 May 2025 with RetryCount ≤ 5, `HR:5064-5070`) is registered only when that endpoint is called. I left it out of the guide. Can you tell from Hangfire config/startup whether it is registered permanently? If yes, the guide could add "failed invoices are retried automatically every hour".
Q11. Does `InsertBranchItemSale` (`HS:3219`) cover the credit / credit-card / installment branch sale screens, and is there an equivalent BM Turnover Part2 copy for sale returns? I wrote "branch sale or sale order" only.
Q12. Search box: `applyFilters` drops the last key of the row object (`SEP ...component.ts:104`, intended for "$$index"). The row JSON ends with `users` (BranchVM `:23`) so all visible fields are searched, and hidden ones (fbrToken, ntn, strn) too. Please confirm that searching for part of an FBR token would match a row — if so, worth a Point to confirm.

## Points that need the owner

- Is the branch **Name** meant to be locked after creation? Today the box is editable but the edit is silently dropped with a success message.
- Should branches with **no Group Code** share customer history with each other (see Q2)?
- 10 active non-HO branches have **POS Id 0/empty** — are they intentionally outside FBR, or is setup missing?
- Should **Branch Account** be required, and limited to 13-50-5xx (the range the Shop Vs HO Balance Report reads)?
- **FBR Token** visibility: the list API returns every branch's token to any signed-in user who opens the screen, and tokens are kept in change history. Acceptable?
- Should the **Edit** button be hidden from non-Admin users who have the Edit right (save is refused for them)?
- Four menu entries open this screen (01-011-000, 01-014-000, 01-012-020, 04-017-000) plus Settings → Branch Maintenance (04-004-003) with Add New. Which ones should stay?
- Business meaning of **Group Code** values (e.g. LC = 14 branches, ABABD = 10): are these "same owner / same shop group"? The guide only says branches with the same code share customer history.

## Changes from review

Every review item below was re-checked by me in the cited code before deciding.

### A. Question answers
- Q1 (non-Admin sees nothing) — ACCEPTED. Re-checked `http.mjs:1797-1806`, `token.interceptor.ts:62-76`, `POP.ts:224-232`, `Program.cs:430-452`. → claim 81, §7 last row.
- Q2 (empty Group Code = one group) — ACCEPTED, stated as framework behaviour in claim 71; DB 28 NULL / 0 empty re-run by me (a1_verify.sql). The '' vs NULL trap — ACCEPTED → claim 72, Points to confirm.
- Q3 (nothing refreshes USER.branches) — conclusion ACCEPTED; one detail REJECTED: "`setUser()` has no callers" is wrong — `user-profile.component.ts:115-116,200-201` call it, but they re-save the same stored user (`:38`), so branches are still not refreshed. → claim 90.
- Q3 extra (only the user's own branches print) — ACCEPTED → claim 69, §5.
- Q4 (Cloud URL is the live path) — ACCEPTED (`HR:5305` commented, `HR:5314`). Not user-facing.
- Q5 (CustomerMobileDirectories writer) — ACCEPTED (`HR:6648-6664`, `HR:9144-9150`) → claim 73.
- Q6 (typing upper-cases the token except the last character) — ACCEPTED; re-checked the Ivy order (`core.mjs:11936-11942`, `ɵɵelementStart` → `createDirectivesInstances`). → claim 57, §3, §5, §9, Points to confirm.
- Q7 (01-012-020 → 404) — ACCEPTED (`app.routing.ts:62-66,214-217`, `files-routing.ts:214-218`) → claim 86, Points to confirm.
- Q8 (Part 1 set by the Turnover Sheet) — ACCEPTED (`PriceChangeRepo.cs:661-672`) → claim 82. The COMMAND-sheet rewrite of Part 1 on saved lines is not added: it belongs to the Turnover Sheet guide.
- Q9 (Welfare Sheet null crash) — ACCEPTED (`EmployeeRepo.cs:725-745`) → claim 87, Points to confirm.
- Q10 (FBR retry job not registered) — ACCEPTED; my own query of `"Hangfire"."set"` key `recurring-jobs` lists 4 jobs and no FBR job (a1_verify.sql). The guide still says nothing about automatic retry.
- Q11 (screens covered; no Part 2 copy for returns) — ACCEPTED (`HS:4820-4835`; `br-sale-return-popup.component.ts:1733,1867-1868,2571,2684-2685`) → claims 45, 83, §8.
- Q12 (search matches hidden values) — ACCEPTED → claim 61, §4.

### B. Partly-wrong claims
- 40 — ACCEPTED (`HS:736`, `:780` use `Length == 0`; `:640`, `:687` use `Length < 3`). Claim and §7 row rewritten.
- 45 — ACCEPTED (`br-cash-sale-popup.component.ts:2408` sets Part2 = 0 on a new line). Claim rewritten; my "line already carries the branch value from the item list" removed.
- 49 — ACCEPTED (`HS:3292-3299` etc.). Claim and §8 rewritten.
- 57 — ACCEPTED (see Q6).
- Notes on verified claims: 2 (Add New also needs Admin) ACCEPTED → claim 58; 8 sorting ACCEPTED → 62; 11 internal names ACCEPTED → 63; 18 blank zone ACCEPTED → 65; 19 Head Office access ACCEPTED → 60; 22 '' ACCEPTED → 72; 29 NIS screen names and no re-send on edit ACCEPTED → 67, 68; 30 "NS" on item code length — not added (not caused by this screen); 34 own branches ACCEPTED → 69; 35 caller count 17 ACCEPTED (corrected in claim 35), salesman Active rule ACCEPTED → 70, CNIC/NTN starting "-" not filled — not added (sale-screen detail); 38 duplicate key ACCEPTED → 74; 42 non-Super-Admin picker — not added (report-filter detail); 44 "contains" ACCEPTED → 75; 47 Br. T/O % ACCEPTED → 84; 52 Enter on dropdown ACCEPTED → 76; 53 document-wide ACCEPTED → 78; 55 "highest + 1" ACCEPTED → 85.

### C. Proposed text replacements
- C1, C2, C3 (name "A/C Maintenance" verified: menu 01-004-000, a1_verify.sql), C4–C13 — ACCEPTED.
- C14–C17, C18 (screen name "Emp Comm HO Auto JV" verified: menu 02-015-002 and the FE call chain `employee-commission-ho-auto-jv.component.ts:1492` → `accounts.service.ts:81-83`), C19, C20 — ACCEPTED.
- C21, C22, C23 — ACCEPTED (plus "clicking outside does not close", claim 79).
- C24–C27 — ACCEPTED.
- C28, C29 (reworded to "On a sale order, every line takes the branch's % when the order is first saved"), C30, C31 — ACCEPTED.
- C32 "(closing the browser is not enough)" — REJECTED. The sign-in token is kept in sessionStorage (`jwt-auth.service.ts:652` `this.sS.setItem(this.JWT_TOKEN, …)`; `FE shared/services/session-store.service.ts:8` `window.sessionStorage`), so once every window is closed the user has to sign in again, and that reloads the branch list. The guide keeps only "Sign out and sign in again".
- C33, C34 — ACCEPTED. C35 — ACCEPTED: "A/C Maintenance", Emp Comm HO Auto JV added, "User privileges" dropped (I only proved that master-user-privileges lists all branches, `master-user-privileges.component.ts:230-234`, not how branches are assigned).
- C36–C40 — ACCEPTED (Points to confirm).

### D. Missed behaviour
- Sorting, "—" display, zone name — ACCEPTED (§4).
- Character counters — ACCEPTED (§5). Inline messages — ACCEPTED (§7). ✕ button, Esc, clicking outside — ACCEPTED (§6).
- Enter on a dropdown / Enter with no change — ACCEPTED (§6).
- Branch Account needs Head Office access — ACCEPTED (§3, §5).
- Non-Admin blank zone/account — ACCEPTED (§5, Points to confirm).
- FBR Token / NTN / STRN case — ACCEPTED.
- Br. T/O % column, Shop Vs HO duplicate key — ACCEPTED.
- Skipped as internal or not needed by users: row tooltips, "No More Data...", loading/empty texts, chips disabled while loading, list load-error toast, list reload after save, `onSearchClick` before the redirect, footer hint, select-all on focus, POS Id decimal 400 (not traced), status-switch hint texts, NULL-abbreviation remark crash (0 rows today), two inline messages that can never appear.

### MOVED TO OWNER
- None of the review items needed only the owner; the existing owner points stay, and the Q6 / Q7 / Q9 / duplicate-account findings were added to them.

### Totals
- Q answers: 14 accepted (Q3 conclusion accepted, one detail rejected).
- Partly-wrong claims: 4 of 4 accepted.
- Notes on verified claims: 16 accepted, 3 true but not added (30, 35 CNIC rule, 42).
- Section C: 39 accepted, 1 rejected (C32).
- Section D: 9 accepted, 13 skipped as internal / not user-facing.
- Overall: ACCEPTED 82, REJECTED 2, MOVED TO OWNER 0, true-but-not-added 16.

## Changes from checker round 1

Each fix was re-checked by me in the code or the Menu table before applying (claims 76, 92-109). EN and UR edited together.

Checker findings (15):
- Claim 76 (Enter in the open Branch Account search box does not save) — APPLIED. Verified `ngx-mat-select-search` `_focus()` (`fesm2015 *.mjs:442,505-514`); claim 76 rewritten; §6 Enter row EN/UR (fix list 15/16).
- U1 "every day" — APPLIED (fix 1/2).
- U2 "marked for Head Office" — APPLIED, sentence deleted (fix 3/4); 01-011-000 has an empty Description (menu.sql).
- U3 dash rule — APPLIED (fix 5/6), claim 99.
- U4 Change History condition — APPLIED (fix 7/8), claim 96.
- U5 look-up on new entries only + "-" values — APPLIED (fix 11/12), claims 92, 93.
- U6 "last saved invoice" — APPLIED (fix 13/14), claim 102.
- U7 Enter on the Branch Account list — APPLIED (fix 15/16), claim 76.
- U8 max-length messages unreachable — APPLIED, row deleted (fix 17/18), claim 98.
- U9 related-screens line — APPLIED, split into two lines (fix 22/23), claim 106.
- U10 Tax = Yes / Not Send rule — APPLIED, but placed as a third bullet after the POS Id / token bullets instead of the inline sentence of fix 9/10, because the code checks POS Id, then token, then Tax (`HR:5176-5189`); an invoice with no POS Id is marked POS Id Empty, never Not Send. Claim 94.
- S1 "Change History Info." — APPLIED (fix 7/8), claim 97.
- S2 both BM T/O report names — APPLIED (fix 20/21), claim 104.
- S3 "Page Not Found!" — APPLIED (fix 24/25), claim 103.
- P1 Urdu sale-return wording — APPLIED (fix 19), Urdu now says the amount is cut from BM Turnover.
- Notes items 26 (claim 76) and 27 a-d (claims 92-94, 96, 98) — APPLIED.

Totals: APPLIED 15, REJECTED 0. (U10 applied with a placement change, proof above.)

Extra issues I found in my own full re-read (step 4), fixed in EN and UR:
1. §1 "Head Office godown screens" — "godown" is not a screen name; replaced by the three verified screen names (claim 107).
2. §4 "every value of each row" — over-general; now "the values of each row" (claim 108).
3. §4 "Click a column heading" — Sr# and Action do not sort; now says so (claim 100).
4. §4 "The total number of rows" — it is the count of rows shown after filters (claim 101).
5. §5 "the zone filter in the sale reports" — over-general; now "in sale reports" (claim 109).
6. §7 and Points to confirm: the JV system error / failure happens only when that JV part has an amount; added (claim 105).
7. §9 FBR FAQ: added the Not Send check, worded as "check Tax = Yes" because the Not Send filter also lists never-sent invoices (claims 94, 95).
8. §10: added "Item Maintenance — the Tax setting" (claims 94, 104).

## Changes from checker round 2

Each fix re-checked by me before applying (code re-read: `HS:636,683,730,774`; `HR:4993,4995`; `HR:6724-6728`; DB a1_r3.sql).

1. EN L127 + L189 JV condition → "(when the BM turnover, SM turnover or Fix commission part of the JV has an amount)" — APPLIED (`HS:774` gated by `fixCommissionJVR.Total`).
2. UR L127 + L189 twin — APPLIED.
3. EN §9 Not Send FAQ reworded (never-tried invoices; not for Installment Sale (I-) / (MPM)) — APPLIED. Verified the NIS skip in `Insert` (`HR:6727`) and the DB count 4,491 of 4,494 NIS null (a1_r3.sql). Claim 110.
4. UR §9 twin — APPLIED.
5. EN §10 Item Maintenance line → "the Tax setting; an invoice with no item set to Tax = Yes is not sent to FBR" — APPLIED (claims 94, 110).
6. UR §10 twin — APPLIED.
7. EN L18 "Welfare Sheet" capitalised — APPLIED (menu 02-010-002, claim 104).
8. Claim 95 corrected (null only; empty → Failed, `HR:4993`) — APPLIED.
9. Claim 105 corrected (Cash HO loop gated by the Fix total) — APPLIED.

Totals: APPLIED 9, REJECTED 0. No other text changed.

## Changes from checker round 3

1. Claim 110: "so their UniqueCode stays null" and "(older invoices)" replaced with the checker's exact text — APPLIED (by the orchestrator; notes-only change, drafts untouched).
