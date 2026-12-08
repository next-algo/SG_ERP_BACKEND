---
screen: Verified By Maintenance
area: Files
route: /files/basic-maintenance/verified-by-maintenance
mcode: 01-012-013
status: draft
reviewed: no
---

# Verified By Maintenance (ویریفائیڈ بائی مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

یہ اُن لوگوں کی لسٹ ہے جو گاہک کی تصدیق کرتے ہیں۔ Customer Maintenance کے ہر گاہک اور Customer Booking کی ہر بکنگ میں **Verified By** کا خانہ اِسی لسٹ سے بھرتا ہے، اور پھر رپورٹ میں دیکھا جا سکتا ہے کہ کس کے تصدیق کیے ہوئے گاہک کیسے نکلے۔

## کون استعمال کرتا ہے

جس کو اِس اسکرین کا View کا حق ملا ہو۔ نیا بنانے کے لیے Insert کا حق اور Edit کے لیے Edit کا حق چاہیے۔ Delete صرف **Super Admin** کو دکھتا ہے۔

## لسٹ والا صفحہ

Add New، All / Active / In-Active والے chips (گنتی کے ساتھ)، اور Search کا خانہ (*Search code, name…*) جو لوڈ ہوئی لسٹ میں ڈھونڈتا ہے۔ ہر لائن پر View، Edit اور (صرف Super Admin کے لیے) Delete بٹن ہیں۔ نیچے Total لکھا آتا ہے۔

**کالم:** Sr#، Code، Name، Status، Action۔

## فیلڈز

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Code | ہاں | تین ہندسے۔ نیا بناتے وقت سسٹم سب سے بڑے استعمال شدہ کوڈ کے بعد والا نمبر ڈال دیتا ہے (ڈیلیٹ ہوئے کوڈ بھی گنے جاتے ہیں)۔ خانے سے باہر نکلتے ہی کوڈ چیک ہوتا ہے۔ Edit میں Code کا خانہ نظر نہیں آتا — کوڈ اوپر عنوان کے نیچے لکھا آتا ہے اور بدلا نہیں جا سکتا۔ |
| Verified By Name | ہاں | 40 حروف تک۔ لکھتے ہوئے بڑے حروف (capital) میں بدل جاتا ہے۔ |
| Status | — | صرف Edit میں نظر آتا ہے: Active یا In-Active۔ نیا ریکارڈ Active محفوظ ہوتا ہے۔ In-Active ریکارڈ Customer Maintenance اور Customer Booking کی لسٹ میں نہیں آتا، لیکن رپورٹوں کے فلٹر میں آتا رہتا ہے۔ |

لسٹ زیادہ سے زیادہ 1000 ریکارڈ لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے؛ یہ پوچھتا ہے *You want to delete this Verified By* اور **Confirm** مانگتا ہے۔ ڈیلیٹ ہوا کوڈ دوبارہ استعمال نہیں ہو سکتا۔ جب تک کچھ بدلیں نہیں Save کا بٹن بند رہتا ہے؛ **Enter** سے Save اور **Esc** سے فارم بند ہوتا ہے۔

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | آپ نے Enter دبایا جبکہ کوڈ یا نام خالی ہے، یا نام 40 حروف سے لمبا ہے۔ | سرخ والا خانہ ٹھیک کریں۔ |
| *The Code Already Exist!!* / *Code Already Exist!* | یہ کوڈ پہلے سے استعمال میں ہے — ڈیلیٹ ہوئے ریکارڈ کا بھی ہو سکتا ہے۔ اگر تینوں ہندسے لکھے بغیر خانے سے باہر نکلیں تب بھی خانے کے نیچے *Code already exists* آتا ہے۔ | تینوں ہندسے لکھیں، یا سسٹم والا کوڈ لے لیں۔ |
| *Verified By (code) Deleted Successfully!* | ریکارڈ ڈیلیٹ ہو گیا۔ | صرف Super Admin کر سکتا ہے۔ |
| *Access Denied* | اِس اسکرین کا View کا حق نہیں، یا اسکرین مینیو کے بغیر کھولی گئی۔ | View کا حق دلوائیں۔ |
| *You are Not Allowed to Copy the Content!* | آپ نے Ctrl + C دبایا جبکہ Print اور Excel میں سے کوئی ایک حق (یا دونوں) نہیں تھا۔ Right-click بھی بند ہوتا ہے۔ | — |

## عام سوالات

**یہ کیوں اہم ہے کہ گاہک کی تصدیق کس نے کی؟**
کیونکہ وصولی کی کارکردگی اِسی سے ناپی جاتی ہے۔ **Verify By Perf Summary** رپورٹ گاہکوں کو تصدیق کرنے والے کے حساب سے گروپ کرتی ہے — تو پتا چل جاتا ہے کہ کس کے تصدیق کیے ہوئے گاہک پیسے نہیں دے رہے۔ **Installment Recovery** اور **Installment Sale Report** میں بھی Verify By کا فلٹر لگتا ہے۔

**نئے گاہک پر 001 کیوں آ جاتا ہے؟**
کوڈ **001 کوئی بندہ نہیں — یہ "001= NEW ACCOUNT" نام کا ریکارڈ ہے**، یعنی تصدیق ہونے تک کی جگہ۔ Customer Maintenance اور Customer Booking دونوں کے فارم اِسی پر کھلتے ہیں، اِس لیے اُس بندے کا کوڈ لگائیں جس نے واقعی تصدیق کی ہو۔ یہ default، Global Settings → Files Settings میں (*Customer — Verified By*، *Booking — Verified By*) لگتے ہیں؛ اِنہیں صرف Admin یا Super Admin بدل سکتا ہے۔

## متعلقہ اسکرینیں

- Customer Maintenance — گاہک پر Verified By یہاں لگتا ہے۔
- Customer Booking — بکنگ پر Verified By یہاں لگتا ہے۔
- Installment Recovery، Installment Sale Report — Verify By کا فلٹر۔
- Verify By Perf Summary، Cust Booking Verify By Wise۔
