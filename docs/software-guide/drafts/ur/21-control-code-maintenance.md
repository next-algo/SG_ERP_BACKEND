---
screen: Control Code Maintenance
area: Files
route: /files/control-code-maintenance
mcode: 01-012-006
status: draft
reviewed: no
---

# Control Code Maintenance (کنٹرول کوڈ مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

Control وہ عنوان ہے جس کے نیچے کھاتوں کا ایک گروپ آتا ہے۔ A/C Maintenance میں ہر کھاتے کو ایک Control کے نیچے رکھا جا سکتا ہے (Control A/C کا خانہ، جو خالی بھی چھوڑا جا سکتا ہے)۔

اِس کمپنی میں Control زیادہ تر **سپلائر اور برانڈ** کے نام ہیں (Dawlance، PEL، Waves Singer، LG، Haier وغیرہ)، اور ساتھ بینک گروپ، ملازمین اور گاہکوں کے گروپ جیسے عنوان۔ Control **300 — INSTALLMENT CONTROL LEDGER** واحد Control ہے جسے سافٹ ویئر اُس کے کوڈ سے پہچانتا ہے: Customer Maintenance سے بننے والا ہر قسطوں والا کھاتہ اِسی کے نیچے جاتا ہے۔

Control کے حساب سے کھاتے Control Ledger، Control Detail Ledger اور Control Code Balance Report میں گروپ ہوتے ہیں۔ Control پر لگی Company کو Stock Vs Payable Report استعمال کرتی ہے۔

## کون استعمال کرتا ہے

ہیڈ آفس کا اکاؤنٹس عملہ۔ نئے Control کم ہی بنتے ہیں۔

## لسٹ والا صفحہ

Add New (Insert کا حق چاہیے)، Filters (Status: All، Active یا Non-Active — لسٹ دوبارہ لوڈ کرتا ہے؛ Active یا Non-Active چننے پر Filters کے ساتھ اُسی نام کا چھوٹا chip نظر آتا ہے)، All / Active / In-Active والے chips گنتی کے ساتھ، اور code، name یا company سے Search۔

**کالم:** Sr#، Code، Name، Company، Status، Action۔ Action میں: View (View کا حق)، Edit (Edit کا حق) اور Delete۔

Control بنانے یا Edit کرنے کے بعد لسٹ دوبارہ لوڈ نہیں ہوتی: نیا Control سب سے اوپر آ جاتا ہے اور Edit والی row اپنی جگہ بدل جاتی ہے۔

## فیلڈز

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Code | ہاں | تین ہندسے۔ سسٹم سب سے بڑے کوڈ کے بعد والا نمبر ڈالتا ہے، مگر صرف 999 تک — اور 999 پہلے سے استعمال میں ہے، اِس لیے ابھی یہ خانہ خالی آتا ہے: کوئی خالی تین ہندسوں والا کوڈ خود لکھیں۔ خانے سے نکلتے ہی چیک ہوتا ہے، اور جب تک کوڈ available نہ دکھے Save کا بٹن بند رہتا ہے (Enter دبانے سے پھر بھی Save کی کوشش ہوتی ہے؛ لیا ہوا کوڈ ہو تو Save رک جاتا ہے)۔ Edit میں Code کا خانہ نہیں آتا اور کوڈ بدلا نہیں جا سکتا۔ |
| Name | ہاں | 40 حروف تک۔ لکھتے ہوئے حروف خود بڑے (capital) ہو جاتے ہیں۔ |
| Company | نہیں | یہ Control کس کمپنی کا ہے۔ لسٹ میں دکھتی ہے۔ Stock Vs Payable Report اِسے استعمال کرتی ہے: اِس Control کے نیچے والے کھاتوں کا payable اِسی کمپنی میں گنا جاتا ہے، اور جس Control کی کمپنی نہ ہو وہ اُس رپورٹ کے payable میں نہیں آتا۔ |
| Status | — | Active یا In-Active۔ نیا Control Active محفوظ ہوتا ہے؛ بٹن Edit میں آتا ہے۔ In-Active Control، A/C Maintenance کی Control A/C لسٹ میں نہیں آتا۔ |

