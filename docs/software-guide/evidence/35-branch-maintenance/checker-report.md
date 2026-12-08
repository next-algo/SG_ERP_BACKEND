# Branch Maintenance — Agent 3 (Checker) report

Checked 2026-11-21 against the code on disk and stm_prod (read-only). I opened every cited file myself and did not rely on either agent's line numbers.

Path abbreviations (same as notes.md): `FE` = `D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app/`, `SEP` = `FE views/utilities/maintenances/separate-branch-maintenance/separate-branch-maintenance.component`, `POP` = `SEP../add-edit-separate-branch-popup/add-edit-separate-branch-popup.component`, `BE` = `D:/ERP/STM ERP/STM_ERP_BACKEND/`, `HR` = `BE ERP.Repository/Repository/Header/HeaderRepo.cs`, `HS` = `BE ERP.Service/Services/Header/HeaderService.cs`, `TR` = `BE ERP.Repository/Repository/Transaction/TransactionRepo.cs`, `BR` = `BE ERP.Repository/Repository/Basic/Branch/BranchRepo.cs`, `CASH` = `FE views/transactions/item-sale/branch-item-sale/br-cash-sale/br-cash-sale-popup/br-cash-sale-popup.component.ts`, `NM` = `LC_Frontend/node_modules/`.

My read-only SQL files in this folder: `c3_menu.sql`, `c3_menu2.sql`, `c3_data.sql`, `c3_data2.sql`, `c3_fbr.sql`, `c3_hangfire.sql`.

Whole-solution greps I ran (backend `*.cs/*.cshtml/*.html/*.sql/*.json` without bin/obj/Migrations, and frontend `*.ts/*.html`):
- `Branches\.(Update|AddAsync|Add\(|AddRange|Remove|Attach|ExecuteUpdate)|UPDATE "Branches|INSERT INTO "Branches` gave only `BR:219` and `BR:261`. The DataMigrationRepo hits are commented out.
- `-w STRN` (BE) gave only Branch.cs, BranchVM.cs, BR:77/98/242, UserRepo.cs:559/606 and AccountService.cs:751. In FE `strn` appears only in the branch models, the two branch popups and the invoice prints.
- `Branch?.NTN|Company?.NTN` (BE) gave only BR:241, UserRepo.cs:559 and AccountService.cs:751. Every other `NTN` hit is the customer or header NTN.
- `GroupCode` (BE) gave only Branch.cs, BranchVM, BR and BlackListRepo.cs:120/129. All other hits are `Customer.GroupCode` (HeaderRepo 1051/4228/4411/4445/4749/4822, LedgerRepo 2587).
- `FBRToken|fbrToken` (BE+FE) gave only BR:75/96/240, HR:5173/5181/5183/5312 and the two popups.
- `UploadInvoiceToFBR(` gave HR:5076 (failed-invoice job), HR:5117 (Resend) and HR:6731 (in `Insert`). There is no call in `Update` (HR:6766+).
- `AddOrUpdate` shows that recurring jobs are registered only in MigrationController endpoints. Prod `Hangfire.set recurring-jobs` has 4 jobs and no FBR job (`c3_hangfire.sql`).
- `UseRelationalNulls|RelationalNulls` (BE *.cs) gave 0 hits.
- `checkMobileFromDirectoryBranchWise(` (FE) found 17 caller files. Every one has the `FORM_TYPE == 'EDIT'` guard within 20 lines above the call.
- `.setUser(|setUserAndToken(` (FE) gave jwt-auth.service.ts:261/317/423/493 and user-profile.component.ts:115-116/200-201.
- `"POS ID : "` (FE) appears in 15 files: the branch sale popups (both copies) and br-sale-return-popup (both copies). There are none in the sale-order popups.

---

## 1. Claim audit (91 claims)

