# Check — 20-designation-maintenance (Designation Maintenance)

Path legend
- FE = D:/ERP/STM ERP/LC_FrontEnd/LC_Frontend/src/app
- BE = D:/ERP/STM ERP/STM_ERP_BACKEND
- GL = FE views/files/basic-maintenance/designation-maintenance/designation-maintenance.component.(ts|html)
- GP = FE views/files/basic-maintenance/designation-maintenance/add-edit-designation-popup/add-edit-designation-popup.component.(ts|html)
- ER = BE ERP.Repository/Repository/Employee/EmployeeRepo.cs (DesignationRepo = lines 1245-1405)
- EMP = FE views/files/employee-maintenance/add-edit-employee-popup/add-edit-employee-popup.component.(ts|html)
- MEM = FE views/hr/maintenances/master-employee-maintenance/add-edit-master-employee-maintenance/add-edit-master-employee-maintenance.component.(ts|html)
- SQL helpers: menu.sql, hr.sql, ctl3.sql, ctl4.sql, dd.sql, dd2.sql, um.sql

Which table the screen saves to: `Designations` (BE ERP.Repository/Model/Domain/Designation.cs: Code[3], Description[40] + BaseEntity). FE `api/Designation/*` (FE shared/services/maintenance/basic-maintenance/designation/designation-maintenance.service.ts:19-45) → `DesignationController` (BE ERP/Controllers/Files/EmployeeController.cs:511-660) → DesignationRepo (ER). The HR module reads the same table: `MasterEmployee.DesignationCode` FK (BE Domain/HR/MasterEmployee.cs:20-23); Files `Employee.DesignationCode` FK (Domain/Employee.cs:40-43). No separate HR designation screen in Menu (hr.sql).

The list page and popup are line-for-line copies of the Department ones (diff run; only names, icon and the update toast differ), so line numbers match the Department check.

## 1. Statement audit

| # | Sentence (short) | Verdict | Evidence | Note |
|---|---|---|---|---|
| 1 | "list of job titles used when creating an employee" | OK | EMP.html:275, EMP.ts:1212-1225; MEM.html:314, MEM.ts:2876-2884 | Files and HR employee forms |
| 2 | "— salesman, branch manager, storekeeper, and so on" | OVER-GENERAL | dd.sql, dd2.sql | Prod has BRANCH MANAGER, but no SALESMAN (SALES OFFICER, SALES MANAGER…) and no STOREKEEPER |
| 3 | "HR and Head Office staff." | n/a | — | role, not behaviour |
| 4 | "Add New, the All / Active / In-Active chips with counts, refresh and search" | WRONG | GL.html:51-55 (refresh commented out); GL.html:8 (Insert right) | |
| 5 | "Columns: Sr#, Code, Designation Description, Status, Action" | WRONG | GL.html:88 header `Description` | |
| 6 | Code "Required: Yes" | OK | GP.ts:112 | |
| 7 | "Three digits" | OK | GP.ts:49; BE ERP.Common/Enum/Enum.cs:318 | |
| 8 | "filled in by the system when adding" | OK | GP.ts:76,179-186; ER:1377-1396 | next = 133 (prod max 132, ctl3.sql) |
| 9 | "It is read-only when editing" | OVER-GENERAL | GP.html:29 (box hidden in Edit/View), GP.html:12 | not shown at all in Edit |
| 10 | Description required, max 40 | OK | GP.ts:113; Designation.cs StringLength(40) | |
| 11 | "A newly added designation is always saved as Active" | OK | ER:1329 | |
| 12 | "The list loads up to 5000 designations" | OK | GL.ts:239 | |
| 13 | "Delete is shown only to a Super Admin" | OK | GL.html:126,195 | |
| 14 | Note: update message reads "Department (…) Updated Successfully!" though a designation was saved | OK | GP.ts:146 `'Department (' + code + ') Updated Successfully!'`; GP.ts:143 calls designation update → ER:1338-1354 updates `Designations` | |
| 15 | *Mandatory Fields Required!* = "Code or description is empty" | OVER-GENERAL | GP.ts:113,121-124 | also when description > 40 chars |
| 16 | *The Code Already Exist!!* = "Another designation uses this code" | OK | GP.ts:227-235; ER:1398-1403 (deleted codes count) | |
| 17 | *Access Denied* = "No right to view this screen" | OK | GL.ts:144-156 | |
| 17a | "Ask for the right in User Rights" | WRONG (name) | um.sql; add-edit-user-form.component.html:422-426 | screen is User Maintenance → Privileges |
| 18 | "Access is controlled by user rights, not by designation" | OK | grep `Designation` in BE ERP.Repository/Repository/User, ERP.Service/Services/Account, FE shared/services/auth/jwt-auth.service.ts → none | |
| 19 | "The designation is for records and reporting" | OK | AttendanceRecordRepo.cs:479,593,716; EmployeeDashboardRepo.cs:145; HRPolicyRepo.cs:875 | shown and filtered in HR screens |
| 20 | "No [designation gets special treatment in salary or commission]" | OK | grep `-rnE "DesignationCode\s*(==|!=)\s*\"|Designation\??\.Description\s*(==|!=)"` BE → only search-text matches (MasterEmployeeRepo.cs:586-587), no rule | |
| 21 | "The salary and commission rules work from the settings on the employee's own record" | UNPROVEN | not traced; positive claim about how salary/commission is computed | drop it, keep only the provable negative |
| 22 | "The same list is used by every branch" | OK | Designation.cs + BaseEntity.cs (no branch column) | |
| 23 | "Make it In-Active rather than deleting it" | OK (advice) | — | but In-Active designations still appear in both employee forms: EMP.ts:1214, MEM.ts:2878 send `"null"` → ER:1295-1296 no status filter. Doc should say so (fix 9) |
| 24 | Related: Employee Maintenance / Department Maintenance / HR reports | OK | Menu 01-006-000, 01-012-010 (rel.sql, hr.sql) | Master Employee Maintenance (08-001-006) missing |
| 25 | "All confirmed — nothing open" | OK | — | |

