---
screen: Customer Booking
area: Files
route: /files/customer-booking (add/edit/view at /files/add-customer-booking, /files/edit-customer-booking, /files/view-customer-booking)
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Customer Booking

## 1. What is this screen?

This is where an enquiry for an installment purchase is recorded **before** it becomes a sale. The customer's details, what they want to buy, the advance they are offering and the installment plan they are asking for are booked here and sent for verification.

The booking then moves through a status — Forwarded, Accepted, Margin & Accepted, Rejected, Delayed or Cancelled — so everyone can see where each case stands.

## 2. Who uses it

Branch sales staff who take the enquiry, and the office staff who verify and decide it.

## 3. The list page

Add New, Filters (branch), per-column filters, refresh and search.

**Status chips:** All, Forwarded, Accepted, Margin & Accepted, Rejected, Delayed, Canceled — each with its own count, so the pending work is visible at a glance.

**Columns:** Sr#, Book #, Branch Name, Form #, Customer Name, CNIC #, Mobile #, Status, Action.

The list is paged on the server, 200 bookings at a time, and the status chips and the search box are applied by the server. Delete needs the **Edit right and Super Admin**.

## 4. Fields — what each one means

### Top

| Field | Required | Notes |
|---|---|---|
| Select Branch | Yes | The branch taking the booking. |
| Trn Date & Time | — | Filled by the system. |
| Booking # | Yes | Typed by hand, maximum 15 characters. It is the branch's own booking number. Separately, the software gives every booking its own running transaction number of its own. |
| Form # | — | The paper form number, where one is used. |
| Online Customer | — | Turn on when the enquiry came through the online form rather than a branch visit. |

### Customer Information

| Field | Required | Notes |
|---|---|---|
| CNIC # | Yes | Must be complete. The check runs **only while adding** a booking. If this CNIC has been booked before, a **CNIC History** icon appears; it lists every earlier booking of that CNIC — **from every branch** — with its date, its status and the branch name, newest first. |
| Customer Name / Father Name | Yes | Maximum 40 characters each. |
| Mobile # | Yes | Must be complete. |
| Address | Yes | Maximum 200 characters. |
| Phone # | No | |
| Booking Remarks | No | Maximum 400 characters. |
| Salesman | No | The employee who took the enquiry. |

### Item Information

| Field | Required | Notes |
|---|---|---|
| Product | Yes | What the customer wants. Maximum 40 characters. |
| Price | Yes | The asking price. |
| Advance | Yes | The advance the customer is offering. |
| Installment | Yes | The monthly installment being asked for. |
| Month | Yes | How many months. |

### Other Information

| Field | Required | Notes |
|---|---|---|
| Verified By | Yes | Who will verify this customer. Starts at 001. |
| Status | — | Forwarded, Accepted, Margin & Accepted, Rejected, Delayed or Cancel. |
| Date & Time | — | When the status was set. |
| Remarks | No | Why the status was set this way. |
| Active Customer | — | Active or In-Active. |

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | A required field is empty or half-filled. | Fill the highlighted fields — CNIC and mobile must be complete. |
| *Could not load booking data* | The booking could not be opened. | Refresh the list and try again. |
| *Customer Booking (…) Deleted Successfully!* | The booking was marked deleted. | Super Admin only. |
| *Access Denied* | No right to view this screen. | Ask for the right in User Rights. |

## 6. Common questions

**What is the difference between a booking and an installment sale?**
A booking is the request, before anything is sold. The installment sale is the actual sale, entered on the Installment Sale (I-) screen once the booking is accepted and the customer is created in Customer Maintenance.

**What does "Margin & Accepted" mean?**
It is an acceptance with a condition on the margin — please see the reviewer note below; the exact business meaning should be written by the business.

**A customer has applied before.**
The CNIC History icon shows every earlier booking for that CNIC, from any branch, with the status each one ended in. Check it before accepting. The icon only appears while a **new** booking is being entered.

**Does a booking create a customer automatically?**
No. The customer is created in Customer Maintenance, and the sale is entered separately.

**Can a CNIC that was rejected before be booked again?**
Yes. The software does not block it — it only shows the CNIC History icon so the earlier bookings can be seen. Whether to accept such a case is a decision for the office, not a system block.

## 7. Related screens

- Customer Maintenance — where the installment customer is created.
- Installment Sale (I-) — the sale itself.
- Customer Booking Summary reports — shop-wise and Verified By wise.
- Verified By Maintenance.

## 8. Points to confirm (reviewer)

- **Margin & Accepted** and **Delayed** — what do they mean in practice, and who sets them?
- Who is allowed to change a booking's status?
- A rejected CNIC can be booked again today — nothing blocks it. Should the software start blocking it?
- Is the **Online Customer** flag connected to the website, or set by hand?