| # | Result | My evidence | Note |
|---|---|---|---|
| 1 | OK | `SEP.html:8-52` (chips + search only), `:160-170` (Edit + History); `SEP.ts:249` export not referenced in html | |
| 2 | OK | `FE views/utilities/maintenances/branch-maintenance/branch-maintenance.component.html:8-13` Add New; CRLF-stripped diff of the two popups: html identical, ts differs only in names/whitespace; Menu 04-004-003 `/branch-maintenance` under 04-004-000 `settings` (c3_menu.sql) | |
| 3 | OK | `SEP.ts:142-155` | |
| 4 | OK | `BE ERP/Controllers/Files/BranchController.cs:100-102`, `:147-149`; `BE ERP.Common/Enum/Enum.cs:503-504` | |
| 5 | OK | `SEP.ts:220` → `FE shared/services/maintenance/branch/branch-maintenance.service.ts:42-45` → `BranchController.cs:42-51` (`[Authorize]`) → `BR:57-119` (no Where, OrderBy Code) | FE method name is `getAllBranchesOfAdmin` |
| 6 | OK | `BR:61-117` | |
| 7 | OK | `SEP.html:11-36`; `SEP.ts:92-118` | |
| 8 | OK | `SEP.html:66-100` | |
| 9 | OK | `SEP.html:196-201`; `SEP.ts:116-117` | Shows the count of the filtered rows |
| 10 | OK | `SEP.html:161` | |
| 11 | OK | `SEP.html:165-169`; `POP.html:21-26`; `FE views/transactions/global-popups/change-history/change-history.component.html:74-109` | Button tooltip is "Change History Info." (see string S1) |
| 12 | OK | `POP.ts:178`; `POP.html:48-53` | |
| 13 | OK | `BR:224-265` (no Name line); `BranchController.cs:119-128`; `POP.ts:217-222` | |
| 14 | OK | grep above → only `BR:219`, `BR:261` | |
| 15 | OK | `POP.ts:179`; `POP.html:77-83` | |
| 16 | OK | `POP.ts:180`; `POP.html:107-113` | |
| 17 | OK | `POP.ts:111-118,181`; `FE shared/services/maintenance/zone/location-zone.service.ts:26-29`; `BE ERP/Controllers/Files/ZoneController.cs:172-185`; `BE ERP.Repository/Repository/Basic/Zone/ZoneRepo.cs:83-89` | |
| 18 | OK | `ZoneController.cs:173`; `POP.ts:112-117` (no error callback) | |
| 19 | OK | `POP.ts:127,138`; `BE ERP.Repository/Repository/Master/MasterRepo.cs:89-104`; `Enum.cs:264` (THIRDLEVEL "3") | |
| 20 | OK | `POP.ts:183`; `POP.html:180-185` | |
| 21 | OK | `POP.ts:184-186`; `POP.html:197-229` | |
| 22 | OK | `POP.ts:187`; `POP.html:239-243` | |
| 23 | OK | `POP.ts:190`; `POP.html:251-256` | |
| 24 | OK | `POP.html:262`; `POP.ts:163-174,202-213` | |
| 25 | OK | `POP.html:11-13` | |
| 26 | OK | `BR:234-257`; `BE ERP.Repository/Audit/ChangeLogUtil.cs:236-293` | |
| 27 | OK | `POP.html:131,161` (option without value); `ChangeLogUtil.cs:251-264,520-524` | |
| 28 | OK | `HR:5169-5184`, `:5194`, `:5312` | Token is trimmed (`:5181`) |
| 29 | OK | `HR:6724-6731` in `Insert` (`HR:5807`, next method `Update` at `HR:6766`); `Enum.cs:242,244,259,936` | |
| 30 | OK | `HR:5162-5184`; `Enum.cs:53-55` | |
| 31 | OK | `FE views/reports/daily-reports/tax-related-reports/daily-fbr-sale-report/daily-fbr-sale-report.component.html:111-120,211-217`; `HR:4997-4999`, `:5026-5027` (E_ codes → status F → Resend) | |
| 32 | OK | `CASH:3268-3290`; grep count 15 files | |
| 33 | OK | `HR:5196-5197` (buyer = `header.NTN`); STRN grep above | |
| 34 | OK | `CASH:3066-3074`; `BE ERP.Service/Services/Account/AccountService.cs:123-125,743-753`; `FE shared/services/auth/jwt-auth.service.ts:261,317,645-655` | |
| 35 | OK | `BE ERP.Repository/Repository/BlackList/BlackListRepo.cs:113-141,183-184`; `CASH:1453-1478`; 17 caller files | Only on a new entry: every caller has `if (FORM_TYPE == 'EDIT') return;` (`CASH:1436-1438`). The draft does not say this (U5) |
| 36 | OK | `CASH:1455-1460` | |
| 37 | OK | `HR:1604,1700,1763,1913`; "Branch A/C:" in `FE views/transactions/head-office-issue-receive/head-office-auto-receive/head-office-receive-auto.component.html:163`, `.../head-office-sale-status/...html:196`, `.../head-office-sale-return-status/...html:187`; used as account `head-office-receive-auto.component.ts:909`, `head-office-sale-status.component.ts:1063`, `head-office-sale-return-status.component.ts:1070` | |
| 38 | OK | `BE ERP.Repository/Repository/Ledger/LedgerRepo.cs:1570-1617`; `Enum.cs:289` | |
| 39 | OK | `BE ERP.Repository/Repository/Employee/EmployeeRepo.cs:703-745`; `Enum.cs:655` | |
| 40 | OK | `HS:640-643` and `HS:687-690` (`Length < 3`); `HS:734-737` and `HS:778-781` (`Length == 0`); 71-29-8/7 at `HS:653,700`; 71-29-{part3} at `HS:743,787` | Each check runs only inside `if (…JVR.Total != 0)` (`HS:636,683,730,774`) |
| 41 | OK | `HR:1474`; `TR:6423` (spot-checked) | |
| 42 | OK | `TR:583-600`; `BR:38-56`; 4 FE callers of `getBranchesByZoneCode(` (3 dashboards + `FE views/reports/apply-filters-popup/apply-filters-popup.component.ts:1621`) | |
| 43 | OK | `HR:1080,4258,4478,4782,4833,5011` (methods mapped) | |
| 44 | OK | `HR:1612` | |
| 45 | OK | `HS:1444-1453` (SO insert always), `HS:1465-1474`, `HS:3290-3300` (fills only Part2 null/0); `CASH:2405-2408` (new line Part2 = 0) | `(Part1 != null \|\| Part1 != 0)` is always true |
| 46 | OK | `TR:9071-9075`; `TR:7440-7444` | |
| 47 | OK | `FE views/reports/employee-reports/bm-turnover-comparison-report/...ts:1347,1426,1479,1531`; `.../bm-turnover-ho-comparison-report/...ts:1350,1436,1502,1561`; `FE views/reports/reports-routing.ts:601,606` | |
| 48 | OK | `TR:9075`; `BE ERP.Repository/Repository/PriceChange/PriceChangeRepo.cs:661-672` | |
| 49 | OK | `HS:3292-3299`, `HS:3411-3418` (grep of all 10 copy sites) | |
| 50 | OK | 63 `Company.Status` hits in TR (method list mapped: SaleReport, SaleReturnReport, GetSaleWithMargin, GetMonthlyProfitReport, GetBranchProfitReportSummary, …BMTurnover, commission summaries); `LedgerRepo.cs:1604`; `EmployeeRepo.cs:715,727`; `BR:121-143` | |
| 51 | OK | `BR:245` (column update only) | |
| 52 | OK | `POP.html:35`, `:285-294`; `POP.ts:36-40,90-92` | |
| 53 | OK | `SEP.ts:27-41` | |
| 54 | OK | `POP.ts:195-200` | |
| 55 | OK | `BR:201-222`; `POP.ts:163,189,208-213` | |
| 56 | OK | c3_data.sql / c3_data2.sql: 79 total, 52 active, 27 inactive; 28 GroupCode NULL, 0 empty; 37 POS empty; active POS empty = 029,031,046,059,065,067,081,084,085,089,090; 20 NULL accounts, of the active ones only 029; 34 token changes; 78/78 tokens contain lower case | |
| 57 | OK | `POP.html:199,214,226`; `FE shared/services/data-store/globally-data-storage.service.ts:689-708`; `NM @angular/core/fesm2015/core.mjs:15189-15232` (`ɵɵelementStart` → `createDirectivesInstances`), `:11936-11942`, `:12561-12575` (host listeners registered in creation mode); `NM @angular/forms/fesm2015/forms.mjs:255` (DefaultValueAccessor host `input` listener). Angular 14.0.4 | |
| 58 | OK | `branch-maintenance.component.html:8-13`; `BranchController.cs:147-149` | |
| 59 | OK | c3_menu.sql: 01-014-000, 01-012-020 and 04-017-000 have Description "HEAD OFFICE"; 01-011-000 has an empty one | The draft over-generalises this (U2) |
| 60 | OK | `POP.ts:138-146` (no `security`); `FE shared/services/maintenance/master/master.service.ts:16-26`; `BE ERP/Controllers/Files/MasterController.cs:66-78`; `BE ERP.Service/Services/SecurityLayer/SecurityLayerService.cs:18-37` | |
| 61 | OK | `SEP.ts:101-113`; `BE ERP.Common/ViewModel/Branch/BranchVM.cs:5-23`; `BE ERP/Program.cs:63-65` (Newtonsoft defaults, nulls kept) | |
| 62 | OK | `SEP.html:69-98`, `:118-149`; `BR:70` | The dash appears only for Abbre, A/C Code, Zone, POS Id, Group Code and BM T/O %. It does not appear for Code, Name, Description or Status. The draft over-generalises this (U3) |
| 63 | OK | `BR:234-245` | |
| 64 | OK | `POP.html:42-45,71-74,101-104` | |
| 65 | OK | `POP.html:125-135` | |
| 66 | OK | `POP.html:162-165` | |
| 67 | OK | `BE ERP/Controllers/Transactions/Branch/BranchItemSaleController.cs:488,581`; `BranchInstallmentSaleMPMController.cs:316,387`; `HS:3755,3916`; `HR:6727`; Menu 02-021-008 / 02-021-010 (c3_menu.sql) | |
| 68 | OK | grep `UploadInvoiceToFBR(` above | |
| 69 | OK | `CASH:3066-3074,3268-3290`; `BE ERP.Repository/Repository/User/UserRepo.cs:553-561,602-609` | |
| 70 | OK | `BlackListRepo.cs:160-170` | |
| 71 | OK | See section 5 | |
| 72 | OK | `POP.html:241`; `ChangeLogUtil.cs:520-524` (null ≠ '') | |
| 73 | OK | `HR:6649-6664` (in `Insert`), `HR:9144-9171` | "Latest" means the details of the last saved invoice: the row is overwritten on every save, whatever the invoice date (U6) |
| 74 | OK | `LedgerRepo.cs:1603-1611` | |
| 75 | OK | `HR:1612` | |
| 76 | **WRONG** (partly) | `POP.html:35` form `(keydown.enter)`; `NM @angular/material/fesm2015/select.mjs` panel template has its own `(keydown)="_handleKeydown($event)"` and is rendered in the CDK overlay, outside the form; `NM ngx-mat-select-search/fesm2015/*.mjs:321,442,505-514` focuses the search input inside that panel when it opens | Enter on the Zone box, open or closed, and on the **closed** Branch Account box does reach the form and save. When the Branch Account list is **open**, focus is in its search box inside the overlay, so Enter never reaches the form's handler. The "also from the Branch Account list" part is therefore wrong for the open list (U7) |
| 77 | OK | `POP.ts:36-40`; `POP.html:27-29` | |
| 78 | OK | `SEP.ts:27-41` | |
| 79 | OK | `SEP.ts:191` | |
| 80 | OK | `POP.html:58,62,87,91,117,189` | The strings exist. The max-length ones cannot appear by typing because the inputs carry `maxlength="40"` / `maxlength="10"` (`POP.html:49,78,108`) and the browser stops the input there (U8) |
| 81 | OK | `BranchController.cs:102`; `BE ERP/Program.cs:415-449` (AddIdentity + JwtBearer as default challenge, no forbid handler); `FE shared/interceptors/token.interceptor.ts:61-77`; `POP.ts:224-232`; `FE shared/services/error-handler.service.ts:12-40` (console only) | |
| 82 | OK | `PriceChangeRepo.cs:661-672`; grep `BMTurnoverPercentage_Part1 =` → only VMs/projections otherwise | |
| 83 | OK | `FE views/transactions/item-sale/branch-item-sale-return/br-sale-return-popup/br-sale-return-popup.component.ts:1733,1868` (from invoice), `:2571,2685` (hand-entered = 0) | |
| 84 | OK | `TR:9056,9069`; `bm-turnover-ho-comparison-report.component.ts:237` | |
| 85 | OK | `BR:201-216` | |
| 86 | OK | `FE shared/components/sidenav/sidenav.template.html:79`; `FE app.routing.ts:62-66,214-217`; FilesModule route list (`FE views/files/files-routing.ts`) has `branch-mnt-user` and no `basic-maintenance` / `files/...` path; `FE views/sessions/sessions.routing.ts:32-33` → NotFoundComponent, whose page text is "Page Not Found!" | |
| 87 | OK | `EmployeeRepo.cs:722-738` | |
| 88 | OK | `HS:640,687,734,778` | This happens only when that JV part's total is not 0 |
| 89 | OK | `SEP.ts:143-148` | |
| 90 | OK | `jwt-auth.service.ts:261,317,640-655,400-410`; `FE views/user/user-ngx-table/user-profile/user-profile.component.ts:38,115-116,200-201` | |
| 91 | OK | `TR:7371,7440-7444` | |

