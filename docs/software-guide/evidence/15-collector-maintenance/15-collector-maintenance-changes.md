# Changes: 15-collector-maintenance

Path keys as in the check file: FE, BE, LIST / POP = Collector list and popup, REPO = `CollectorRepo.cs`, CUST = customer popup .ts,
GS = `FE views/utilities/global-settings/global-settings.component.html`. Prod reads re-run on 2026-11-28 (`menu2.sql`, `menu4.sql`, `menu5.sql`, `cust.sql`, `gv.sql`, `gv2.sql`).

## Fix list

1. APPLIED. Route `/files/basic-maintenance/collector-maintenance`. Proof: menu2.sql (01-000-000 State empty, 01-012-000 `files/basic-maintenance`, 01-012-008 `/collector-maintenance`); sidenav.template.html:79; app.routing.ts:62-66; files-routing.ts:59-63.
2. APPLIED. `mcode: 01-012-008` (menu2.sql).
3. APPLIED-MODIFIED. Added "(some older customers have none)" so the sentence is not over-general (Checker #2 note). Proof: CUST:434 `Validators.required`; cust.sql re-run: 563 of 100,604 live customers have no collector. "the people who collect installments" removed (Checker #1, unproven: the table holds only Code + Name, and 013 is `013= NEW ACCOUNTS`, gv.sql).
4. APPLIED. LIST.ts:153-158; LIST.html:8, 118-129.
5. APPLIED. LIST.html:51-54 Refresh commented out; :57 `Search code, name…`; :241 `Total:` (list html identical to Regional Manager except the comment and the Add tooltip — diff run).
6. APPLIED. LIST.html:83-93 heading `Name`.
7. APPLIED. POP.ts:47 mask; REPO:59-78 (`IgnoreQueryFilters` :62); POP.html:29, 11-13, 37 `(blur)`.
8. APPLIED. POP.html:62-63 `toUpperCase()`.
9. APPLIED. POP.html:78; REPO:90 insert forces Active; CUST:895 `filterDescription = null` → REPO:24-26 Active only; installment-recovery-report.component.ts:593 and daily-installment-sale-report.component.ts:588, collector-collection-report.component.ts:359, collector-performance-summary.component.ts:548 all load collectors with `"All"`.
10. APPLIED. Toast strings checked in code, exactly: `this.toastr.success('Regional Manager (' + this.data.data.code + ') Updated Successfully!');` (POP.ts:146, Edit) and `this.toastr.success('New Regional Manager Added Successfully!');` (POP.ts:164, Add). Delete confirm `text: "You want to delete this Collector"` (LIST.ts:267), Confirm button; REPO:55, 62, 84 (deleted codes block reuse); POP.html:107, 26; POP.ts:30-34.
11. APPLIED. POP.ts:121-124, 113; POP.html:60-65 (no `maxlength` attribute).
12. APPLIED-MODIFIED. Added that the inline note *Code already exists* also shows if the box is left with fewer than three digits, and "Type all three digits". Proof: POP.ts:212-221 (underscore → `codeAvailability = false`); POP.html:47-49. Rest as given: POP.ts:234; REPO:52-57, 84.
13. APPLIED-MODIFIED. Copy row: "without having both the Print and the Excel right" + "Right-click is blocked too". Proof: LIST.ts:30 (`[3] == false || [4] == false`), LIST.ts:36-42. Access Denied row as given: LIST.ts:146-158.
14. APPLIED. Collector Perf Summary groups per collector (BE ERP.Service/Services/Report/ReportService.cs:1567-1592); Collector Collection Report lists receipts (CRV/CPV/BPV/BRV Ledgers) with the customer's current collector (BE ERP.Repository/Repository/Ledger/LedgerRepo.cs:2573-2600); Installment Recovery filter installment-recovery-report.component.html:379-398 + HeaderRepo.cs:4223; Installment Sale Report filter daily-installment-sale-report.component.html:180-200 + HeaderRepo.cs:953-955.
15. APPLIED. Traced myself: LedgerRepo.cs:2586 filter on `x.Customer.CollectorCode` and :2595-2596 output `x.Customer.CollectorCode / Collector.Name`; HeaderRepo.cs:4223 filter and :4268-4269 output `x.customer.CollectorCode / Collector.Name`; ReportService.cs:1574 groups on that output. `CollectorCode` is stored only on `Customers` (BE ERP.Repository/Model/Domain/Customer.cs:38; grep of Domain finds no other entity with it), so no receipt keeps the collector it was collected under. Only writers: CustomerRepo.cs:52 (import/upsert) and :222 (customer edit). In-Active not offered: CUST:895.
16. APPLIED. menu4.sql 03-011-004 `Installment Recovery`.
17. APPLIED. Setting key and rights checked: default `customerCollectorCode: '013'` (FE shared/config/transaction-checks.config.ts:312), stored under global key `TRANSACTION_CHECKS` (transaction-checks.config.ts:237); prod has no `TRANSACTION_CHECKS` row (gv.sql, gv2.sql re-run: 0 rows), so the code default 013 applies today. Global Settings → **Files Settings** (GS:47-52 nav item), card *Customer & Booking — New Record Defaults*, row *Customer — Collector* (GS:3723-3737); the select is `[disabled]="USER.roleName != 'Admin' && USER.roleName != 'Super Admin'"` (GS:3735) and the Save / Defaults / Discard bar shows only for Admin or Super Admin (GS:3692-3693). Name `013= NEW ACCOUNTS` (gv.sql). Old customer with no collector also gets it: CUST:434 `item.collectorCode || default`, CUST:456-458. Modified only by adding "→ Files Settings" to the path so the user can find it.
18. APPLIED. menu4.sql 03-011-004, 03-011-001.
19. APPLIED. menu4.sql 03-011-007 `Collector Perf Summary`.

Also changed (forced by fix 17): POC note now reads "013= NEW ACCOUNTS" (exact record name, gv.sql). The open POC question is kept (business practice, not answerable from code).

## Missed behaviour added
- Inline *Code already exists* when the code is incomplete (Checker missed #6) — in fix 12.
- Right-click blocked without Print/Excel right — in fix 13 (LIST.ts:36-42).

## New claims

- Collector required on Customer Maintenance; some older customers have none — CUST:434; cust.sql.
- View / Insert / Edit rights; Super Admin delete — LIST.ts:153-158; LIST.html:8,118-129.
- Search box on loaded list; footer total; no Refresh — LIST.html:51-57,241.
- Columns Sr#, Code, Name, Status, Action — LIST.html:83-93.
- Next code counts deleted codes; code checked on leaving box; Code box hidden in Edit — REPO:59-78; POP.html:29,37,11-13.
- Name in capitals — POP.html:62-63.
- Status only in Edit; new always Active; In-Active not on Customer Maintenance but in report filters — POP.html:78; REPO:90; CUST:895; installment-recovery-report.component.ts:593.
- Delete confirm text + Confirm; deleted code not reusable — LIST.ts:262-281; REPO:52-57,84.
- Save greyed until change; Enter saves; Esc closes — POP.html:107,26; POP.ts:30-34.
- Save toasts say "Regional Manager" — POP.ts:146,164.
- *Mandatory Fields Required!* on Enter, also name > 40 — POP.ts:121-124,113.
- *Code already exists* note when incomplete — POP.ts:212-221; POP.html:47-49.
- *Access Denied*; copy toast; right-click blocked — LIST.ts:146-158, 28-42.
- Collector Perf Summary totals per collector; Collector Collection Report lists receipts under the customer's collector; Recovery + Sale Report filter — ReportService.cs:1567-1592; LedgerRepo.cs:2573-2600; HeaderRepo.cs:4223, 953-955.
- Moving a customer moves all of that customer's past collections in reports — LedgerRepo.cs:2586,2595-2596; HeaderRepo.cs:4223,4268-4269; Customer.cs:38.
- Customers move only by editing each one — CustomerRepo.cs:222 (and :52 import).
- Form starts on 013, also when editing an old customer with none — CUST:434,456-458.
- Default set in Global Settings → Files Settings, *Customer — Collector*; only Admin / Super Admin can change — GS:47-52, 3723-3737, 3692-3693; transaction-checks.config.ts:312.
