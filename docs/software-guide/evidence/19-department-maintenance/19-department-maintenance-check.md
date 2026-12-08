# Check — 19-department-maintenance (Department Maintenance)

Path legend
- FE = D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app
- BE = D:/ERP/STM ERP/STM_ERP_BACKEND
- DL = FE views/files/basic-maintenance/department-maintenance/department-maintenance.component.(ts|html)
- DP = FE views/files/basic-maintenance/department-maintenance/add-edit-department-popup/add-edit-department-popup.component.(ts|html)
- ER = BE ERP.Repository/Repository/Employee/EmployeeRepo.cs (DepartmentRepo = lines 1081-1243)
- EMP = FE views/files/employee-maintenance/add-edit-employee-popup/add-edit-employee-popup.component.(ts|html)
- MEM = FE views/hr/maintenances/master-employee-maintenance/add-edit-master-employee-maintenance/add-edit-master-employee-maintenance.component.(ts|html)
- SQL helpers in this folder: menu.sql, menu2.sql, menu3.sql, ctl3.sql, ctl4.sql, ctl5.sql, dd.sql, dd2.sql, hr.sql, rel.sql, um.sql

Which table the screen saves to: `Departments` (entity BE ERP.Repository/Model/Domain/Department.cs: Code[3], Description[40] + BaseEntity). Frontend `api/Department/*` (FE shared/services/maintenance/basic-maintenance/department/department-maintenance.service.ts:19-45) → `DepartmentController` (BE ERP/Controllers/Files/EmployeeController.cs:665-805) → DepartmentRepo (ER). This is the same table the HR module reads: `MasterEmployee.DepartmentCode` FK (BE ERP.Repository/Model/Domain/HR/MasterEmployee.cs:26-29), `JobPosting` / `JobApplication` FKs (HR/JobPosting.cs:18-21, HR/JobApplication.cs:24-27), Files `Employee.DepartmentCode` FK (Domain/Employee.cs:22-25). There is no separate HR department screen: Menu has only 01-012-010 for departments (hr.sql).

## 1. Statement audit

