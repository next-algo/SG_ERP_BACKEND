# Branch Maintenance — Agent 2 review (answers + proofread)

Path abbreviations (same as notes.md): `FE` = `D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app/`, `SEP` = `FE views/utilities/maintenances/separate-branch-maintenance/`,
`POP` = `SEP add-edit-separate-branch-popup/add-edit-separate-branch-popup.component`, `BE` = `D:/ERP/STM ERP/STM_ERP_BACKEND/`,
`HR` = HeaderRepo.cs, `HS` = HeaderService.cs, `TR` = TransactionRepo.cs, `BR` = BranchRepo.cs. `NM` = `D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/node_modules/`.
Read-only DB helpers written by me in the work folder: `a2_check.sql`, `a2_hangfire.sql`, `a2_hangfire2.sql`, `a2_hangfire3.sql`, `a2_menu.sql`, `a2_menu2.sql`…`a2_menu6.sql`, `a2_abbr.sql`, `a2_dup.sql`, `a2_c56.sql` (all run on stm_prod via stmsql.py, 2026-11-21).
Versions checked: Angular 14.0.4 (Ivy), rxjs 6.5.4 (`LC_Frontend/package.json:25,80`), EF Core 9.0.5 + Npgsql EF 9.0.4 (`BE ERP.Repository/ERP.Repository.csproj:15,27`).

---

## A. Answers to the Writer's questions

### Q1 — what a non-Admin sees when pressing Update — PROVEN
- Backend: `BE ERP/Controllers/Files/BranchController.cs:100-103` `[Authorize(Roles = Admin + "," + SuperAdmin)]`; role claim = `ClaimTypes.Role` = `user.IRole.Name` (`BE ERP.Service/Services/Account/AccountService.cs:82`, `:654`). JWT scheme set at `BE ERP/Program.cs:433-449` with **no** `Events`/`OnForbidden`. grep `OnForbidden|UseStatusCodePages|Forbid` in `BE ERP` → only WhatsappInbox/NexupClient/UserSecurity hits, nothing global. Pipeline `Program.cs:582-593`: UseCors → UseAuthentication → UseAuthorization → UserSessionGuard (which only answers 401). So a non-Admin gets the default JwtBearer forbid: **HTTP 403 with an empty body**. No web.config in repo (`find -name web.config` → none).
- Frontend interceptor: only one (`FE app.module.ts:97-101` → `FE shared/interceptors/token.interceptor.ts`); it handles only `status === 401` (`:68-75`), everything else is re-thrown (`:76`).
- Angular 14 XHR backend: empty body with responseType json → `body = body !== '' ? JSON.parse(body) : null` (`NM @angular/common/fesm2015/http.mjs:1799-1805`), so `HttpErrorResponse.error === null` (`:1837-1839`).
- Component error callback `POP.ts:224-232`: `this.spinnerSave = false;` runs, then `Swal.fire({ text: error.error.message })` throws `TypeError` while building the argument → Swal never opens. rxjs 6.5.4 reports the thrown error asynchronously → global `ErrorHandlerService` (`FE shared/services/error-handler.service.ts:12-40`) which only writes to the browser console.
- **What the user sees:** nothing — no success toast, no error popup; the spinner stops, the form stays open, the Update button becomes clickable again. Nothing is saved.
- Same 403 also hits the zone list (`ZoneController.cs:172-173`, Admin/Super Admin only) whose subscribe has no error callback (`POP.ts:111-118`) → zone dropdown empty for non-Admins (console error only).

### Q2 — branches with empty Group Code — PROVEN (code + documented EF Core null semantics) / runtime SQL not captured
- Code `BE ERP.Repository/Repository/BlackList/BlackListRepo.cs:118-131`: `_branchGroup` is a **local variable** read from the DB (`.Select(x => x.GroupCode).FirstOrDefaultAsync()`), then `Branches.Where(x => x.GroupCode == _branchGroup)`. A captured local becomes a SQL parameter.
- grep `UseRelationalNulls` over BE *.cs (excl bin/obj) → 0 hits, so EF Core 9 uses C# null semantics: `nullableColumn == @param` is rewritten so that a null parameter matches `IS NULL` rows (EF Core's documented null-comparison behaviour; EF 9 also specialises the SQL per null parameter value). So a branch with NULL Group Code gets every other NULL-Group-Code branch added to its search list.
- DB (`a2_check.sql`): 28 branches have `GroupCode IS NULL`, **0** have `''`, 0 blank-with-spaces. So today all 28 no-group branches share one mobile directory pool.
- Extra trap found: if a user types a Group Code and then deletes it, the control value is `''` (input handler `POP.html:241`), so it is saved as empty string, which does **not** equal NULL → that branch would then match only other `''` branches.
- Confidence note: the null translation is framework behaviour, not app code; the owner can confirm with an EF SQL log if needed. The Point to confirm can now be phrased as fact.