**Totals: 90 OK, 1 WRONG (claim 76), 0 UNPROVEN.**

---

## 2. Draft-to-claim coverage: unsupported or over-general sentences in draft-en.md

| ID | Line | Sentence | Problem | Proof |
|---|---|---|---|---|
| U1 | 18 | "…read by other parts of the software **every day**…" | "Every day" is a usage-frequency claim that code cannot prove. | — |
| U2 | 22 | "The menu entries for this screen are marked for Head Office." | Over-general. 01-011-000, which is this guide's own mcode, has an empty Description. Only 3 of the 4 entries say HEAD OFFICE, and the Description is not shown in the sidebar (sidenav shows `item.name` only). | c3_menu.sql; `sidenav.template.html:31,79-82` |
| U3 | 36 | "An empty value, or a POS Id / BM T/O % of 0, shows as —." | Over-general. Code, Name, Description and Status have no dash. | `SEP.html:108-116,151-158` |
| U4 | 42 | "…only when the branch has been changed before." | The button needs saved change logs (`changeLogs?.length > 0`). Today 37 of 79 branches have none, including branches that may have been changed before logging existed. | `SEP.html:166`; c3_data2.sql (42 with history) |
| U5 | 82 | "…when you type a customer's mobile number, the software looks it up… it fills in the customer name, address, CNIC and NTN…" | (a) This runs only on a new entry. All 17 callers return early in EDIT mode. (b) A stored CNIC or NTN that starts with "-" is not filled (it comes back null). | `CASH:1436-1438`; `BlackListRepo.cs:173-177` |
| U6 | 84 | "…it keeps the latest details per mobile number per branch." | The row is overwritten by the **last saved** invoice, not the latest-dated one. | `HR:9146-9160` |
| U7 | 109 | "…and also when you press Enter on the Zone or Branch Account list." | False for the open Branch Account list: Enter in its search box stays in the overlay (claim 76). | see claim 76 |
| U8 | 125 | "*Maximum length (40 characters) exceeded* / *Maximum length (10 characters) exceeded* \| Shown under Name, Description (40) or Abbreviation (10)." | Not reachable by typing or pasting, because `maxlength` on the input stops the text at 40 or 10. The DB columns are also 40 and 10 (`Branch.cs:12-19`). | `POP.html:49,78,108` |
| U9 | 176 | "Branch sale, sale return and sale order screens — the printed invoice and the mobile number look-up." | Over-general. Sale-order popups do not print POS ID/NTN/STRN (0 of the 15 print files), and sale-return popups have no mobile look-up (not among the 17 callers). | greps above |
| U10 | 72 | "…the software sends it to FBR (when FBR sending is switched on) using this branch's POS Id and FBR Token." | Over-general. After the POS Id and token checks, the invoice is sent only if at least one of its items has Tax = Yes. Otherwise it is marked "Not Send" and not sent. Agent 2 misread this check as "item code length", and the Writer skipped it as "not caused by this screen". It still makes the draft's sentence untrue. | `HR:5186-5189`, `HR:524-531` (`CheckItemCodeLength` returns true only if any item `TaxStatus == "Y"`; the length check after it is dead code); label "Tax" Yes/No at `FE views/files/item-maintenance/add-edit-item-popup/add-edit-item-popup.component.html:225-230`; Menu 01-005-000 "Item Maintenance"; FBR Sale Report option "Not Send" (`daily-fbr-sale-report.component.html:120`) |

