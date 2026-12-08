---
screen: Department Maintenance
area: Files
route: /files/department-maintenance
mcode: 01-012-010
status: draft
reviewed: no
---

# Department Maintenance (ڈیپارٹمنٹ مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

یہ ڈیپارٹمنٹوں کی لسٹ ہے جو ملازم پر لگائے جاتے ہیں — مثلاً SALES، HEAD OFFICE، WAREHOUSE، HR اور IT۔ یہی لسٹ Employee Maintenance میں اور HR ماڈیول میں (Master Employee Maintenance، job posting اور job application) استعمال ہوتی ہے، اور HR کی attendance رپورٹیں ڈیپارٹمنٹ کے حساب سے فلٹر ہو سکتی ہیں۔

## کون استعمال کرتا ہے

HR اور ہیڈ آفس کا عملہ۔

## لسٹ والا صفحہ

Add New (Insert کا حق چاہیے)، All / Active / In-Active والے chips گنتی کے ساتھ، اور Search۔

**کالم:** Sr#، Code، Description، Status، Action۔ Action میں: View (View کا حق)، Edit (Edit کا حق) اور Delete۔

## فیلڈز

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Code | ہاں | تین ہندسے۔ نیا بناتے وقت سسٹم اگلا کوڈ خود ڈالتا ہے (اب تک کا سب سے بڑا کوڈ، ڈیلیٹ شدہ سمیت، جمع ایک)۔ آپ دوسرا کوڈ بھی لکھ سکتے ہیں؛ خانے سے نکلتے ہی چیک ہوتا ہے۔ Edit میں Code کا خانہ نہیں آتا — کوڈ فارم کے اوپر لکھا ہوتا ہے اور بدلا نہیں جا سکتا۔ |
| Department Description | ہاں | 40 حروف تک۔ لکھتے ہوئے حروف خود بڑے (capital) ہو جاتے ہیں۔ |
| Status | — | Active یا In-Active۔ نیا ڈیپارٹمنٹ ہمیشہ Active محفوظ ہوتا ہے۔ |

جب تک آپ کچھ بدلیں نہیں اور سارے خانے ٹھیک نہ ہوں، Save کا بٹن بند رہتا ہے۔ فارم میں Enter دبانے سے بھی Save ہو جاتا ہے۔

لسٹ زیادہ سے زیادہ 5000 ڈیپارٹمنٹ لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے۔ Delete یہ نہیں دیکھتا کہ ڈیپارٹمنٹ میں ابھی ملازم ہیں یا نہیں۔

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | کوڈ یا نام خالی ہے، یا نام 40 حروف سے لمبا ہے۔ | خانے بھریں۔ |
| *The Code Already Exist!!* | یہ کوڈ پہلے سے کسی ڈیپارٹمنٹ کا ہے۔ | سسٹم والا کوڈ لے لیں۔ |
| *Code Already Exist!* | Save پر پتا چلا کہ یہ کوڈ پہلے سے لیا ہوا ہے (ڈیلیٹ شدہ ڈیپارٹمنٹ کا کوڈ بھی گنا جاتا ہے)۔ | دوسرا کوڈ لکھیں۔ |
| *Access Denied* | اسکرین کا حق نہیں۔ | ایڈمن سے اِس اسکرین کا View حق دلوائیں (User Maintenance → Privileges)۔ |
| *You are Not Allowed to Copy the Content!* | آپ نے Ctrl + C دبایا۔ کاپی کے لیے Print اور Excel دونوں حق چاہییں، اور آپ کے پاس اِن میں سے کم از کم ایک نہیں ہے۔ | — |

## عام سوالات

**ڈیپارٹمنٹ اب استعمال نہیں ہوتا۔**
In-Active کر دیں۔ جو ملازم پہلے سے اِس میں ہیں اُن پر یہی رہے گا۔ دھیان رہے: In-Active ڈیپارٹمنٹ Employee Maintenance اور Master Employee Maintenance کی Department لسٹ میں پھر بھی آتا ہے، یعنی چنا جا سکتا ہے۔

**نام بدل سکتے ہیں؟**
ہاں۔ Edit کر کے Save کر دیں، جہاں جہاں دکھتا ہے نیا نام آ جائے گا۔

**کیا ہر برانچ کے اپنے ڈیپارٹمنٹ ہوتے ہیں؟**
نہیں۔ ڈیپارٹمنٹوں کی ایک ہی لسٹ ہے جو ہر برانچ کے لیے ہے۔

## متعلقہ اسکرینیں

- Employee Maintenance — ڈیپارٹمنٹ وہیں چنا جاتا ہے۔
- Designation Maintenance — عہدے۔ عہدہ کسی ڈیپارٹمنٹ سے جُڑا ہوا نہیں ہوتا۔
- Master Employee Maintenance (HR) — ڈیپارٹمنٹ یہاں بھی چنا جاتا ہے۔
- HR کی attendance رپورٹیں — ڈیپارٹمنٹ کے حساب سے فلٹر۔
- User Maintenance → HR → Location Access → Departments — HR والا یوزر کن ڈیپارٹمنٹوں کا عملہ دیکھ سکتا ہے۔

## ریویو کرنے والے سے تصدیق

- In-Active ڈیپارٹمنٹ Employee Maintenance اور Master Employee Maintenance کی Department لسٹ میں پھر بھی آتا ہے۔ کیا ایسا ہی ہونا چاہیے؟
