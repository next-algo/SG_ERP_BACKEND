---
screen: Collector Maintenance
area: Files
route: /files/basic-maintenance/collector-maintenance
mcode: 01-012-008
status: draft
reviewed: no
---

# Collector Maintenance (کلکٹر مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

یہ کلکٹروں کی لسٹ ہے۔ Customer Maintenance میں ہر گاہک کے ساتھ ایک کلکٹر لگانا لازمی ہے (کچھ پرانے گاہکوں کا کلکٹر نہیں لگا)، اور پھر وصولی کلکٹر کے حساب سے دیکھی جاتی ہے۔

## کون استعمال کرتا ہے

جس کو اِس اسکرین کا View کا حق ملا ہو۔ نیا بنانے کے لیے Insert کا حق اور Edit کے لیے Edit کا حق چاہیے۔ Delete صرف **Super Admin** کو دکھتا ہے۔

## لسٹ والا صفحہ

Add New، All / Active / In-Active والے chips (گنتی کے ساتھ)، اور Search کا خانہ (*Search code, name…*) جو لوڈ ہوئی لسٹ میں ڈھونڈتا ہے۔ ہر لائن پر View، Edit اور (صرف Super Admin کے لیے) Delete بٹن ہیں۔ نیچے Total لکھا آتا ہے۔

**کالم:** Sr#، Code، Name، Status، Action۔

## فیلڈز

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Code | ہاں | تین ہندسے۔ نیا بناتے وقت سسٹم سب سے بڑے استعمال شدہ کوڈ کے بعد والا نمبر ڈال دیتا ہے (ڈیلیٹ ہوئے کوڈ بھی گنے جاتے ہیں)۔ خانے سے باہر نکلتے ہی کوڈ چیک ہوتا ہے۔ Edit میں Code کا خانہ نظر نہیں آتا — کوڈ اوپر عنوان کے نیچے لکھا آتا ہے اور بدلا نہیں جا سکتا۔ |
| Collector Name | ہاں | 40 حروف تک۔ لکھتے ہوئے بڑے حروف (capital) میں بدل جاتا ہے۔ |
| Status | — | صرف Edit میں نظر آتا ہے: Active یا In-Active۔ نیا کلکٹر ہمیشہ Active محفوظ ہوتا ہے۔ In-Active کلکٹر Customer Maintenance کی لسٹ میں نہیں آتا، لیکن رپورٹوں کے فلٹر میں آتا رہتا ہے۔ |

لسٹ زیادہ سے زیادہ 1000 کلکٹر لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے؛ یہ پوچھتا ہے *You want to delete this Collector* اور **Confirm** مانگتا ہے۔ ڈیلیٹ ہوا کوڈ دوبارہ استعمال نہیں ہو سکتا۔ جب تک کچھ بدلیں نہیں Save کا بٹن بند رہتا ہے؛ **Enter** سے Save اور **Esc** سے فارم بند ہوتا ہے۔

> **دھیان رہے:** Save کے میسج میں ریجنل مینیجر کا نام آتا ہے حالانکہ **کلکٹر** محفوظ ہوا ہے: نیا بنانے پر *"New Regional Manager Added Successfully!"* اور Edit کے بعد *"Regional Manager (…) Updated Successfully!"*۔ یہ صرف میسج کی لکھائی کی بات ہے؛ کلکٹر ٹھیک محفوظ ہوتا ہے۔

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | آپ نے Enter دبایا جبکہ کوڈ یا نام خالی ہے، یا نام 40 حروف سے لمبا ہے۔ | سرخ والا خانہ ٹھیک کریں۔ |
| *The Code Already Exist!!* / *Code Already Exist!* | یہ کوڈ پہلے سے کسی کلکٹر کا ہے — ڈیلیٹ ہوئے کا بھی ہو سکتا ہے۔ اگر تینوں ہندسے لکھے بغیر خانے سے باہر نکلیں تب بھی خانے کے نیچے *Code already exists* آتا ہے۔ | تینوں ہندسے لکھیں، یا سسٹم والا کوڈ لے لیں۔ |
| *Collector (code) Deleted Successfully!* | کلکٹر ڈیلیٹ ہو گیا۔ | صرف Super Admin کر سکتا ہے۔ |
| *Access Denied* | اِس اسکرین کا View کا حق نہیں، یا اسکرین مینیو کے بغیر کھولی گئی۔ | View کا حق دلوائیں۔ |
| *You are Not Allowed to Copy the Content!* | آپ نے Ctrl + C دبایا جبکہ Print اور Excel میں سے کوئی ایک حق (یا دونوں) نہیں تھا۔ Right-click بھی بند ہوتا ہے۔ | — |

## عام سوالات

**کلکٹر کہاں لگتا ہے؟**
گاہک کے ریکارڈ میں، Customer Maintenance کے اندر۔ **Collector Perf Summary** ہر کلکٹر کی وصولی کا ٹوٹل دکھاتی ہے، **Collector Collection Report** ہر رسید کو گاہک کے کلکٹر کے نیچے دکھاتی ہے، اور **Installment Recovery** اور **Installment Sale Report** میں کلکٹر کا فلٹر لگتا ہے۔

**کلکٹر نوکری چھوڑ گیا۔**
اُسے In-Active کر دیں؛ پھر وہ گاہکوں کے لیے لسٹ میں نہیں آتا۔ جو گاہک اُس سے جڑے ہیں وہ تب تک اُسی کے رہتے ہیں جب تک آپ ایک ایک گاہک Edit کر کے دوسرے کلکٹر پر منتقل نہ کریں۔ دھیان رہے: رپورٹیں ہمیشہ گاہک کا موجودہ کلکٹر لیتی ہیں، اِس لیے منتقل کرنے کے بعد اُس گاہک کی ساری وصولی — پرانی بھی — نئے کلکٹر کے نیچے دکھتی ہے۔

**کیا کلکٹر اور رسید والا "Inspector" اسٹیٹس ایک ہی چیز ہے؟**
سافٹ ویئر میں نہیں۔ کلکٹر گاہک کے ریکارڈ پر لگتا ہے۔ **I (Inspector)** اسٹیٹس Cash Receipt Voucher میں ہر رسید پر الگ لگتا ہے، اور Installment Recovery رپورٹ "Inspector" والی وصولی اِسی سے گنتی ہے۔ دونوں آپس میں جڑے نہیں، اِس لیے I والی رسید کو گاہک کے کلکٹر سے نہیں ملایا جاتا۔

**نئے گاہک پر 013 کیوں آ جاتا ہے؟**
کلکٹر **013 کوئی بندہ نہیں — یہ "013= NEW ACCOUNTS" نام کا ریکارڈ ہے**، یعنی جب تک اصل کلکٹر نہ لگے تب تک کی جگہ۔ Customer Maintenance کا فارم اِسی پر کھلتا ہے (اُس پرانے گاہک کو Edit کرتے وقت بھی جس کا کلکٹر نہیں لگا)، اِس لیے کلکٹر طے ہوتے ہی اُس کا کوڈ لگا دیں۔ یہ default، Global Settings → Files Settings میں (*Customer — Collector*) لگتا ہے؛ اِسے صرف Admin یا Super Admin بدل سکتا ہے۔

## متعلقہ اسکرینیں

- Customer Maintenance — گاہک کا کلکٹر یہاں لگتا ہے۔
- Installment Recovery، Installment Sale Report — کلکٹر کا فلٹر۔
- Collector Collection Report، Collector Perf Summary۔
