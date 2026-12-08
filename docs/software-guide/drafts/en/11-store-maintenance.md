---
screen: Store Maintenance
area: Files
route: /files/store-maintenance
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Store Maintenance

## 1. What is this screen?

This is where storage locations are created — the showroom and the godowns. Every sale, purchase, issue and receive records which store the goods moved in or out of, and that list of stores comes from here.

There is **one list of stores for the whole company** — stores are not created separately per branch.

Store **02** is the showroom everywhere in the software, and some screens treat it specially: goods cannot be issued back to Head Office straight from store 02, and a sale return can go into store 02 only on the same day as the original invoice.

## 2. Who uses it

Whoever has the rights to this screen. Adding needs the **Insert** right, editing needs the **Edit** right, and the delete button is shown only to a **Super Admin**.

## 3. The list page

| Control | What it does |
|---|---|
| Add New | Opens a blank store form. Shown only with the Insert right. |
| All / Active / In-Active | Filters the list and shows how many stores are in each state. |
| Refresh | Reloads the list. |
| Search | Searches the loaded list as you type, across its columns. |

The list loads up to **100 stores**.

**Columns:** Sr#, Code, Description, Abbrevation, Stock (Yes / No), Status, Action.

**Actions:** View (eye) with the View right, Edit (pencil) with the Edit right, and Delete (bin) for a Super Admin. Delete asks for confirmation, then marks the store as deleted; it disappears from the list.

## 4. Fields — what each one means

The form opens as a small window. **Enter** saves, **Esc** closes. In View mode every field is locked.

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Two digits. When adding, the system fills in the next number after the highest code already used, and says straight away whether a typed code is free. The code field is not shown when editing, so a code can never be changed. |
| Store Description | Yes | The store name. Maximum 60 characters. |
| Remarks | No | Maximum 60 characters. Saved with the store; nothing outside this screen reads it. |
| Abbreviation | Yes | Short name, maximum 6 characters. Used wherever there is no room for the full name — see section 6. |
| Stock | — | Yes or No. A new store starts at **Yes**. Decides whether the store counts in Head Office stock — see section 6. |
| Status | — | Active or In-Active. The form describes In-Active as "Inactive and hidden" — see section 6 for where it is hidden. |

## 5. Buttons

- **Save** / **Update** — or press **Enter**.
- **Close** — or press **Esc**.

## 6. What these settings change elsewhere

### Stock = Yes / No

Every Head Office stock calculation counts **only stores marked Stock = Yes**. A Head Office store marked **No** is skipped. This applies to:

- the Head Office stock shown against items in the item list;
- the stock shown on the Cost Sheet, and when an item is looked up for costing;
- the godown and shop stock views;
- the Head Office Re-order Level and Minimum Level reports.

It does **not** apply to **branch** stock, which counts every store, or to the **Item Stock Report**.

### Abbreviation

The abbreviation is what appears in place of the store name in:

- the godown stock panel beside the item table on the branch sale screens (item sale, cash, credit, credit card and both installment sale screens), the Sale Return screen and the Demand screen;
- the godown stock views and the Head Office Minimum Level report;
- the Head Office Sale Detail report (the sale store and sale-return store columns);
- the Shop Stock Comparison report, where each store becomes a column headed by its abbreviation.

So keep abbreviations short, unique and recognisable.

### Status

Making a store **In-Active** hides it from the store lists of the screens that load only active stores. Some other screens and reports load all stores, so an In-Active store still appears there. A store is never truly removed — even a deleted store's code stays taken.

## 7. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Store Description is required* / *Abbreviation is required* / *Code is required* | A required field is empty. | Fill it in. |
| *Maximum length (60 characters) exceeded* / *(6 characters)* | The text is too long. | Shorten it. |
| *The Code Already Exist!!* / *Code already exists* | Another store — including a deleted one — already uses this code. | Use the code the system suggests. |
| *Mandatory Fields Required!* | Save was pressed with a required field empty. | Fill the highlighted fields. |
| *Not Found!* | The store being updated no longer exists. | Refresh the list and try again. |
| *Access Denied* | You do not have the View right for this screen. | Ask for the right in User Rights. |

## 8. How the numbers are calculated

**Next code** = the highest store code already used (deleted stores included) + 1, written as two digits. Because the code is two digits, the automatic numbering stops after **99** — the form then gets no code to suggest.

## 9. Common questions

**Can I change a store code later?**
No. The code field is not shown when editing.

**A Head Office quantity looks short.**
Check whether the store the goods are in is marked **Stock = No**. Such stores are left out of Head Office stock.

**I made a store In-Active and it still shows in a report.**
Only the screens that load active stores hide it. Some reports load all stores.

**Why can I not re-use the code of a deleted store?**
Deleted stores are still in the database, and the code check includes them.

## 10. Related screens

- Item Movement — transfers stock between stores.
- Branch Item Issue, Item Receive, Demand — movement in and out of a branch.
- Branch sale screens and Sale Return — show the godown stock panel by abbreviation.
- Item Stock Report, Shop Stock Comparison, Minimum Level report — stock per store.

## 11. Points to confirm (reviewer)

None — everything on this screen is traced in code.
