---
screen: Series Maintenance
area: Files
route: /files/series-maintenance
mcode: TBD
status: draft
reviewed: no
---

# Series Maintenance (سیریز مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

Series اُس لائن کا نام ہے جس میں کسی برانڈ کا ماڈل آتا ہے — جیسے "انورٹر" سیریز یا "اکانومی" سیریز۔ یہ آئٹم پر لگانا لازمی نہیں، بس ملتے جلتے ماڈل اکٹھے رکھنے کے لیے ہے۔

## کون استعمال کرتا ہے

ہیڈ آفس کا عملہ جو پروڈکٹ کا ریکارڈ سنبھالتا ہے۔

## لسٹ والا صفحہ

Add New، All / Active / In-Active والے chips، Refresh اور Search۔

**کالم:** Sr#، Code، Series Description، Status، Action۔

## فیلڈز

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Code | ہاں | تین ہندسے، نیا بناتے وقت سسٹم خود ڈالتا ہے۔ Edit میں صرف پڑھنے کے لیے۔ |
| Series Description | ہاں | 40 حروف تک۔ |
| Status | — | Active یا In-Active۔ |

لسٹ زیادہ سے زیادہ 1000 سیریز لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے۔

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | کوڈ یا نام خالی ہے۔ | خانے بھریں۔ |
| *The Code Already Exist!!* | یہ کوڈ پہلے سے کسی سیریز کا ہے۔ | سسٹم والا کوڈ لے لیں۔ |
| *Access Denied* | اسکرین کا حق نہیں۔ | User Rights میں حق دلوائیں۔ |

## عام سوالات

**کیا آئٹم پر Series لگانا ضروری ہے؟**
نہیں۔ Type، Company، Category اور Capacity لازمی ہیں؛ Series اختیاری ہے اور بعد میں ہٹائی بھی جا سکتی ہے۔

**Series اور Category میں کیا فرق ہے؟**
Category بتاتی ہے کہ چیز کیا ہے (مثلاً AC)۔ Series بتاتی ہے کہ وہ برانڈ کی کون سی لائن کی ہے۔

**کون سی رپورٹ Series استعمال کرتی ہے؟**
کوئی نہیں۔ Type، Company، Category اور Capacity کے برعکس، کوئی رپورٹ Series پر فلٹر یا گروپ نہیں کرتی — یہ صرف آئٹم پر لگی ہوئی ایک نشانی ہے۔

**آئٹم بناتے ہوئے نئی Series بن سکتی ہے؟**
ہاں — آئٹم کے فارم میں Series کے ساتھ **+** کا بٹن ہوتا ہے۔

## متعلقہ اسکرینیں

- Item Maintenance — Series وہیں لگتی ہے۔
- Type، Company، Category اور Capacity Maintenance۔
