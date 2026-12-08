---
screen: Type Maintenance
area: Files
route: /files/type-maintenance
mcode: 01-012-001
status: draft
reviewed: no
---

# Type Maintenance (ٹائپ مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

یہ پروڈکٹ کی Type کی لسٹ ہے۔ ہر آئٹم کا ایک **Type** ہوتا ہے، اور ہر Category کسی Type سے جُڑی ہوتی ہے۔

آئٹم پر Type، Company، Category اور Capacity کے الگ الگ خانے ہیں۔ صرف Category خود کسی Type سے جُڑی ہوتی ہے: آئٹم کے فارم میں Category چنیں تو اُس کی Type خود بھر جاتی ہے۔ آئٹم کے فارم میں Category کی لسٹ Type کے حساب سے چھوٹی نہیں ہوتی۔

## کون استعمال کرتا ہے

ہیڈ آفس کا عملہ جو پروڈکٹ کا ریکارڈ سنبھالتا ہے۔

## لسٹ والا صفحہ

Add New (Insert کا حق چاہیے)، All / Active / In-Active والے chips گنتی کے ساتھ، اور Search۔

**کالم:** Sr#، Code، Description، Status، Action۔ Action میں: View (View کا حق)، Edit (Edit کا حق) اور Delete۔

## فیلڈز

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Code | — | تین ہندسے، نیا بناتے وقت سسٹم خود ڈالتا ہے (سب سے بڑے کوڈ کے بعد والا)۔ آپ دوسرا کوڈ بھی لکھ سکتے ہیں؛ خانے سے نکلتے ہی چیک ہوتا ہے۔ Edit میں Code کا خانہ نہیں آتا اور کوڈ بدلا نہیں جا سکتا۔ |
| Type Description | ہاں | 40 حروف تک۔ لکھتے ہوئے حروف خود بڑے (capital) ہو جاتے ہیں۔ |
| Status | — | Active یا In-Active۔ |

جب تک آپ کچھ بدلیں نہیں، Save کا بٹن بند رہتا ہے۔ فارم میں Enter دبانے سے بھی Save ہو جاتا ہے۔

لسٹ زیادہ سے زیادہ 1000 Type لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے۔ Delete یہ نہیں دیکھتا کہ کوئی آئٹم یا Category ابھی یہ Type استعمال کر رہی ہے یا نہیں۔

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | نام خالی ہے یا 40 حروف سے لمبا ہے۔ | ٹھیک کر دیں۔ |
| *The Code Already Exist!!* | یہ کوڈ پہلے سے استعمال میں ہے۔ | سسٹم والا کوڈ لے لیں۔ |
| *Code Already Exist!* | کوڈ پہلے سے لیا ہوا تھا پھر بھی Save دبایا گیا (فارم نہیں روکتا)۔ | دوسرا کوڈ لکھیں۔ |
| *Access Denied* | اسکرین کا حق نہیں۔ | ایڈمن سے اِس اسکرین کا View حق دلوائیں (User Maintenance → Privileges)۔ |
| *You are Not Allowed to Copy the Content!* | آپ نے Ctrl + C دبایا۔ کاپی کے لیے Print اور Excel دونوں حق چاہییں، اور آپ کے پاس اِن میں سے کم از کم ایک نہیں ہے۔ | — |
| *Type (code) Deleted Successfully!* | Type ڈیلیٹ ہو گیا۔ | صرف Super Admin کر سکتا ہے۔ |

## عام سوالات

**Type کہاں کام آتا ہے؟**
ہر آئٹم پر یہ لازمی خانہ ہے، اور آئٹم کی زیادہ تر رپورٹوں میں فلٹر کے طور پر — اسٹاک، سیل، مارجن وغیرہ۔ Category Maintenance میں کسی Category کی Type بدلیں تو پہلے سے محفوظ آئٹموں کی Type نہیں بدلتی؛ صرف وہ آئٹم نئی Type لیتے ہیں جن کے فارم میں بعد میں یہ Category چنی جائے۔

**آئٹم بناتے ہوئے نیا Type بن سکتا ہے؟**
ہاں۔ آئٹم کے فارم میں Type کے ساتھ **+** کا بٹن ہوتا ہے، وہی فارم کھول دیتا ہے۔

**Type اب استعمال نہیں ہوتا۔**
In-Active کر دیں تاکہ آئٹم کے فارم کی Type لسٹ میں نہ آئے۔ پرانے آئٹم پر وہی رہے گا۔ دھیان رہے: جس Category کی Type In-Active ہو، وہ Category چننے پر یہی Type آئٹم پر لگ جاتی ہے۔

## متعلقہ اسکرینیں

- Company، Category اور Capacity Maintenance — آئٹم پر چنے جانے والے باقی خانے۔
- Item Maintenance — Type وہیں لگتا ہے۔
- آئٹم کی رپورٹیں — Type کے حساب سے فلٹر۔

## جو Type اِس وقت استعمال میں ہیں

Geyser Appliances، Air Condition Appliances، Kitchen Appliances، Small Appliances، Ref & DF Appliances، Washer & Dryer Appliances، Audio & Video Appliances، Others Appliances اور Discontinued Appliances۔

## ریویو کرنے والے سے تصدیق

- **Discontinued Appliances** ایک Type ہے، Status نہیں۔ کیا کوئی آئٹم بند ہونے پر In-Active کرنے کے بجائے اِس Type میں ڈالا جاتا ہے؟ (نومبر 2026: Discontinued Appliances کے نیچے 137 Active آئٹم ہیں، اور زیادہ تر In-Active آئٹم دوسری Type میں ہیں۔)
