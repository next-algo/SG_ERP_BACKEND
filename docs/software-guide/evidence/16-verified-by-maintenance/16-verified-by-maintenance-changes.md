# Changes: 16-verified-by-maintenance

Path keys as in the check file: FE, BE, LIST / POP = Verified By list and popup (folder `verfied-by-maintenance`), REPO = `VerificationRepo.cs`,
CUST = customer popup .ts, BOOK = customer booking popup .ts, GS = `FE views/utilities/global-settings/global-settings.component.html`.
Prod reads re-run on 2026-11-28 (`menu2.sql`, `menu4.sql`, `menu5.sql`, `cust.sql`, `gv.sql`, `gv2.sql`).

## Fix list

1. APPLIED. Route `/files/basic-maintenance/verified-by-maintenance`. Proof: menu2.sql (01-000-000 State empty, 01-012-000 `files/basic-maintenance`, 01-012-013 `/verified-by-maintenance`); sidenav.template.html:79; app.routing.ts:62-66; files-routing.ts:65-68.
2. APPLIED. `mcode: 01-012-013` (menu2.sql).
3. APPLIED. CUST:447 (`verificationCode` required); BOOK:410 (`verificationCode` required); ReportService.cs:1671-1696. "before a sale is booked" removed (unproven).
4. APPLIED. LIST.ts:134-139; LIST.html:8, 118-129.
5. APPLIED. LIST.html:51-54 (Refresh commented out), :57, :241 (html identical to Regional Manager except comment and Add tooltip — diff run).
6. APPLIED. LIST.html:83-93.
7. APPLIED. POP.ts:47; REPO:56-75 (`IgnoreQueryFilters` :59); POP.html:11-13, 29, 37.
8. APPLIED. POP.html:62-63.
9. APPLIED. POP.html:78 (toggle Edit/View only); new form status: POP.ts:97 `status = true` → :134-136 `ACTIVE` (REPO:76-90 does not force it; wording "is saved as Active" without "always" kept from the Checker); CUST:915 and BOOK:630 `filterDescription = null` → REPO:29-32 Active only; installment-recovery-report.component.ts:574, daily-installment-sale-report.component.ts:608, verify-by-performance-summary.component.ts:423 load with `"All"`.
10. APPLIED. LIST.ts:222, 247 (`text: "You want to delete this Verified By"`), Confirm; REPO:21-26, 78-81 (deleted codes block reuse); POP.html:107, 26; POP.ts:30-34.
11. APPLIED. POP.ts:120-123, 112; POP.html:60-65 (no `maxlength` attribute).
12. APPLIED-MODIFIED. Added the inline *Code already exists* note for an incomplete code and "Type all three digits". Proof: POP.ts:211-219; POP.html:47-49 (popup .ts/.html identical to Regional Manager except names — diff run). Rest as given: POP.ts:233; REPO:21-26, 80.
13. APPLIED-MODIFIED. Copy row: "without having both the Print and the Excel right" + "Right-click is blocked too". Proof: LIST.ts:30, 36-42. Access Denied as given: LIST.ts:127-139.
14. APPLIED. Verify By Perf Summary groups on `Verify` (ReportService.cs:1671-1696); Installment Recovery has only a *Verify By:* filter (installment-recovery-report.component.html:256-275; HeaderRepo.cs:4226); Installment Sale Report filter (daily-installment-sale-report.component.html:205-210; HeaderRepo.cs:956-958).
15. APPLIED-MODIFIED. Added "→ Files Settings" to the Global Settings path so it can be found. Setting keys and rights checked: `customerVerificationCode: '001'` and `bookingVerificationCode: '001'` (transaction-checks.config.ts:313, 316), key `TRANSACTION_CHECKS` (:237), no prod row (gv.sql / gv2.sql re-run: 0 rows) so 001 applies today; Global Settings nav item *Files Settings* (GS:47-52), rows *Customer — Verified By* (GS:3740-3750) and *Booking — Verified By* (GS:3775-3785), each select `[disabled]="USER.roleName != 'Admin' && USER.roleName != 'Super Admin'"`; Save bar Admin/Super Admin only (GS:3692-3693). Record name `001= NEW ACCOUNT` (gv.sql). Forms start on it: CUST:447, 459-461; BOOK:410, 418-420.
16. APPLIED. BOOK:410; menu5.sql 01-010-000 `Customer Booking`.
17. APPLIED. menu4.sql 03-011-004, 03-011-001.
18. APPLIED. menu4.sql 03-011-008 `Verify By Perf Summary`, 03-011-011 `Cust Booking Verify By Wise` (fixes parity P1).

Also changed (forced by fix 15): POC note now reads "001= NEW ACCOUNT" (exact record name, gv.sql). The open POC question is kept (not answerable from code).

## Missed behaviour added
- Inline *Code already exists* when the code is incomplete (Checker missed #5) — fix 12.
- Right-click blocked without Print/Excel right — fix 13.
- Not added: the Add / Update success toasts (*New Verified By Added Successfully!*, *Verified By (code) Updated Successfully!*, POP.ts:163,145) — they are correctly named and need no warning.

## New claims

- Verified By field on every customer and booking, filled from this list — CUST:447,915; BOOK:410,630.
- View / Insert / Edit rights; Super Admin delete — LIST.ts:134-139; LIST.html:8,118-129.
- Search on loaded list; footer total; no Refresh — LIST.html:51-57,241.
- Columns Sr#, Code, Name, Status, Action — LIST.html:83-93.
- Next code counts deleted codes; code checked on leaving box; Code box hidden in Edit — REPO:56-75; POP.html:29,37,11-13.
- Name in capitals — POP.html:62-63.
- Status only in Edit; new saved Active; In-Active not on Customer Maintenance / Customer Booking, still in report filters — POP.html:78; POP.ts:97,134-136; CUST:915; BOOK:630; REPO:29-32; installment-recovery-report.component.ts:574.
- Delete confirm + Confirm; deleted code not reusable — LIST.ts:242-261; REPO:21-26,78-81.
- Save greyed until change; Enter saves; Esc closes — POP.html:107,26; POP.ts:30-34.
- *Mandatory Fields Required!* on Enter, also name > 40 — POP.ts:120-123,112.
- *Code already exists* note when incomplete — POP.ts:211-219; POP.html:47-49.
- *Access Denied*; copy toast; right-click blocked — LIST.ts:127-139, 28-42.
- Verify By Perf Summary groups by verifier; Recovery + Sale Report filter — ReportService.cs:1671-1696; HeaderRepo.cs:4226, 956-958.
- Defaults in Global Settings → Files Settings, Admin / Super Admin only — GS:47-52, 3740-3750, 3775-3785, 3692-3693; transaction-checks.config.ts:313,316.
