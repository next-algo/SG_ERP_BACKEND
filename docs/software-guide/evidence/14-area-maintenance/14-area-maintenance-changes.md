# Changes: 14-area-maintenance

Path keys as in the check file: FE, BE, LIST / POP = Area list and popup, REPO = `AreaRepo.cs`, CUST = customer popup .ts,
RMREPO = `BE ERP.Repository/Repository/Basic/RegionalManager/RegionalManagerRepo.cs`. Prod reads re-run on 2026-11-28 (`menu2.sql`, `menu4.sql`, `cust.sql`, `names.sql`).

## Fix list

1. APPLIED. `screen: Area Manager Maintenance`. Proof: menu2.sql 01-012-012 Name `Area Manager Maintenance`.
2. APPLIED. `route: /files/basic-maintenance/area-maintenance`. Proof: menu2.sql States (01-000-000 empty, 01-012-000 `files/basic-maintenance`, 01-012-012 `/area-maintenance`); sidenav.template.html:79; app.routing.ts:62-66; files-routing.ts:55-58.
3. APPLIED. `mcode: 01-012-012` (menu2.sql).
4. APPLIED. Title `# Area Manager Maintenance` (en) / `(ایریا مینیجر مینٹیننس)` (ur). files-routing.ts:58.
5. APPLIED-MODIFIED. The Checker's line "named after an area manager or a group of accounts … not after a place" was rewritten to say only what the stored names are, as instructed: "each name is a person's name (some with a phone number) or a group name such as "13=NEW ACCOUNT" or "19= VEHICLE A/C BAD DEBITS"; none is the name of a place". Examples are quoted exactly as stored (with the code prefix). "area manager" as a role was not asserted for each name. Proof: names.sql re-run on prod: 26 rows; group names in rows 11 `11=DOCTOR SB. LIST`, 13 `13=NEW ACCOUNT`, 15/17 `… D-GROUP`, 19 `19= VEHICLE A/C BAD DEBITS`, 22 `22= ZERO COLLECTION GROUP`, 25 `25 = ZERO COLLECTION GROUP F&S TEAM`; rows 18, 20, 21 carry a phone number; the rest are person names; no place names. Rest of the fix as given: CUST:431 (area optional), cust.sql (24,862 of 100,604 live customers no area; 7 areas no manager), Area.cs:15, HeaderRepo.cs:4224-4225.
6. APPLIED. LIST.ts:155-160; LIST.html:9, 137-148.
7. APPLIED. POP.ts:165 (required); POP.ts:119 `filterDescription = null` → RMREPO:31-33 Active only; POP.html:99-102 **+** button (hidden in View); POP.ts:328-334 new manager added to list and patched into the field.
8. APPLIED. LIST.html:52-55 (Refresh commented out), :59 placeholder `Search code, description, manager…`, :137-148 row buttons, :272 `Total:`; LIST.ts:98-121 filters loaded rows.
9. APPLIED. LIST.html:118-126 (`—` when `regionalManagerName` is empty).
10. APPLIED. POP.ts:58 (2-digit mask); REPO:61-80 (`IgnoreQueryFilters` :64); POP.html:35 `(blur)`; POP.ts:260-304; POP.html:30 (Code box only for new), :12-14 (`Code: …` under heading).
11. APPLIED. POP.html:57-60 counter `n/40`; :63 `maxlength="40"`; :64-65 `toUpperCase()`.
12. APPLIED. POP.ts:119 → RMREPO:31-33.
13. APPLIED. POP.html:112 (toggle Edit/View only); REPO:92 (insert forces Active); CUST:875 `filterDescription = null` (area list) → REPO:33-35 Active only; installment-recovery-report.component.ts:611 `'All'` (area filter list).
14. APPLIED. LIST.ts:245, 267-283 (`You want to delete this Area`, Confirm, `Area (code) Deleted Successfully!`); REPO:22-27, 84-87 (deleted codes block reuse); POP.html:139 (Save disabled while `formChanges == false`), :27 Enter; POP.ts:35-39 Esc.
15. APPLIED. POP.ts:196 `'Regional Manager (' + this.data.data.code + ') Updated Successfully!'`; POP.ts:214 `'New Regional Manager Added Successfully!'`.
16. APPLIED. POP.ts:171-175; POP.html:27 (Enter); POP.html:139 (button disabled while invalid).
17. APPLIED-MODIFIED. "also shows while the code is not complete" changed to "also shows if you leave the box with only one digit typed", because the check runs only on blur. Proof: POP.html:35 `(blur)="checkCodeAvailability($event)"`; POP.ts:262,267-270 (underscore → `codeAvailability = false`); POP.html:44-46; POP.ts:284; REPO:86.
18. APPLIED. Row removed (en + ur). POP.html:63 `maxlength="40"` stops input at 40; the 40-limit is covered in the field table (fix 11).
19. APPLIED-MODIFIED. Copy row wording: "without having both the Print and the Excel right" + "Right-click is blocked too". Proof: LIST.ts:30 condition `PermissionArray[3] == false || PermissionArray[4] == false`; LIST.ts:36-42. Access Denied row as given: LIST.ts:148-160.
20. APPLIED. Area.cs:15; CUST:431; HeaderRepo.cs:4277-4278.
21. APPLIED. Verified the report queries myself: Installment Recovery filters on `x.customer.Area.RegionalManagerCode` (HeaderRepo.cs:4225) and reads `RegionalManagerCode/Name = x.customer.Area.RegionalManager…` at run time (HeaderRepo.cs:4277-4278); Instal. Performance Comp and Collector / Verify By Perf Summary group on that same result (ReportService.cs:1567-1614, 1671-1696, all call `InstallmentRecovery_FromInstallmentTable`, HeaderRepo.cs:4172); Installment Sale Report filter uses `c.Area.RegionalManagerCode` on the customer (HeaderRepo.cs:950-952). The area-to-manager link is stored only in `Areas.RegionalManagerCode` (Area.cs:15); no sale, receipt or installment row stores it (grep of `RegionalManagerCode|AreaCode|CollectorCode|VerificationCode` in BE ERP.Repository/Model/Domain finds only Area.cs, Customer.cs, CustomerBooking.cs); AreaRepo.Update overwrites it with no log (REPO:139-144). So old periods move to the new manager.
22. APPLIED. en `- Regional Manager — …`; ur `- Regional Manager — وہ مینیجر جن سے یہ اسکرین جڑتی ہے۔` (parity P1). menu2.sql 01-012-011.
23. APPLIED. menu4.sql 03-011-004 `Installment Recovery`.
24. APPLIED-MODIFIED. (a) Group-records question reworded without judgement: "Some area records carry a group name instead of a person's name (…). Please confirm how these group records are meant to be used, so the guide can explain them." Proof: names.sql. (b) Bug line kept after my own check: POP.ts:354 filters `bank.description.toLowerCase()`, but the manager list is `RegionalManagerVM` with only `Code`, `Name`, `Status` (BE ERP.Common/ViewModel/Basic/RegionalManagerVM.cs:5-8; mapped in RegionalManagerService.cs:24-27, returned as-is by RegionalManagerController.cs:44-57). `description` is undefined, so `.toLowerCase()` throws on the first typed letter and `filteredManagers` is never updated (POP.ts:340-356, fired from POP.ts:95-99). Wording says "drop-down" instead of "list". No Urdu change (POC not in Urdu, as in reference ur/22).

