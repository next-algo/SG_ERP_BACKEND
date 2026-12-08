---
screen: Branch Maintenance
area: Files
route: /utilities/branch-mnt-user
mcode: 01-011-000
status: draft
reviewed: no
---

# Branch Maintenance

## 1. What is this screen?

This screen holds the settings of each branch: its name, zone, its account in the Head Office books, its FBR details, its group and its BM Turnover %.

You can **edit** an existing branch here. You cannot add a new branch on this screen, and you cannot delete one. New branches are added from **Settings → Branch Maintenance**, which uses the same form plus an **Add New** button (shown with the Insert right; saving still needs the Admin or Super Admin role).

Several of these settings are read by other parts of the software: the FBR upload of sale invoices, the printed sale invoice, the customer look-up on the sale screens, the Head Office Item Receive Auto, Sale Status and Sale Return Status screens, the commission JV and turnover reports, and the Welfare Sheet. Section 5 explains each one.

## 2. Who uses it

Anyone with the View right can open the list, but **only a user with the Admin or Super Admin role can save a change**.

## 3. Before you start

- The **zone** must already exist in Zone Maintenance. The zone list in the form is filled only for an Admin or Super Admin.
- The branch's account must already exist for **Head Office** in **A/C Maintenance**, be **Active**, and lie between **13-50-001 and 13-50-999**. Other accounts are not offered. The list is filled only if Head Office is one of your branches; otherwise it stays empty.
- For FBR, keep the branch's **POS Id** and **FBR Token** ready, exactly as FBR issued them. **Paste** the FBR Token into its box. If you type it, the box turns the letters into capitals and the saved token will not match.

## 4. The list page

The All / Active / In-Active chips with counts, and a search box. The search looks through the values of each row, including values that are not shown as columns, such as the FBR Token, NTN and STRN.

**Columns:** Sr#, Code, Name, Description, Abbre, A/C Code, Zone, POS Id, Group Code, BM T/O %, Status, Action.

