# Changes: 12-account-code-maintenance (Writer pass, 6 Dec 2026)

Path legend as in the check file (FE, BE, ACL, ACP, MC, MR, VM, ENT, AFP).
Live-vs-working-tree: only `ACL.ts` has an uncommitted diff in the FE repo (Excel footer + PDF `type` cell). All ACL.ts proofs
below are from the HEAD (live) version, copied to `files-b03/acl-head.ts` (`git show HEAD:src/app/views/files/account-code-maintenance/account-code-maintenance.component.ts`).
Backend: uncommitted diffs in ControlRepo.cs / CompanyRepo.cs touch only the next-code functions (not the lines cited here); proofs use HEAD.
New read-only SQL helpers: `b03-acm-w1.sql` (menu names), `b03-acm-w2.sql` (Global Settings menu, GlobalVariables keys).

## Fix list

1. APPLIED — en:2 / ur:2 `screen: A/C Maintenance`. Menu 01-004-000 Name `A/C Maintenance` (b03-acm.sql); FE views/files/files-routing.ts:44.
2. APPLIED — en:5 / ur:5 `mcode: 01-004-000` (b03-acm.sql, only live row).
3. APPLIED — H1 in both files.
4. APPLIED — §1 both files. add-edit-coa-popup.component.ts:569-572 (same Master/Insert + Master/Update); ACP.ts:176 no validator; b03-acm.sql 81,665 no control.
5. APPLIED — §3 both files. MR.cs:203, 289 (`!EndsWith("-000")`); CustomerRepo.cs:151-185 (Insert only; AccountDescription = entity.Name; ControlCode = Constants.INSTALLMENT_CONTROL_LEDGER); Enum.cs:343 = "300"; b03-acm2.sql Control 300 = INSTALLMENT CONTROL LEDGER.
6. APPLIED — Filters row both files. acl-head.ts:522-523 (LEVEL 3), 536-550 (HO if in USER.branches, else branches[0]).
7. APPLIED — All / Active / In-Active row deleted in both. ACL.html:55-71 is a commented-out block.
8. APPLIED-MODIFIED — Health row both files. Issue names from ACL.html:177-195. Changed the last sentence: the checker's "Refresh, the search box or a column filter brings the full list back" is not exact — search/column filter end the Health subset but the list then follows that search/filter, not the full list (acl-head.ts:366-409 applyFilters filters Temp by search/column then clears healthIssue). New text: "Refresh brings the list back; typing in the search box or a column filter also ends it." Refresh = ACL.html:103-104 `getAccountCodeData()` → acl-head.ts:636-668 reloads Temp and calls applyFilters.
9. APPLIED — Column filters row both files. ACL.html:97-100 (toggle), 208 (`*ngIf="showColumnFilters && viewMode == 'list'"`, bar placed above p-table).
10. APPLIED-MODIFIED — Download row both files. Checker text applied (ACL.html:523 `TableCount != 0 && ([3] || [4])`, 530 PDF needs [3], 533 Excel no own check). Added one sentence for fix 30 (see 30): "Both files hold the accounts now in the list (after search and filters): code, description, control code, control name and company." Proof: acl-head.ts:765 Excel uses `this.TableData`; acl-head.ts:735-743 Excel columns Sr_No, AC_Code, Account_Description, Control_Code, Control_Name, Company_Name; acl-head.ts:795 PDF header and :836 `setPDFData(this.TableData)`; PDF rows push companyName (acl-head.ts:808). This sentence is true before and after the pending fix and does not assert the PDF column position or the Excel count.
11. APPLIED — new paragraph after Columns, both files. acl-head.ts:39-53 (Ctrl+C blocked and contextmenu prevented when `[3] == false || [4] == false`).
12. APPLIED — Account Description both files. ACP.html:94-95 (maxlength 60, toUpperCase on input).
13. APPLIED-MODIFIED — NTN / STRN rows both files. Checker text applied, plus "(the error box that opens shows no message)". Proof: VM.cs:31-35 StringLength 15/20; MC.cs:19 `[ApiController]` → automatic 400 ValidationProblemDetails (no `InvalidModelStateResponseFactory` anywhere in BE: grep empty); ACP.ts:227-231, 245-249 Swal text = `error.error.message` (absent in ProblemDetails); FE token.interceptor.ts:62-68 handles only 401. Capitals: ACP.html:117, 126.
14. APPLIED-MODIFIED — Debit/Credit Amount both files. "No report, voucher or balance reads them" kept (BE grep: Master Debit/CreditAmount read only in Extension.cs:611-612 projection; MR.cs:247-248 write). Checker's "they only appear in the Excel download of the Chart of Acounts screen" is incomplete: the Chart of Acounts add/edit form also has Debit/Credit Amount inputs (add-edit-coa-popup.component.html:228, 235; .ts:274-275). New text: "Apart from this form, they show only on the Chart of Acounts screen (its form and its Excel download)." Excel: chart-of-account.component.ts:1202-1203. FE grep of debitAmount in views/files + views/reports/list: only these places.
15. APPLIED — Credit Days both files. br-credit-sale-popup.component.ts:3206 `creditDay: item.creditDays`; same on ho-item-sale-popup:1843, ho-item-sale-return-popup:1829, good-received-note:761, head-office-purchase-popup:528, head-office-purchase:765, head-office-purchase-return:603; HeaderRepo.cs:1326 (`x.Header.CreditDay`), 1395-1396 (due days = now − (date + CreditDays)); Menu 03-007-013 `Invoice Payment Report` (b03-acm-w1.sql).
16. APPLIED-MODIFIED — Tax % both files. Usage confirmed: payment-methods-popup.component.ts:689-705, multi-payment-so-popup.component.ts (branch-sale-order):693-708, installment-payment-methods-popup.component.ts:710-725, add-invoice-crv-popup.component.ts:1015-1030 — each sets cardChargesPercentage = `item.taxPercentage` only when it is 0. Narrowed "On a credit-card account" to "On the account that the sale screens use as the default credit card payment account": the account is chosen by `getAccountCode('CREDIT CARD')` = the `byDefaultPaymentAccountsForBranchSale` entry described 'CREDIT CARD' (payment-methods-popup.component.ts:1008-1018), not any card account. Screen names: routes transactions-routing.ts:370-372 (Item Sale Transaction → BranchItemSalePopupComponent), 315-317 (Sale Order (MPM)), 437-439 (Installment Sale (I-) (MPM)), 115-117 (CRV; add-invoice-crv-popup opened from cash-receipt-voucher-maintenance.component.ts); Menu 02-021-007, 02-021-009, 02-021-010, 02-018-001 (b03-acm-w1.sql).
17. APPLIED — Control A/C both files. ACP.ts:176 (no validator); ACP.html:209 Clear option, 222-225 required line; ACL getControlCodes filterDescription '' (acl-head.ts:694-711) → ControlRepo.cs (HEAD) :22-25 Status Active when FilterDescription empty; b03-acm.sql 81,665 / 149,761 = 54.5 % no control ("about half").
18. APPLIED — Company both files. ACP.ts:178; ACP.html:239 Clear, 246-249; getCompanyList search=null → sent as string "null" (company-maintenance.service.ts:16) so `!IsNullOrEmpty(Search)` → reportType '1' → Active only (CompanyRepo.cs HEAD :60-67; acl-head.ts reportType '1').
19. APPLIED — Status/history paragraph both files. ACP.html:21-26 (Admin/Super Admin, Edit or View, changeLogs length > 0), 254 (`Edit || View`), 257-264 labels; ACP.ts:147, 164, 201-212 (new = status 1).
20. APPLIED-MODIFIED — *N account(s)…* row both files. "to see the full list again" → "to bring the list back" (Refresh reloads and re-applies any search text still in the box: acl-head.ts:636-668 → applyFilters). No status chips: ACL.html:55-71.
21. APPLIED — Access Denied both files. acl-head.ts:480-490; Menu 06-001-000 User Maintenance (b03-acm4.sql); same wording as other finished drafts.
22. APPLIED — two new rows both files. ACP.ts:332-342; global-settings.component.html:41 tab "Transaction Checks", 3832-3846 card "Account Code Maintenance", row "Installment A/C only from Customer Maintenance"; transaction-checks.config.ts:324 default false; prod has no TRANSACTION_CHECKS row (b03-acm3.sql, b03-acm-w2.sql) → Off. acl-head.ts:39-53 copy block.
23. APPLIED — success line after table, both files. ACP.ts:221, 239.
24. APPLIED — §7 both files. MR.cs:192-206.
25. APPLIED-MODIFIED — FAQ "accounts without a control", both files. The checker's "does not appear under any control in the control reports (Control Code Balance Report and the control ledgers)" is not exact for Control Code Balance Report: with Control = All it filters nothing by control (LedgerRepo.cs:1675, 1692 are `WhereIf(ControlCode != ALL …)`), so such accounts are included there. Control Ledger / Control Detail Ledger always filter `ControlCodes.Contains(x.Master.ControlCode)` (LedgerRepo.cs:1176, 1211 via ReportService.cs:453-493; LedgerController.cs:395, 442). New text: "Such an account is left out of the Control Ledger and Control Detail Ledger, and out of the Control Code Balance Report whenever a control is picked there." Menu names 03-002-008, 03-002-009, 03-007-008 (b03-acm-w1.sql).
26. APPLIED — Credit % FAQ both files. VM.cs has no CreditPercentage; ACP.ts:171 `item.creditPercentage || 0` (list rows from MR.cs GetAllData are Master entities, no such property).
27. APPLIED — Related screens both files. Menu 03-001-009 `Chart of A/C`, 01-008-000 `Chart of Acounts` (b03-acm.sql). Forced change: the Credit Limit row in §5 also said "Chart of Account report" → changed to "Chart of A/C report" in both files (same menu proof).
28. APPLIED-MODIFIED — Points to confirm, Tax % / Credit % (EN; UR via fix 31). Dropped "from old data": prod shows 95 accounts with Tax % 18 created after 1 Jan 2025, the last on 1 Dec 2026 (b03-acm2.sql query 4), so "old data" is not proven. Also "card-charges percentage of credit-card accounts" → "of the default credit-card account" (see 16). Counts: b03-acm.sql (115,724 of 149,761 = 18; 0.174 ×44, 0.928 ×10).
29. APPLIED — Card % point (EN; UR via 31). BE grep `CardPercentage`: MR.cs:250 (update pass-through), 416 (import), Extension.cs:620 (projection); FE grep `cardPercentage`: only form controls ACP.ts:175 and add-edit-coa-popup.ts:282, no input in any .html; b03-acm.sql 37 non-zero.
30. APPLIED-MODIFIED — PDF / Excel defect point. Live (HEAD) code still has the defects (acl-head.ts:753 `'Count: '+ this.TableCount[0]` where TableCount is a number; acl-head.ts:807 extra `Data[i].type` cell before companyName vs 6 headers at :795), but the working tree already holds an undeployed fix (git diff: footer → `Data.length`, `type` push removed). Per instruction the guide must stay true both before and after deploy, so it does not state the bug and does not say it is fixed. EN/UR reviewer point instead: "The code waiting for release changes the PDF download (the Company Name column) and the count line at the end of the Excel download. After the next deploy, check that the PDF shows company names under Company Name and that the Excel count is right." The Download row (fix 10) describes only what both files contain.
31. APPLIED-MODIFIED — Urdu "ریویو کرنے والے سے تصدیق" section added, matching EN §10 after fixes 28-30 as modified above (no "پرانے ڈیٹا سے"; "پہلے سے لگے credit card والے کھاتے"; release/deploy check wording instead of the bug statement).

