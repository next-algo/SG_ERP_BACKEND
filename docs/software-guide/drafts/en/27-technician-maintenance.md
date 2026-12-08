---
screen: Technician Maintenance
area: Files
route: /files/technician-maintenance
mcode: TBD — take from the Menu table in production
status: draft
reviewed: no
---

# Technician Maintenance

## 1. What is this screen?

This is the list of technicians who attend customer complaints. Each complaint is assigned to a technician from this list, and the technician's performance is then reported from it.

## 2. Who uses it

Head Office service department staff.

## 3. The list page

Add New, the All / Active / In-Active chips with counts, refresh and search.

**Columns:** Sr#, Code, Technician Name, Description, Mobile Number, Status, Action.

This list loads only **100 technicians** at a time — the smallest limit of any Files screen. Delete is shown only to a **Super Admin**.

## 4. Fields

| Field | Required | Notes |
|---|---|---|
| Code | Yes | Three digits, filled in by the system when adding. Read-only when editing. |
| Technician Name | Yes | Maximum 20 characters. **The name has to be unique** among technicians. |
| Technician Type | Yes | **In House** (company staff) or **Out Source** (outside contractor). |
| Mobile # | No | Must be complete if entered. |
| Whatsapp # | No | Used for sending complaint details on WhatsApp. |
| Technician Description | Yes | Maximum 60 characters. |
| Address | No | Maximum 60 characters. |
| Status | — | Active or In-Active. |

## 5. Rules the system checks

| Message | What it means | What to do |
|---|---|---|
| *Mandatory Fields Required!* | A required field is empty. | Fill the highlighted fields. |
| *Code Already Exist!* | Another technician uses this code. | Use the code the system suggests. |
| *Name Already Exist!* | Another technician already has this name. | Use a different name — two technicians with the same name are not allowed. |
| *Technician (code) Deleted Successfully!* | The technician was marked deleted. | Super Admin only. |

## 6. Common questions

**What is the difference between In House and Out Source?**
In House is the company's own technician; Out Source is an outside person or firm. It is recorded here so complaints and costs can be separated between the two.

**Why is the WhatsApp number separate from the mobile number?**
Because the number used for calls is not always the one used on WhatsApp. Complaint details are sent on the WhatsApp number.

**Is a technician tied to one branch or area?**
No. Any technician can be assigned to any complaint, from any branch — the software puts no restriction on it. Who goes where is decided by the service department.

**A technician has left.**
Make him In-Active. Complaints already assigned to him keep their history.

## 7. Related screens

- Complaint Booking and the Complaint Management console.
- Technician Complaint Portal — where a technician sees their own complaints.
- Complaint Reports.

## 8. Points to confirm (reviewer)

- Are Out Source technicians paid per complaint? A search of the whole solution found **no rate, charge or payment field for technicians anywhere** — unlike installers, who have a rate list. So if they are paid per visit, that is happening outside the software. Should it be recorded here?