لسٹ زیادہ سے زیادہ 10,000 Control لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے۔ Delete یہ نہیں دیکھتا کہ Control کے نیچے کھاتے ہیں یا نہیں۔

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | کوڈ یا نام خالی ہے، یا نام 40 حروف سے لمبا ہے۔ | خانے بھریں۔ |
| *The Code Already Exist!!* | یہ کوڈ پہلے سے کسی Control کا ہے۔ | کوئی دوسرا کوڈ لکھیں۔ |
| *Code Already Exist!* | Save پر پتا چلا کہ یہ کوڈ پہلے سے لیا ہوا ہے۔ | دوسرا کوڈ لکھیں۔ |
| *Access Denied* | اسکرین کا حق نہیں۔ | ایڈمن سے اِس اسکرین کا View حق دلوائیں (User Maintenance → Privileges)۔ |
| *You are Not Allowed to Copy the Content!* | آپ نے Ctrl + C دبایا۔ کاپی کے لیے Print اور Excel دونوں حق چاہییں، اور آپ کے پاس اِن میں سے کم از کم ایک نہیں ہے۔ | — |

## عام سوالات

**کیا Control اکثر بنانے پڑتے ہیں؟**
نہیں۔ نئے Control کم ہی بنتے ہیں۔ کھاتے A/C Maintenance میں بنتے ہیں اور پہلے سے موجود Control کے نیچے رکھے جاتے ہیں۔

**کھاتے کا Control نہ ہو تو کیا ہوتا ہے؟**
وہ کھاتہ Control Ledger اور Control Detail Ledger میں نہیں آئے گا، اور Control Code Balance Report میں بھی نہیں جب کوئی خاص Control چنا ہو۔ A/C Maintenance کا data health check ایسے کھاتے ڈھونڈ لیتا ہے۔

**Control کو دوسری کمپنی میں لے جا سکتے ہیں؟**
ہاں، Edit کر کے۔ نیچے والے کھاتوں کی اپنی کمپنی وہی رہتی ہے؛ فرق Stock Vs Payable Report میں آتا ہے، جہاں اِس Control کے سارے کھاتوں کا payable نئی کمپنی میں چلا جاتا ہے۔ پہلے اکاؤنٹس والوں سے پوچھ لیں۔

## متعلقہ اسکرینیں

- A/C Maintenance — کھاتے اِنہی Control کے نیچے رکھے جاتے ہیں؛ وہاں کا Add Control Code بٹن یہی فارم کھولتا ہے۔
- Control Ledger، Control Detail Ledger، Control Code Balance Report۔
- Customer Maintenance — ہر نئے کسٹمر کا کھاتہ Control 300 کے نیچے جاتا ہے۔
- Stock Vs Payable Report — ہر Control پر لگی Company استعمال کرتی ہے۔

## ریویو کرنے والے سے تصدیق

- کیا گائیڈ میں اہم Control نام سے لکھے جائیں، اب جب پتا ہے کہ زیادہ تر سپلائر اور برانڈ کے نام ہیں؟
- کوڈ 999 استعمال ہو چکا ہے، اِس لیے سسٹم اب کوئی کوڈ نہیں بتا سکتا۔ کیا 999 (IZONE AR TRADING) آخری کوڈ ہونا تھا؟
- Delete یہ نہیں دیکھتا کہ Control کے نیچے کھاتے ہیں یا نہیں (Control 300 کے نیچے 66,000 سے زیادہ کھاتے ہیں)۔ کیا اِسے روکنا چاہیے؟
- chip یا Search لگا ہو اور کوئی row Edit کریں، تو اسکرین کی اپنی پوری لسٹ میں کوئی دوسری row بدل جاتی ہے۔ chip یا Search بدلنے پر غلط row دکھتی ہے، جب تک لسٹ دوبارہ لوڈ نہ ہو (صفحہ reload یا Filters)۔
