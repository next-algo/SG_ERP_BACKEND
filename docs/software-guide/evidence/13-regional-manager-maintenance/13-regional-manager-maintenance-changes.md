# Changes: 13-regional-manager-maintenance

Path keys as in the check file: FE = `D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app`, BE = `D:/ERP/STM ERP/STM_ERP_BACKEND`,
LIST / POP / REPO = Regional Manager list, popup, `RegionalManagerRepo.cs`. Prod reads re-run on 2026-11-28 with `menu2.sql`, `menu4.sql`, `menu5.sql`, `cust.sql`.

## Fix list

1. APPLIED. `screen: Regional Manager` (en + ur). Proof: menu2.sql row 01-012-011 Name `Regional Manager`, Status 1.
2. APPLIED. Route `/files/basic-maintenance/regional-manager-mainten`. Proof: Menu 01-000-000 State empty, 01-012-000 State `files/basic-maintenance`, 01-012-011 State `/regional-manager-mainten` (menu2.sql); sidenav builds `item.state + '/' + lvl2.state + '/' + lvl3.state` (FE shared/components/sidenav/sidenav.template.html:79); Angular drops the empty segment from `//`; route `files/basic-maintenance` loads FilesModule (FE app.routing.ts:62-66), child `regional-manager-mainten` (FE views/files/files-routing.ts:50-53).
3. APPLIED. `mcode: 01-012-011` (menu2.sql).
4. APPLIED. Proof: menu name (menu2.sql), page title (files-routing.ts:53); `Area.RegionalManagerCode` is `string?` (BE ERP.Repository/Model/Domain/Area.cs:15); 7 non-deleted areas without manager (cust.sql, re-run); customer `areaCode` has no validator (FE views/files/customer-maintenance/add-edit-customer-popup/add-edit-customer-popup.component.ts:431); 24,862 of 100,604 live customers without area (cust.sql, re-run).
5. APPLIED. LIST.ts:153-158 (View right), LIST.html:8 (Insert), :122 (Edit), :126 (`USER?.roleName == 'Super Admin'`).
6. APPLIED. LIST.html:8-40 (Add New, chips), :51-54 (Refresh commented out), :57 placeholder `Search code, name…`, :118-129 row buttons, :241 `Total:`. Search runs on the loaded rows (LIST.ts:98-121).
7. APPLIED. LIST.html:83-93 headings `Sr#`, `Code`, `Name`, `Status`, `Action`.
8. APPLIED. POP.ts:47 mask 3 digits; REPO:59-78 next code incl. deleted (`IgnoreQueryFilters` :62); POP.html:37 `(blur)="checkCodeAvailability"`; POP.html:29 Code box only when not Edit/View; POP.html:11-13 `Code: …` under heading.
9. APPLIED. POP.html:58 label `Regional Manager Name`; POP.html:62-63 `toUpperCase()` on input/blur; POP.ts:112 `maxLength(40)`.
10. APPLIED. POP.html:78 toggle only Edit/View; REPO:90 insert forces Active; Area popup loads managers with `filterDescription = null` (FE views/files/basic-maintenance/area-maintenance/add-edit-area-popup/add-edit-area-popup.component.ts:119) → REPO:31-33 Active only; report filters load with `'All'` (FE views/reports/installments-reports/installment-recovery-report/installment-recovery-report.component.ts:629; daily-installment-sale-report.component.ts:568).
11. APPLIED-MODIFIED. Added the success toast text *Regional Manager (code) Deleted Successfully!* to the sentence, so the doc matches the Area doc. Proof: LIST.ts:262-278 (`text: "You want to delete this Regional Manager"`, `confirmButtonText: 'Confirm'`, toast at :278); REPO:24,62 deleted codes block reuse; POP.html:107 Save disabled while `formChanges == false`; POP.html:26 Enter → `onSaveClick()`; POP.ts:30-34 Esc closes.
12. APPLIED. POP.ts:120-123 (toast only from `onSaveClick`); POP.html:107 (button disabled while invalid, so only Enter reaches it); POP.ts:112 + no `maxlength` attribute on the input (POP.html:60-65).
13. APPLIED-MODIFIED. Added that the inline note *Code already exists* also shows when the box is left with the code incomplete, and "Type all three digits" to What to do (Checker listed this under missed behaviour #7 but not in the fix). Proof: POP.ts:211,216-219 (underscore → `codeAvailability = false`); POP.html:47-49 (note shows when `!codeAvailability` and not required-error); POP.ts:233 `The Code Already Exist!!`; REPO:82-85 `Code Already Exist!`; REPO:21-26 `IgnoreQueryFilters`.
14. APPLIED. LIST.ts:146-151 (no `?m=` → *Access Denied*), :154-158 (no View right); menu5.sql has no "User Rights" row.
15. APPLIED-MODIFIED. Wording changed from "without the Print and Excel rights" to "without having both the Print and the Excel right", and added "Right-click is blocked too". Proof: LIST.ts:30 condition is `PermissionArray[3] == false || PermissionArray[4] == false` (missing either one blocks); LIST.ts:36-42 context menu blocked under the same condition.
16. APPLIED-MODIFIED. Screen name `Instal. Performance Comparison` changed to the exact menu name `Instal. Performance Comp` (menu4.sql row 03-011-010; the breadcrumb is `Installment Performance Comparison`, FE views/reports/reports-routing.ts:660-662). Sentence split so "always through the customer's area" applies to the reports only, not to Area Manager Maintenance. Proof: recovery filter installment-recovery-report.component.html:325-343 + BE ERP.Repository/Repository/Header/HeaderRepo.cs:4225; sale filter daily-installment-sale-report.component.html:155-170 + HeaderRepo.cs:950-952; summary table BE ERP.Service/Services/Report/ReportService.cs:1596-1614, called by ManagerPerformanceSummaryComponent (manager-performance-summary.component.ts:1254 → ReportController.cs:2386-2395).
17. APPLIED. Urdu Q&A on login restored (parity P1). Same facts as en lines 49-50.
18. APPLIED. LIST.ts:261-291 (no usage check before delete); BE ERP.Repository/Repository/Basic/Area/AreaRepo.cs:32 `Include(RegionalManager)` + BE ERP.Repository/DbContext.cs:896-897 filter hides status 5 → name null; area list shows `—` (area-maintenance.component.html:118-126); report filter lists come from REPO GetAll, which keeps the global filter (REPO:30).
19. APPLIED. menu2.sql 01-012-012 `Area Manager Maintenance`.
20. APPLIED-MODIFIED. Same name change as item 16: `Instal. Performance Comp` (menu4.sql 03-011-010). Installment Recovery = 03-011-004, Installment Sale Report = 03-011-001 (menu4.sql).

## New claims

- Menu name Regional Manager under Files → Basic Maintenance; page title Regional Manager Maintenance — menu2.sql; files-routing.ts:53.
- An area can be linked to one manager; optional on older records — Area.cs:15; cust.sql (7 areas).
- Customer area optional — add-edit-customer-popup.component.ts:431; cust.sql.
- View / Insert / Edit rights and Super Admin delete — LIST.ts:153-158; LIST.html:8,118,122,126.
- Search box *Search code, name…* filters the loaded list; footer total — LIST.html:57,241; LIST.ts:98-121.
- No Refresh button — LIST.html:51-54 (commented out).
- Columns Sr#, Code, Name, Status, Action — LIST.html:83-93.
- Next code counts deleted codes — REPO:61-62.
- Code checked when you leave the box — POP.html:37; POP.ts:209-253.
- Code box hidden in Edit/View, code under heading — POP.html:29, 11-13.
- Name in capitals as you type — POP.html:62-63.
- Status only when editing; new always Active — POP.html:78; REPO:90.
- In-Active manager not offered on Area Manager Maintenance, still in report filters — add-edit-area-popup.component.ts:119 + REPO:31-33; installment-recovery-report.component.ts:629; daily-installment-sale-report.component.ts:568.
- Delete confirm text, Confirm button, deleted toast — LIST.ts:262-278.
- Deleted code cannot be reused — REPO:21-26 (check ignores filter), REPO:82-85.
- Save greyed until a change; Enter saves; Esc closes — POP.html:107, 26; POP.ts:30-34.
- *Mandatory Fields Required!* only on Enter; also name > 40 — POP.ts:120-123, 112; POP.html:60-65 (no maxlength attr).
- *Code already exists* note also when code incomplete — POP.ts:211-219; POP.html:47-49.
- *Code Already Exist!* from server — REPO:84.
- *Access Denied* without View right or without `?m=` — LIST.ts:146-158.
- *You are Not Allowed to Copy the Content!* when Print or Excel right missing; right-click blocked — LIST.ts:28-42.
- Manager appears on Area Manager Maintenance; Installment Recovery and Installment Sale Report filters; Instal. Performance Comp summary, always via the customer's area — add-edit-area-popup.component.html:79-108; HeaderRepo.cs:4225, 950-952; ReportService.cs:1596-1614.
- Delete does not check areas; areas keep the code, name stops showing, manager not pickable in filters — LIST.ts:261-291; AreaRepo.cs:32; DbContext.cs:896-897; area-maintenance.component.html:118-126; REPO:30.