Click a column heading (all except Sr# and Action) to sort by it. An empty Abbre, A/C Code, Zone, POS Id, Group Code or BM T/O % shows as —, and so does a POS Id or BM T/O % of 0. The Zone column shows the zone name; the A/C Code column shows the account code.

The list shows every branch, active or not. The number of rows shown is given at the bottom.

**Action column:**
- **Edit** (pencil) — shown only with the Edit right.
- **Change History Info.** (clock) — shown only to an **Admin** or **Super Admin**, and only when the branch has saved change history. It lists who changed which setting, when, and the old and new value. Settings are shown by their internal names, for example ZoneCode, BranchAccount, POSId, FBRToken, BMTurnoverPercentage_Part2.

There is no Add New, Delete, Excel or Print button on this screen.

## 5. Fields — what each one means

| Field | Required | Notes |
|---|---|---|
| Name | Yes | Maximum 40 characters (a counter shows n/40), turned into capitals. **It cannot be changed here** — see below. |
| Description | Yes | Maximum 40 characters (counter n/40), turned into capitals when you leave the box. |
| Abbreviation | No | Short name, maximum 10 characters (counter n/10), capitals. |
| Branch Zone | No | Picked from the zone list (all zones, active or not). **Clear** removes it. The list is filled only for an Admin or Super Admin; for others it is empty and the saved zone shows blank. |
| Branch Account in Head Office | No | Picked from the active Head Office accounts 13-50-001 to 13-50-999. The list shows only the account name (not the code); the search looks at the name. **Clear** removes it. The list is empty if Head Office is not one of your branches. |
| POS Id | Yes | A number. 0 is accepted. |
| FBR Token | No | The token FBR issued for this branch. Paste it — typing turns the letters into capitals and the token is saved that way (all but the last letter typed). |
| NTN | No | The branch's NTN. Printed on the branch's sale invoices; not sent to FBR. |
| STRN | No | The branch's STRN. Printed on the branch's sale invoices; not sent to FBR. |
| Group Code | No | Any short code, turned into capitals. Branches with the same code share customer history (see below). |
| BM Turnover % | No | A number, 0 if left alone. |
| Status | — | Active / Inactive switch. Shown only when editing. |

The branch **Code** is not a field. It is shown at the top of the form.

### Name cannot be changed

The Name box can be typed in, but when you press **Update** the software does not save the name. It keeps the old name and still shows *Branch (code) Updated Successfully!*. The name is set only when the branch is first added.

### What each setting drives

**POS Id and FBR Token — the FBR upload.**
When a new sale invoice or sale return is saved at a branch (not at Head Office, and not on the **Installment Sale (I-)** or **Installment Sale (I-) (MPM)** screens), the software sends it to FBR (when FBR sending is switched on) using **this branch's** POS Id and FBR Token. Both are read at the moment of saving, so a change here applies to the next invoice. Only a newly saved invoice is sent; editing an invoice does not send it again.
- POS Id empty or 0 → the invoice is not sent. It is marked **POS Id Empty**.
- FBR Token empty → the invoice is not sent. It is marked **FBR Token Empty**.
- Both filled, but no item on the invoice has **Tax** set to **Yes** in Item Maintenance → the invoice is not sent. It is marked **Not Send**.

These marks appear in the **FBR Sale Report** status filter. After you fix the POS Id or token here, failed invoices can be sent again with the **Resend** link in that report.

**POS Id, NTN and STRN — the printed invoice.**
The branch sale and sale return invoices print **POS ID**, **NTN** and **STRN** at the top right, each one only if it is filled. They are **not** sent to FBR — only the POS Id is. They are taken from the branch details loaded when you signed in, and only for the branches you have access to. If the invoice's branch is not one of your branches, these three lines are not printed.

**Group Code — the customer look-up on the sale screens.**
On the branch sale screens and sale orders, when you type a customer's mobile number on a new entry (not when editing a saved one), the software looks it up in the customer mobile directory of **this branch and of every branch with the same Group Code**. If it finds the number, it fills in the customer name, address, CNIC and NTN (a CNIC or NTN that starts with "-" is left empty), and the salesman if he is still an Active employee of this branch, and shows *REPEATED -* with the date and branch of the last record. If not, it shows *\*\* NEW \*\**. If the number is in the black list, the screen shows *The Mobile # is in Black List!!* instead.

So branches with the same Group Code share their customer history. Branches with **no** Group Code are treated as one group with each other. The customer history is updated every time a new sale invoice with a mobile number is saved; for each mobile number and branch it keeps the details of the last saved invoice.

**Branch Account in Head Office — Head Office books and reports.**
- On the Head Office **Item Receive Auto**, **Sale Status** and **Sale Return Status** screens, this account is shown as **Branch A/C** and is used as the branch's account on the entry.
- The **Shop Vs HO Balance Report** uses it to match a branch with its account at Head Office. Two active branches with the same Branch Account, or two with none, stop this report with an error.
- The **Welfare Sheet** uses it for a branch's employees: the account is this one with **13-50** changed to **91-11**. Head Office employees use the Head Office staff welfare account instead.
- The **Emp Comm HO Auto JV** screen (branch-wise automated commission JV) posts each branch's commission against this account, and builds the expense account from its last digits. For example, with account 13-50-523: BM turnover goes to **71-29-823**, SM turnover to **71-29-723**, and Fix and Cash HO commission to **71-29-523**.
- Some other comparison reports also read it.

**Zone — filters.**
The zone filter in sale reports and in the dashboards' filters uses it: choosing a zone narrows the reports, and the branch list, to branches in that zone.

**Abbreviation — short branch name in reports.**
Several reports show the abbreviation as the branch name — for example the FBR Sale Report, the installment recovery lists and the installment customer search. On the Head Office **Item Receive Auto** screen, the remark for a branch's issue contains *REC AT HO, FROM (abbreviation) ISS# …*.

**BM Turnover % — the branch manager's turnover.**
See section 8.

**Status — In-Active branches drop out.**
An In-Active branch is left out of many sale, margin, profit, commission and BM turnover reports, the Shop Vs HO Balance Report, the Welfare Sheet, and the branch lists that show active branches only. Its past entries are not deleted.

## 6. Buttons and shortcuts

| Key / button | What it does |
|---|---|
| Enter | Saves the form at once — even when **Update** is greyed out, and also when you press Enter on the Zone box or on the closed Branch Account box (Enter typed in the Branch Account search box does not save). With nothing changed it still shows the success message. |
| Esc | Closes the form without saving and without asking. |
| ✕ (top right) | Closes without saving. |
| Update | Saves. It stays greyed out until you change something. |
| Close | Closes without saving. |
| Ctrl + C | Blocked anywhere on this screen (also in the open form) unless you have both the Print and the Excel right. |
| Right-click | Blocked on the list under the same rule. |

Clicking outside the form does not close it.

## 7. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | Name, Description or POS Id is empty. | Fill the field. Put 0 in POS Id if the branch has none. |
| *Branch Name is required* / *Description is required* / *POS Id is required* | Shown under the empty box. | Fill it. |
| *Branch (code) Updated Successfully!* | The change was saved. (A name change is still not saved — see section 5.) | — |
| *Invalid A/C Code of Branch In Head Office!* | Shown on **Emp Comm HO Auto JV** when a branch's account has fewer than three parts separated by "-" (checked for the BM and SM turnover parts). A branch with no account at all stops the JV with a system error instead (when the BM turnover, SM turnover or Fix commission part of the JV has an amount). | Pick the correct Branch Account here, then generate the JV again. |
| *You are Not Allowed to Copy the Content!* | You pressed Ctrl + C without the Print and Excel rights. | — |
| *Access Denied* | You opened the screen without the View right (or not from the menu). | Ask for the right. |
| (nothing appears) | Your role is not Admin or Super Admin. The server refuses the save; no success or error message appears and the form stays open. | Ask an Admin or Super Admin to make the change. |

## 8. How the numbers are calculated

**BM Turnover** (the branch manager's turnover) has two parts:
- **Part 1** is kept on the item (set by the Turnover Sheet).
- **Part 2** is the **BM Turnover %** on this screen.

When a branch sale is saved, each new line takes the branch's current BM Turnover %. A line already saved with a % keeps it. On a sale order, every line takes the branch's % when the order is first saved. For each sale line:

> BM Turnover = Saleman Rate × Quantity × (Part 1 × Part 2) ÷ 100

Sale returns are taken off when the return is made from the invoice (the return line carries the invoice line's %). A return line entered by hand carries 0 % and takes nothing off.

This figure is what the **BM T/O Comparison Report**, the **BM T/O HO Comparison Report** and the BM turnover part of **Emp Comm HO Auto JV** (**BM TURNOVER COM**) use.

Because the % is copied onto the sale line when it is saved, **changing the BM Turnover % here affects new sale lines only**. Lines already saved keep their %, except lines saved with 0 %, which take the new % if that sale is edited and saved again.

The **Br. T/O %** column of the **BM T/O HO Comparison Report** shows the branch's current % from this screen, even for past dates.

## 9. Common questions

**I changed the branch name and pressed Update. It said "Updated Successfully" but the name did not change.**
That is how the software works today: the name is not saved on edit. See Points to confirm.

**A branch's invoices are not reaching FBR.**
Open the branch here and check **POS Id** (not 0) and **FBR Token**. If the token was typed, paste it again (typing changes its letters to capitals). Then open the **FBR Sale Report**, filter the status to *POS Id Empty* or *FBR Token Empty*, and use **Resend**. The *Not Send* filter also lists invoices the software never tried to send. For a branch invoice listed there that is not from the **Installment Sale (I-)** or **Installment Sale (I-) (MPM)** screens, check in Item Maintenance that at least one of its items has **Tax** = **Yes**; that is not set on this screen.

**I changed the NTN, STRN or POS Id but the printed invoice still shows the old one.**
The printed invoice takes these from the branch details loaded when you signed in. Sign out and sign in again.

**How do I add a new branch?**
Not here. Use **Settings → Branch Maintenance** (Add New). The new branch gets the number after the highest existing code, in three digits.

**Should I make a closed branch In-Active?**
Making it In-Active removes it from many reports and lists (see section 5). Its old entries stay.

**Two branches share customers. How do I make one find the other's customers?**
Give both the same **Group Code**.

## 10. Related screens

- Settings → Branch Maintenance — the same screen with **Add New**.
- Zone Maintenance — the zones.
- Item Maintenance — the **Tax** setting; an invoice with no item set to **Tax** = **Yes** is not sent to FBR.
- A/C Maintenance — the 13-50 branch accounts at Head Office.
- FBR Sale Report — the FBR status of each invoice, and Resend.
- Branch sale and sale return screens — the printed invoice.
- Branch sale and sale order screens — the mobile number look-up.
- Item Receive Auto, Sale Status, Sale Return Status (Head Office) — use the branch account.
- Emp Comm HO Auto JV — the branch-wise commission JV.
- Shop Vs HO Balance Report, Welfare Sheet.
- BM T/O Comparison Report, BM T/O HO Comparison Report, Turnover Sheet.

## 11. Points to confirm (reviewer)

- **Name is not saved on edit.** The software keeps the old name and still says "Updated Successfully". Is the name meant to be fixed after a branch is added? If so, the box should be read-only; if not, it needs to be saved.
- **Branches with no Group Code.** 28 branches have no Group Code. In the mobile number look-up they are treated as one group, so they share customer history with each other. Is that wanted? (A Group Code typed and then deleted is saved as an empty text, which is not the same as "no Group Code".)
- **Users without the Admin role** can see the Edit button (if they have the Edit right) and fill the form, but the save is refused with no message, and the zone list in the form stays empty for them. The Branch Account list also stays empty for users who do not have Head Office in their branches. Should the button be hidden for them?
- **Branch Account empty or repeated.** The Welfare Sheet fails with a system error if an active branch (other than Head Office) with welfare employees has no Branch Account; the Emp Comm HO Auto JV fails if any listed branch has none (when the BM turnover, SM turnover or Fix commission part of the JV has an amount); the Shop Vs HO Balance Report fails if two active branches have the same account or both have none. Should the account be required and unique?
- **Typing changes case.** Typing in the FBR Token / NTN / STRN boxes turns letters into capitals; a typed FBR token is saved in capitals except the last letter. Should these boxes keep the exact text?
- **FBR Token** is sent to the browser of anyone who opens this list, and old and new tokens are kept in the change history. Is that acceptable?
- **10 active branches (besides Head Office) have no POS Id** (0 or empty): 031, 046, 059, 065, 067, 081, 084, 085, 089, 090. Their new sale invoices are marked *POS Id Empty* and not sent to FBR. Are these branches meant to be outside FBR?
- The Branch Account list allows **13-50-001 to 13-50-999**, but the Shop Vs HO Balance Report reads only accounts starting **13-50-5**. Should the list be limited to 13-50-5xx?
- This screen is also on the menu as 01-014-000, 01-012-020 (under Basic Maintenance) and 04-017-000 (Utilities). 01-012-020 opens the "Page Not Found!" page, because its link is built as /files/basic-maintenance/files/branch-mnt-user. Are four menu entries needed?
