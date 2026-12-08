---
screen: Regional Manager
area: Files
route: /files/basic-maintenance/regional-manager-mainten
mcode: 01-012-011
status: draft
reviewed: no
---

# Regional Manager Maintenance (ریجنل مینیجر مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

یہ ریجنل مینیجروں کی لسٹ ہے۔ مینیو میں اِس کا نام **Regional Manager** ہے (Files → Basic Maintenance)؛ صفحے کے اوپر Regional Manager Maintenance لکھا آتا ہے۔ ایک Area کسی ایک ریجنل مینیجر سے جڑ سکتا ہے، اور ایک گاہک کسی ایک Area سے — اِسی طرح وصولی ریجنل مینیجر کے حساب سے دیکھی جا سکتی ہے۔ پرانے ریکارڈ میں یہ دونوں لازمی نہیں: کچھ Area کسی ریجنل مینیجر سے جڑے نہیں، اور Customer Maintenance میں Area والا خانہ لازمی نہیں۔

## کون استعمال کرتا ہے

جس کو اِس اسکرین کا View کا حق ملا ہو۔ نیا بنانے کے لیے Insert کا حق اور Edit کے لیے Edit کا حق چاہیے۔ Delete صرف **Super Admin** کو دکھتا ہے۔

## لسٹ والا صفحہ

Add New، All / Active / In-Active والے chips (گنتی کے ساتھ)، اور Search کا خانہ (*Search code, name…*) جو لوڈ ہوئی لسٹ میں ڈھونڈتا ہے۔ ہر لائن پر View، Edit اور (صرف Super Admin کے لیے) Delete بٹن ہیں۔ نیچے Total لکھا آتا ہے۔

**کالم:** Sr#، Code، Name، Status، Action۔

## فیلڈز

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Code | ہاں | تین ہندسے۔ نیا بناتے وقت سسٹم سب سے بڑے استعمال شدہ کوڈ کے بعد والا نمبر ڈال دیتا ہے (ڈیلیٹ ہوئے کوڈ بھی گنے جاتے ہیں)۔ خانے سے باہر نکلتے ہی کوڈ چیک ہوتا ہے۔ Edit میں Code کا خانہ نظر نہیں آتا — کوڈ اوپر عنوان کے نیچے لکھا آتا ہے اور بدلا نہیں جا سکتا۔ |
| Regional Manager Name | ہاں | 40 حروف تک۔ لکھتے ہوئے بڑے حروف (capital) میں بدل جاتا ہے۔ |
| Status | — | صرف Edit میں نظر آتا ہے: Active یا In-Active۔ نیا ریکارڈ ہمیشہ Active محفوظ ہوتا ہے۔ In-Active مینیجر Area Manager Maintenance کی لسٹ میں نہیں آتا، لیکن رپورٹوں کے فلٹر میں آتا رہتا ہے۔ |

لسٹ زیادہ سے زیادہ 1000 مینیجر لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے؛ یہ پوچھتا ہے *You want to delete this Regional Manager* اور **Confirm** پر ریکارڈ ڈیلیٹ نشان ہو جاتا ہے (*Regional Manager (code) Deleted Successfully!*) اور پھر ہر جگہ سے چھپ جاتا ہے۔ ڈیلیٹ ہوا کوڈ دوبارہ استعمال نہیں ہو سکتا۔ جب تک کچھ بدلیں نہیں Save کا بٹن بند رہتا ہے؛ **Enter** سے Save اور **Esc** سے فارم بند ہوتا ہے۔

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | آپ نے Enter دبایا جبکہ کوڈ یا نام خالی ہے، یا نام 40 حروف سے لمبا ہے۔ | سرخ والا خانہ ٹھیک کریں۔ |
| *The Code Already Exist!!* / *Code Already Exist!* | یہ کوڈ پہلے سے کسی مینیجر کا ہے — ڈیلیٹ ہوئے کا بھی ہو سکتا ہے۔ اگر تینوں ہندسے لکھے بغیر خانے سے باہر نکلیں تب بھی خانے کے نیچے *Code already exists* آتا ہے۔ | تینوں ہندسے لکھیں، یا سسٹم والا کوڈ لے لیں۔ |
| *Access Denied* | اِس اسکرین کا View کا حق نہیں، یا اسکرین مینیو کے بغیر کھولی گئی۔ | View کا حق دلوائیں۔ |
| *You are Not Allowed to Copy the Content!* | آپ نے Ctrl + C دبایا جبکہ Print اور Excel میں سے کوئی ایک حق (یا دونوں) نہیں تھا۔ Right-click بھی بند ہوتا ہے۔ | — |

## عام سوالات

**ریجنل مینیجر کہاں کام آتا ہے؟**
Area Manager Maintenance میں (ہر Area کا مینیجر)۔ رپورٹوں میں یہ ہمیشہ گاہک کے Area کے ذریعے آتا ہے: **Installment Recovery** اور **Installment Sale Report** میں اِس کا فلٹر لگتا ہے، اور **Instal. Performance Comp** میں یہ الگ خلاصے کی ٹیبل کے طور پر آتا ہے۔

**کیا اِس سے مینیجر کو لاگ اِن ملتا ہے؟**
نہیں۔ یہ ریکارڈ صرف رپورٹ کے لیے ایک نام ہے۔ لاگ اِن الگ سے User Maintenance میں بنتا ہے۔

**مینیجر کمپنی چھوڑ گیا، ریکارڈ ڈیلیٹ کر دیں؟**
نہیں، In-Active کر دیں۔ Delete یہ چیک نہیں کرتا کہ کوئی Area ابھی اُس مینیجر سے جڑا ہے یا نہیں: اُن Area پر مینیجر کا کوڈ رہتا ہے، لیکن نام نظر آنا بند ہو جاتا ہے اور رپورٹ کے فلٹر میں وہ مینیجر چنا نہیں جا سکتا۔

## متعلقہ اسکرینیں

- Area Manager Maintenance — ہر Area ایک ریجنل مینیجر سے جڑا ہوتا ہے۔
- Customer Maintenance — گاہک کا Area۔
- Installment Recovery، Installment Sale Report — ریجنل مینیجر کا فلٹر؛ Instal. Performance Comp — ریجنل مینیجر کے حساب سے خلاصہ۔