| # | Sentence (short) | Verdict | Evidence | Note |
|---|---|---|---|---|
| 1 | "list of departments used when creating an employee" | OK | EMP.html:232-251, EMP.ts:1191-1199; MEM.html:293, MEM.ts:2827-2835 | Used by Files Employee Maintenance AND HR Master Employee Maintenance; also Job Posting/Application, HR attendance filters, User Maintenance Location Access (see §3) |
| 2 | "— sales, accounts, store, and so on" | OVER-GENERAL | dd.sql, dd2.sql (prod) | Prod has SALES, "ACCOUTS & FINANCE", no STORE department (WAREHOUSE, GODOWN-1, GD-… instead). Use real names |
| 3 | "Employee lists and reports can then be grouped by department" | OVER-GENERAL | BE ERP.Repository/Repository/HR/AttendanceRecord/AttendanceRecordRepo.cs:478,592,715; FE views/hr/maintenances/master-employee-maintenance/employee-filter-popup/employee-filter-popup.component.html:54 | Code FILTERS by department; no grouping found for the employee lists |
| 4 | "HR and Head Office staff." | n/a | — | Not a behaviour statement (no code can prove a role); left as is |
| 5 | "Add New, the All / Active / In-Active chips with counts, refresh and search" | WRONG | DL.html:51-55 (refresh button is inside `<!-- -->`), DL.html:8 (Add New needs Insert right `PermissionArray[2]`) | There is no refresh button |
| 6 | "Columns: Sr#, Code, Department Description, Status, Action" | WRONG | DL.html:88 header text is `Description` | The `Cols` array (DL.ts:168-173) is not used by the static header template |
| 7 | Code "Required: Yes" | OK | DP.ts:112 | |
| 8 | "Three digits" | OK | DP.ts:49 (mask), BE ERP.Common/Enum/Enum.cs:319 | |
| 9 | "filled in by the system when adding" | OK | DP.ts:76,179-186; ER:1216-1235 | Highest code incl. deleted rows (IgnoreQueryFilters ER:1219) + 1; next would be 249 (prod max 248, ctl3.sql). User may overwrite it (missed, §3) |
| 10 | "It is read-only when editing" | OVER-GENERAL | DP.html:29 (Code box only when mode is not Edit/View); DP.html:12 (code shown in header); ER:1178-1187 (Update never changes Code) | In Edit the box is not shown at all |
| 11 | Description "Required: Yes", "Maximum 40 characters" | OK | DP.ts:113; Department.cs StringLength(40) | |
| 12 | "A newly added department is always saved as Active" | OK | ER:1167; DP.html:77 (toggle only in Edit/View) | |
| 13 | "The list loads up to 5000 departments" | OK | DL.ts:247 | |
| 14 | "Delete is shown only to a Super Admin" | OK | DL.html:126,195 (`USER?.roleName == 'Super Admin'`) | |
| 15 | *Mandatory Fields Required!* = "Code or description is empty" | OVER-GENERAL | DP.ts:121-124; DP.ts:113 | Also shown when the description is over 40 characters (form invalid). Reached via Enter (DP.html:24); the Save button is disabled while invalid (DP.html:107) |
| 16 | *The Code Already Exist!!* = "Another department uses this code" | OK | DP.ts:227-235; ER:1238-1242 | Deleted departments' codes also count (IgnoreQueryFilters) |
| 17 | *Access Denied* = "No right to view this screen" | OK | DL.ts:151-163 | |
| 17a | "Ask for the right in User Rights" | WRONG (name) | um.sql: no screen called "User Rights"; rights are on User Maintenance → Privileges tab (FE views/user/user-ngx-table/add-edit-user-form/add-edit-user-form.component.html:422-426) | |
| 18 | "Make it In-Active … Employees already in it keep their history" | OK | ER:1176-1193 (only the Department row changes) | |
| 19 | "… and it stops appearing for new employees" | WRONG | EMP.ts:1193 and MEM.ts:2829 send `filterDescription = "null"`; ER:1133-1134 filters only for "1"/"2" → In-Active rows are returned; EMP.html:245 and MEM.html:293 list them all | In-Active departments still appear in both employee forms (also employee-bulk-maintenance.component.ts:206) |
| 20 | "Can I rename … Everywhere it is shown, the new name appears" | OK | ER:1186; FKs by code: Employee.cs:22-25, MasterEmployee.cs:26-29; grep `DepartmentName\|DepartmentDescription` over BE Model → no stored copy | |
| 21 | "There is one list of departments, shared by every branch" | OK | Department.cs + BaseEntity.cs (no branch column) | |
| 22 | Related: "Employee Maintenance — where the department is chosen" | OK | EMP.html:232-251; Menu 01-006-000 "Employee Maintenance" (rel.sql) | Should also list Master Employee Maintenance (08-001-006) |
| 23 | Related: "Designation Maintenance — the job titles inside a department" | WRONG | BE Domain/Designation.cs (Code, Description only); Employee.cs:22,40 hold the two codes separately | A designation is not inside a department |
| 24 | Related: "HR reports — grouped by department" | OVER-GENERAL | same as #3 | filter, not group |
| 25 | "All confirmed — nothing open" | OK | — | |

Greps run: `grep -rn "Departments\b|\.Departments\." BE (ERP, ERP.Service, ERP.Repository, ERP.Common)`; `grep -rn "Department\b|DepartmentCode" BE ERP.Repository/Model/Domain`; `grep -rn "\"Departments\"|JOIN.*Department" --include=*.cs --include=*.sql BE` (no raw SQL); `grep -rlnE "DepartmentAPIsService|api/Department/" FE` (13 files: Files employee, HR master employee, holiday, job posting/application, attendance reports, update-attendance, employee bulk); `grep -rnE "DepartmentCode\s*(==|!=)\s*\"" BE` (no hard-coded department code).

