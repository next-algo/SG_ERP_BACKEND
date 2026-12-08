---
screen: Cash Receipt Voucher (CRV)
area: Transactions → Accounting
route: /transactions/crv-maintenance
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Cash Receipt Voucher (CRV)

## 1. What is this screen?

This is where money received in cash is recorded. The cash account is debited and the account the money came from is credited.

Its most common use is receiving monthly installments from installment customers. When you enter an installment customer's account, the screen shows their balance, their installment amount and their outstanding, and fills in the installment amount for you.

## 2. Who uses it

Branch cashier and accounts staff.

## 3. Before you start

- Know the account the money is being received from (the customer's account for an installment).
- Know how the money came in: cash in hand, or against an invoice split across cash, cheque, online transfer or card.
- For installment collection, know whether it was collected by the customer himself, through a bank, or by an inspector.

## 4. The list page

**Top bar:** Add New, **Invoice Payment**, Filters (branch and financial year), Refresh, and search.

**Columns:** Sr#, Date, CRV #, Remarks, Total, Type, Action.

The **Type** column shows how the money was received — Cash, Cheque, Online or Credit Card.

## 5. Fields — what each one means

### Normal voucher (Add New)

| Field | Required | Notes |
|---|---|---|
| CRV # | — | The voucher number. Type and press Enter to open an existing voucher. |
| A/C Code | Yes | The cash account being debited. If your user has a default cash account it is filled automatically. |
| Trn Date / Time | — | Date and time of the receipt. |
| Remarks | Yes | Starts as *CASH RECEIVED*. Maximum 100 characters. |
| Invoice # | No | The invoice this receipt relates to. |

**The entry table** — one line per account the money is received from:

| Column | Notes |
|---|---|
| A/C Code | The account being credited. Press Enter to search. |
| Description | Required. A short note for the ledger. |
| Receipt | The receipt book number. Filling it sets the Status to **I** (Inspector) automatically. |
| Credit Amount | The amount received. For an installment account the customer's installment amount is filled in for you. |
| Status | How it was collected: **S** Self, **B** Bank, **I** Inspector, **N** Normal. |
| Curr. Bal | The account's current balance. |
| Action | Delete the row. |

**The installment panel** at the bottom shows, for the account on the current line:
- **Bal** — the customer's balance
- **Inst** — their monthly installment amount
- **O/S** — their outstanding amount

If the balance is zero, the screen warns *"Please Note: Receipt not Allowed due to zero Balance!!"* — the account is already settled.

### Invoice Payment

The **Invoice Payment** button opens a different window, used when a single receipt is split across several payment methods:

1. Find the invoice — by Sale Year and INV #, or by Instal. INV # / Instal. A/C.
2. The invoice details and the customer are filled in.
3. Choose the **Collection Type** (Self, Bank, Inspector, Normal).
4. Enter the payment split:

| Method | What has to be entered |
|---|---|
| Cash | Amount. |
| Cheque | Amount, cheque number, bank name. |
| Online | Amount, transaction ID, from bank, to bank, account title. |
| Credit Card | Amount, transaction ID, bank, card charges % and card charges amount. |

There is a limit on how many entries of each type can be added, set centrally.

## 6. Buttons and shortcuts

- **Save** — Alt + S. After saving, the screen asks *"Do you want Print?"*.
- **Print** — Alt + P.
- **Download PDF**.
- **Close** — Alt + C.

## 7. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *You can't Enter A/C (…) as Credit Account!!!* | The account being credited is the same as the cash account being debited. | Choose a different account for the line. |
| *Please Add Description of A/C …* | A line has an account but no description. | Write a short description. |
| *Please Enter Transaction Status of Entry: …* | A line has no Status. | Set S, B, I or N. The legend is shown by the screen. |
| *Please Add at-least one Entry!!* | The table is empty. | Add at least one line. |
| *Please Add Valid Account Code!!* | An account code is incomplete. | Press Enter and pick from the list. |
| *Balance is Zero — Receipt not Allowed due to zero Balance!!* | The installment account is already fully paid. | Check with the customer before receiving more. |
| *Empty Voucher Cannot be Saved!* | The voucher has nothing in it. | Add the entries. |
| *Invalid Account Code …* | The account does not exist in this branch. | Use the search to pick a valid account. |
| *Please Enter the Cheque Number against Payment …* | A cheque entry has no cheque number. | Fill it in. |
| *Duplicate Cheque Numbers are not allowed in Cheque Payment!* | The same cheque number is entered twice. | Correct the duplicate. |
| *Please Enter the Transaction Id against Payment …* | An online or card entry has no transaction ID. | Fill it in. |
| *Duplicate Transaction IDs are not allowed…* | The same transaction ID is entered twice. | Correct the duplicate. |
| *You can not add more than N Cheque / Online / Credit Card Payments!* | You have reached the limit for that method. | Combine the entries, or ask for the limit to be raised. |

## 8. How the numbers are calculated

- **Voucher total** = the sum of the credit amounts on the lines.
- Each line **credits** the account on the line and the whole total **debits** the cash account at the top.
- **Installment amount** filled in for you = the installment amount agreed on that customer's installment sale.
- **O/S (outstanding)** shown in the panel comes from the customer's installment ledger.
- **Status (S / B / I / N)** is not just a note — the Installment Recovery Report uses it to split a branch's collection into Self, Bank and Inspector.

## 9. Common questions

**What is the difference between Add New and Invoice Payment?**
Add New is the normal cash voucher — one or more accounts, all received in cash. Invoice Payment is for one invoice whose payment is split across cash, cheque, online and card in one go.

**The installment amount came in by itself. Can I change it?**
Yes. If the customer paid more or less, type the actual amount received.

**What do S, B, I and N mean?**
Self, Bank, Inspector and Normal — how the money was collected. Entering a receipt book number sets it to Inspector automatically.

**The customer wants to pay more than one installment.**
Enter the full amount received. How it is treated in recovery is explained in the Installment Recovery Report guide — anything above two installments is reported as **Extra**.

**Why does the screen warn me about zero balance?**
That customer's account is already settled. Check before taking more money.

## 10. Related screens

- Installment Sale (I-) — where the installment schedule is created.
- Installment Ledger and Installment Recovery Report — where these receipts show up.
- Bank Receipt Voucher — the same idea for money received into a bank.
- Cash Payment Voucher — for money paid out.
- Customer Ledger — the account view of these entries.

## 11. Points to confirm (reviewer)

- **Normal (N)** status — when should the staff use it rather than Self?
- Who is allowed to use **Invoice Payment**, and in which situations?
- Should the guide state the maximum number of cheque / online / card entries?
- Are card charges borne by the customer or the company?
