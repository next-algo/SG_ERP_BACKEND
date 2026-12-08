---
screen: Bank Maintenance
area: Files
route: /files/bank-maintenance
mcode: TBD
status: draft
reviewed: no
---

# Bank Maintenance (بینک مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

یہ بینکوں کے ناموں کی لسٹ ہے، جو پورے سافٹ ویئر میں استعمال ہوتی ہے — چیک، آن لائن ٹرانسفر اور کارڈ کی ادائیگی میں، جہاں بینک کا نام لکھنا پڑتا ہے۔

## کون استعمال کرتا ہے

ہیڈ آفس کا اکاؤنٹس عملہ۔

## لسٹ والا صفحہ

Add New، All / Active / In-Active والے chips، Refresh اور Search۔

**کالم:** Sr#، Code، Bank Description، Status، Action۔

## فیلڈز

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Code | ہاں | تین ہندسے، نیا بناتے وقت سسٹم خود ڈالتا ہے۔ Edit میں صرف پڑھنے کے لیے۔ |
| Bank Description | ہاں | بینک کا نام، 40 حروف تک۔ |
| Status | — | Active یا In-Active۔ |

لسٹ زیادہ سے زیادہ 1000 بینک لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے۔

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | کوڈ یا نام خالی ہے۔ | خانے بھریں۔ |
| *The Code Already Exist!!* | یہ کوڈ پہلے سے کسی بینک کا ہے۔ | سسٹم والا کوڈ لے لیں۔ |
| *Access Denied* | اسکرین کا حق نہیں۔ | User Rights میں حق دلوائیں۔ |

## عام سوالات

**کیا یہ بینک اکاؤنٹ والی بات ہے؟**
نہیں۔ یہ صرف بینکوں کے ناموں کی لسٹ ہے۔ کمپنی کے اپنے بینک **کھاتے** Account Code Maintenance میں بنتے ہیں۔

**بینک کا نام کہاں استعمال ہوتا ہے؟**
ادائیگی کی انٹریوں میں: چیک (چیک کس بینک کا ہے)، آن لائن (کس بینک سے کس بینک میں گیا) اور کارڈ (رقم کس بینک میں آئی)۔

**ادائیگی کی اسکرین پر کوئی بینک نہیں مل رہا۔**
یہاں بنا دیں، یا دیکھیں کہ وہ Active ہے۔

## متعلقہ اسکرینیں

- Cash Receipt Voucher — Invoice Payment میں چیک، آن لائن اور کارڈ پر بینک لکھا جاتا ہے۔
- Bank Receipt Voucher اور Bank Payment Voucher۔
- Bank Register اور Cash & Bank Balance کی رپورٹیں۔
