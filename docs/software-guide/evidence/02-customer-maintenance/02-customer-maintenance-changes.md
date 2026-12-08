# Changes: 02-customer-maintenance (writer pass on the FIX LIST)

Path keys as in the check file (FE, BE, LIST, POP, CTRL, REPO, DOCCTRL, DOCREPO, HR, LR, RS, TC, GS, ISALE).
Live-code check: FE working tree (branch Rana_Umer) has no diff in any cited FE file, and the cited FE content is identical on
origin/master and origin/Testing (customer popup commit 94765a710 is in both). BE: CollectorRepo.cs, VerificationRepo.cs and
InstallmentDocumentRepo.cs have uncommitted diffs, but only in GetNextCode; the HEAD GetAll used here is unchanged.
Prod data re-run read-only on 6 Dec 2026 (b02-data.sql, b02-data2.sql, b02-docs.sql, b02-menu.sql, b02-menu2.sql).

Totals: APPLIED 28, APPLIED-MODIFIED 6 (items 6, 11, 14, 18, 21, 36), REJECTED 0 (items 22 and 35 are empty placeholders, not counted).

1. APPLIED. mcode 01-013-000 (EN + UR); UR route now matches EN. b02-menu.sql (01-013-000 Customer Maintenance, Status 1); files-routing.ts:165-175.
2. APPLIED. LIST.ts:128-132 (View right [0] else Access Denied); LIST.html:10 (Add New needs [2]), 188 (Edit [1]), 193 (Delete = [1] and roleName 'Super Admin').
3. APPLIED. GroupController.cs:40 (GetList only); DataController.cs:682 InsertOrUpdateGroup is an API with no FE caller (grep `InsertOrUpdateGroup` in FE src: none); prod Groups 001 A … 006 "006 DOCTOR SB." (b02-menu2.sql).
4. APPLIED. LIST.ts:341-369 (client-side over this.Temp); LIST.ts:82 rows = 100; LIST.html:132 no rows-per-page options.
5. APPLIED. REPO:88-94 (MobileNumber included); LIST.ts:609-618 (debounced as you type).
6. APPLIED-MODIFIED. Added the success toast *Customer (…) Deleted Successfully!* (missed behaviour #2) to EN + UR. Proof: LIST.ts:249-287 (window.open '_blank'), LIST.ts:577-606 (confirm text, 'Confirm', status = DELETE, toast LIST.ts:594); POP.html:589 (no Save in VIEW); REPO:262-271 (account status untouched); REPO:113-121 + 106-111 (codes read from Masters, which keep the row).
7. APPLIED. POP.ts:277-295; POP.html:26-47, 50, 449; upper-casing POP.html:93,105,118,169,181,193,326,337,348,386,434.
8. APPLIED. Headings changed in EN + UR. POP.html:54,139,203,318,396,427,460.
9. APPLIED. POP.ts:521-549 (codeAvailability true only when a code came back), POP.ts:958-961 (getNextCode on NEW when form opens); POP.html:80-82; REPO:113-149.
10. APPLIED. POP.ts:426 (noUnderscoreValidator); POP.html:160 *Invalid Mobile #*.
11. APPLIED-MODIFIED. Added **Collector Perf Summary**: it also filters on the customer's Area. Proof: collector-performance-summary.component.html:104-122 (live Area Mng control, not commented), .ts:1267 (areaManagerCode sent); ReportService.cs:1508-1511 → HeaderRepo.InstallmentRecovery_FromInstallmentTable, HR:4234 (`x.customer.AreaCode`). Installment Recovery: installment-recovery-report.component.html:352-370. Verify By Perf Summary has no Area filter (no areaManagerCode in its .ts).
12. APPLIED. POP.html:225-229, 628; POP.ts:392-395; REPO:220.
13. APPLIED. POP.html:188-197 (no own phone/mobile); POP.ts:429.
14. APPLIED-MODIFIED. Dropped "a holding record rather than a person": that is an inference from the record's name, not provable from code. The text now quotes only the name: today 013 (named "013= NEW ACCOUNTS"). Rest as proposed. Proof: POP.ts:434, 456-458; POP.ts:888-906 (filterDescription null) + CollectorRepo.cs HEAD GetAll (WhereIf null/"NULL" → Status Active); TC:312; GS:3741-3746; prod GlobalVariables TRANSACTION_CHECKS rows = 0 and Collectors 013 = "013= NEW ACCOUNTS" (b02-data.sql).
15. APPLIED. POP.ts:962-974 → EmployeeController.cs:54-71 GetEmployeeOfBranch; POP.html:270 *Clear* option; HR:4618 CareOf = customer.EmployeeCode; installment-ledger.component.html:390-397 *C/O:*.
16. APPLIED. POP.html:323-389; POP.ts:437-443.
17. APPLIED. POP.html:396-421 (*Vehicle (optional)*, *Chasis #*); POP.ts:444-446.
18. APPLIED-MODIFIED. Same change as 14 (dropped "a holding record rather than a person"; quotes name "001= NEW ACCOUNT"). Proof: POP.ts:447, 459-461; POP.ts:908-926 + VerificationRepo.cs HEAD GetAll (Active only when filter null); TC:313; GS:3753; b02-data.sql.
19. APPLIED. POP.html:296-299; POP.ts:448; TC:315; GS:3777. Re-ran whole-solution grep `smsstatus` -i (BE *.cs/*.sql/*.json, FE *.ts/*.html): only CustomerVM.cs:46, Customer.cs:64, CustomerRepo.cs:238, the customer form and the Global Settings default.
20. APPLIED. POP.html:309 (`code | name`); POP.ts:449, 465-467, 928-944; TC:314; GS:3765; HR:1060, 4237, 4758, 4831; LR:2629; RS:1508-1511, 1612-1615; filter controls confirmed live in installment-recovery-report.html:218, collector-collection-report.html:116, collector-performance-summary.html:215, verify-by-performance-summary.html:186, customer-search.component.html:225, customer-search-popup.component.html:162 (opened from add-edit-cash-receipt-voucher-popup.component.ts:625); installment-console.component.html:137-154 commented out.
21. APPLIED-MODIFIED. "Only when editing" replaced by "Shown only for an existing customer, and saved only from Edit": the toggle renders for VIEW too (`*ngIf="!isNewMode"`), but VIEW has no Save and onSaveClick returns in VIEW. Proof: POP.html:576-577, 589; POP.ts:303, 592-595, 603-614; REPO:262-271.
22. (placeholder, nothing to do)
23. APPLIED. HR:4233-4237 and LR:2627-2629 filter on `customer.*` current values; whole-BE grep for `CollectorCode` outside Customer/queryParameters finds no stored copy on headers or ledgers, and no *.sql file references CollectorCode / VerificationCode / AreaCode; old values only in change log REPO:213,222,237,239.
24. APPLIED. POP.html:40-46, 460-563; POP.ts:648-651, 670-697, 731-814; type list = globally-data-storage.service.ts:1899-1914 → api/InstallmentDocument/GetList with reportType '1' → InstallmentDocumentRepo.cs:20 (Active only) + IsRequired; menu 01-012-015 *Lease Document Mainten* (b02-menu.sql); prod required types 01,02,03,06,14,19 (b02-menu2.sql); DOCREPO:145-154 (untick → Status Deleted); DbContext.cs:1013 (deleted rows hidden); uploads: InstallmentDocumentUploadPopupComponent used by br-installment-sale, br-separate-installment-sale, br-instal-sale-mpm popups; installment-ledger installment-document-view-popup.component.ts:98-135 (upload) and .html:31-38.
25. APPLIED. POP.ts:69-72 (Alt+R); POP.html:579-582 (changeLogs length > 0).
26. APPLIED. POP.ts:416-453, 596-600 (invalid → toast), 629, 716; REPO:106-111, 134-157 (Masters check, *Code Already Exist!*; LIMITE when middle part > 99); CTRL:99-110 (GetNextCode returns ex.Message only), 151-158 (Insert returns `ex.Message + " - " + InnerException?.Message`); POP.ts:539-547 (Next-code error shown on open); POP.html:80 (readonly code); DOCCTRL:194-197; LIST.ts:37-51, 122-132.
27. APPLIED. REPO:113-149 (Masters, IgnoreQueryFilters, excludes -00- and -000 rows, max + 1, 14-01-001 when none).
28. APPLIED. REPO:173-183 (TransactionYear = current FY).
29. APPLIED. LIST.ts:590-591 (delete = update with Status 5); REPO:262-271 (only AccountDescription rewritten, status untouched).
30. APPLIED. REPO:106-111 (check per code + branch); b02-data2.sql re-run: 15,475 codes used in more than one branch.
31. APPLIED. ISALE:1259 (accountCodeIncludeL1 '14'), 1269 (status ACTIVE) → MasterRepo.cs:165 (Masters.Status filter, no uncommitted diff); REPO:262-271; b02-data.sql 252 status mismatches.
32. APPLIED. POP.html:507-510; DOCREPO:145-154.
33. APPLIED. b02-menu2.sql (01-012-012 Area Manager Maintenance, 01-012-008 Collector Maintenance, 01-012-013 Verified By Maintenance, 01-012-015 Lease Document Mainten, 04-004-002 / 07-002-000 Global Settings); GS:3697-3783.
34. APPLIED. Menu 03-011-004 *Installment Recovery*, 03-011-002 *Installment Ledger* (b02-menu.sql); upload popups as in 24.
35. (placeholder, nothing to do)
36. APPLIED-MODIFIED. Numbers refreshed: b02-docs.sql re-run on 6 Dec 2026 gives 133 without documents out of 2,975 (not 3,007; the 90-day window moved). Text says "133 of the 2,975 customers added in the 90 days before 6 Dec 2026". Last two items rephrased as plain questions ("Should the software be checked …?", "Should this be fixed in the software?"). Other proofs: GroupController.cs:40; b02-menu2.sql; smsstatus grep (item 19); b02-data.sql 77 customers without account; REPO:262-265 (null account → error after the customer is saved); POP.ts:185-194 vs 731-784 (doc types loaded by a separate async call); installment-console.component.ts:287, 405, 1300 (RECOVERY_GROUP global, also set by IRR, CCR, CPS, VBPS, MPS and booking summaries) and .html:137-154 (commented).

## New claims

- Section 2: View right needed; Insert to add; Edit to edit; Delete only for Super Admin with Edit. — LIST.ts:128-132; LIST.html:10,188,193
- Groups have no maintenance screen; existing groups A, B, C, D, DD, 006 DOCTOR SB. — GroupController.cs:40; FE grep InsertOrUpdateGroup none; b02-menu2.sql
- Column filter boxes narrow only the 100 loaded customers. — LIST.ts:82, 341-369
- Search includes mobile number, runs as you type. — REPO:93; LIST.ts:609-618
- View/Edit/Add New open in a new browser tab; View read-only, no Save. — LIST.ts:249-287; POP.html:589; POP.ts:592-595
- Delete confirm text, Confirm button, toast *Customer (…) Deleted Successfully!*; account stays; code not given again. — LIST.ts:577-606; REPO:106-121, 262-271
- Form = one page with sections Identity/Contact/Account Setup (chip Account)/Guarantor/Vehicle/Notes; Documents chip opens pane; most boxes upper-case incl. Email. — POP.ts:277-295; POP.html:26-47, 93-434
- Customer Code filled when form opens = next after highest; green = filled, red = none. — POP.ts:521-549, 958-961; POP.html:80-82
- Mobile # must be complete if typed. — POP.ts:426; POP.html:160
- Area = area manager; filters Installment Recovery and Collector Perf Summary. — HR:4234; IRR.html:352-370; CPS.html:104-122, CPS.ts:1267; RS:1508-1511
- Mode only stored, shown on preview card. — POP.html:225-229, 628; REPO:220
- Permanent Address max 100, no own phone/mobile. — POP.ts:429; POP.html:188-197
- Collector: Active only; default from Global Settings (*Customer — Collector*), today 013 "013= NEW ACCOUNTS"; old customer without one gets default when opened. — POP.ts:434, 456-458, 888-906; CollectorRepo.cs GetAll (HEAD); TC:312; GS:3741-3746; b02-data.sql
- Employee: branch employee, shown as C/O on Installment Ledger, *Clear* removes. — POP.ts:962-974; POP.html:270; HR:4618; installment-ledger.component.html:390-397
- Guarantor labels, none required, lengths 40/100, CNIC/phone/mobile complete if typed. — POP.html:323-389; POP.ts:437-443
- Vehicle optional; *Chasis #*; max 25. — POP.html:396-421; POP.ts:444-446
- Verified By: Active only; default from Global Settings, today 001 "001= NEW ACCOUNT"; old customer without one gets default. — POP.ts:447, 459-461, 908-926; VerificationRepo.cs GetAll (HEAD); TC:313; GS:3753; b02-data.sql
- SMS YES/NO; default from Global Settings, today YES; nothing reads it. — POP.html:296-299; POP.ts:448; TC:315; GS:3777; grep smsstatus
- Group shown as code | name; default from Global Settings, today 001 (A); filter in IRR, CCR, CPS, VBPS, Customer Search, CRV customer search window. — POP.html:309; POP.ts:449, 465-467; TC:314; GS:3765; HR:1060,4237,4758,4831; LR:2629; filter controls listed in item 20
- Active Customer toggle: shown for existing customers, saved only from Edit; account not changed. — POP.html:576-577, 589; POP.ts:303, 592-595; REPO:262-271
- Reports use current Area/Collector/Verified By/Group; old value only in change history. — HR:4233-4237; LR:2627-2629; REPO:213,222,237,239
- Documents pane: types from Lease Document Mainten; NEW message; auto-attach of active Required types on save (today 6 named types); Edit lists customer's rows with tick; Load New adds other types (Required ones ticked); untick removes on save; status words and uploaded counter; uploads happen in Installment Sale / Installment Ledger; uploaded tick locked with tooltip; view/download; history icon for Admin/Super Admin on changed rows. — POP.html:40-46, 460-563; POP.ts:648-651, 670-697, 731-814; globally-data-storage.service.ts:1899-1914; InstallmentDocumentRepo.cs:20; DOCREPO:145-154; b02-menu2.sql; upload popups (item 24)
- Alt + R = Return. — POP.ts:69-72
- History button shown to Admin/Super Admin once changes exist. — POP.html:579-582
- *Mandatory Fields Required!* covers empty required, half-typed numbers, too-long text, bad email. — POP.ts:416-453, 596-600
- *Code Already Exist! -* = same code created in the branch after the form opened. — REPO:106-111, 154-157; CTRL:151-158; POP.html:80
- *LIMITE EXCEED!* shown when the form opens; last code 14-99-999. — REPO:134-142; CTRL:99-110; POP.ts:539-547
- *Customer (…) Updated Successfully!* — POP.ts:629, 716
- *No data found to update.* when all documents unticked on an existing customer; customer details already saved. — POP.ts:618-626, 710-713; DOCCTRL:194-197
- *Access Denied* without View right or without ?m. — LIST.ts:122-132
- *You are Not Allowed to Copy the Content!*, right-click blocked, when Print or Excel right missing. — LIST.ts:37-51
- Code = highest 14- account in branch chart of accounts (deleted counted) + 1; starts 14-01-001; gaps not reused. — REPO:113-149
- Account created for current financial year (UR parity). — REPO:173-183
- Deleting a customer leaves the account as it was. — LIST.ts:590-591; REPO:262-271
- Codes unique only inside a branch; same code in many branches. — REPO:106-111; b02-data2.sql (15,475)
- Installment Sale finds the customer via the Active account in that branch; customer In-Active does not hide it. — ISALE:1259,1269; MasterRepo.cs:165; REPO:262-271
- Uploaded tick locked; unticking would remove the row holding the file. — POP.html:507-510; DOCREPO:145-154
- Related screens names; Global Settings → Files Settings for defaults. — b02-menu.sql; b02-menu2.sql; GS:3697-3783
- POC: Group not maintainable; SMS unused; 77 customers without account; 133 of 2,975 without documents; Console hidden group filter still applied. — see item 36

## Round 3 (orchestrator, 7 Dec 2026)
All round-2 FIX LIST items applied verbatim as the Checker wrote them (exact current text → exact replacement, each matched once). No other text changed. Round-2 Checker found all earlier items correct, so this closes the doc.