Notes that are not errors: the Points to confirm line "the Emp Comm HO Auto JV fails if any listed branch has none" holds only when that JV part's total is not 0 (`HS:636,683,730,774`). That is acceptable as a question to the owner.

**Total: 10 unsupported or over-general sentences.**

---

## 3. Exact strings (code and Menu table, character by character)

Checked and matching: *Branch (code) Updated Successfully!* (`POP.ts:221`); *Mandatory Fields Required!*; *Branch Name is required*; *Description is required*; *POS Id is required*; the two *Maximum length …* strings; *Invalid A/C Code of Branch In Head Office!* (`HS:643`); *You are Not Allowed to Copy the Content!*; *Access Denied*; *The Mobile # is in Black List!!*; *REPEATED -*; *\*\* NEW \*\**; *REC AT HO, FROM … ISS# …*; **POS Id Empty** / **FBR Token Empty**; **Resend**; **Branch A/C**; **Br. T/O %**; **BM TURNOVER COM** (`HS:634`); every field label, column header and chip; Clear, Update, Close, Add New; the screen names Branch Maintenance, Settings, Zone Maintenance, A/C Maintenance, Installment Sale (I-), Installment Sale (I-) (MPM), FBR Sale Report, Item Receive Auto, Sale Status, Sale Return Status, Shop Vs HO Balance Report, Welfare Sheet, Emp Comm HO Auto JV, BM T/O Comparison Report, BM T/O HO Comparison Report, Turnover Sheet (c3_menu.sql, all Status 1).

| ID | Line | Draft text | Code / Menu text |
|---|---|---|---|
| S1 | 42 | **Change History** (clock) | The button has only an icon, with tooltip `Change History Info.` (`SEP.html:165`) |
| S2 | 144 | the **BM T/O Comparison** reports | Menu names: `BM T/O Comparison Report` (03-006-023) and `BM T/O HO Comparison Report` (03-006-022) |
| S3 | 192 | the "page not found" page | The page text is `Page Not Found!` (`FE views/sessions/not-found/*.html`) |

**Total: 3 string mismatches.**

---

## 4. The two rejections

**Q3 (setUser() has callers): the Writer is right.** `user-profile.component.ts:115-116` and `:200-201` call `jwtService.setUser(...)`, so Agent 2's "setUser() has no callers" is wrong. Those calls write back the same stored user object (`:38` `this.jwtService.getUser()`, with only image or phone changed), so they do not refresh `branches`. Agent 2's conclusion ("nothing refreshes USER.branches during a session") still stands: `checkTokenIsValid` keeps `setUserAndToken` commented out (`jwt-auth.service.ts:404`).

**C32 ("closing the browser is not enough"): the Writer is right to reject it.**
- The token is stored in sessionStorage: `getJwtToken()` reads `this.sS` (`jwt-auth.service.ts:519-520`), it is written at `:652`, and `sS = window.sessionStorage` (`FE shared/services/session-store.service.ts:8`).
- APP_USER (with `branches`) is stored in localStorage (`:563`, `:654`; `FE shared/services/local-store.service.ts:7`).
- When every window is closed, the token is normally gone. The next visit needs a sign-in, and `setUserAndToken` then rewrites APP_USER with fresh branches. So Agent 2's "it is localStorage, closing is not enough" ignores the token.

Other storage paths I checked:
- **"Remember me"** (`FE views/sessions/signin/signin.component.ts:41-51,195-236`) stores only the **username** in a 30-day cookie, not the token or the user.
- **`borrowSessionFromOpenTab`** (`jwt-auth.service.ts:142-160`) copies sessionStorage from another open tab into a new tab. It does not refresh APP_USER.
- The branch list for printing is read only from APP_USER (`getBranchDetail` → `this.USER.branches`, `CASH:3066-3074`).

A browser's own "continue where you left off" setting can restore sessionStorage, so "closing the browser" would not be a reliable instruction either way. The draft's "Sign out and sign in again" is the only provable advice. **Keep the rejection.**

---

## 5. Agent 2's answers (spot-check) and claim 71

| Q | Verdict |
|---|---|
| Q1 (non-Admin sees nothing) | Correct. I checked `Program.cs:415-449` myself: AddIdentity plus `DefaultChallengeScheme = JwtBearer`, so Forbid falls back to JwtBearer and gives a 403 with an empty body. The interceptor handles only 401. The `error.error.message` TypeError fires before Swal. |
| Q2 (no Group Code = one group) | Correct (below). |
| Q3 | Conclusion correct, detail wrong (see section 4). The extra point "closing the browser is not enough — it is localStorage" is also wrong (section 4). Neither reached the guide. |
| Q4 | Not user-facing. |
| Q5 | Correct (`HR:6649-6664`, `HR:9144-9171`). Sale returns and sale orders do not write it. |
| Q6 | Correct (Ivy order verified in core.mjs/forms.mjs). |
| Q7 | Correct (404), but the page title is "Page Not Found!" (S3). |
| Q8 | Correct. |
| Q9 | Correct (`EmployeeRepo.cs:735-738` runs in memory after `ToListAsync`). |
| Q10 | Correct. Prod has 4 recurring jobs and no FBR job (c3_hangfire.sql). |
| Q11 | Correct. |
| Q12 | Correct (Newtonsoft keeps nulls, so every key is present in rows[0]). |
| Note on claim 30 | Agent 2 called the "NS" check an "item code length check". It is actually "no item with Tax = Yes" (`HR:524-531`). See U10. |