Totals: APPLIED 21 · APPLIED-MODIFIED 10 · REJECTED 0.

## New claims

- §1: Chart of Acounts screen adds/edits the same accounts — add-edit-coa-popup.component.ts:569-572.
- §1: control optional — ACP.ts:176; MR.cs:192-216 no control check.
- §3: 14-xx-xxx blocked, 14-00-000 / 14-xx-000 allowed — MR.cs:203, 289.
- §3: new customer → account with customer name under control 300 — CustomerRepo.cs:173-185; Enum.cs:343.
- §4 Filters: opens in Head Office if user has it, else first branch — acl-head.ts:536-550.
- §4 Health: four issue names — ACL.html:177-195; click shows subset — acl-head.ts:337-351.
- §4 Health: Refresh brings the list back; search box or column filter ends it — ACL.html:103-104; acl-head.ts:366-409 (healthIssue cleared, TableData rebuilt from Temp).
- §4 Column filters: icon opens boxes above the list, list view only — ACL.html:97-100, 208.
- §4 Download: visible only with rows and Print or Excel right; PDF needs Print; Excel always in menu — ACL.html:523, 530, 533.
- §4 Download: both files hold current list rows with code, description, control code, control name, company — acl-head.ts:735-743, 765, 795-808, 836.
- §4 copy block: Ctrl+C toast and no right-click unless both Print and Excel — acl-head.ts:39-53.
- §5 Account Description capitals — ACP.html:95.
- §5 NTN ≤15 / STRN ≤20, capitals, longer refused on Save, error box without message — VM.cs:31-35; MC.cs:19; ACP.ts:227-231, 245-249; ACP.html:117, 126.
- §5 Debit/Credit Amount: nothing reads them; shown only on Chart of Acounts form + Excel — Extension.cs:611-612; add-edit-coa-popup.component.html:228, 235; chart-of-account.component.ts:1202-1203.
- §5 Credit Limit: "Chart of A/C report" name — Menu 03-001-009.
- §5 Credit Days copied onto invoice on Credit Sale and HO sale/purchase screens; Invoice Payment Report uses invoice credit days; Chart of A/C report lists it — br-credit-sale-popup.component.ts:3206; ho-item-sale-popup:1843; ho-item-sale-return-popup:1829; good-received-note:761; head-office-purchase-popup:528; head-office-purchase:765; head-office-purchase-return:603; HeaderRepo.cs:1326, 1395-1396; reports/list/chart-of-account.component.ts:134.
- §5 Tax %: card-charges % start value on the default credit-card payment account in Item Sale Transaction, Sale Order (MPM), Installment Sale (I-) (MPM), CRV invoice; only when still 0 — payment-methods-popup.component.ts:689-705, 1008-1018; multi-payment-so-popup.component.ts:693-708; installment-payment-methods-popup.component.ts:710-725; add-invoice-crv-popup.component.ts:1015-1030.
- §5 Control A/C: Active controls only, Clear option, required line never appears, ~half have none — ACP.html:209, 222-225; ACP.ts:176; ControlRepo.cs:22-25; b03-acm.sql.
- §5 Company: Active only, Clear, required line never checked — ACP.html:239, 246-249; ACP.ts:178; company-maintenance.service.ts:16; CompanyRepo.cs:59-66.
- §5 Account Status in Edit and View, labels Active/Inactive; new always Active; history icon for Admin/Super Admin once changed — ACP.html:21-26, 254-264; ACP.ts:147, 201-212.
- §6 *N account(s)…*: press Refresh — ACL.html:103-104.
- §6 Access Denied → User Maintenance → Privileges — Menu 06-001-000.
- §6 *Open Installment A/C from Customer Maintenance!!* only when the Global Settings switch is On — ACP.ts:332-342; global-settings.component.html:41, 3837-3846; transaction-checks.config.ts:324.
- §6 *You are Not Allowed to Copy the Content!* — acl-head.ts:39-45.
- §6 success toasts — ACP.ts:221, 239.
- §7 checks include the 14 rule — MR.cs:203.
- §8 accounts without control: left out of Control Ledger / Control Detail Ledger, and of Control Code Balance Report when a control is picked — LedgerRepo.cs:1176, 1211, 1675, 1692; ReportService.cs:453-493.
- §8 Credit % reopens as 0 — ACP.ts:171; VM.cs (no field).
- §9 Chart of Acounts (Files) related screen — Menu 01-008-000.
- §10 Credit % no API field / no DB column — VM.cs; b03-acm.sql information_schema.
- §10 Tax %: card accounts 0.174 / 0.928, most others 18 — b03-acm.sql, b03-acm2.sql.
- §10 Card % 37 accounts, no screen sets it, nothing reads it — b03-acm.sql; greps above.
- §10 pending release changes PDF Company Name column and Excel count line — `git diff` of ACL.ts vs HEAD (acl-head.ts:753, 807).

## Round 3 (orchestrator, 7 Dec 2026)
All round-2 FIX LIST items applied verbatim as the Checker wrote them (exact current text → exact replacement, each matched once). No other text changed. Round-2 Checker found all earlier items correct, so this closes the doc.