### Q3 — any other path that refreshes `USER.branches` — PROVEN: none
- `USER` on sale popups = `jwtService.getUser()` (`br-cash-sale-popup.component.ts:311`) = localStorage key APP_USER (`FE shared/services/auth/jwt-auth.service.ts:562-563`; `ls` = `window.localStorage`, `FE shared/services/local-store.service.ts:7`).
- Writers of APP_USER: grep `APP_USER|dd33744015|setUserAndToken(|\.setUser(` over FE *.ts → only `jwt-auth.service.ts:261` (password sign-in), `:317` (OTP sign-in), `:423`/`:493` (sign-out, sets null), and `setUser()` `:640-643` which has **no callers**. `checkTokenIsValid` `:400-410` keeps `setUserAndToken` commented out. `borrowSessionFromOpenTab` `:142-160` copies only sessionStorage, not APP_USER.
- So branch details stay as of sign-in until the user signs out (closing the browser is not enough — it is localStorage). Advice "sign out and sign in again" stands.
- Extra finding: the list holds only the **signed-in user's** branches: Super Admin gets all (`AccountService.cs:123-125` → `UserRepo.cs:602-609`), others only assigned ones (`UserRepo.cs:553-561`); OTP sign-in (`AccountService.cs:683`, `VerifyToken`) always uses only assigned branches, even for Super Admin. `getBranchDetail` returns null when the invoice's branch is not in that list (`br-cash-sale-popup.component.ts:3066-3074`), and then POS ID/NTN/STRN are not printed (`:3268-3290` guard on `branchDetails?.…`).

### Q4 — FBR URL — PROVEN
`HR:5303-5305` local call commented out; `HR:5312` Bearer = branch token; `HR:5314` `PostAsync(FBR_URL.Cloud_URL, …)`; `BE ERP.Common/Enum/Enum.cs:7` Cloud_URL = FBR gateway "…/imsp/v1/api/Live/PostData". Live path confirmed.

### Q5 — who writes CustomerMobileDirectories — PROVEN
- grep `CustomerMobileDirector` over BE (excl Migrations) → writers: `HR:6649-6664` (inside `Insert`, `HR:5807`) calls `InsertOrUpdateCustomerMobileDirectory` (`HR:9144-9171`); and `HS:68-80` (`InsertOrUpdate(HeaderDVM)`, an import path) via `CustomerMobileRepo.cs:16-36`.
- Condition `HR:6650`: `Entity.Type == INV && MobileNumber not empty`. One row per (mobile, branch); an existing row is **overwritten** with the latest invoice's name/salesman/address/CNIC/NTN/STN/date (`HR:9146-9160`).
- Only on **insert** of an invoice (no call in the update path: grep `InsertOrUpdateCustomerMobileDirectory(` → only `HR:6652`). Not written by sale returns or sale orders (they are not INV). All branch sale screens insert through `HeaderRepo.Insert` (HS insert map: InsertBranchItemSale `HS:3307`, InstallmentSale_MPM `HS:3849`, CashSale `HS:4247`), so new branch invoices with a mobile number always feed it.

### Q6 — FBR Token / NTN / STRN letter case — PROVEN: the Writer's conclusion is only half right
- Listener order in Ivy: `ɵɵelementStart` → `createDirectivesInstances` → `invokeDirectivesHostBindings` (`NM @angular/core/fesm2015/core.mjs:11936-11942`, `ɵɵelementStart` body line +39). So DefaultValueAccessor's host `(input)` listener is registered **before** the template `(input)` listener → it fires first and copies the element text into the control; then `onInputChange` (`FE shared/services/data-store/globally-data-storage.service.ts:689-708`) upper-cases only `inputElement.value` (no patchValue, no new input event).
- Result: on each keystroke the control gets the box text as it is at that moment — which already holds the previous characters in CAPITALS. So:
  - **Pasted** in one go (one input event) → saved with original case. (Matches DB: 78/78 tokens contain lower-case, 34 changed via this screen — `a2_c56.sql`.)
  - **Typed** character by character → saved as capitals except the **last** character typed (e.g. typing `abc` saves `ABc`). Editing an existing token with two or more keystrokes also capitalises the whole token except the last typed character.
- Same applies to NTN and STRN (digits unaffected). Name, Abbreviation, Group Code patch the control themselves (`POP.html:51,110,241`), Description patches on blur (`:81`) — those end fully upper-case.
- Guide impact: tell users to **paste** the FBR token; add an owner point (box should not change case).

### Q7 — menu link of 01-012-020 — PROVEN: link is broken (goes to 404)
- Menu states not rewritten anywhere: tree built in `BE ERP.Service/Services/Menu/MenuService.cs:295-360` copying `State` as-is (`MenuRepo.cs:83-98`); grep FE services for `.state =|state.replace` → nothing.
- Prod rows (`a2_menu.sql`): 01-000-000 state '' ; 01-012-000 `files/basic-maintenance` ; 01-012-020 `files/branch-mnt-user`; other level-3 rows are `/type-maintenance` etc.
- Link formula level 3 `FE shared/components/sidenav/sidenav.template.html:79` (same in `header-top.component.html:49`) → `/files/basic-maintenance/files/branch-mnt-user`. Angular splits link strings on '/' and drops empty parts (`NM @angular/router/fesm2015/router.mjs:1878-1892`) — that is why `//type-maintenance` works. Routes: `files/basic-maintenance` loads FilesModule (`FE app.routing.ts:62-66`), whose route list has only `branch-mnt-user` (`FE views/files/files-routing.ts:214-218`), no `files/branch-mnt-user` → falls to `'**'` → `auth/404` (`app.routing.ts:214-217`).
- So 01-012-020 cannot open this screen; 01-011-000 / 01-014-000 / 04-017-000 (`utilities/branch-mnt-user`) and Settings 04-004-003 (`/settings//branch-maintenance` → `/settings/branch-maintenance`) do work.