**Claim 71: decision OK. The sentence can stay in the guide body.**
- Versions: `Microsoft.EntityFrameworkCore` 9.0.5 (`BE ERP.Repository/ERP.Repository.csproj:15`), `Npgsql.EntityFrameworkCore.PostgreSQL` 9.0.4 (`:27`). The resolved `Microsoft.EntityFrameworkCore.Relational/9.0.5` is in `BE ERP.Repository/obj/project.assets.json`.
- Expression: `_dbContext.Branches.Where(x => x.GroupCode == _branchGroup)` (`BlackListRepo.cs:128-131`). The left side is the **column** `Branch.GroupCode`, which is `string?` (`BE ERP.Repository/Model/Domain/Branch.cs:33`) with no value converter or fluent config (grep `GroupCode` in DbContext.cs: 0). The right side is a **captured local** `string? _branchGroup`, read from the DB at `:118-121`. EF turns the closure into a SQL parameter. Both sides are nullable.
- Null semantics: `UseRelationalNulls` has 0 hits, and the options at `Program.cs:179-183` only set the connection and a warning. The EF Relational 9.0.5 XML doc for `UseRelationalNulls` says: "By default, Entity Framework will use C# semantics for null values, and generate SQL to compensate for differences in how the database handles nulls." Under C# semantics `null == null` is true. `SqlNullabilityProcessor` is documented as "optimize it based on parameter values": with a null parameter the comparison becomes `"GroupCode" IS NULL`, and even without that optimisation the compensation is `= @p OR (col IS NULL AND @p IS NULL)`. Either way it is never a plain `= NULL`.
- Data: 28 NULL, 0 empty-string group codes (c3_data.sql).
- So a NULL-group branch's search list contains every NULL-group branch. This is proven by documented framework behaviour plus the code; no runtime SQL log was captured. The Points to confirm wording ("treated as one group … Is that wanted?") is accurate.

---

## 6. English–Urdu parity

Section by section, the facts, numbers (13-50-001/999, 71-29-823/723/523, 28, 10 branch codes, n/40, n/10, menu codes) and English-quoted messages match. Nothing is added or dropped. Software terms stay in English or in the accepted Urdu-script forms used by the reference drafts. "کھاتہ" for Account is explicitly allowed by the owner's Urdu style note. The Urdu is plain spoken Urdu; the only slightly formal word is "مقابل" (line 90), which is acceptable.

| ID | Urdu line | Mismatch |
|---|---|---|
| P1 | 142: "Sale Return تب منفی ہوتی ہے جب Return انوائس سے بنائی جائے … اور وہ کچھ منفی نہیں کرتی۔" | The English says returns are **taken off the BM Turnover**. The Urdu says "the Sale Return *becomes negative* only when…". That is a different and misleading statement: the return quantity is always negative in the formula. |

Every English fix below has a matching Urdu fix, and they must be applied together.

**Total: 1 parity mismatch.**

---

## 7. Safety

`grep -nEi "\.cs\b|\.ts\b|\.html|src/|repo|controller|password|secret|connection|host=|server=|bearer|eyJ|api/|https?://|[A-Za-z0-9]{24,}"` over both drafts found only the word "report". There is no secret, token value, connection string or source path. The only path-like text is the browser route `/files/basic-maintenance/files/branch-mnt-user` in Points to confirm (reviewer-only, a URL rather than a code path) and the front-matter route. Safety: **clean**.

---

## 8. VERDICT: **FAIL**

There is 1 WRONG claim, 10 unsupported sentences, 3 string mismatches and 1 parity mismatch.

### FIX LIST (apply mechanically; the EN and UR item in each pair go together)