Totals: OK 18, WRONG 3 (#4, #5, #17a), OVER-GENERAL 3 (#2, #9, #15), UNPROVEN 1 (#21).

## 2. Exact strings

| Item | Doc | Code / Menu | Result |
|---|---|---|---|
| `screen` | Designation Maintenance | Menu 01-012-009 | OK |
| `mcode` (en L5 / ur L5) | TBD … / TBD | 01-012-009 (only live row) | MISMATCH |
| `route` | /files/designation-maintenance | FE app.routing.ts:58 + files-routing.ts:92 | OK (sidebar link is /files/basic-maintenance/designation-maintenance; both work) |
| `area` | Files | Menu 01-000-000 → 01-012-000 | OK |
| column "Designation Description" | | GL.html:88 "Description" | MISMATCH |
| *"Department (…) Updated Successfully!"* | | GP.ts:146 | OK |
| *Mandatory Fields Required!* / *The Code Already Exist!!* / *Access Denied* | | GP.ts:123, GP.ts:233, GL.ts:148,155 | OK |
| "User Rights" | | no such screen (um.sql) | MISMATCH |
| label "Designation Description" | | GP.html:58 | OK |

String mismatches: 3.

## 3. Missed behaviour
1. View / Edit / Add New need the View / Edit / Insert rights (GL.html:8,118-126).
2. Suggested code can be typed over; checked on leaving the box ("Code is available" / "Code already exists") (GP.html:29-50).
3. Description turns to capitals while typing (GP.html:62-63).
4. Save stays off until a change is made and the form is valid; Enter saves (GP.html:24,107).
5. Texts: *New Designation Added Successfully!* (GP.ts:164); delete confirm *You want to delete this Designation* (GL.ts:260); *Designation (code) Deleted Successfully!* (GL.ts:274).
6. Server duplicate on Save: *Code Already Exist!* Error popup (ER:1321-1324).
7. Delete has no in-use check (GL.ts update with Status 5 → ER:1338-1354).
8. Ctrl+C blocked *You are Not Allowed to Copy the Content!* without both Print and Excel rights (GL.ts:28-33).
9. In-Active designations are still offered in Employee Maintenance and Master Employee Maintenance (§1 #23).
10. HR use: Master Employee Maintenance designation box (MEM.html:314), attendance report / update-attendance filters (FE views/hr/reports/employee-attendance-report/employee-attendance-report.component.ts:729; views/hr/transactions/update-attendance-record/update-attendance-record.component.ts:279).

## 4. Points to confirm
"All confirmed". Nothing to answer. Possible new reviewer point: In-Active designations still selectable (§3.9).

## 5. English–Urdu parity

| # | EN | UR line | Mismatch |
|---|---|---|---|
| P1 | L5 mcode | ur L5 `mcode: TBD` | wrong in both |
| P2 | L51-52 Q "Does any designation get special treatment in salary or commission? No…" | — | dropped in Urdu |
| P3 | L63-65 Points to confirm "All confirmed" | — | section dropped |

Other sections match; messages in English; software terms in English; spoken Urdu. Parity mismatches: 3.

## 6. Safety
No secrets, tokens, connection strings or code paths in either file. Clean.

## 7. VERDICT: FAIL

FIX LIST
1. en L5 `mcode: TBD — take from the Menu table in production` → `mcode: 01-012-009`; ur L5 `mcode: TBD` → `mcode: 01-012-009` (menu.sql).
2. en L14 — "This is the list of job titles used when creating an employee — salesman, branch manager, storekeeper, and so on." → "This is the list of job titles (designations) chosen on an employee — for example SALES OFFICER, BRANCH MANAGER and SALES MANAGER. The same list is used in Employee Maintenance and in the HR module's Master Employee Maintenance." (dd2.sql; EMP.html:275; MEM.html:314). ur L14 — "یہ عہدوں کی لسٹ ہے جو ملازم بناتے وقت چنے جاتے ہیں — سیلزمین، برانچ مینیجر، اسٹور کیپر وغیرہ۔" → "یہ عہدوں (designation) کی لسٹ ہے جو ملازم پر لگائے جاتے ہیں — مثلاً SALES OFFICER، BRANCH MANAGER اور SALES MANAGER۔ یہی لسٹ Employee Maintenance میں اور HR ماڈیول کی Master Employee Maintenance میں استعمال ہوتی ہے۔"
3. en L22 — "Add New, the All / Active / In-Active chips with counts, refresh and search." → "Add New (needs the Insert right), the All / Active / In-Active chips with counts, and search." (GL.html:8,51-55). ur L22 — "Add New، All / Active / In-Active والے chips، Refresh اور Search۔" → "Add New (Insert کا حق چاہیے)، All / Active / In-Active والے chips گنتی کے ساتھ، اور Search۔"
4. en L24 — "**Columns:** Sr#, Code, Designation Description, Status, Action." → "**Columns:** Sr#, Code, Description, Status, Action. In Action: View (needs the View right), Edit (needs the Edit right) and Delete." (GL.html:88,118-126). ur L24 — "**کالم:** Sr#، Code، Designation Description، Status، Action۔" → "**کالم:** Sr#، Code، Description، Status، Action۔ Action میں: View (View کا حق)، Edit (Edit کا حق) اور Delete۔"
5. en L30 — "Three digits, filled in by the system when adding. It is read-only when editing." → "Three digits. When adding, the system fills in the next code (the highest code ever used, deleted ones included, plus one). You can type another code; it is checked when you leave the box. When editing, the Code box is not shown — the code appears at the top of the form and cannot be changed." (GP.html:12,29-50; ER:1377-1403). ur L30 — "تین ہندسے، نیا بناتے وقت سسٹم خود ڈالتا ہے۔ Edit میں صرف پڑھنے کے لیے۔" → "تین ہندسے۔ نیا بناتے وقت سسٹم اگلا کوڈ خود ڈالتا ہے (اب تک کا سب سے بڑا کوڈ، ڈیلیٹ شدہ سمیت، جمع ایک)۔ آپ دوسرا کوڈ بھی لکھ سکتے ہیں؛ خانے سے نکلتے ہی چیک ہوتا ہے۔ Edit میں Code کا خانہ نہیں آتا — کوڈ فارم کے اوپر لکھا ہوتا ہے اور بدلا نہیں جا سکتا۔"
6. en L31 — "Maximum 40 characters." → "Maximum 40 characters. Letters change to capitals as you type." (GP.html:62-63). ur L31 — "40 حروف تک۔" → "40 حروف تک۔ لکھتے ہوئے حروف خود بڑے (capital) ہو جاتے ہیں۔"
7. en L42 — "| *Mandatory Fields Required!* | Code or description is empty. |" → "| *Mandatory Fields Required!* | Code or description is empty, or the description is longer than 40 characters. |" (GP.ts:113,121-124). ur L42 — "کوڈ یا نام خالی ہے۔" → "کوڈ یا نام خالی ہے، یا نام 40 حروف سے لمبا ہے۔"
8. en after L43 — add "| *Code Already Exist!* | On Save, the code was already taken (a deleted designation's code counts too). | Type a different code. |" (ER:1321-1324,1398-1403). ur after L43 — add "| *Code Already Exist!* | Save پر پتا چلا کہ یہ کوڈ پہلے سے لیا ہوا ہے (ڈیلیٹ شدہ عہدے کا کوڈ بھی گنا جاتا ہے)۔ | دوسرا کوڈ لکھیں۔ |"
9. en L44 — "Ask for the right in User Rights." → "Ask an administrator for the View right on this screen (User Maintenance → Privileges)." (um.sql). ur L44 — "User Rights میں حق دلوائیں۔" → "ایڈمن سے اِس اسکرین کا View حق دلوائیں (User Maintenance → Privileges)۔"
10. en L52 — "No. The salary and commission rules work from the settings on the employee's own record, not from their designation. The same list is used by every branch." → "No. No salary or commission rule in the software looks at the designation. The same list is used by every branch." (grep in §1 #20; #21 unproven). ur — after L49 add the dropped Q: "**کیا کسی عہدے کے لیے تنخواہ یا کمیشن میں کوئی خاص اصول ہے؟**\nنہیں۔ سافٹ ویئر کا کوئی تنخواہ یا کمیشن والا اصول عہدہ نہیں دیکھتا۔ یہی لسٹ ہر برانچ کے لیے ہے۔"
11. en L55 — "Make it In-Active rather than deleting it." → "Make it In-Active rather than deleting it. Note: an In-Active designation still appears in the Designation list of Employee Maintenance and Master Employee Maintenance, so it can still be picked." (EMP.ts:1214; MEM.ts:2878; ER:1295-1296). ur L52 — "ڈیلیٹ کرنے کے بجائے In-Active کر دیں۔" → "ڈیلیٹ کرنے کے بجائے In-Active کر دیں۔ دھیان رہے: In-Active عہدہ Employee Maintenance اور Master Employee Maintenance کی Designation لسٹ میں پھر بھی آتا ہے، یعنی چنا جا سکتا ہے۔"
12. en after L59 — add "- Master Employee Maintenance (HR) — where the designation is also chosen." (MEM.html:314). ur after L56 — add "- Master Employee Maintenance (HR) — عہدہ یہاں بھی چنا جاتا ہے۔"
13. ur end — add "## ریویو کرنے والے سے تصدیق\n\nسب طے ہے — اِس اسکرین پر کچھ باقی نہیں۔" (parity P3).

## Round 2

Inputs: en/20-designation-maintenance.md, ur/20-designation-maintenance.md, 20-designation-maintenance-changes.md (13 items: 12 APPLIED, 1 APPLIED-MODIFIED, 0 REJECTED).

### R2.1 Round-1 FIX LIST applied?
Fixes 1-12 are applied exactly in en and ur: mcode L5/L5; L14/L14; L22/L22; L24/L24; L30/L30; L31/L31; L44/L44; L46/L46; L47/L47; L56 and ur Q L55-56; L59/L59; L64/L64. Fix 13 (MODIFIED): the Points section carries the In-Active point instead of "nothing open", in both files (L68-70 / L68-70). Verified: EMP.ts:1214, MEM.ts:2878 send "null"; EmployeeRepo.cs:1295-1296 filters only "1"/"2". Accepted.

### R2.2 New claims audited
| Claim | Verdict | Evidence |
|---|---|---|
| L34 Save off until change + valid; Enter saves | OK | GP.html:24,107 (identical to Department) |
| L36 "Delete does not check whether employees still have the designation" | OK | GL.ts:256-286 (status 5 via update, no lookup); EmployeeRepo.cs:1338-1354 |
| L48 Ctrl+C row | OK | GL.ts:28-33 |
| L56 "No salary or commission rule in the software looks at the designation" | OK | whole-BE grep `DesignationCode\|\.Designation\b` (ERP, ERP.Service, ERP.Repository, ERP.Common) → display, filters, save/change-log, migration only; none in salary/commission code |
| "list reloads after Add/Edit" | OK | designation-maintenance.component.ts openAddEditDialog → `this.onSearchClick()` (diff vs Department: no change in that block) |

### R2.3 Sentence pass and exact strings
Changed/new sentences checked: 24 — OK 24, WRONG 0, OVER-GENERAL 0, UNPROVEN 0.
Exact strings, whole doc: front matter OK (Menu 01-012-009 "Designation Maintenance", route files-routing.ts:92); "Description" GL.html:88; "Designation Description" GP.html:58; *"Department (…) Updated Successfully!"* GP.ts:146; *Mandatory Fields Required!* GP.ts:123; *The Code Already Exist!!* GP.ts:233; *Code Already Exist!* EmployeeRepo.cs:1323; *Access Denied* GL.ts:148,155; Ctrl+C GL.ts:31; "User Maintenance → Privileges" OK.
- MISMATCH (1): ur L53 "اجازت **User Rights** سے طے ہوتی ہے" names "User Rights" as if it were a screen. There is no screen with that name (um.sql); round 1 replaced the same name in the Access Denied row. EN L53 says "user rights" in lowercase, as a general phrase, which is fine.

String mismatches: 1.

### R2.4 EN–UR parity
Every section matches apart from the R2.3 line: EN gives a general phrase, while UR gives what looks like a screen name. That line is counted once, under string mismatches. Other parity mismatches: 0.

### R2.5 Safety
Clean.

### VERDICT (Round 2): FAIL

FIX LIST
1. ur L53 — current "نہیں۔ اجازت User Rights سے طے ہوتی ہے، عہدے سے نہیں۔ عہدہ صرف ریکارڈ اور رپورٹ کے لیے ہے۔" → "نہیں۔ اجازت یوزر کو دیے گئے حقوق سے طے ہوتی ہے (User Maintenance → Privileges)، عہدے سے نہیں۔ عہدہ صرف ریکارڈ اور رپورٹ کے لیے ہے۔" and, to keep parity, en L53 — current "No. Access is controlled by user rights, not by designation. The designation is for records and reporting." → "No. Access is controlled by the rights given to the user (User Maintenance → Privileges), not by designation. The designation is for records and reporting." (proof: um.sql — no "User Rights" menu row; add-edit-user-form.component.html:426 "Privileges" tab; grep `Designation` in BE ERP.Repository/Repository/User and FE jwt-auth.service.ts → none).

## Round 3 (orchestrator)

The round-2 FIX LIST and the optional additions were applied word for word by the orchestrator, after it re-verified each proof: Privileges tab in add-edit-user-form html; item popup onChangeCategory patches typeCode; TypeRepo.GetAll active-only on null filter; CategoryRepo type cascade. The drafts were published after that.
