---
screen: Technician Maintenance
area: Files
route: /files/technician-maintenance
mcode: TBD
status: draft
reviewed: no
---

# Technician Maintenance (ٹیکنیشن مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

یہ اُن ٹیکنیشن کی لسٹ ہے جو گاہکوں کی شکایتوں پر جاتے ہیں۔ ہر شکایت اِسی لسٹ میں سے کسی ٹیکنیشن کو دی جاتی ہے، اور پھر اُس کی کارکردگی کی رپورٹ بھی یہیں سے بنتی ہے۔

## کون استعمال کرتا ہے

ہیڈ آفس کا سروس ڈیپارٹمنٹ۔

## لسٹ والا صفحہ

Add New، All / Active / In-Active والے chips، Refresh اور Search۔

**کالم:** Sr#، Code، Technician Name، Description، Mobile Number، Status، Action۔

یہ لسٹ ایک وقت میں صرف **100 ٹیکنیشن** لوڈ کرتی ہے — Files کی سب اسکرینوں میں سب سے کم۔ Delete صرف **Super Admin** کو دکھتا ہے۔

## فیلڈز

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Code | ہاں | تین ہندسے، نیا بناتے وقت سسٹم خود ڈالتا ہے۔ Edit میں صرف پڑھنے کے لیے۔ |
| Technician Name | ہاں | 20 حروف تک۔ ٹیکنیشنوں میں **نام دوبارہ نہیں ہو سکتا**۔ |
| Technician Type | ہاں | **In House** (کمپنی کا اپنا بندہ) یا **Out Source** (باہر کا ٹھیکیدار)۔ |
| Mobile # | نہیں | لکھیں تو پورا نمبر لکھیں۔ |
| Whatsapp # | نہیں | شکایت کی تفصیل واٹس ایپ پر اِسی نمبر پر جاتی ہے۔ |
| Technician Description | ہاں | 60 حروف تک۔ |
| Address | نہیں | 60 حروف تک۔ |
| Status | — | Active یا In-Active۔ |

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | کوئی ضروری خانہ خالی ہے۔ | نمایاں خانے بھریں۔ |
| *Code Already Exist!* | یہ کوڈ پہلے سے کسی ٹیکنیشن کا ہے۔ | سسٹم والا کوڈ لے لیں۔ |
| *Name Already Exist!* | یہ نام پہلے سے کسی ٹیکنیشن کا ہے۔ | دوسرا نام رکھیں — ایک ہی نام کے دو ٹیکنیشن نہیں بن سکتے۔ |
| *Technician (code) Deleted Successfully!* | ٹیکنیشن ڈیلیٹ ہو گیا۔ | صرف Super Admin کر سکتا ہے۔ |

## عام سوالات

**In House اور Out Source میں کیا فرق ہے؟**
In House کمپنی کا اپنا ٹیکنیشن ہے، Out Source باہر کا بندہ یا فرم۔ یہ اِس لیے رکھا جاتا ہے تاکہ دونوں کی شکایتیں اور خرچہ الگ الگ دیکھے جا سکیں۔

**واٹس ایپ نمبر الگ کیوں ہے؟**
کیونکہ کال والا نمبر اور واٹس ایپ والا نمبر ہمیشہ ایک نہیں ہوتا۔ شکایت کی تفصیل واٹس ایپ والے نمبر پر جاتی ہے۔

**ٹیکنیشن نوکری چھوڑ گیا۔**
In-Active کر دیں۔ جو شکایتیں پہلے اُس کے نام لگی ہیں، اُن کا ریکارڈ محفوظ رہے گا۔

## متعلقہ اسکرینیں

- Complaint Booking اور Complaint Management۔
- Technician Complaint Portal — جہاں ٹیکنیشن اپنی شکایتیں دیکھتا ہے۔
- Complaint Reports۔