1. **draft-en.md L18.** Replace `read by other parts of the software every day:` with `read by other parts of the software:`
2. **draft-ur.md L18.** Replace `سافٹ ویئر کے دوسرے حصے روز پڑھتے ہیں:` with `سافٹ ویئر کے دوسرے حصے پڑھتے ہیں:`
3. **draft-en.md L22.** Delete `The menu entries for this screen are marked for Head Office. ` (the line then starts "Anyone with the View right…").
4. **draft-ur.md L22.** Delete `مینو میں اِس اسکرین کے خانوں پر ہیڈ آفس لکھا ہے۔ `
5. **draft-en.md L36.** Replace `An empty value, or a POS Id / BM T/O % of 0, shows as —.` with `An empty Abbre, A/C Code, Zone, POS Id, Group Code or BM T/O % shows as —, and so does a POS Id or BM T/O % of 0.`
6. **draft-ur.md L36.** Replace `خالی قیمت، یا POS Id / BM T/O % اگر 0 ہو، تو — دکھتا ہے۔` with `Abbre، A/C Code، Zone، POS Id، Group Code یا BM T/O % خالی ہو تو — دکھتا ہے؛ POS Id یا BM T/O % اگر 0 ہو تب بھی — دکھتا ہے۔`
7. **draft-en.md L42.** Replace `- **Change History** (clock) — shown only to an **Admin** or **Super Admin**, and only when the branch has been changed before.` with `- **Change History Info.** (clock) — shown only to an **Admin** or **Super Admin**, and only when the branch has saved change history.`
8. **draft-ur.md L42.** Replace `- **Change History** (گھڑی) — صرف **Admin** یا **Super Admin** کو دکھتا ہے، اور تب ہی جب برانچ میں پہلے کبھی تبدیلی ہوئی ہو۔` with `- **Change History Info.** (گھڑی) — صرف **Admin** یا **Super Admin** کو دکھتا ہے، اور تب ہی جب برانچ کی Change History محفوظ ہو۔`
9. **draft-en.md L72.** Replace `the software sends it to FBR (when FBR sending is switched on) using **this branch's** POS Id and FBR Token.` with `the software sends it to FBR (when FBR sending is switched on) using **this branch's** POS Id and FBR Token. It is sent only if at least one item on it has **Tax** set to **Yes** in Item Maintenance; otherwise it is marked **Not Send**.`
10. **draft-ur.md L72.** Replace `اور **اِسی برانچ** کا POS Id اور FBR Token استعمال کرتا ہے۔` with `اور **اِسی برانچ** کا POS Id اور FBR Token استعمال کرتا ہے۔ انوائس تب ہی جاتی ہے جب اُس میں کم از کم ایک آئٹم کا **Tax** Item Maintenance میں **Yes** ہو؛ ورنہ اُس پر **Not Send** لگ جاتا ہے۔`
11. **draft-en.md L82.** Replace `when you type a customer's mobile number, the software looks it up` with `when you type a customer's mobile number on a new entry (not when editing a saved one), the software looks it up`. In the same line, replace `it fills in the customer name, address, CNIC and NTN, and the salesman` with `it fills in the customer name, address, CNIC and NTN (a CNIC or NTN that starts with "-" is left empty), and the salesman`
12. **draft-ur.md L82.** Replace `پر جب آپ کسٹمر کا موبائل نمبر لکھتے ہیں،` with `پر جب آپ نئی انٹری میں (محفوظ انٹری Edit کرتے وقت نہیں) کسٹمر کا موبائل نمبر لکھتے ہیں،`. In the same line, replace `کسٹمر کا نام، پتہ، CNIC اور NTN بھر دیتا ہے،` with `کسٹمر کا نام، پتہ، CNIC اور NTN بھر دیتا ہے (جو CNIC یا NTN "-" سے شروع ہو وہ خالی رہتا ہے)،`
13. **draft-en.md L84.** Replace `it keeps the latest details per mobile number per branch.` with `for each mobile number and branch it keeps the details of the last saved invoice.`
14. **draft-ur.md L84.** Replace `ہر برانچ میں ہر موبائل نمبر کی سب سے نئی تفصیل رکھی جاتی ہے۔` with `ہر برانچ میں ہر موبائل نمبر کے لیے آخری محفوظ ہونے والی انوائس کی تفصیل رکھی جاتی ہے۔`
15. **draft-en.md L109.** Replace `and also when you press Enter on the Zone or Branch Account list.` with `and also when you press Enter on the Zone box or on the closed Branch Account box (Enter typed in the Branch Account search box does not save).`
16. **draft-ur.md L109.** Replace `اور تب بھی جب آپ Zone یا Branch Account کی لسٹ پر Enter دبائیں۔` with `اور تب بھی جب آپ Zone کے خانے پر، یا بند Branch Account کے خانے پر Enter دبائیں (Branch Account کے Search والے خانے میں Enter دبانے سے Save نہیں ہوتا)۔`
17. **draft-en.md L125.** Delete the whole row `| *Maximum length (40 characters) exceeded* / *Maximum length (10 characters) exceeded* | Shown under Name, Description (40) or Abbreviation (10). | Shorten the text. |`
18. **draft-ur.md L125.** Delete the whole row `| *Maximum length (40 characters) exceeded* / *Maximum length (10 characters) exceeded* | Name، Description (40) یا Abbreviation (10) کے نیچے آتا ہے۔ | لکھائی چھوٹی کریں۔ |`
19. **draft-ur.md L142.** Replace `Sale Return تب منفی ہوتی ہے جب Return انوائس سے بنائی جائے` with `Sale Return کی رقم BM Turnover سے تب کٹتی ہے جب Return انوائس سے بنائی جائے`. In the same line, replace `اور وہ کچھ منفی نہیں کرتی۔` with `اور وہ کچھ نہیں کاٹتی۔`
20. **draft-en.md L144.** Replace `This figure is what the **BM T/O Comparison** reports and the BM turnover part` with `This figure is what the **BM T/O Comparison Report**, the **BM T/O HO Comparison Report** and the BM turnover part`
21. **draft-ur.md L144.** Replace `یہی رقم **BM T/O Comparison** والی رپورٹیں اور **Emp Comm HO Auto JV**` with `یہی رقم **BM T/O Comparison Report**، **BM T/O HO Comparison Report** اور **Emp Comm HO Auto JV**`
22. **draft-en.md L176.** Replace `- Branch sale, sale return and sale order screens — the printed invoice and the mobile number look-up.` with two lines: `- Branch sale and sale return screens — the printed invoice.` and `- Branch sale and sale order screens — the mobile number look-up.`
23. **draft-ur.md L176.** Replace `- برانچ کی سیل، Sale Return اور Sale Order والی اسکرینیں — پرنٹ والی انوائس اور موبائل نمبر کی تلاش۔` with two lines: `- برانچ کی سیل اور Sale Return والی اسکرینیں — پرنٹ والی انوائس۔` and `- برانچ کی سیل اور Sale Order والی اسکرینیں — موبائل نمبر کی تلاش۔`
24. **draft-en.md L192.** Replace `opens the "page not found" page` with `opens the "Page Not Found!" page`
25. **draft-ur.md L192.** Replace `"page not found" والا صفحہ` with `"Page Not Found!" والا صفحہ`
26. **notes.md claim 76.** Append: ` EXCEPTION: when the Branch Account list is open, focus is in the ngx-mat-select-search box inside the CDK overlay (outside the form), so Enter there does not reach the form's (keydown.enter) and does not save — NM ngx-mat-select-search/fesm2015 _focus() :505-514; select panel (keydown) in NM @angular/material/fesm2015/select.mjs template. [corrected by checker]`
27. **notes.md.** Add these claims with proof:
    - (a) The mobile look-up runs only on a new entry: `CASH:1436-1438` and the same guard in all 17 callers. A CNIC, NTN or STN starting with "-" is returned null: `BlackListRepo.cs:173-177`.
    - (b) FBR is sent only if at least one item has TaxStatus "Y", otherwise the invoice gets UniqueCode "NS" ("Not Send"): `HR:5186-5189`, `HR:524-531`, `daily-fbr-sale-report.component.html:120`, item label "Tax" Yes/No at `add-edit-item-popup.component.html:225-230`.
    - (c) The change-history button needs saved change logs: `SEP.html:166`. 37 of 79 branches have none (`c3_data2.sql`).
    - (d) The max-length inputs are capped by the `maxlength` attribute: `POP.html:49,78,108`.


---

## Round 2

Checked 2026-11-27 against the updated draft-en.md, draft-ur.md and notes.md (claims 1-109, plus "## Changes from checker round 1"). I re-opened the code myself for every new or rewritten claim. New read-only SQL file: `c3_r2_nis.sql`.

### R2-1. My 15 round-1 fixes

| Round-1 item | EN | UR | Result |
|---|---|---|---|
| 1/2 "every day" | L18 removed | L18 "روز" removed | OK |
| 3/4 "marked for Head Office" | L22 sentence deleted | L22 deleted | OK |
| 5/6 dash rule | L36 | L36 | OK |
| 7/8 Change History Info. + condition | L42 | L42 | OK |
| 9/10 Tax = Yes / Not Send (U10) | L75, as a third bullet | L75 | OK. The placement is **correct, and better than my inline wording**. The code checks POS Id (`HR:5176-5177`), then token (`:5181-5184`), then Tax (`:5186-5189`), so an invoice with no POS Id is always E_PE and never NS. |
| 11/12 look-up on new entry only + "-" | L83 | L83 | OK |
| 13/14 last saved invoice | L85 | L85 | OK |
| 15/16 Enter / closed Branch Account box | L110 | L110 | OK |
| 17/18 max-length row deleted | §7 | §7 | OK |
| 19 Urdu sale-return wording | — | L142 | OK |
| 20/21 both BM T/O report names | L144 | L144 | OK |
| 22/23 related-screens split | L177-178 | L177-178 | OK |
| 24/25 "Page Not Found!" | L194 | L194 | OK (`FE views/sessions/not-found/not-found.component.html:7`) |
| 26 notes claim 76 | rewritten | — | OK |
| 27 notes new claims | 92-94, 96, 98 | — | OK |

### R2-2. New and rewritten claims (76, 92-109)

