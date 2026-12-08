---
screen: Designation Maintenance
area: Files
route: /files/designation-maintenance
mcode: 01-012-009
status: draft
reviewed: no
---

# Designation Maintenance (ڈیزگنیشن مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

یہ عہدوں (designation) کی لسٹ ہے جو ملازم پر لگائے جاتے ہیں — مثلاً SALES OFFICER، BRANCH MANAGER اور SALES MANAGER۔ یہی لسٹ Employee Maintenance میں اور HR ماڈیول کی Master Employee Maintenance میں استعمال ہوتی ہے۔

## کون استعمال کرتا ہے

HR اور ہیڈ آفس کا عملہ۔

## لسٹ والا صفحہ

Add New (Insert کا حق چاہیے)، All / Active / In-Active والے chips گنتی کے ساتھ، اور Search۔

**کالم:** Sr#، Code، Description، Status، Action۔ Action میں: View (View کا حق)، Edit (Edit کا حق) اور Delete۔

## فیلڈز

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Code | ہاں | تین ہندسے۔ نیا بناتے وقت سسٹم اگلا کوڈ خود ڈالتا ہے (اب تک کا سب سے بڑا کوڈ، ڈیلیٹ شدہ سمیت، جمع ایک)۔ آپ دوسرا کوڈ بھی لکھ سکتے ہیں؛ خانے سے نکلتے ہی چیک ہوتا ہے۔ Edit میں Code کا خانہ نہیں آتا — کوڈ فارم کے اوپر لکھا ہوتا ہے اور بدلا نہیں جا سکتا۔ |
| Designation Description | ہاں | 40 حروف تک۔ لکھتے ہوئے حروف خود بڑے (capital) ہو جاتے ہیں۔ |
| Status | — | Active یا In-Active۔ نیا عہدہ ہمیشہ Active محفوظ ہوتا ہے۔ |

جب تک آپ کچھ بدلیں نہیں اور سارے خانے ٹھیک نہ ہوں، Save کا بٹن بند رہتا ہے۔ فارم میں Enter دبانے سے بھی Save ہو جاتا ہے۔

لسٹ زیادہ سے زیادہ 5000 عہدے لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے۔ Delete یہ نہیں دیکھتا کہ یہ عہدہ ابھی کسی ملازم پر لگا ہے یا نہیں۔

> **دھیان رہے:** Update کے بعد میسج آتا ہے *"Department (…) Updated Successfully!"* حالانکہ **عہدہ** محفوظ ہوا ہے۔ یہ صرف لکھائی کی بات ہے؛ عہدہ ٹھیک محفوظ ہوتا ہے۔

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | کوڈ یا نام خالی ہے، یا نام 40 حروف سے لمبا ہے۔ | خانے بھریں۔ |
| *The Code Already Exist!!* | یہ کوڈ پہلے سے کسی عہدے کا ہے۔ | سسٹم والا کوڈ لے لیں۔ |
| *Code Already Exist!* | Save پر پتا چلا کہ یہ کوڈ پہلے سے لیا ہوا ہے (ڈیلیٹ شدہ عہدے کا کوڈ بھی گنا جاتا ہے)۔ | دوسرا کوڈ لکھیں۔ |
| *Access Denied* | اسکرین کا حق نہیں۔ | ایڈمن سے اِس اسکرین کا View حق دلوائیں (User Maintenance → Privileges)۔ |
| *You are Not Allowed to Copy the Content!* | آپ نے Ctrl + C دبایا۔ کاپی کے لیے Print اور Excel دونوں حق چاہییں، اور آپ کے پاس اِن میں سے کم از کم ایک نہیں ہے۔ | — |

## عام سوالات

**کیا عہدے سے یہ طے ہوتا ہے کہ بندہ سافٹ ویئر میں کیا کر سکتا ہے؟**
نہیں۔ اجازت یوزر کو دیے گئے حقوق سے طے ہوتی ہے (User Maintenance → Privileges)، عہدے سے نہیں۔ عہدہ صرف ریکارڈ اور رپورٹ کے لیے ہے۔

**کیا کسی عہدے کے لیے تنخواہ یا کمیشن میں کوئی خاص اصول ہے؟**
نہیں۔ سافٹ ویئر کا کوئی تنخواہ یا کمیشن والا اصول عہدہ نہیں دیکھتا۔ یہی لسٹ ہر برانچ کے لیے ہے۔

**عہدہ اب استعمال نہیں ہوتا۔**
ڈیلیٹ کرنے کے بجائے In-Active کر دیں۔ دھیان رہے: In-Active عہدہ Employee Maintenance اور Master Employee Maintenance کی Designation لسٹ میں پھر بھی آتا ہے، یعنی چنا جا سکتا ہے۔

## متعلقہ اسکرینیں

- Employee Maintenance — عہدہ وہیں چنا جاتا ہے۔
- Master Employee Maintenance (HR) — عہدہ یہاں بھی چنا جاتا ہے۔
- Department Maintenance۔
- HR کی رپورٹیں۔

## ریویو کرنے والے سے تصدیق

- In-Active عہدہ Employee Maintenance اور Master Employee Maintenance کی Designation لسٹ میں پھر بھی آتا ہے۔ کیا ایسا ہی ہونا چاہیے؟
