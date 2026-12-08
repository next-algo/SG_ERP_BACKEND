# Changes — 21-control-code-maintenance

Path legend (as the check file): CL = FE views/files/basic-maintenance/control-code-maintenance/control-code-maintenance.component.(ts|html),
CP = .../add-edit-control-code-popup/add-edit-control-code-popup.component.(ts|html), CR = BE ERP.Repository/Repository/Basic/Control/ControlRepo.cs,
ACL / ACP = FE views/files/account-code-maintenance/account-code-maintenance.component.(ts|html) / add-edit-ac-popup/add-edit-ac-popup.component.(ts|html),
SVP = BE ERP.Repository/Sql/StockVsPayable.sql, LR = BE ERP.Repository/Repository/Ledger/LedgerRepo.cs, UF = FE views/user/user-ngx-table/add-edit-user-form/add-edit-user-form.component.html.
New SQL helpers written by the Writer in this folder: ctl6.sql, ctl7.sql (read-only).

Summary: 23 items — APPLIED 19, APPLIED-MODIFIED 4, REJECTED 0.

## Re-checks asked by the coordinator
- **Highest code 999 / no suggested code: CONFIRMED.** ctl6.sql (28 Nov 2026): max("Code") = '999', max as int = 999, 196 rows, 0 deleted. CR:62-81: next = (999+1) = "1000", length 4 > CONTROL_LENGTH 3 (BE ERP.Common/Enum/Enum.cs:311) → returns null (CR:74-75). ControlController.GetNextCode returns `{ result: null }` without error (ERP/Controllers/Files/Basic/ControlController.cs:85-96). CP.ts:148-158 patches code = null and sets codeAvailability = false → box empty, Save button off (CP.html:126) until a typed code passes the blur check (CP.ts:172-216).
- **Accounts with no control: CONFIRMED in substance, numbers drift.** ctl6.sql / ctl3.sql re-run: 81,572 of 149,405 non-deleted accounts have no control (Checker had 81,558 of 149,350 — live data has grown). ctl7.sql: all 81,572 are NULL, none are '' (so the `ControlCode.Contains(...)` filters in LR never match them). The guide text gives no count, only that the box "can also be left empty" (ACP.ts:176, no validator).
- **Stock Vs Payable uses the control's company: CONFIRMED.** SVP:140-153 — payable is grouped by `ctl."CompanyCode"` via Masters.ControlCode → Controls; `ctl."CompanyCode" IS NOT NULL` drops controls with no company. SVP is loaded as `SqlScripts.StockVsPayable` (ERP.Repository/Sql/SqlScripts.cs:15) and run by ItemRepo.cs:4093. Menu rows 03-003-028 and 03-007-012 "Stock Vs Payable Report" (ctl.sql re-run).

## Fix list
1. APPLIED — mcode 01-012-006. Proof: menu.sql re-run.
2. APPLIED — account can be put under one control, box may be empty. Proof: ACP.ts:176 (no validator); ACP.html:198-212 (label "Control A/C", "Clear" option at :208).
3. APPLIED — "only control used by its code". Proof: Enum.cs:342 `INSTALLMENT_CONTROL_LEDGER = "300"`; only use CustomerRepo.cs:178; grep for any control var compared to a 3-digit literal in BE + FE → none.
4. APPLIED — controls group only the control reports; company used by Stock Vs Payable. Proof: LR:327-336, 1163-1171, 1622-1665 are the only ControlCode readers in LR; whole-repo ControlCode grep (BE Repository/Service) shows no Trial Balance reader; SVP:140-153.
5. APPLIED — "New controls are added rarely". Proof: ctl5.sql re-run: 183 created 2023, 7 in 2024, 6 in 2026; 186 of 196 have a ModificationDate, so "changed rarely" was dropped.
6. APPLIED — Filters button; no Refresh; search by code, name, company. Proof: CL.html:8,14-18 (Filters), 64-68 (refresh commented out), 71 (placeholder "Search code, name, company…"); apply-filters-popup.component.html:874-883 (All / Active "1" / Non-Active "0"); CL.ts:264-286 (onSearchClick after the popup closes); CL.ts:300 sends the chosen status; CR:56-57.
   Note: the Checker's §3.1 "a chip shows the chosen status" was NOT added — the popup writes the status name to `filteredAccountStatusName` (apply-filters-popup.component.ts:723-733), while the chip on this list reads `filteredStatusName` (CL.html:20-25), so the chip does not reliably show it.
