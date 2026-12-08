---
screen: Company Maintenance
area: Files
route: /files/company-maintenance
mcode: TBD
status: draft
reviewed: no
---

# Company Maintenance (کمپنی مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

یہ اُن برانڈز کی لسٹ ہے جن کا مال بیچا جاتا ہے — یعنی ہر آئٹم کے پیچھے جو کمپنی ہے۔ ساتھ ہی یہاں وہ سیٹنگ بھی ہوتی ہے جس سے طے ہوتا ہے کہ اُس برانڈ پر **انسینٹو** بنے گا یا نہیں، اور وہ کس کھاتے میں جائے گا۔

## کون استعمال کرتا ہے

ہیڈ آفس کا عملہ جو پروڈکٹ اور برانڈ کے معاملات دیکھتا ہے۔

## شروع کرنے سے پہلے

**Control A/C** اور انسینٹو والے دونوں کھاتے پہلے سے Account Code Maintenance میں بنے ہوں۔

## لسٹ والا صفحہ

Add New، All / Active / In-Active والے chips، Refresh اور Search۔

**کالم:** Sr#، Code، Company Description، Abbreviation، Incentive Abbrev.، Incen. Allowed، Inc. Allowed On، Control Code، Status، Action۔

## فیلڈز

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Code | ہاں | تین ہندسے، نیا بناتے وقت سسٹم خود ڈالتا ہے (سب سے بڑے کوڈ کے بعد والا)۔ Edit میں صرف پڑھنے کے لیے۔ |
| Company Description | ہاں | برانڈ کا نام، 40 حروف تک۔ |
| Company Abbreviation | نہیں | چھوٹا نام، 10 حروف تک۔ |
| Control A/C | نہیں | اِس کمپنی کے کھاتے کس Control کے نیچے آئیں گے۔ |
| Incentive Abbreviation | نہیں | انسینٹو کے کاغذوں پر چھپنے والا چھوٹا نام۔ |
| Incentive Allowed | — | آن یا آف۔ آف ہو تو اِس برانڈ پر انسینٹو نہیں بنتا۔ **آن کرتے ہی Incentive Abbreviation، Incentive Debit A/C اور Incentive Credit A/C لازمی ہو جاتے ہیں۔** |
| Incentive Applicable On | — | **Invoice Date** یا **Transaction Date** — انسینٹو کا عرصہ کس تاریخ سے ناپا جائے۔ |
| Incentive Debit A/C / Incentive Credit A/C | نہیں | انسینٹو کی انٹری اِن دو کھاتوں میں جاتی ہے۔ |
| Status | — | Active یا In-Active۔ |

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | کوڈ یا نام خالی ہے۔ | خانے بھریں۔ |
| *The Code Already Exist!!* | یہ کوڈ پہلے سے کسی کمپنی کا ہے۔ | سسٹم والا کوڈ لے لیں۔ |
| *This item is currently in stock at the branch and cannot be marked as inactive.* | کمپنی کو In-Active کرنا چاہا جبکہ اُس کے آئٹموں کا اسٹاک برانچ میں موجود ہے۔ | پہلے وہ اسٹاک ختم کریں۔ |
| *This item is currently in stock at the Head Office and cannot be marked as inactive.* | یہی بات، مگر اسٹاک ہیڈ آفس میں ہے۔ | پہلے ہیڈ آفس کا اسٹاک ختم کروائیں۔ |
| *Not Found!* | جو کمپنی بدل رہے ہیں وہ موجود نہیں۔ | لسٹ Refresh کریں۔ |
| *Access Denied* | اسکرین کا حق نہیں۔ | User Rights میں حق دلوائیں۔ |

لسٹ زیادہ سے زیادہ 1000 کمپنیاں لوڈ کرتی ہے۔ Delete صرف **Super Admin** کو دکھتا ہے۔

## عام سوالات

**Invoice Date اور Transaction Date میں کیا فرق ہے؟**
اِس سے طے ہوتا ہے کہ سسٹم انسینٹو کا عرصہ کس تاریخ سے گنے۔ Invoice Date یعنی سپلائر کی انوائس کی تاریخ، اور Transaction Date یعنی جس دن انٹری سافٹ ویئر میں ڈالی گئی۔

**کسی برانڈ پر انسینٹو نہیں بن رہا۔**
پہلے یہاں **Incentive Allowed** دیکھیں، پھر انسینٹو والے کھاتے۔

**آئٹم بناتے ہوئے نئی کمپنی بن سکتی ہے؟**
ہاں — آئٹم کے فارم میں Company کے ساتھ **+** کا بٹن ہوتا ہے۔

## متعلقہ اسکرینیں

- Item Maintenance — ہر آئٹم کسی کمپنی کا ہوتا ہے۔
- Category Maintenance۔
- Incentive JV اور Company Incentive Report۔
- Account Code Maintenance — یہاں استعمال ہونے والے کھاتے۔