| # | Result | My evidence | Note |
|---|---|---|---|
| 76 | OK | `POP.html:35,125-135,154-166`; ngx-mat-select-search `_focus()` (`fesm2015 *.mjs:442,505-514`); MatSelect panel `(keydown)` lives in the overlay | |
| 92 | OK | `CASH:1436-1438`; grep: 17 of 17 callers have the EDIT guard | |
| 93 | OK | `BlackListRepo.cs:173-180` | |
| 94 | OK | `HR:5176-5189`, `HR:524-531`; `Enum.cs:59` "NS"; `daily-fbr-sale-report.component.html:120`; `add-edit-item-popup.component.html:225-230`; Menu 01-005-000 | |
| 95 | **WRONG** (partly) | `HR:4993` (`Status == "AF"` → `UniqueCode == ""` or starts with `E_`), `HR:4995` (`Status == NS` → `UniqueCode == null` or `== "NS"`) | Only a **null** UniqueCode is listed under Not Send. An empty UniqueCode is listed under **Failed**. The claim says "empty/null". |
| 96 | OK | `SEP.html:166`; c3_data2.sql (42 of 79 with history) | |
| 97 | OK | `SEP.html:165` | |
| 98 | OK | `POP.html:49,78,108` | |
| 99 | OK | `SEP.html:106-158` | |
| 100 | OK | `SEP.html:68-99`; grep count of `pSortableColumn=` is 10 | |
| 101 | OK | `SEP.html:199`; `SEP.ts:116-117` | |
| 102 | OK | `HR:9146-9160` | |
| 103 | OK | `not-found.component.html:7` | |
| 104 | OK | c3_menu.sql, c3_menu2.sql (all names exact, Status 1) | |
| 105 | **WRONG** (partly) | `HS:636` (BM: `bMTurnOverCommissionJVR.Total`), `:683` (SM), `:730` (Fix: `fixCommissionJVR.Total`), `:774` (the **Cash HO** loop is also gated by **`fixCommissionJVR.Total`**, not by `cashHOCommissionJVR.Total`) | "Only for a JV part whose total is not 0" is false for the Cash HO part. That part's checks and null-account crash run when the **Fix** total is not 0, even if the Cash HO total is 0, and they do not run when only Cash HO has an amount. So the errors happen when the BM, SM or Fix part has an amount. |
| 106 | OK | 15 print files and 17 look-up files (round-1 greps) | |
| 107 | OK | claims 37 and 104 | |
| 108 | OK | `SEP.ts:103-108` | |
| 109 | OK | claim 42 | |

**Round-2 claim totals: 17 OK, 2 WRONG (95, 105), 0 UNPROVEN.**

### R2-3. The Writer's 8 extra fixes

| # | Change | Result |
|---|---|---|
| 1 | §1 three HO screen names | OK (Menu 02-020-003/004/005). But the same sentence ends with "the welfare sheet" in lower case, which is not the screen name (string R2-S1). |
| 2 | §4 "the values of each row" | OK |
| 3 | §4 Sr#/Action do not sort | OK |
| 4 | §4 "number of rows shown" | OK |
| 5 | §5 "zone filter in sale reports" | OK |
| 6 | §7 L127 + §11 L189 "(when that part of the JV has an amount)" | **Over-general / wrong.** It rests on claim 105, and the Cash HO part is gated by the Fix total (`HS:774`). (R2-U1) |
| 7 | §9 FBR FAQ "Not Send" check | **Over-general.** "If the invoice shows as Not Send, check … Tax = Yes" sends the reader to Item Maintenance for every Not Send invoice. The Not Send filter also lists every invoice with a null UniqueCode, which means invoices the software never tried to send (`HR:4995`; the upload in `Insert` is skipped for Head Office and NIS, `HR:6724-6731`). Prod has 4,491 of 4,494 NIS invoices with a null UniqueCode (`c3_r2_nis.sql`). (R2-U2) |
| 8 | §10 Item Maintenance line | **Over-general.** "the Tax setting that decides whether an invoice goes to FBR" presents Tax as the deciding setting. It is only one of the conditions, alongside FBR on/off, POS Id, token, Head Office and the NIS screens. (R2-U3) |

### R2-4. Sentence pass on changed lines and full exact-string pass

These changed sentences are supported: L18 (except the string issue), L32, L36, L38, L42, L75, L77, L83, L85, L95, L110, L144, L177-178 and L194.

The unsupported or over-general ones are R2-U1 (L127, L189), R2-U2 (L156) and R2-U3 (L174).

Exact strings re-checked across the whole draft: every quoted message, label, tooltip and screen name matches the code or the Menu table, including "Change History Info.", "Not Send", "Tax", "Yes", "Item Maintenance" and "Page Not Found!". The one exception is:

| ID | Line | Draft | Should be |
|---|---|---|---|
| R2-S1 | EN 18 | `and the welfare sheet.` | Screen name `Welfare Sheet` (Menu 02-010-002). The Urdu L18 already has "Welfare Sheet". |

### R2-5. English–Urdu parity (whole files)

I compared every section line by line (L14-L194 in both). Facts, numbers, codes and English-quoted strings match, nothing is added or dropped, and the Urdu stays plain. **0 parity mismatches.** Fixes 1-6 below need their Urdu twins, which are included.

### R2-6. Safety

The same scan over both drafts gives 0 hits. **Clean.**

### Round 2 counts
- Claims (new or rewritten): 17 OK / 2 WRONG / 0 UNPROVEN.
- Unsupported or over-general sentences: 4 (L127, L189, L156, L174).
- String mismatches: 1.
- Parity mismatches: 0.

## VERDICT (Round 2): **FAIL**

### FIX LIST (Round 2)