Totals: OK 15, WRONG 5 (#5, #6, #17a, #19, #23), OVER-GENERAL 5 (#2, #3, #10, #15, #24), UNPROVEN 0.

## 2. Exact strings

| Item | Doc | Code / Menu | Result |
|---|---|---|---|
| front matter `screen` | Department Maintenance | Menu 01-012-010 Name "Department Maintenance" | OK |
| front matter `mcode` (en L5, ur L5) | "TBD — take from the Menu table in production" / "TBD" | 01-012-010, Status 1, only live row (menu.sql, hr.sql) | MISMATCH |
| front matter `route` | /files/department-maintenance | FE app.routing.ts:58 `files` + FE views/files/files-routing.ts:87 | OK. Note: the sidebar link is built as /files/basic-maintenance/department-maintenance (Menu 01-012-000 State `files/basic-maintenance` + `/department-maintenance`; FE app.routing.ts:63 mounts FilesModule there too). Both open the screen |
| front matter `area` | Files | Menu 01-000-000 Files → 01-012-000 Basic Maintenance | OK |
| column "Department Description" | — | DL.html:88 "Description" | MISMATCH |
| *Mandatory Fields Required!* | | DP.ts:123 | OK |
| *The Code Already Exist!!* | | DP.ts:233 | OK |
| *Access Denied* | | DL.ts:154,161 | OK |
| "User Rights" | | no such Menu name (um.sql) | MISMATCH |
| field label "Department Description" | | DP.html:58 | OK |
| "Employee Maintenance" | | Menu 01-006-000 | OK |
| "Designation Maintenance" | | Menu 01-012-009 | OK |

String mismatches: 3 (mcode, column heading, "User Rights").

## 3. Missed behaviour

1. View (eye) button needs the View right; Edit (pencil) needs the Edit right; Add New needs the Insert right (DL.html:8,118-126).
2. When adding, the suggested code can be typed over; it is checked when you leave the box and the box shows "Code is available" / "Code already exists" (DP.html:29-50; DP.ts:209-253).
3. Description letters are turned into capitals while typing (DP.html:62-63).
4. Save stays off until something is changed and the form is valid; Enter saves; footer "Press Enter to save" (DP.html:24,94-107).
5. Success / confirm texts: *New Department Added Successfully!* (DP.ts:164), *Department (code) Updated Successfully!* (DP.ts:146), delete confirm *You want to delete this Department* (DL.ts:267), *Department (code) Deleted Successfully!* (DL.ts:281).
6. Server-side duplicate on Save: *Code Already Exist!* in an Error popup (ER:1159-1162; DP.ts:167-175).
7. Delete has no "in use" check: it just sets Status 5 through Update (DL.ts:277-278; ER:1176-1193).
8. Ctrl+C is blocked with *You are Not Allowed to Copy the Content!* unless the user has both Print and Excel rights (DL.ts:33-39).
9. HR use of the same list (the doc only names Employee Maintenance): HR Master Employee Maintenance department box (MEM.html:293), Job Posting / Job Application (job-posting-form ts:891-897, job-application-form ts:1021), attendance report filters (AttendanceRecordRepo.cs:478,592,715), and User Maintenance → Location Access → Departments, which decides which departments' staff an HR user sees (BE ERP.Repository/Repository/HR/MasterEmployee/MasterEmployeeRepo.cs:953-968; BE ERP.Repository/Repository/User/UserRepo.cs:594-614; add-edit-user-form.component.html:657-659).
10. Search box text "Search code, description…" searches the loaded rows on screen (DL.html:57; DL.ts:103-127).

## 4. Points to confirm
Doc says "All confirmed — nothing open on this screen." Nothing to answer. New reviewer point worth adding: In-Active departments are still offered in Employee Maintenance and Master Employee Maintenance (§1 #19) — is that intended?

## 5. English–Urdu parity

| # | EN | UR line | Mismatch |
|---|---|---|---|
| P1 | L5 mcode | ur L5 `mcode: TBD` | front matter wrong in both (fix to 01-012-010) |
| P2 | L52-53 Q "Does each branch keep its own departments? No. There is one list…" | — | dropped in Urdu |
| P3 | L58 "Designation Maintenance — the job titles inside a department." | ur L55 `- Designation Maintenance۔` | detail dropped (EN text itself is wrong; keep both aligned after fix) |
| P4 | L59 "HR reports — grouped by department." | ur L56 `- HR کی رپورٹیں۔` | detail dropped |
| P5 | L61-63 "Points to confirm — All confirmed" | — | section dropped (reviewed Urdu draft 35-branch-maintenance keeps "ریویو کرنے والے سے تصدیق") |
| P6 | L14 "grouped by department" | ur L14 `ڈیپارٹمنٹ کے حساب سے دیکھی جا سکتی ہیں` | different meaning ("viewed by"); both get replaced by the fix |

Software terms kept in English: yes. Messages in English: yes. Plain spoken Urdu: yes.
Parity mismatches: 6.

## 6. Safety
Grep of both files for `.cs|.ts|src/|password|secret|connection|host=|eyJ|api/|https?://` → none. Clean.

## 7. VERDICT: FAIL

FIX LIST
1. en L5 — current `mcode: TBD — take from the Menu table in production` → `mcode: 01-012-010` (proof: menu.sql). ur L5 — `mcode: TBD` → `mcode: 01-012-010`.
2. en L14 — current "This is the list of departments used when creating an employee — sales, accounts, store, and so on. Employee lists and reports can then be grouped by department." → "This is the list of departments chosen on an employee — for example SALES, HEAD OFFICE, WAREHOUSE, HR and IT. The same list is used in Employee Maintenance and in the HR module (Master Employee Maintenance, job postings and job applications), and HR attendance reports can be filtered by department." (proof: dd2.sql; EMP.html:232-251; MEM.html:293; AttendanceRecordRepo.cs:478). ur L14 → "یہ ڈیپارٹمنٹوں کی لسٹ ہے جو ملازم پر لگائے جاتے ہیں — مثلاً SALES، HEAD OFFICE، WAREHOUSE، HR اور IT۔ یہی لسٹ Employee Maintenance میں اور HR ماڈیول میں (Master Employee Maintenance، job posting اور job application) استعمال ہوتی ہے، اور HR کی attendance رپورٹیں ڈیپارٹمنٹ کے حساب سے فلٹر ہو سکتی ہیں۔"
3. en L22 — "Add New, the All / Active / In-Active chips with counts, refresh and search." → "Add New (needs the Insert right), the All / Active / In-Active chips with counts, and search." (proof DL.html:8,51-55). ur L22 — "Add New، All / Active / In-Active والے chips، Refresh اور Search۔" → "Add New (Insert کا حق چاہیے)، All / Active / In-Active والے chips گنتی کے ساتھ، اور Search۔"
4. en L24 — "**Columns:** Sr#, Code, Department Description, Status, Action." → "**Columns:** Sr#, Code, Description, Status, Action. In Action: View (needs the View right), Edit (needs the Edit right) and Delete." (proof DL.html:88,118-126). ur L24 — "**کالم:** Sr#، Code، Department Description، Status، Action۔" → "**کالم:** Sr#، Code، Description، Status، Action۔ Action میں: View (View کا حق)، Edit (Edit کا حق) اور Delete۔"
5. en L30 — "Three digits, filled in by the system when adding. It is read-only when editing." → "Three digits. When adding, the system fills in the next code (the highest code ever used, deleted ones included, plus one). You can type another code; it is checked when you leave the box. When editing, the Code box is not shown — the code appears at the top of the form and cannot be changed." (proof DP.html:12,29-50; ER:1216-1242). ur L30 — "تین ہندسے، نیا بناتے وقت سسٹم خود ڈالتا ہے۔ Edit میں صرف پڑھنے کے لیے۔" → "تین ہندسے۔ نیا بناتے وقت سسٹم اگلا کوڈ خود ڈالتا ہے (اب تک کا سب سے بڑا کوڈ، ڈیلیٹ شدہ سمیت، جمع ایک)۔ آپ دوسرا کوڈ بھی لکھ سکتے ہیں؛ خانے سے نکلتے ہی چیک ہوتا ہے۔ Edit میں Code کا خانہ نہیں آتا — کوڈ فارم کے اوپر لکھا ہوتا ہے اور بدلا نہیں جا سکتا۔"
6. en L31 — "Maximum 40 characters." → "Maximum 40 characters. Letters change to capitals as you type." (proof DP.html:62-63). ur L31 — "40 حروف تک۔" → "40 حروف تک۔ لکھتے ہوئے حروف خود بڑے (capital) ہو جاتے ہیں۔"
7. en L40 — "| *Mandatory Fields Required!* | Code or description is empty. | Fill the highlighted fields. |" → "| *Mandatory Fields Required!* | Code or description is empty, or the description is longer than 40 characters. | Fill the highlighted fields. |" (proof DP.ts:113,121-124). ur L40 — "کوڈ یا نام خالی ہے۔" → "کوڈ یا نام خالی ہے، یا نام 40 حروف سے لمبا ہے۔"
8. en after L41 — add row "| *Code Already Exist!* | On Save, the code was already taken (a deleted department's code counts too). | Type a different code. |" (proof ER:1159-1162,1238-1242; DP.ts:167-175). ur after L41 — add "| *Code Already Exist!* | Save پر پتا چلا کہ یہ کوڈ پہلے سے لیا ہوا ہے (ڈیلیٹ شدہ ڈیپارٹمنٹ کا کوڈ بھی گنا جاتا ہے)۔ | دوسرا کوڈ لکھیں۔ |"
9. en L42 — "Ask for the right in User Rights." → "Ask an administrator for the View right on this screen (User Maintenance → Privileges)." (proof um.sql; add-edit-user-form.component.html:422-426). ur L42 — "User Rights میں حق دلوائیں۔" → "ایڈمن سے اِس اسکرین کا View حق دلوائیں (User Maintenance → Privileges)۔"
10. en L47 — "Make it In-Active. Employees already in it keep their history, and it stops appearing for new employees." → "Make it In-Active. Employees already in it keep it. Note: an In-Active department still appears in the Department list of Employee Maintenance and Master Employee Maintenance, so it can still be picked." (proof EMP.ts:1193; MEM.ts:2829; ER:1133-1134). ur L47 — "In-Active کر دیں۔ پہلے سے موجود ملازمین کا ریکارڈ ویسا ہی رہے گا، اور نئے ملازم کے لیے وہ آنا بند ہو جائے گا۔" → "In-Active کر دیں۔ جو ملازم پہلے سے اِس میں ہیں اُن پر یہی رہے گا۔ دھیان رہے: In-Active ڈیپارٹمنٹ Employee Maintenance اور Master Employee Maintenance کی Department لسٹ میں پھر بھی آتا ہے، یعنی چنا جا سکتا ہے۔"
11. ur after L50 — add the dropped Q: "**کیا ہر برانچ کے اپنے ڈیپارٹمنٹ ہوتے ہیں؟**\nنہیں۔ ڈیپارٹمنٹوں کی ایک ہی لسٹ ہے جو ہر برانچ کے لیے ہے۔" (parity P2).
12. en L58 — "- Designation Maintenance — the job titles inside a department." → "- Designation Maintenance — job titles. A designation is not tied to any department." (proof Designation.cs; Employee.cs:22,40). ur L55 — "- Designation Maintenance۔" → "- Designation Maintenance — عہدے۔ عہدہ کسی ڈیپارٹمنٹ سے جُڑا ہوا نہیں ہوتا۔"
13. en L59 — "- HR reports — grouped by department." → "- Master Employee Maintenance (HR) — where the department is also chosen.\n- HR attendance reports — can be filtered by department.\n- User Maintenance → Location Access → Departments — which departments' staff an HR user can see." (proof MEM.html:293; AttendanceRecordRepo.cs:478; MasterEmployeeRepo.cs:953-968; add-edit-user-form.component.html:657-659). ur L56 — "- HR کی رپورٹیں۔" → "- Master Employee Maintenance (HR) — ڈیپارٹمنٹ یہاں بھی چنا جاتا ہے۔\n- HR کی attendance رپورٹیں — ڈیپارٹمنٹ کے حساب سے فلٹر۔\n- User Maintenance → Location Access → Departments — HR والا یوزر کن ڈیپارٹمنٹوں کا عملہ دیکھ سکتا ہے۔"
14. ur end — add section "## ریویو کرنے والے سے تصدیق\n\nسب طے ہے — اِس اسکرین پر کچھ باقی نہیں۔" (parity P5; or, if the reviewer accepts the new point in §4, add it to both files).

## Round 2

Inputs: en/19-department-maintenance.md, ur/19-department-maintenance.md, 19-department-maintenance-changes.md (14 items: 12 APPLIED, 2 APPLIED-MODIFIED, 0 REJECTED).

### R2.1 Round-1 FIX LIST applied?
| Fix | en | ur | Result |
|---|---|---|---|
| 1 mcode | L5 `01-012-010` | L5 `01-012-010` | OK |
| 2 section 1 | L14 | L14 | OK, exact |
| 3 list page | L22 | L22 | OK |
| 4 columns | L24 | L24 | OK |
| 5 Code | L30 | L30 | OK |
| 6 capitals | L31 | L31 | OK |
| 7 Mandatory | L42 | L42 | OK |
| 8 Code Already Exist! | L44 | L44 | OK |
| 9 Privileges | L45 | L45 | OK |
| 10 In-Active | L51 | L51 | OK |
| 11 branch Q (ur) | L56-57 | L56-57 | OK |
| 12 Designation line | L62 | L62 | OK |
| 13 related (MODIFIED) | L63-65 | L63-65 | OK — "User Maintenance → HR → Location Access → Departments" verified: tab label "HR" at add-edit-user-form.component.html:584, Location Access section inside that tab at :626-630 (before the Godowns tab at :728), Departments column + tooltip at :654-658. Better than my text; accepted |
| 14 Points (MODIFIED) | L67-69 | L67-69 | OK — point verified: EMP.ts:1193, MEM.ts:2829 send "null"; EmployeeRepo.cs:1133-1134 filters only "1"/"2"; EMP.ts:1203-1204 / MEM.ts:2838-2839 show the whole response. Accepted |

### R2.2 New claims audited
| Claim (doc line) | Verdict | Evidence |
|---|---|---|
| L34 "Save button stays off until you change something and every field is valid" | OK | DP.html:107 `itemForm.invalid \|\| formChanges == false \|\| spinnerSave == true` |
| L34 "Pressing Enter in the form also saves" | OK | DP.html:24 `(keydown.enter)="…onSaveClick()"`; DP.ts:120-177 (invalid form → toast, else save) |
| L36 "Delete does not check whether employees are still in the department" | OK | DL.ts:264-293 (no lookup; status 5 sent through update); EmployeeRepo.cs:1176-1193 (no employee query) |
| L46 Ctrl+C row | OK | DL.ts:33-39 (`PermissionArray[3] == false \|\| PermissionArray[4] == false`) |
| L65 path + "which departments' staff an HR user can see" | OK | add-edit-user-form.component.html:584,626-630,654-658 (tooltip "Which departments of this location the user sees in HR reports…"); MasterEmployeeRepo.cs:953-968 |
| changes file "list reloads after Add/Edit" (no wrong-row bug here) | OK | DL.ts:210 `this.onSearchClick()`; :211-231 commented out |

### R2.3 Sentence pass (changed sentences) and exact strings
Changed/new sentences checked: 26 — OK 26, WRONG 0, OVER-GENERAL 0, UNPROVEN 0.
Exact strings, whole doc: front matter (screen = Menu "Department Maintenance", mcode 01-012-010 live, route /files/department-maintenance = app.routing.ts:58 + files-routing.ts:87, area Files) OK; "Description" header DL.html:88; label "Department Description" DP.html:58; *Mandatory Fields Required!* DP.ts:123; *The Code Already Exist!!* DP.ts:233; *Code Already Exist!* EmployeeRepo.cs:1161; *Access Denied* DL.ts:154,161; *You are Not Allowed to Copy the Content!* DL.ts:37; "User Maintenance" Menu 06-001-000; tab labels "Privileges" (:426), "HR" (:584); "Location Access" (:630); "Departments" (:657); "Employee Maintenance" 01-006-000; "Master Employee Maintenance" 08-001-006; "Designation Maintenance" 01-012-009. String mismatches: 0.

### R2.4 EN–UR parity
Section by section (1-8): same facts, same messages in English, nothing added or dropped, software terms in English, spoken Urdu. Parity mismatches: 0.

### R2.5 Safety
No secrets, tokens, connection strings or code paths in either file. Clean.

### VERDICT (Round 2): PASS

## Round 3 (orchestrator)

Round 2 was PASS. For 21, the orchestrator also added the optional status-chip detail, after verifying it (FilterPermissions.ts:34 AANStatus → apply-filters-popup.component.ts:897-907 → CL.html:20-25). The drafts were published after that.
