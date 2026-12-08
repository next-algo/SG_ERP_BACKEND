---
screen: Capacity Maintenance
area: Files
route: /files/capacity-maintenance
mcode: TBD
status: draft
reviewed: no
---

# Capacity Maintenance (کیپیسٹی مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

Capacity پروڈکٹ کا سائز یا ناپ ہے — جیسے 1.0 ٹن، 1.5 ٹن، 32 انچ، 200 لیٹر۔ ہر آئٹم پر یہ لازمی ہے، اور اِسی سے ملتے جلتے آئٹم ایک دوسرے سے الگ پہچانے جاتے ہیں۔

ڈھانچہ ایسے چلتا ہے: **Type → Company → Category → Capacity → Item**۔

## کون استعمال کرتا ہے

ہیڈ آفس کا عملہ جو پروڈکٹ کا ریکارڈ سنبھالتا ہے۔

## لسٹ والا صفحہ

Add New، All / Active / In-Active والے chips، Refresh اور Search۔

**کالم:** Sr#، Code، Capacity Description، Status، Action۔

## فیلڈز

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Code | ہاں | تین ہندسے، نیا بناتے وقت سسٹم خود ڈالتا ہے (سب سے بڑے کوڈ کے بعد والا)۔ Edit میں صرف پڑھنے کے لیے۔ |
| Capacity Description | ہاں | 40 حروف تک۔ |
| Status | — | Active یا In-Active۔ |

لسٹ زیادہ سے زیادہ 1000 Capacity لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے۔ Category اور Company کے برعکس، Capacity کو اُس وقت بھی In-Active کیا جا سکتا ہے جب اُس کے آئٹموں کا اسٹاک موجود ہو۔

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | کوڈ یا نام خالی ہے۔ | خانے بھریں۔ |
| *The Code Already Exist!!* | یہ کوڈ پہلے سے استعمال میں ہے۔ | سسٹم والا کوڈ لے لیں۔ |
| *Incorrect Format!* | جو قدر سرور کو گئی وہ صحیح شکل میں نہیں تھی۔ | صفحہ Ctrl + F5 سے تازہ کریں اور دوبارہ کوشش کریں۔ |

## عام سوالات

**کیا Capacity کسی Category سے جڑی ہوتی ہے؟**
آئٹم کے فارم میں Capacity کی لسٹ چنی ہوئی Category کے حساب سے چھوٹی ہو جاتی ہے، تاکہ صرف مناسب ناپ ہی سامنے آئیں۔

**آئٹم بناتے ہوئے نئی Capacity بن سکتی ہے؟**
ہاں — آئٹم کے فارم میں Capacity کے ساتھ **+** کا بٹن ہوتا ہے۔

**Capacity لکھنے کا کوئی طریقہ ہے؟**
سب ایک ہی انداز میں لکھیں، مثلاً ہر جگہ "1.5 TON"، نہ کہ کہیں "1.5 Ton" اور کہیں "1.5T"۔ رپورٹیں اِسی لکھائی پر گروپ بناتی ہیں۔

## متعلقہ اسکرینیں

- Type، Company اور Category Maintenance۔
- Item Maintenance — Capacity ہر آئٹم پر لازمی ہے۔
- آئٹم کی رپورٹیں — Capacity کے حساب سے فلٹر۔
