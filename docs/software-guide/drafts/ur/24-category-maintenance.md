---
screen: Category Maintenance
area: Files
route: /files/category-maintenance
mcode: TBD
status: draft
reviewed: no
---

# Category Maintenance (کیٹیگری مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

Category پروڈکٹ کے گروپ ہیں جو Type کے اندر آتے ہیں — جیسے AC، فریج، LED۔ ہر آئٹم کسی ایک Category کا ہوتا ہے، اور بہت سی رپورٹیں Category کے حساب سے بنتی ہیں۔

ڈھانچہ ایسے چلتا ہے: **Type → Company → Category → Capacity → Item**۔

## کون استعمال کرتا ہے

ہیڈ آفس کا عملہ جو پروڈکٹ کا ریکارڈ سنبھالتا ہے۔

## شروع کرنے سے پہلے

**Type** پہلے سے بنا ہونا چاہیے — یہاں یہ خانہ لازمی ہے۔

## لسٹ والا صفحہ

Add New، All / Active / In-Active والے chips، Refresh اور Search۔

**کالم:** Sr#، Code، Category Description، Abbreviation، Incentive Abbrev.، PCT Code، Type، Status، Action۔

## فیلڈز

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Code | ہاں | تین ہندسے، نیا بناتے وقت سسٹم خود ڈالتا ہے (سب سے بڑے کوڈ کے بعد والا)۔ Edit میں صرف پڑھنے کے لیے۔ |
| Category Description | ہاں | 40 حروف تک۔ |
| Abbreviation | نہیں | چھوٹا نام، 10 حروف تک۔ |
| Incentive Abbreviation | نہیں | انسینٹو کے کاغذوں کے لیے چھوٹا نام۔ |
| PCT Code | نہیں | اِس Category کے لیے ٹیکس والا کوڈ، 8 حروف تک۔ |
| Type | ہاں | یہ Category کس Type کے نیچے آتی ہے۔ |
| Status | — | Active یا In-Active۔ |

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | کوئی ضروری خانہ خالی ہے۔ | نمایاں خانے بھریں۔ |
| *The Code Already Exist!!* | یہ کوڈ پہلے سے کسی Category کا ہے۔ | سسٹم والا کوڈ لے لیں۔ |
| *This item is currently in stock at the branch and cannot be marked as inactive.* | اِس Category کے آئٹموں کا اسٹاک برانچ میں موجود ہے۔ | پہلے وہ اسٹاک ختم کریں۔ |
| *This item is currently in stock at the Head Office and cannot be marked as inactive.* | یہی بات، مگر اسٹاک ہیڈ آفس میں ہے۔ | پہلے ہیڈ آفس کا اسٹاک ختم کروائیں۔ |

لسٹ زیادہ سے زیادہ 1000 Category لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے۔ یہی اسٹاک والا اصول **Company Maintenance** پر بھی لگتا ہے۔

## عام سوالات

**Category In-Active کیوں نہیں ہو رہی؟**
کیونکہ اُس کے آئٹموں کا اسٹاک ابھی موجود ہے۔ سسٹم روکتا ہے تاکہ بند شدہ Category کے نیچے اسٹاک نہ پڑا رہ جائے۔

**Category کہاں کہاں دکھتی ہے؟**
ہر آئٹم پر، آئٹم کی رپورٹوں کے فلٹر میں، اور Installment Recovery Report کے **Item** والے کالم میں — وہاں گاہک کی خریدی ہوئی چیز کی Category دکھتی ہے۔

**PCT Code کس لیے ہے؟**
یہ Category کا ٹیکس والا کوڈ ہے۔ دھیان رہے کہ سافٹ ویئر اصل میں کون سا استعمال کرتا ہے: **Daily FBR Sale Report** میں **آئٹم** کا PCT کوڈ چھپتا ہے، Category کا نہیں۔ Category والا کوڈ اِس اسکرین اور Category List رپورٹ میں دکھتا ہے، اِس سے آگے کوئی اِسے نہیں پڑھتا — تو جس آئٹم کا PCT کوڈ FBR رپورٹ میں چاہیے، وہ آئٹم پر ہی لگائیں۔

## متعلقہ اسکرینیں

- Type، Company اور Capacity Maintenance۔
- Item Maintenance — آئٹم کسی Category کا ہوتا ہے۔
- Item Sale، Item Margin اور Item Stock کی رپورٹیں۔
