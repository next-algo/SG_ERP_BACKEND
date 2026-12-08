# Changes — 19-department-maintenance

Path legend (same as the check file): FE = LC_Frontend/src/app, BE = STM_ERP_BACKEND,
DL = FE views/files/basic-maintenance/department-maintenance/department-maintenance.component.(ts|html),
DP = .../department-maintenance/add-edit-department-popup/add-edit-department-popup.component.(ts|html),
ER = BE ERP.Repository/Repository/Employee/EmployeeRepo.cs, EMP = FE views/files/employee-maintenance/add-edit-employee-popup/add-edit-employee-popup.component.(ts|html),
MEM = FE views/hr/maintenances/master-employee-maintenance/add-edit-master-employee-maintenance/add-edit-master-employee-maintenance.component.(ts|html),
UF = FE views/user/user-ngx-table/add-edit-user-form/add-edit-user-form.component.html

Summary: 14 items — APPLIED 12, APPLIED-MODIFIED 2, REJECTED 0.

## Fix list

1. APPLIED — mcode 01-012-010 (en + ur). Proof: menu.sql re-run 28 Nov 2026 (01-012-010 Department Maintenance, Status 1).
2. APPLIED — section 1 rewritten (SALES, HEAD OFFICE, WAREHOUSE, HR, IT; Employee Maintenance + HR Master Employee / job posting / job application; attendance filter). Proof: dd2.sql re-run (001 SALES, 002 HEAD OFFICE, 215 WAREHOUSE, 216 HR, 220 IT); EMP.html:245; MEM.html:293; HR job-posting / job-application components import DepartmentAPIsService (grep); AttendanceRecordRepo.cs:478,592,715.
3. APPLIED — no Refresh; Add New needs Insert. Proof: DL.html:8 (`PermissionArray[2]`), DL.html:51-54 (refresh commented out).
4. APPLIED — column "Description"; View/Edit rights. Proof: DL.html:88, 118, 122, 126.
5. APPLIED — Code text. Proof: DP.html:12, 29 (box only when not Edit/View), 37 (blur check); DP.ts:76,179-186; ER:1216-1235 (IgnoreQueryFilters, max + 1); ER:1178-1187 (Update never changes Code).
6. APPLIED — capitals. Proof: DP.html:62-63 (`toUpperCase()` on input and blur).
7. APPLIED — Mandatory also when > 40. Proof: DP.ts:113 (maxLength 40), DP.ts:121-124.
8. APPLIED — *Code Already Exist!* row. Proof: ER:1159-1162, ER:1237-1242 (IgnoreQueryFilters), DP.ts:167-175 (Error popup with server message).
9. APPLIED — "User Maintenance → Privileges". Proof: um.sql (no "User Rights" menu; 06-001-000 User Maintenance); UF:426 tab label "Privileges".
10. APPLIED — In-Active still listed. Proof: EMP.ts:1193 and MEM.ts:2829 send `filterDescription = "null"`; ER:1133-1134 filters only "1"/"2"; DepartmentController GetAll passes through (EmployeeController.cs:759-763; EmployeeService.cs:143-146); EMP.ts:1203-1204 and MEM.ts:2838-2839 put the whole response in the list with no status filter.
11. APPLIED — Urdu branch question restored.
12. APPLIED — Designation not tied to a department. Proof: BE ERP.Repository/Model/Domain/Designation.cs (Code, Description only); Employee.cs:22-25 and :40-43 hold the two codes separately.
13. APPLIED-MODIFIED — path written as "User Maintenance → **HR** → Location Access → Departments", because Location Access sits inside the HR tab of the user form. Proof: UF:584 (HR tab), UF:626-630 (Location Access inside it), UF:654-658 (Departments column with tooltip); MasterEmployeeRepo.cs:953-968. Other two lines applied as given (MEM.html:293; AttendanceRecordRepo.cs:478).
14. APPLIED-MODIFIED — Urdu "Points to confirm" section added, but with the new reviewer point from the check §4 instead of "nothing open"; the same point added to EN section 8 (replacing "All confirmed"). Proof for the point: see item 10.

## Missed behaviour added (check §3)

- §3.1 rights → done via items 3/4.
- §3.2 suggested code can be typed over → item 5.
- §3.3 capitals → item 6.
- §3.4 Save off until changed and valid; Enter saves → new sentence under Fields. Proof: DP.html:107 (`itemForm.invalid || formChanges == false`), DP.html:26 (`keydown.enter` → onSaveClick), DP.ts:80-82.
- §3.7 Delete has no in-use check → new sentence. Proof: DL.ts:277-278 (status 5 sent through update), ER:1176-1193 (only Description/Status written, no lookup of employees).
- §3.8 Ctrl+C → new rules row. Proof: DL.ts:33-39.
- Not added: §3.5 success/confirm toasts (not needed to use the screen); §3.10 search wording (already covered by "search").

## Checked and not applicable
- "Edit while a filter is on replaces the wrong row": does NOT apply here — after Add/Edit the list is reloaded from the server (DL.ts:210 `this.onSearchClick()`; the in-place code at DL.ts:211-231 is commented out).

## New claims
- In-Active department still in Employee/Master Employee lists — EMP.ts:1193, MEM.ts:2829, ER:1133-1134.
- Next code = highest ever (deleted included) + 1 — ER:1216-1235.
- Typed code checked on leaving the box — DP.html:37, DP.ts:209-253.
- Code box not shown in Edit; code at top; cannot change — DP.html:12,29; ER:1186-1187.
- Capitals while typing — DP.html:62-63.
- Save off until change + valid; Enter saves — DP.html:26,107.
- Delete does not check employees — DL.ts:277-278; ER:1176-1193.
- Mandatory also for > 40 chars — DP.ts:113,121-124.
- *Code Already Exist!* on Save, deleted codes count — ER:1159-1162,1237-1242.
- *You are Not Allowed to Copy the Content!* — DL.ts:33-39.
- Access Denied: ask for View right in User Maintenance → Privileges — DL.ts:159-163; UF:426.
- Add New needs Insert; View/Edit need View/Edit rights — DL.html:8,118,122.
- Designation not tied to department — Designation.cs; Employee.cs:22-25,40-43.
- Location Access → Departments decides HR visibility — UF:654-658; MasterEmployeeRepo.cs:953-968.
- Attendance reports filter by department — AttendanceRecordRepo.cs:478,592,715.