### Q8 — where Part 1 is set — PROVEN
- Item.BMTurnoverPercentage_Part1 is written only by `PriceChangeRepo.UpdateTurnover_PriceList` (`BE ERP.Repository/Repository/PriceChange/PriceChangeRepo.cs:661-672`), called for Turnover Sheets of type POLICY on insert (`:3683-3687`), update (`:4103`) and by the pending-sheet job `UpdateTurnOverPendingSheetJob` (`:200-212`; recurring job "Update TurnOver Pending Sheet Job" is registered in prod Hangfire, `a2_hangfire2.sql`). Excel import of the sheet `PriceChangeController.cs:3604-3605`.
- Sale line copies Part 1 from the item list: e.g. `br-cash-sale-popup.component.ts:2351` / `:2407` (`result.bmTurnoverPercentage_Part1`); item list projection `ItemRepo.cs:1422,1633`.
- Extra: a Turnover Sheet of type COMMAND rewrites Part 1 on **already saved** sale lines in a date range (`PriceChangeRepo.cs:3689-3693` → `UpdateAllSalesTransactionsAccordingToUpdatedTurnoverSheet` `:3096`, `:3133-3135`); Part 2 is never rewritten there (whole-BE grep of `BMTurnoverPercentage_Part2` writers → only HS copies + BranchRepo).

### Q9 — Welfare Sheet with null Branch Account — PROVEN
`BE ERP.Repository/Repository/Employee/EmployeeRepo.cs:703-745`: rows are loaded with `ToListAsync()` (`:710-718`, `:722-730`), then `_employeeDetail.Select(...)` is LINQ-to-objects (deferred; runs when the result is serialised). `:738` `x.Branch.BranchAccount.Replace("13-50","91-11")` → NullReferenceException for any active non-HO branch (group "other branches", incl. not 001) whose BranchAccount is NULL and that has a welfare employee. An empty string `''` would not crash (gives `''`). Today only 029 (handled by the ternary) is empty among active branches (wf.sql / `a2_dup.sql`: 20 NULL accounts, all on in-active branches except 029).

### Q10 — FBR retry job — PROVEN: not registered in prod; leave it out of the guide
- Registration only inside the endpoint `BE ERP/Controllers/Utilities/MigrationController.cs:566-578` (`AddOrUpdate("Send All Failed Invoices Again To FBR", …, "0 0 * * * *")`). grep `RecurringJob.|AddOrUpdate|IRecurringJobManager` over BE excluding that controller → only DI registrations (`DependencyInjection.cs:118`, `Program.cs:282`); no startup registration.
- Prod Hangfire storage (schema "Hangfire", `Program.cs:96-106`): `recurring-jobs` set has 4 entries — Complaint Type Links Backfill Job, Send Installment Ledger To Customer Via Official Whatsapp Job, Update Price List On Shopify Job, Update TurnOver Pending Sheet Job — **no FBR job**; `Hangfire.job` has 0 rows invoking `SendAllFailedInvoicesAgainToFBR` (`a2_hangfire*.sql`). Do not write "retried automatically".

### Q11 — which screens `InsertBranchItemSale` covers; Part 2 on sale returns — PROVEN
- `BranchItemSale/Insert` → `InsertBranchItemSale` (`BranchItemSaleController.cs:53,116`) is called by the cash, credit, credit-card and installment sale popups (`branchItemSaleApiService.insert` at `br-cash-sale-popup…ts:1954`, `br-credit-card-sale-popup…ts:2122`, `br-credit-sale-popup…ts:2192`, `br-installment-sale-popup…ts:2562`); `BranchItemSale/InsertInstallmentSale` → also `InsertBranchItemSale` (`BranchItemSaleController.cs:426,488-490`) for "Installment Sale (I-)" (`br-separate-installment-sale-popup…ts:2603`); MPM installment → `InsertInstallmentSale_MPM` (`BranchInstallmentSaleMPMController.cs:318`). All have the Part 2 copy (method map: `HS:1450/1472/1608/1671/3298/3417/3832/3935/4238/4385`).
- Sale returns: **no** Part 2 copy in `InsertBranchItemSaleReturn` (`HS:4820-4831`) or its update (whole-file grep of `BMTurnoverPercentage_Part2 = _branchDetails` → 10 hits, none in return methods). The return line keeps whatever the screen sends: a return built from an invoice copies the invoice line's Part 1/Part 2 (`br-sale-return-popup.component.ts:1795-1868`), a line entered by hand gets 0 (`:2684-2685`, `:946-947`) → it takes **nothing** off the BM turnover.
- Also corrects claim 45: sale screens never take Part 2 from the item list — a newly picked item gets `bmTurnoverPercentage_Part2 = 0` (`br-cash-sale-popup.component.ts:2408`; grep `result.bmTurnoverPercentage_Part2` over FE transactions → 0 hits), so the server always fills new lines with the branch's **current** %, and fills any saved line whose Part 2 is 0 when the sale is edited (`HS:3292-3299`, `:3411-3418`).