## Missed behaviour added
- None beyond the Checker's list (all of its missed items 1-11 are covered by fixes 6-19; item 7 = POC bug line).

## New claims

- Stored area names are person names (some with phone) or group names; none is a place — names.sql (prod, 26 rows).
- Customer area optional; some areas without manager — CUST:431; Area.cs:15; cust.sql.
- View / Insert / Edit rights; Super Admin delete — LIST.ts:155-160; LIST.html:9,137-148.
- Regional Manager required; only Active managers listed; **+** adds and selects the new one — POP.ts:119,165,328-334; RMREPO:31-33; POP.html:99-102.
- Search *Search code, description, manager…* on loaded list; footer total; no Refresh — LIST.html:52-55,59,272; LIST.ts:98-121.
- Manager column shows — when empty — LIST.html:118-126.
- Next code counts deleted codes; code checked on leaving the box; Code box hidden in Edit — REPO:61-80; POP.html:30,35,12-14.
- Name counter n/40, stops at 40, capitals — POP.html:57-65.
- Status only when editing; new always Active; In-Active area not on Customer Maintenance, still in report filters — POP.html:112; REPO:92; CUST:875; REPO:33-35; installment-recovery-report.component.ts:611.
- Delete confirm text / Confirm / toast; deleted code not reusable — LIST.ts:267-283; REPO:22-27,84-87.
- Save greyed until change; Enter saves; Esc closes — POP.html:139,27; POP.ts:35-39.
- Save toasts say "Regional Manager" — POP.ts:196,214.
- *Mandatory Fields Required!* on Enter with a required field empty — POP.ts:171-175.
- *Code already exists* also after leaving the box with one digit — POP.ts:262-270; POP.html:44-46.
- *Code Already Exist!* from server — REPO:86.
- *Access Denied* — LIST.ts:148-160. *You are Not Allowed to Copy the Content!*, right-click blocked — LIST.ts:28-42.
- Reports always use the area's current manager; old periods move; old link not kept — HeaderRepo.cs:4225,4277-4278,950-952; ReportService.cs:1595-1614; Area.cs:15; REPO:139-144.
- POC: drop-down search does not filter — POP.ts:354 vs RegionalManagerVM.cs:5-8.
