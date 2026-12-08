# Changes — 20-designation-maintenance

Path legend: as the check file (GL, GP, ER, EMP, MEM). UF = FE views/user/user-ngx-table/add-edit-user-form/add-edit-user-form.component.html.
List and popup are copies of the Department ones (re-diffed 28 Nov 2026: only names, icons, toasts and log texts differ).

Summary: 13 items — APPLIED 12, APPLIED-MODIFIED 1, REJECTED 0.

## Fix list

1. APPLIED — mcode 01-012-009. Proof: menu.sql re-run.
2. APPLIED — SALES OFFICER, BRANCH MANAGER, SALES MANAGER; Files + HR forms. Proof: dd.sql / dd2.sql re-run (035 SALES OFFICER, 007 BRANCH MANAGER, 040 SALES MANAGER); EMP.html:275; MEM.html:314.
3. APPLIED — no Refresh; Insert right. Proof: GL.html:8, 51-54.
4. APPLIED — "Description" column; rights. Proof: GL.html:88,118,122,126.
5. APPLIED — Code text. Proof: GP.html:12,29,37; ER:1377-1396 (IgnoreQueryFilters), ER:1338-1350 (Code not updated).
6. APPLIED — capitals. Proof: GP.html:62-63.
7. APPLIED — Mandatory also > 40. Proof: GP.ts:113,121-124.
8. APPLIED — *Code Already Exist!* row. Proof: ER:1321-1324, ER:1398-1403.
9. APPLIED — User Maintenance → Privileges. Proof: um.sql; UF:426.
10. APPLIED — salary/commission answer reduced to the provable negative; Urdu Q restored. Proof: whole-BE grep `DesignationCode|.Designation` (ERP, ERP.Service, ERP.Repository, ERP.Common; 28 Nov 2026): only display (HRPolicyRepo.cs:875, LeaveRepo.cs:1144,1259, LeaveLedgerRepo.cs:528, MasterEmployeeRepo.cs:238,424,453,916), filters (AttendanceRecordRepo.cs:479,582-593,707-716; AttendanceEODRepo.cs:261,273; EmployeeDashboardRepo.cs:145; MasterEmployeeRepo.cs:586-630,667-670,1108), save/change-log (EmployeeRepo.cs:907; MasterEmployeeRepo.cs:107) and data migration — no salary or commission rule.
11. APPLIED — In-Active still listed. Proof: EMP.ts:1214, MEM.ts:2878 (`"null"`), ER:1294-1296 (filters only "1"/"2").
12. APPLIED — Master Employee Maintenance in related screens. Proof: MEM.html:314.
13. APPLIED-MODIFIED — Urdu Points section added with the In-Active reviewer point (check §4) instead of "nothing open"; same point put in EN section 8. Proof: item 11.

## Missed behaviour added (check §3)
- §3.4 Save off until change + valid, Enter saves — GP.html:26,107 (same lines as Department, diff identical).
- §3.7 Delete no in-use check — GL.ts:270-271 (status 5 via update), ER:1338-1354.
- §3.8 Ctrl+C row — GL.ts:28-33 (toast at :31).
- §3.1-3.3, 3.6, 3.9, 3.10 covered by fix items 3-8, 11, 12. §3.5 toasts not added (not needed).

## Checked and not applicable
- "Edit while a filter is on replaces the wrong row": not here — the list reloads after Add/Edit (designation-maintenance.component.ts openAddEditDialog → `this.onSearchClick()`, same as DL.ts:210; diff shows no difference in that block).

## New claims
- In-Active designation still offered — EMP.ts:1214; MEM.ts:2878; ER:1294-1296.
- No salary/commission rule reads designation — grep listed in item 10.
- Next code highest ever + 1, typed code checked on blur, Code hidden in Edit — ER:1377-1396; GP.html:12,29,37.
- Capitals — GP.html:62-63. Save/Enter — GP.html:26,107.
- Delete does not check employees — GL.ts:270-271; ER:1338-1354.
- *Code Already Exist!* (deleted codes count) — ER:1321-1324,1398-1403.
- Ctrl+C toast — GL.ts:28-33.
- Rights for Add New/View/Edit — GL.html:8,118,122.