### Q12 — does search match hidden fields like FBR token — PROVEN: yes
`SEP …component.ts:101-113`: keys of row 0 minus the last one. Newtonsoft camelCase output (`BE ERP/Program.cs:64-65`, nulls included by default) follows BranchVM order (`BE ERP.Common/ViewModel/Branch/BranchVM.cs:5-23`) → last key `users` is dropped; searched: code, name, description, abbreviation, zone, zoneCode, branchAccount, posId, **fbrToken, ntn, strn**, groupCode, bmTurnoverPercentage_Part2, changeLogs (array → "[object Object]"), status (1/2), userCount. Typing part of a token finds the row. (Typing "1" matches every Active row via status; "object" matches every branch with change history.)

---

## B. Claim-by-claim proofread

| # | Result | What I found | Correction |
|---|---|---|---|
| 1 | VERIFIED | `SEP html:8-52` (chips + search only), `:160-170` (Edit + History). `exportIEmployeeTableToExcel` `SEP ts:249` not referenced in html. | — |
| 2 | VERIFIED | diff (CRLF-stripped) of the two screens: list html differs only by Add New block (`branch-maintenance.component.html:8-14`, `PermissionArray[2]`), TS only comments/activity strings, popup .ts/.html identical. Menu 04-004-003 `/branch-maintenance` under `settings` (`a2_menu.sql`). | Add New also needs Admin/Super Admin to save (`BranchController.cs:149`). |
| 3 | VERIFIED | `SEP ts:142-155`. | — |
| 4 | VERIFIED | `BranchController.cs:102,149`; `Enum.cs:501-504`. | — |
| 5 | VERIFIED | `SEP ts:220` → `branch-maintenance.service.ts:42-45` → `BranchController.cs:42-51` (`[Authorize]`) → `BR:57-119` (no Where, OrderBy Code). | — |
| 6 | VERIFIED | `BR:65-81`, `:85-117`. | — |
| 7 | VERIFIED | `SEP html:11-36`, `SEP ts:74-118`. | See Q12 for searched fields. |
| 8 | VERIFIED | `SEP html:66-100`. | Also: all columns except Sr#/Action are sortable (`pSortableColumn`). |
| 9 | VERIFIED | `SEP html:196-201`. | — |
| 10 | VERIFIED | `SEP html:161`. | — |
| 11 | VERIFIED | `SEP html:165-169`; `POP.html:21-26`; popup columns `views/transactions/global-popups/change-history/change-history.component.html:74-109`. | Setting names appear as internal names (e.g. ZoneCode, BranchAccount, POSId, FBRToken, BMTurnoverPercentage_Part2) because `BR:234-245` logs those strings. |
| 12 | VERIFIED | `POP.ts:178`; `POP.html:48-53`. | — |
| 13 | VERIFIED | `BR:224-265` no Name line; no change → no Update, `SaveChangesAsync` 0; `BranchController.cs:119-128` Ok; `POP.ts:217-222`. | — |
| 14 | VERIFIED | grep `Branches\.(Update|AddAsync|Add\(|AddRange|Remove|Attach)|ExecuteUpdate|UPDATE "Branches"` → only `BR:219`, `BR:261` (+ commented DataMigrationRepo). | — |
| 15 | VERIFIED | `POP.ts:179`; `POP.html:77-83`. | — |
| 16 | VERIFIED | `POP.ts:180`; `POP.html:107-113`. | — |
| 17 | VERIFIED | `POP.ts:181,111-118`; `location-zone.service.ts:26-29`; `ZoneController.cs:19,172-178`; `ZoneRepo.cs:83-89`. | — |
| 18 | VERIFIED | `ZoneController.cs:173`; `POP.ts:112-117` no error callback. | Also: a saved zone is then shown blank (no matching option) — see D. |
| 19 | VERIFIED (incomplete) | `POP.ts:120-148`; `MasterController.cs:54-82` → `MasterRepo.cs:47-104`. | Missing: `MasterController.cs:73-78` runs `CheckBranches("029")` (`SecurityLayerService.cs:18-37`) because the popup never sets `security` → user without Head Office (029) in his branch list gets *User has no access to this branch!* as a 400, swallowed (no error callback `POP.ts:139-146`) → empty account list. Option text = `accountDescription` only (`POP.html:162-165`). |
| 20 | VERIFIED | `POP.ts:183`; `POP.html:180-185`. | — |
| 21 | VERIFIED | `POP.ts:184-186`; `POP.html:197-229`. | Case behaviour: see Q6. |
| 22 | VERIFIED | `POP.ts:187`; `POP.html:239-243`. | Cleared box saves `''`, not null (Q2). |
| 23 | VERIFIED | `POP.ts:190`; `POP.html:251-256`. | — |
| 24 | VERIFIED | `POP.html:262-274`; `POP.ts:202-213`. | — |
| 25 | VERIFIED | `POP.html:11-13`; `POP.ts:177`. | — |
| 26 | VERIFIED | `BR:233-257`; `ChangeLogUtil.cs:236-290`. | Status changes are logged too. |
| 27 | VERIFIED | `POP.html:131,161` (no value → undefined → property dropped from JSON → null in C#); `ChangeLogUtil.cs:247-264`. | — |
| 28 | VERIFIED | `HR:5154-5184` (FBR_STATUS `:5162-5165`, branch read `:5169-5173`, token trimmed `:5180`), Bearer `HR:5312`, POSID `HR:5194`. | — |
| 29 | VERIFIED | `HR:6724-6731` in `Insert` (`HR:5807`); `Enum.cs:242/244` (true in both builds), `:259`, `:936`. | NIS = "Installment Sale (I-)" and "Installment Sale (I-) (MPM)" (`BranchItemSaleController.cs:488`, `BranchInstallmentSaleMPMController.cs:316`; menu 02-021-008 / 02-021-010, `a2_menu3.sql`). Edits never re-send (only `HR:6731`, `:5076`, `:5117` call the upload). |
| 30 | VERIFIED | `HR:5162-5184`; `Enum.cs:53-55`. | Also E_NS-type "not send" when item code length check fails (`HR:5185-5188`). |
| 31 | VERIFIED | `daily-fbr-sale-report.component.html:111-120` (labels *POS Id Empty*, *FBR Token Empty*), `:213`, `:216` (Resend for status F/O); `HR:4997-4998`, `:5026-5027`, `HR:5108-5117`. | — |
| 32 | VERIFIED | `br-cash-sale-popup…ts:3268-3290`; equal counts of `"POS ID : "`, `"NTN : "`, `"STRN : "` in 15 files (grep -c). | — |
| 33 | VERIFIED | `HR:5196-5197` buyer NTN; whole-BE grep `-w STRN` (cs/cshtml/html/sql) → only Branch.cs, BranchVM, BR, UserRepo:559/606, AccountService:751. | — |
| 34 | VERIFIED | `br-cash-sale-popup…ts:3066-3074,3191`; `AccountService.cs:123-125,743-753`; `UserRepo.cs:553-561,602-609`; `jwt-auth.service.ts:261,317`. | Add: only the printing user's own branches are in that list (Q3). |
| 35 | VERIFIED | `BlackListRepo.cs:113-141,184`; `BlackListController.cs:105-110`; service `:47-51`; `br-cash-sale-popup…ts:1449-1478`. | Caller count is **17** files (9 popups, most in two copies), not 18. Salesman is filled only if he is an Active employee of the **current** branch (`BlackListRepo.cs:160-170`); CNIC/NTN starting with "-" are not filled (`:173-180`). |
| 36 | VERIFIED | `br-cash-sale-popup…ts:1456-1462`. | — |
| 37 | VERIFIED | `HR:1604,1700,1763,1913`; FE `.ts:863,909,966`, `:1013,1063`, `:1007,1070`; "Branch A/C:" labels in the three html files. | — |
| 38 | VERIFIED | `LedgerRepo.cs:1570-1617`; `Enum.cs:289`. | Extra: `_key` is a dictionary keyed by BranchAccount (`:1603-1611`) → two **active** branches with the same account (or both empty) make the report throw a duplicate-key error. Today none (`a2_dup.sql`). |
| 39 | VERIFIED | `EmployeeRepo.cs:703-745`; menu 02-010-002. | See Q9 (null → crash). |
| 40 | PARTLY WRONG | BM `HS:640-643` and SM `HS:685-688` check `Length < 3`, but Fix and Cash HO check `lastCode.Length == 0` (`HS:734-736`, `:778-780`) which never fires; a short account there fails with an index error, and a NULL account fails everywhere with a null-reference error (`.Split` on null `HS:640`). Check runs for **every** branch in the list, even with 0 amount (before `if amt != 0`). | "*Invalid A/C Code of Branch In Head Office!* only from the BM and SM parts, when the account has fewer than three '-' parts; an empty account gives a system error instead." Screen = "Emp Comm HO Auto JV" (02-015-002; `accounts.service.ts:81-83` → `AccountsController.cs:567`). |
| 41 | VERIFIED | `HR:1474` (GetPaymentReceiveStatus), `TR:6423`, `TR:9643/9696/9765/9853` (methods mapped by awk). | — |
| 42 | VERIFIED | `TR:583-600`; 67 `Company.ZoneCode/Zone` refs in TR; `BR:38-56`; 4 FE callers of `getBranchesByZoneCode(`. | Non-Super-Admin zone→branch picker shows only his own active branches in active zones (`BR:48-55`). |
| 43 | VERIFIED | `HR:911,1080,1310,4258,4478,4782,4833,5011`; `LedgerRepo.cs:1396,1634,2592` (methods mapped). | — |
| 44 | VERIFIED (wording) | `HR:1612`: `OrderNumber + " REC AT HO, FROM {abbr} ISS# {no} {dd/MM/yyyy}"`. | Remark **starts with the order number**; draft should say "contains". |
| 45 | PARTLY WRONG | Copy locations correct (`HS:1450…4385`, methods 1442/1462/1596/1657/3219/3310/3748/3888/4156/4311). Wrong part: "the line normally already carries the branch value from the item list" — sale popups set Part 2 = 0 on a newly picked item (`br-cash-sale-popup…ts:2408`, `:2352` keeps existing), grep of `result.bmTurnoverPercentage_Part2` in FE transactions → 0; ItemRepo `:1370/1576` value is unused by the sale screens. | "New lines arrive with 0 and the server fills the branch's current %; saved lines with a non-zero % keep it." |
| 46 | VERIFIED | `TR:9071-9075,9123-9127,9175-9179,9230-9236,7440-7444`. | — |
| 47 | VERIFIED | Both report components call the four endpoints (`bm-turnover-ho-comparison-report…ts:1350,1436,1502,1561`; `bm-turnover-comparison-report…ts:1347,1426,1479,1531`); `ReportController.cs:770,878`; menus 03-006-022 / 03-006-023. | Extra: "BM T/O HO Comparison Report" shows a **Br. T/O %** column = the branch's *current* % from this screen (`TR:9056,9067` Margin2 → `bm-turnover-ho-comparison-report…ts:237`). |
| 48 | VERIFIED (now proven by me) | `PriceChangeRepo.cs:661-672` called from `:212`, `:3686`, `:4103`. | Part 1 set by the Turnover Sheet (policy). |
| 49 | PARTLY WRONG | Lines with a saved non-zero % keep it (`HS:3295`), but a line whose Part 2 is 0 (e.g. sold while the branch % was 0, or a newly added line during edit) takes the **current** % when that sale is edited and saved again (`HS:3292-3299`, `:3411-3418`, `:4232-4239`, `:4379-4386`). Sale-order **insert** always overwrites (`HS:1447-1451`, `:1606-1609`). | "Changing the % affects new sale lines, and lines saved with 0 % if that sale is edited later." |
| 50 | VERIFIED | Spot-checked `TR:2205,4320,4862,6395,7360,7412,8255,9043,9097,9149,9201`; 63 `Company.Status` hits; `LedgerRepo.cs:1604`; `EmployeeRepo.cs:726`; `BR:121-143`. | — |
| 51 | VERIFIED | Only a column update `BR:245`. | — |
| 52 | VERIFIED | `POP.html:35`, `POP.ts:36-40`, `POP.html:285-294`, `POP.ts:90-92`. | Missing nuance: Enter on the Zone / Branch Account dropdown also saves (MatSelect does not stop propagation: `NM @angular/material/fesm2015/select.mjs:541-582` only preventDefault). |
| 53 | VERIFIED | `SEP ts:27-41`. | keydown listener is document-wide (also in the open form); right-click only inside the screen host. |
| 54 | VERIFIED | `POP.ts:196-199`, `:178-183`. | — |
| 55 | VERIFIED | `BR:201-222` (string max + 1, PadLeft 3); `POP.ts:163,189,208-213`. | "Highest + 1", not "next free" (gaps are not reused). |
| 56 | VERIFIED | Re-run: 79 / 52 / 27; GroupCode NULL 28; POS empty 37; active POS empty `029,031,046,059,065,067,081,084,085,089,090`; 20 NULL BranchAccount; 34 token changes; 78 tokens filled (`a2_check.sql`, `a2_c56.sql`). | — |
| 57 | PARTLY WRONG | See Q6: true only when the token is pasted in one action; typed tokens are saved in capitals except the last typed character. | Reword; add owner point. |

---

## C. Draft text problems (draft-en.md) with proposed replacements

### Front matter / §1
1. §1 para 2 "New branches are added from **Settings → Branch Maintenance**, which uses the same form plus an **Add New** button." — fine, but add the role rule: → "New branches are added from **Settings → Branch Maintenance**, which uses the same form plus an **Add New** button (shown with the Insert right; saving still needs the Admin or Super Admin role)."

### §2 Who uses it
2. "Head Office administrators." — not provable as a fact (only menu descriptions say HEAD OFFICE / ADMIN). → "The menu entries for this screen are marked for Head Office. Anyone with the View right can open the list, but **only a user with the Admin or Super Admin role can save a change**."

### §3 Before you start
3. "The branch's account must already exist at **Head Office** in Account Code Maintenance…" — menu name is **A/C Maintenance** (01-004-000, `a2_menu5.sql`) and the list needs Head Office access (claim 19 note). → "The branch's account must already exist for **Head Office** in **A/C Maintenance**, be **Active**, and lie between **13-50-001 and 13-50-999**. The list is filled only if Head Office (029) is one of your branches; otherwise it stays empty."
4. Missing: zone list needs Admin role. Add: "The zone list is filled only for an Admin or Super Admin."
5. "keep the branch's POS Id and FBR Token ready, exactly as FBR issued them." → add "**Paste** the FBR Token into its box. If you type it, the box turns the letters into capitals and the saved token will not match."

### §4 The list page
6. "The search looks through the values of each row." → "The search looks through every value of each row, including values that are not shown as columns, such as the FBR Token, NTN and STRN."
7. Missing: sorting and display of empty values. Add: "Click a column heading to sort by it. An empty value, or a POS Id / BM T/O % of 0, shows as —. The Zone column shows the zone name; the A/C Code column shows the account code."
8. "It lists who changed which setting, when, and the old and new value." → add "Settings are shown by their internal names, for example ZoneCode, BranchAccount, POSId, FBRToken, BMTurnoverPercentage_Part2."

### §5 Fields table
9. Branch Zone row → "Picked from the zone list (all zones, active or not). **Clear** removes it. The list is filled only for an Admin or Super Admin; for others it is empty and the saved zone shows blank."
10. Branch Account row → "Picked from the active Head Office accounts 13-50-001 to 13-50-999. The list shows only the account name (not the code); the search looks at the name. **Clear** removes it. The list is empty if Head Office is not one of your branches."
11. FBR Token row "The token FBR issued for this branch." → "The token FBR issued for this branch. Paste it — typing turns the letters into capitals and the token is saved that way (all but the last letter typed)."
12. NTN / STRN rows: add "Printed on the branch's sale invoices; not sent to FBR."
13. Group Code row "Any short code, turned into capitals." → "Any short code, turned into capitals. Branches with the same code share customer history (see below)."

### §5 "What each setting drives"
14. FBR paragraph "(not Head Office, and not on the new installment sale)" → "(not at Head Office, and not on the **Installment Sale (I-)** or **Installment Sale (I-) (MPM)** screens)". Add after "applies to the next invoice": "Only a newly saved invoice is sent; editing an invoice does not send it again."
15. "POS Id, NTN and STRN — the printed invoice" para → append: "They are taken from the branch details loaded when you signed in, and only for the branches you have access to. If the invoice's branch is not one of your branches, these three lines are not printed."
16. Group Code para: "it fills in the customer name, address, CNIC, NTN and salesman" → "it fills in the customer name, address, CNIC and NTN, and the salesman if he is still an Active employee of this branch." Add: "If the number is in the black list, the screen shows *The Mobile # is in Black List!!* instead. The customer history is updated every time a new sale invoice with a mobile number is saved; it keeps the latest details per mobile number per branch." Add: "Branches with **no** Group Code are treated as one group with each other."
17. "*REPEATED -* with the date and branch of the last record" — OK (date dd/MM/yyyy + branch Name, `BlackListRepo.cs:184`).
18. Commission JV bullet "The **branch-wise automated commission JV** posts…" → name the screen: "The **Emp Comm HO Auto JV** screen (branch-wise automated commission JV) posts…".
19. Shop Vs HO bullet → add "Two active branches with the same Branch Account, or two with none, stop this report with an error."
20. Abbreviation para "the remark for a branch's issue reads *REC AT HO, FROM (abbreviation) ISS# …*" → "the remark for a branch's issue contains *REC AT HO, FROM (abbreviation) ISS# …*".

### §6 Buttons and shortcuts
21. Enter row "Saves the form (same as **Update**)." → "Saves the form at once — even when **Update** is greyed out, and also when you press Enter on the Zone or Branch Account list. With nothing changed it still shows the success message."
22. Esc row → "Closes the form without saving and without asking." Add row: "✕ (top right) | Closes without saving." (Tooltip *Close (Esc Key)*.)
23. Ctrl+C row "Blocked on the list unless…" → "Blocked anywhere on this screen (also in the open form) unless you have both the Print and the Excel right. Right-click is blocked on the list under the same rule."

### §7 Rules the system checks
24. *Invalid A/C Code of Branch In Head Office!* row: "a branch's account is not in the form 13-50-xxx" → "Shown on **Emp Comm HO Auto JV** when a branch's account has fewer than three parts separated by '-' (checked for the BM and SM turnover parts). A branch with no account at all stops the JV with a system error instead." What to do: unchanged.
25. Last row "Update does not save, with no success message" → Message column: "(nothing appears)"; meaning: "Your role is not Admin or Super Admin. The server refuses the save; no success or error message appears and the form stays open."
26. Missing inline messages (exact text, `POP.html:58,62,87,91,117,189`): *Branch Name is required*, *Description is required*, *POS Id is required*, *Maximum length (40 characters) exceeded*, *Maximum length (10 characters) exceeded* — add as rows or one note ("shown under the box").
27. *Access Denied* row → "You opened the screen without the View right (or not from the menu)."

### §8 How the numbers are calculated
28. "**Part 1** is kept on the item." → "**Part 1** is kept on the item (set by the Turnover Sheet)."
29. "When a branch sale or sale order is saved, each line takes a copy of the branch's BM Turnover %." → "When a branch sale is saved, each new line takes the branch's current BM Turnover %. A line already saved with a % keeps it. (Sale orders take it on every first save.)"
30. "Sale returns are taken off." → "Sale returns are taken off when the return is made from the invoice (the return line carries the invoice line's %). A return line entered by hand carries 0 % and takes nothing off."
31. "**changing the BM Turnover % here affects new sales only**. Sales already saved keep the % they were saved with." → "**changing the BM Turnover % here affects new sale lines only**. Lines already saved keep their %, except lines saved with 0 %, which take the new % if that sale is edited and saved again." Add: "The **Br. T/O %** column of the BM T/O HO Comparison Report shows the branch's current % from this screen, even for past dates."

### §9 Common questions
32. "I changed the NTN… Sign out and sign in again." — correct; add "(closing the browser is not enough)".
33. "The new branch gets the next free three-digit code." → "The new branch gets the number after the highest existing code, in three digits."
34. "A branch's invoices are not reaching FBR." answer — fine; optionally add "If you typed the token, re-paste it (typing changes its letters to capitals)."

### §10 Related screens
35. "Account Code Maintenance" → "A/C Maintenance". Add "Emp Comm HO Auto JV — the branch-wise commission JV". "User privileges — assigning branches to users" — not traced by Writer or me (UNPROVEN which screen assigns branches); drop or move to Points to confirm.

### §11 Points to confirm
36. Group Code point → "**Branches with no Group Code.** 28 branches have no Group Code. In the mobile number look-up they are treated as one group, so they share customer history with each other. Is that wanted?"
37. Non-Admin point → add "…and the Branch Account list stays empty for users who do not have Head Office in their branches."
38. Branch Account point → "The Welfare Sheet (other branches) fails with a system error if an active branch with welfare employees has no Branch Account; the Emp Comm HO Auto JV fails if any listed branch has none; the Shop Vs HO Balance Report fails if two active branches have the same account or both have none. Should the account be required and unique?"
39. Menu point → add "01-012-020 (under Basic Maintenance) opens the 'page not found' page, because its link is built as /files/basic-maintenance/files/branch-mnt-user."
40. New point: "Typing in the FBR Token / NTN / STRN boxes turns letters into capitals; a typed FBR token is saved in capitals except the last letter. Should these boxes keep the exact text?"

---

## D. Missed fields / behaviour (my own pass over SEP .ts/.html and POP .ts/.html)

List page (`SEP`)
- Column sorting on Code, Name, Description, Abbre, A/C Code, Zone, POS Id, Group Code, BM T/O %, Status (`SEP html:69-98`).
- Empty/zero display "—" for Abbre, A/C Code, Zone, POS Id (0 too), Group Code, BM T/O % (0 too) (`:119-148`); Zone shows zone **name** (`BR:70`), A/C Code shows the code.
- Row tooltips (name/description/zone), "No More Data..." last row (`:172-174`), "Loading data…" / "No records to display" (`:181-189`), chips disabled while loading (`:13,21,29`), search placeholder *Search code, name, description, zone…* and ✕ clear icon (`:47-50`).
- Load error: `toastr.error(error.error.message)` (`SEP ts:230-235`) — shows the server message on a 400; on an empty-body error it throws and shows nothing.
- After a save the list reloads and keeps the chip + search filter (`SEP ts:209`, `:225`).
- `onSearchClick()` runs even when access is denied (before navigation) (`SEP ts:145-156`) — not user-visible.

Form (`POP`)
- Char counters Name n/40, Description n/40, Abbreviation n/10 (orange near limit) (`POP.html:42-45,71-74,101-104`).
- Inline messages: *Branch Name is required*, *Description is required*, *POS Id is required*, *Maximum length (40 characters) exceeded* (Name, Description), *Maximum length (10 characters) exceeded* (Abbreviation). Two inline messages can never appear (no required validator): *Branch Zone is required* (`:137-140`), *Branch Account in Head Office is required* (`:168-171`).
- Header: "Code: xxx" (edit) / "Create a new branch record" (add) (`:11-16`); ✕ close button with tooltip *Close (Esc Key)* (`:27-29`); header Change History button (Admin/Super Admin, logs exist) (`:21-26`).
- Footer hint "Press Enter to update/save" (`:281-283`); Close disabled while saving (`:285`).
- POS Id and BM Turnover % select all text on focus (`:183,254`); both `type=number` (decimals/negatives can be typed; POS Id is int on server — a decimal would fail model binding with a 400 that has no `message`, so the error popup would show only "Error"; not traced further).
- Status switch hint *Active and visible* / *Inactive and hidden* and label Active/Inactive (`:266-272`).
- Dialog cannot be closed by clicking outside (`SEP ts:191` disableClose).
- **Enter on a dropdown saves** (claim 52 note); **Enter with no change** saves and shows success.
- **Branch Account list needs Head Office branch access** (`MasterController.cs:73-78`, `SecurityLayerService.cs:18-37`) — not in Writer's trace.
- Non-Admin / non-HO user: saved Zone and Branch Account show **blank** (value kept but no matching option), save still sends the old codes.
- FBR Token/NTN/STRN case behaviour (Q6).
- Cleared Group Code / Abbreviation are saved as `''` (input handlers patch the value); on Add, an untouched Abbreviation is saved NULL. NULL abbreviation would break Item Receive Auto remarks (`HR:1612` `.Trim()` on null, client-side projection) — today 0 NULL abbreviations (`a2_abbr.sql`); low priority.
- Other readers of these columns not in the trace: BM T/O HO Comparison Report "Br. T/O %" column = branch current Part 2 (`TR:9056,9067`, FE `…ho-comparison-report…ts:237`); Shop Vs HO duplicate-key failure (`LedgerRepo.cs:1603-1611`).

---

## E. Verdict

- Claims: **53 verified** (incl. 48 now proven), **0 wrong**, **4 partly wrong** (40, 45, 49, 57), **0 unproven**.
- Questions: Q1–Q12 all answered from code/DB (Q2 rests on documented EF Core null semantics, stated as such).
- Overall: solid, well-traced draft; the main fixes are the BM-turnover copy rules (45/49 + sale returns), the FBR-token typing trap (57), the Head-Office-access condition on the Branch Account list, Enter-on-dropdown saving, the broken 01-012-020 menu link, and exact screen names (A/C Maintenance, Emp Comm HO Auto JV, Installment Sale (I-)/(MPM)).