1. **draft-en.md L127 and L189.** The string occurs twice; replace both. Replace `(when that part of the JV has an amount)` with `(when the BM turnover, SM turnover or Fix commission part of the JV has an amount)`
2. **draft-ur.md L127 and L189.** The string occurs twice; replace both. Replace `(جب JV کے اُس حصے میں کوئی رقم ہو)` with `(جب JV کے BM turnover، SM turnover یا Fix کمیشن والے حصے میں کوئی رقم ہو)`
3. **draft-en.md L156.** Replace `If the invoice shows as *Not Send*, check in Item Maintenance that at least one of its items has **Tax** = **Yes**; that is not set on this screen.` with `The *Not Send* filter also lists invoices the software never tried to send. For a branch invoice listed there that is not from the **Installment Sale (I-)** or **Installment Sale (I-) (MPM)** screens, check in Item Maintenance that at least one of its items has **Tax** = **Yes**; that is not set on this screen.`
4. **draft-ur.md L156.** Replace `اگر انوائس *Not Send* دکھائے تو Item Maintenance میں دیکھیں کہ اُس کے کم از کم ایک آئٹم کا **Tax** = **Yes** ہو؛ یہ اِس اسکرین پر نہیں لگتا۔` with `*Not Send* والے فلٹر میں وہ انوائسیں بھی آتی ہیں جنہیں سافٹ ویئر نے FBR کو بھیجنے کی کوشش ہی نہیں کی۔ اگر وہاں برانچ کی ایسی انوائس ہو جو **Installment Sale (I-)** یا **Installment Sale (I-) (MPM)** والی اسکرین کی نہیں، تو Item Maintenance میں دیکھیں کہ اُس کے کم از کم ایک آئٹم کا **Tax** = **Yes** ہو؛ یہ اِس اسکرین پر نہیں لگتا۔`
5. **draft-en.md L174.** Replace `- Item Maintenance — the **Tax** setting that decides whether an invoice goes to FBR.` with `- Item Maintenance — the **Tax** setting; an invoice with no item set to **Tax** = **Yes** is not sent to FBR.`
6. **draft-ur.md L174.** Replace `- Item Maintenance — **Tax** والی سیٹنگ، جس سے طے ہوتا ہے کہ انوائس FBR کو جائے گی یا نہیں۔` with `- Item Maintenance — **Tax** والی سیٹنگ؛ جس انوائس کے کسی آئٹم کا **Tax** = **Yes** نہ ہو وہ FBR کو نہیں جاتی۔`
7. **draft-en.md L18.** Replace `and the welfare sheet.` with `and the Welfare Sheet.`
8. **notes.md claim 95.** Replace `(UniqueCode empty/null)` with `(UniqueCode null; an empty UniqueCode is listed under Failed, HR:4993)`
9. **notes.md claim 105.** Replace the sentence `The JV errors (Invalid A/C Code message and the null-account system error) happen only for a JV part whose total is not 0.` with `The JV errors (Invalid A/C Code message and the null-account system error) happen only when the BM, SM or Fix part total is not 0 (HS:636 BM, :683 SM, :730 Fix); the Cash HO loop at HS:774 is gated by fixCommissionJVR.Total, not by its own total. [corrected by checker round 2]`


---

## Round 3

Checked 2026-11-27. New read-only SQL files: `c3_r3.sql`, `c3_r3b.sql`.

### R3-1. The 9 round-2 fixes

| # | Where | Result |
|---|---|---|
| 1 | EN L127 and L189 | OK. Both say "(when the BM turnover, SM turnover or Fix commission part of the JV has an amount)". |
| 2 | UR L127 and L189 | OK. Both say "(جب JV کے BM turnover، SM turnover یا Fix کمیشن والے حصے میں کوئی رقم ہو)". |
| 3 | EN L156 | OK, exact. |
| 4 | UR L156 | OK, exact. |
| 5 | EN L174 | OK, exact. |
| 6 | UR L174 | OK, exact. |
| 7 | EN L18 | OK ("and the Welfare Sheet."). UR L18 already had "Welfare Sheet". |
| 8 | notes claim 95 | OK |
| 9 | notes claim 105 | OK |

### R3-2. Claims 95, 105 and 110 against the code

| # | Result | My evidence | Note |
|---|---|---|---|
| 95 | OK | `HR:4993` (Failed = UniqueCode `""` or starts with `E_`); `HR:4995` (Not Send = UniqueCode null or `"NS"`) | |
| 105 | OK | `HS:636` (BM total), `:683` (SM total), `:730` (Fix total), `:774` (Cash HO loop gated by `fixCommissionJVR.Total`) | |
| 110 | **WRONG (partly, notes only)** | `HR:6724-6731` (no upload for Head Office or NIS); `BranchItemSaleController.cs:488,581`; `BranchInstallmentSaleMPMController.cs:316,387`; `HR:4995` | The core point is proven: NIS and Head Office invoices are never uploaded, and their null UniqueCode puts them under Not Send. Two parts of the claim are not exact. (a) "so their UniqueCode stays null": the code only skips the upload and keeps whatever value the invoice was saved with, and the claim's own count shows 3 of 4,494 NIS invoices are not null. (b) "227,125 null of 895,587 (older invoices)": `c3_r3b.sql` shows null UniqueCodes on non-NIS, non-Head-Office branch invoices in recent months too (for example 40 in Nov 2025, 5 in Nov 2026). The code does try to upload those, so "older invoices" is not proven. |

**The FAQ wording is accurate.** "The *Not Send* filter also lists invoices the software never tried to send":
- The filter is UniqueCode null or "NS" (`HR:4995`).
- "NS" is the no-Tax-item result. It is set inside `UploadInvoiceToFBR` (`HR:5186-5189`) before any API call, and the third bullet (L75) already covers it.
- The word "also" correctly adds the null invoices, which include every NIS and Head Office invoice that was never uploaded (`HR:6724-6731`).
- The sentence does not claim that every null invoice was never tried. That is right, because a few recent non-NIS invoices are null too.
- The next sentence only says "check … Tax = Yes" for branch invoices that are not from the (I-) screens. It does not claim a cause.

### R3-3. Diff-level check

- Both drafts still have 194 lines, with the same heading positions.
- I compared every EN line outside L18/127/156/174/189 against my round-2 reading (line starts plus distinctive phrases at L36, 38, 75, 85, 95, 110, 142, 144, 178, 192). They are identical.
- The UR lines outside L127/156/174/189 also match round 2 (spot phrases at L36, 75, 85, 95, 142).
- All three drafts files (draft-en.md, draft-ur.md, notes.md) were modified in the same minute (11:20-11:21), consistent with a single edit pass.
- No other change found.

### R3-4. Parity and exact strings (changed sections)

- **Parity:** EN and UR at L18, 127, 156, 174 and 189 carry the same facts, the same screen names and the same parentheses. 0 mismatches.
- **Exact strings:** the new quoted or bold strings are *Not Send*, **Installment Sale (I-)**, **Installment Sale (I-) (MPM)**, **Tax**, **Yes**, Item Maintenance and Welfare Sheet. They match `daily-fbr-sale-report.component.html:120`, Menu 02-021-008 / 02-021-010 / 01-005-000 / 02-010-002, and `add-edit-item-popup.component.html:225-230`. 0 mismatches.

### R3-5. Safety

The same scan over both drafts gives 0 hits. **Clean.**

### Round 3 counts
- Claims checked (95, 105, 110): 2 OK / 1 WRONG (110, notes only) / 0 UNPROVEN.
- Unsupported sentences in the drafts: 0.
- String mismatches: 0.
- Parity mismatches: 0.
- Unintended changes: 0.

## VERDICT (Round 3): **FAIL** (notes.md only; draft-en.md and draft-ur.md are clean)

### FIX LIST (Round 3)

1. **notes.md claim 110.** Replace `(`HR:6724-6728`), so their UniqueCode stays null, and the NS filter includes null (`HR:4995`).` with `(`HR:6724-6728`), so no FBR result is written for them and they keep the UniqueCode they were saved with (normally null), and the NS filter includes null (`HR:4995`).` In the same claim, replace `non-NIS 227,125 null of 895,587 (older invoices)` with `non-NIS 227,125 null of 895,587 (mostly before April 2025, but some recent ones too — c3_r3b.sql; the FAQ therefore says only that the filter *also* lists never-tried invoices)`.