7. APPLIED — columns Name, Company; rights. Proof: CL.html:102,105,139,143,147.
8. APPLIED-MODIFIED — Checker text said "Save stays off until the code is free". The Save button does (CP.html:126), but Enter calls onSaveClick directly (CP.html:26) and onSaveClick does not look at codeAvailability (CP.ts:218-276), so a taken code still goes to the server and is refused there (CR:92-95). Text now: "the Save button stays off until the code is shown as available (pressing Enter still tries to save; a taken code is then refused)". Rest as given (CR:62-81; ctl6.sql; CP.html:29; CR:109-130).
9. APPLIED — field "Name", capitals. Proof: CP.html:54-58; CP.ts:135.
10. APPLIED — Company used by Stock Vs Payable. Proof: SVP:140-153.
11. APPLIED — new control saved Active; switch in Edit; In-Active not offered in A/C Maintenance. Proof: CP.ts:136-138 (status 1, tempStatus true), CP.ts:225-236; CP.html:98; ACL.ts:694-711 (`filterDescription = ''` → dropDownAllControlCode) → CR:23-25 (empty filter = Active only); ACP.ts:134 reads that list.
12. APPLIED — Urdu line restored (10,000 / Super Admin). Proof: CL.ts:299; CL.html:147.
13. APPLIED — Mandatory also > 40. Proof: CP.ts:134-135, 219-222. (Save button is not disabled by an invalid form here — CP.html:126 — so the toast is reachable by click too.)
14. APPLIED — "Type a different code". Proof: item 8 / CR:74-75.
15. APPLIED — *Code Already Exist!* row. Proof: CR:92-95.
16. APPLIED — User Maintenance → Privileges. Proof: um.sql; UF:426.
17. APPLIED — Q answer rewritten. Proof: ctl5.sql; ACP.html:198-212.
18. APPLIED-MODIFIED — Checker text: "It does not appear in the Control Ledger, Control Detail Ledger or Control Code Balance Report." Wrong for the Balance Report when no control is chosen: LR:1633,1650,1665 apply the control filter only `WhereIf(ControlCode != ALL)`; with "All" every account is included, control or not. The report's default control value is 'All' (globally-data-storage.service.ts:427; control--balance-report.component.ts:238,851). Text now: "...or in the Control Code Balance Report for a chosen control." Ledgers part kept: LR:336,1171 (`ControlCode.Contains(x.Master.ControlCode)` never matches NULL; ctl7.sql shows all no-control rows are NULL). Health check: ACL.html:89-93,136-142 ("No Control" row).
19. APPLIED — accounts keep their own company; only Stock Vs Payable moves. Proof: CR:121-123 (only Name, CompanyCode, Status written); Master.cs:24-27 (own CompanyCode); SVP:141,146,152.
20. APPLIED — A/C Maintenance name + Add Control Code button. Proof: rel.sql (Menu "A/C Maintenance"); ACP.html:213-216 (tooltip "Add Control Code"); ACP.ts:13,254-269 (opens AddEditControlCodePopupComponent).
21. APPLIED — "Control Detail Ledger". Proof: ctl.sql (03-002-009).
22. APPLIED — Customer Maintenance + Stock Vs Payable replace Trial Balance / Balance Sheet. Proof: CustomerRepo.cs:171-180; SVP:140-153; bs.sql (no Balance Sheet menu row).
23. APPLIED-MODIFIED — all three new points verified and added (EN + UR), with two wording changes:
    (a) 999 / IZONE AR TRADING — ctl6.sql (999 IZONE AR TRADING, company 268, 411 accounts). As given.
    (b) Delete has no in-use check — CL.ts:334-335 (status 5 sent through update), CR:109-130 (no account lookup). Count changed from "66,249" to "more than 66,000": ctl6.sql now shows 66,290.
    (c) Edit-while-filtered — CL.ts:238-242: `TableData[index] = res; Temp[index] = res;` where index is the row index in the filtered TableData (CL.html:144), but Temp is the unfiltered list (CL.ts:102-125). Wording made exact: the wrong row shows when the chip or search is changed (applyFilters rebuilds from Temp), until the list is reloaded (page reload or Filters → onSearchClick, CL.ts:283).

## Missed behaviour added (check §3)
- §3.2 list not reloaded after Add / Edit; new control at top — CL.ts:220-242 (`// this.onSearchClick()` commented; `Temp.unshift(res)`).
- §3.8 Delete no in-use check — sentence under Fields + reviewer point. CL.ts:334-335; CR:109-130.
- §3.12 Ctrl+C row — CL.ts:33-39.
- §3.1, 3.3, 3.4, 3.7, 3.9, 3.10, 3.13 covered by fix items 6, 8, 9, 11, 15, 20, 7.
- Not added: §3.5 Company search/Clear (obvious from the box), §3.6 toasts, §3.11 Company Maintenance's own Control field (belongs in that screen's doc).

## New claims
- Next code is empty today (999 used) — CR:62-81; Enum.cs:311; ctl6.sql; CP.ts:148-158.
- Save button off until code available; Enter still saves; taken code refused — CP.html:26,126; CP.ts:218-276; CR:92-95.
- Code box hidden in Edit, code unchangeable — CP.html:29; CR:121-123.
- Name capitals — CP.html:57-58.
- Company drives Stock Vs Payable payable; no-company controls left out — SVP:140-153.
- New control saved Active; switch only in Edit — CP.ts:136-138; CP.html:98.
- In-Active control not offered in A/C Maintenance — ACL.ts:698; CR:23-25.
- Filters: All / Active / Non-Active, reloads — apply-filters-popup.component.html:878-882; CL.ts:283,300; CR:56-57.
- Search by code, name, company — CL.html:71; CL.ts:109-122.
- List not reloaded after add/edit; new row at top — CL.ts:220-242.
- Delete does not check accounts — CL.ts:334-335; CR:109-130.
- Only control 300 used by code; customers put under it — Enum.cs:342; CustomerRepo.cs:178.
- Controls group accounts only in Control Ledger / Detail Ledger / Balance Report — LR:327-336,1163-1171,1622-1665.
- No-control account absent from ledgers and from Balance Report for a chosen control — LR:336,1171,1633; ctl7.sql.
- Moving a control's company: accounts keep their company; Stock Vs Payable moves — CR:121-123; Master.cs:24-27; SVP:141.
- A/C Maintenance Add Control Code opens this form — ACP.html:213-216; ACP.ts:254-269.
- Ctrl+C toast — CL.ts:33-39. Access Denied → User Maintenance → Privileges — CL.ts:152-163; UF:426.
- Edit-while-filtered wrong row — CL.ts:238-242.
