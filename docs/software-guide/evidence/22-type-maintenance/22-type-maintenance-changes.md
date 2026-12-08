# Changes — 22-type-maintenance

Path legend (as the check file): TL = FE views/files/basic-maintenance/type-maintenance/type-maintenance.component.(ts|html),
TP = .../add-edit-type-popup/add-edit-type-popup.component.(ts|html), TR = BE ERP.Repository/Repository/Basic/Type/TypeRepo.cs,
IP = FE views/files/item-maintenance/add-edit-item-popup/add-edit-item-popup.component.(ts|html), UF = FE views/user/user-ngx-table/add-edit-user-form/add-edit-user-form.component.html.

Summary: 12 items — APPLIED 11, APPLIED-MODIFIED 1, REJECTED 0.

## Fix list
1. APPLIED — mcode 01-012-001. Proof: menu.sql re-run.
2. APPLIED — "list of product types"; category linked to a type. Proof: IP.ts:485 (typeCode required); BE Model/Domain/Category.cs:25-26 (TypeCode FK).
3. APPLIED — no Type → Company → Category → Capacity chain. Proof: Item.cs:20-39 (separate FKs); Company.cs (no TypeCode; only ControlCode at :22); Capacity.cs (Code, Description); IP.ts:973-988 loads all categories with no type filter, IP.ts:1245-1262 filters only by search text.
4. APPLIED — no Refresh; Insert right. Proof: TL.html:8; TL.html:51-55 (commented out, same block as Department).
5. APPLIED — column "Description"; rights. Proof: TL.html:88,118,122,126.
6. APPLIED — Code typed over / hidden in Edit. Proof: TP.html:29,37; TP.ts:180-254; TR:102-121 (IgnoreQueryFilters); TR:144-156 (Code not updated).
7. APPLIED — capitals. Proof: TP.html:62-64.
8. APPLIED — Mandatory also > 40. Proof: TP.ts:111,120-123.
9. APPLIED — *Code Already Exist!* + *Access Denied* rows. Proof: TP.html:108 (Save disabled only by `formChanges == false || spinnerSave == true`, no code check); TR:130-135; TP.ts:167-175; TL.ts:145-158.
10. APPLIED — related-screens wording. Proof: Item.cs:20-33.
11. APPLIED — Urdu "types in use" section moved after related screens.
12. APPLIED-MODIFIED — Urdu Points section added; the optional data line was added to BOTH files, dated "November 2026" because counts drift. Proof: typ2.sql re-run 28 Nov 2026: type 010 = 137 Active + 610 In-Active; In-Active items in other types = 11,982 (465+886+983+2164+1258+3806+585+1835); grep `"010"|DISCONTINUED` over BE Repository/Service/Enum → no rule.

## Missed behaviour added (check §3)
- §3.5 Save off until something changes; Enter saves — TP.html:26,108; TP.ts:78-80. (Unlike Department, the Save button is not tied to form validity.)
- §3.7 Delete no in-use check — TL.ts:274-275 (status 5 via update); TR:144-156 (no item/category lookup).
- §3.9 Ctrl+C row — TL.ts:28-34 (toast at :32).
- §3.1-3.4, 3.8 covered by items 4-9. §3.10 covered by item 3. §3.6 toasts not added.

## Checked and not applicable
- "Edit while a filter is on replaces the wrong row": not here — TL.ts:203 `this.onSearchClick()` reloads after Add/Edit (in-place code TL.ts:204-224 is commented out).

## New claims
- Category list in the item form not narrowed by Type — IP.ts:973-988,1245-1262.
- Only Category is linked to a Type — Category.cs:25-26; Company.cs; Capacity.cs.
- Typed code checked on blur; Code hidden in Edit — TP.html:29,37; TR:154-155.
- Capitals — TP.html:62-64.
- Save off until change; Enter saves — TP.html:26,108.
- Save not blocked by a taken code → *Code Already Exist!* — TP.html:108; TR:132-135.
- Mandatory also > 40 — TP.ts:111,120-123.
- Access Denied → View right via User Maintenance → Privileges — TL.ts:145-158; UF:426.
- Ctrl+C toast — TL.ts:28-34.
- Delete does not check items/categories — TL.ts:274-275; TR:144-156.
- Rights for Add New/View/Edit — TL.html:8,118,122.
- 137 Active items in Discontinued Appliances; most In-Active items in other types (reviewer point) — typ2.sql.

## Round 3 (orchestrator, 6 Dec 2026)
- EN L54 / UR L54: "Changing a category's Type ... changes the Type of every item" was WRONG. CategoryRepo.cs (HEAD) Update L138-139 copies the new TypeCode/PCTCode onto the tracked entity before the comparisons at L179/L188, so the item ExecuteUpdate never runs; InsertOrUpdate L271-272 vs L278/L286 same. Prod: 94 items differ from their category's Type, 2,071 differ in PCT Code (files-b05 checker, b05-cat.sql). Item form copies Type/PCT from the category on pick (add-edit-item-popup.component.ts:961-971). Replaced with "does not change items already saved".
