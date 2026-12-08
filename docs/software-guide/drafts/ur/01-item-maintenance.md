---
screen: Item Maintenance
area: Files
route: /files/item-maintenance (add/edit opens at /files/add-item and /files/edit-item)
mcode: 01-005-000
status: draft
reviewed: no
---

# Item Maintenance (آئٹم مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

یہاں کمپنی کی ہر پروڈکٹ بنائی جاتی ہے اور اُس کی معلومات تازہ رکھی جاتی ہیں — اُس کا Item Code، نام، کون سی کمپنی اور کیٹیگری کا ہے، Tax لگے گا یا نہیں، اور Serial Number چاہیے یا نہیں۔

جب تک آئٹم یہاں نہ بنے، نہ اُس کی خریداری ہو سکتی ہے، نہ فروخت، نہ اُس کی رپورٹ بن سکتی ہے۔ اگر Sale کی اسکرین پر کوئی آئٹم نظر نہ آئے تو عام طور پر تین وجوہات ہوتی ہیں: آئٹم بنا ہی نہیں، In-Active ہے، یا اُس برانچ کے لیے Visible نہیں کیا گیا۔

**خیال رکھیں:** قیمتیں یہاں نہیں لگتیں، صرف دِکھتی ہیں۔ قیمت Price List اور Cost Sheet والی اسکرینوں سے آتی ہے۔

## کون استعمال کرتا ہے

وہ یوزر جنہیں اِس اسکرین کے حقوق (View، Add، Edit) دیے گئے ہوں۔ لائیو سسٹم پر یہ Admin لیول کے اکاؤنٹ ہیں؛ عام User لیول اکاؤنٹس کے پاس یہاں کوئی حق نہیں۔ آئٹم Delete صرف Super Admin کر سکتا ہے، اور وہ بھی تب جب اُس کے پاس Edit کا حق ہو۔

## شروع کرنے سے پہلے

آئٹم بنانے سے پہلے یہ چار چیزیں پہلے سے موجود ہونی چاہئیں (ہر ایک کو فارم میں **+** کے بٹن سے وہیں بنایا بھی جا سکتا ہے):

- Type
- Company
- Category
- Capacity

## لسٹ والا صفحہ

لسٹ ایک وقت میں 100 آئٹم دکھاتی ہے اور آگے بڑھنے پر اگلے لوڈ کرتی جاتی ہے، اِس لیے ہزاروں آئٹم ہوں تب بھی سست نہیں ہوتی۔

| بٹن | کیا کرتا ہے |
|---|---|
| Add New | نیا آئٹم بنانے کا فارم براؤزر کی نئی ٹیب میں کھولتا ہے۔ صرف اُنہیں دکھتا ہے جن کے پاس Add کا حق ہو۔ |
| All / Active / In-Active | لسٹ چھانٹتا ہے اور ساتھ گنتی بھی دکھاتا ہے۔ |
| Dormant | وہ Active آئٹم دکھاتا ہے جن کی 12 مہینے سے کوئی ٹرانزیکشن نہیں ہوئی اور کہیں اسٹاک بھی نہیں، ساتھ گنتی بھی۔ |
| Regular / Local | آئٹم کی قسم کے حساب سے چھانٹتا ہے اور ساتھ گنتی بھی دکھاتا ہے۔ |
| List / Tree | List عام ٹیبل ہے۔ Tree میں آئٹم Company یا Category کے نیچے گروپ ہو جاتے ہیں، تاکہ ایک وقت میں ایک گروپ کھولا جا سکے۔ |
| Insights (چارٹ کا نشان) | پوری لسٹ لوڈ کر کے خلاصہ دکھاتا ہے: کتنے فیصد Active ہیں، کتنے Regular اور Local، کتنوں کو Serial چاہیے، اور سب سے زیادہ آئٹم والی کمپنیاں اور کیٹیگریاں۔ کسی کمپنی یا کیٹیگری پر کلک کریں تو لسٹ صرف اُسی کے آئٹم دکھاتی ہے۔ |
| Health (ڈھال کا نشان) | ڈیٹا کی غلطیاں پکڑتا ہے: ایک ہی کوڈ دو بار، اور خالی Description۔ کسی غلطی پر کلک کریں تو صرف وہی آئٹم دکھتے ہیں۔ |
| Filter (قیف کا نشان) | Code اور Description کے نیچے چھوٹے فلٹر باکس کھول دیتا ہے۔ |
| Refresh | لسٹ اور گنتی دوبارہ لوڈ کرتا ہے۔ |
| Search | لکھتے ہی Item Code اور Description میں تلاش کرتا ہے۔ |

Insights، Health اور Tree صرف وہی آئٹم گنتے ہیں جو اوپر چنے ہوئے Status اور Type والے chips سے ملتے ہوں۔

**کالم:** Sr#، Item Code، Item Description، Item Type (Regular / Local)، Serial No. (Required / Optional)، MRP Print (Yes / No)، Status (Active / In-Active)، Action۔

Edit (پنسل) آئٹم کو نئی ٹیب میں کھولتا ہے؛ یہ صرف Edit کا حق رکھنے والوں کو دکھتا ہے (باقیوں کو *No Access* دکھتا ہے)۔ Delete صرف اُس Super Admin کو دکھتا ہے جس کے پاس Edit کا حق بھی ہو، اور پہلے تصدیق پوچھتا ہے۔ Delete اسٹاک چیک نہیں کرتا۔

جن کے پاس Print یا Excel کا حق نہیں، وہ لسٹ سے کاپی نہیں کر سکتے: Ctrl + C دبانے پر *You are Not Allowed to Copy the Content!* آتا ہے اور right-click بھی نہیں چلتا۔

## فیلڈز — کس کا کیا مطلب

فارم پانچ حصوں میں ہے۔ اوپر والے chips پر کلک کرنے سے سیدھا اُس حصے پر پہنچ جاتے ہیں، اور جو حصہ مکمل ہو جائے وہ سبز ہو جاتا ہے۔ کونے میں لکھا ہوتا ہے کہ ابھی کتنے ضروری خانے باقی ہیں۔

### Identity (شناخت)

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Model Number | ہاں | یہی آئٹم کا کوڈ ہے۔ زیادہ سے زیادہ 15 حروف۔ اسپیس خود ہٹ جاتی ہے اور حروف بڑے ہو جاتے ہیں۔ کوڈ دوبارہ نہیں ہو سکتا، In-Active آئٹم کا کوڈ بھی نہیں۔ خانے سے باہر نکلتے ہی سسٹم چیک کرتا ہے: سبز نشان کا مطلب کوڈ خالی ہے؛ اگر لیا ہوا ہو تو *The Code Already Exist!!* کا پاپ اپ آتا ہے۔ ایک بار Save ہو جائے تو پھر بدل نہیں سکتا۔ |
| PCT Code | نہیں | ٹیکس والا کوڈ، زیادہ سے زیادہ 8 حروف، حروف خود بڑے ہو جاتے ہیں۔ Category چننے پر خود اُسی Category سے آ جاتا ہے۔ Category Maintenance میں Category کا PCT Code بدلیں تو اُس Category کے سب آئٹم پر بدل جاتا ہے۔ یہ ہر انوائس کی سطر کے ساتھ FBR کو جاتا ہے، **Sale Tax Register** میں HS Code کے طور پر دکھتا ہے، اور **FBR Sale Report** میں انوائس کی تفصیل میں ہر سطر کے سامنے آتا ہے (ہمیشہ آئٹم کا موجودہ کوڈ)۔ |
| Warranty | نہیں | کچھ بھی لکھ سکتے ہیں، جیسے *1 YEAR / 10 YEARS COMPRESSOR*۔ زیادہ سے زیادہ 40 حروف، حروف خود بڑے ہو جاتے ہیں۔ |
| Description | ہاں | آئٹم کا نام، جو پورے سافٹ ویئر میں دکھتا ہے۔ 50 حروف تک، حروف خود بڑے ہو جاتے ہیں۔ یہ بھی دوبارہ نہیں ہو سکتا (چھوٹے اور بڑے حروف ایک ہی مانے جاتے ہیں)۔ |

### Classification (درجہ بندی)

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Type | ہاں | Category چننے پر خود آ جاتا ہے؛ چاہیں تو بدل سکتے ہیں۔ |
| Company | ہاں | کون سا برانڈ ہے۔ |
| Category | ہاں | |
| Capacity | ہاں | |
| Series | نہیں | لگانا ضروری نہیں، بعد میں ہٹایا بھی جا سکتا ہے۔ |
| Visible On Branches | نہیں | شروع میں **All** چنا ہوتا ہے۔ یہ آئٹم کن برانچوں میں چلے گا؛ لسٹ میں صرف Active برانچیں آتی ہیں۔ **All** کا مطلب سب برانچیں، بعد میں بننے والی بھی۔ خالی چھوڑ دیں تو بھی آئٹم سب برانچوں کے لیے Save ہوتا ہے۔ آئٹم کسی برانچ میں نظر نہ آئے تو سب سے پہلے یہی فیلڈ دیکھیں۔ |

### Tax & Stock

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Tax | ہاں | Yes یا No؛ نیا آئٹم No سے شروع ہوتا ہے (یہ default Global Settings میں ہے)۔ **سیل FBR تک جائے گی یا نہیں، یہ اُس کی ایک شرط ہے۔** انوائس اپلوڈ ہوتے وقت سسٹم اُس کے آئٹم دیکھتا ہے: اگر ایک بھی آئٹم پر Tax = Yes نہ ہو تو انوائس بھیجی ہی نہیں جاتی۔ |
| Tax Rate (%) | ہاں | نئے آئٹم پر 18 آتا ہے (یہ default Global Settings میں ہے)۔ اگر کسی آئٹم کا Tax Rate 0 ہو تو آئٹم کھولنے پر فارم یہی default دکھاتا ہے، اور Save کرنے پر وہی لکھا جاتا ہے۔ برانچ کی Sale والی اسکرینوں پر یہ ہر سیل کی سطر پر لکھا جاتا ہے اور MRP کے اندر شامل GST اِسی سے نکلتا ہے، چاہے Tax Yes ہو یا No۔ FBR کو جانے والی انوائس کی سطر پر بھی آئٹم کے PCT کوڈ کے ساتھ یہی شرح لکھی جاتی ہے۔ |

اِس حصے میں ایک نوٹ لکھا ہے کہ Order Quantity، Reorder Level اور Supplier کہیں اور سنبھالے جاتے ہیں، اور نیچے والی قیمتیں سسٹم خود نکالتا ہے۔

**جو خانے محفوظ تو ہوتے ہیں مگر کچھ نہیں کرتے۔** **Warranty**، **Installment %** اور **Installment Rate** Save ہوتے ہیں مگر کوئی اور اسکرین اِنہیں استعمال نہیں کرتی (Warranty صرف اِسی اسکرین کی جھلک میں دکھتی ہے؛ Installment % آگے Install. Item List کو جاتا ہے مگر وہاں نہ دکھتا ہے نہ کام آتا ہے)۔ آئٹم کے ریکارڈ میں **Order Quantity**، **Re-order Level** اور **Web Index** بھی ہیں، جو یہ فارم دکھاتا ہی نہیں اور کوئی اِنہیں نہیں پڑھتا۔ اِن میں سے دو کا دھوکا آسانی سے ہو جاتا ہے:

- **Item Reorder Level** رپورٹ یہاں لکھا ہوا Re-order Level نہیں پڑھتی — وہ سیل کی مقدار سے چلتی ہے۔
- **Install. Item List** بھی یہاں والا Installment Rate استعمال نہیں کرتی؛ وہ اپنا حساب خود لگاتی ہے (نیچے "حساب کیسے لگتا ہے" دیکھیں)۔

### Rates (قیمتیں)

یہ ساری قیمتیں یہاں صرف **دِکھتی** ہیں، لکھی نہیں جا سکتیں: Purchase Rate، Sale Man Rate، Sale Rate، MRP، Fix Rate، Lock Rate، Halaf Rate، Actual Rate، Star Rate، Web Rate، Web Discount، Saleman Turnover، Branch Manager Turnover، Cash Commission، Fix Commission اور اُن کی تاریخیں۔ یہ **Pricing & Comm Sheets** والی اسکرینوں (Price List Updation، Pricing Hub، Local Price Sheet، Turnover Sheet، Web Price Sheet) سے بدلتی ہیں، یہاں سے نہیں۔

صرف دو چیزیں یہاں لکھی جا سکتی ہیں: **Installment %** اور **Installment Rate**۔

اِن میں سے کئی ریٹ سافٹ ویئر کے دوسرے حصوں میں بھی کام آتے ہیں۔ اہم یہ ہیں:

| ریٹ | سافٹ ویئر اِس سے کیا کرتا ہے |
|---|---|
| **Lock Rate** | بیچنے کی نچلی حد۔ Sale کی اسکرین پر اِس سے کم ریٹ قبول نہیں ہوتا، جب تک برانچ یا یوزر کو ہیڈ آفس سے چھوٹ نہ ملی ہو۔ |
| **Sale Man Rate** | یہ بھی بیچنے کی نچلی حد ہے۔ برانچ کی Sale والی اسکرینوں پر اِس سے کم ریٹ لکھیں تو *Sale Rate cannot be less than Saleman Rate!!* آتا ہے، اور Save پر *Sale Rate of Item (code) cannot be less than Saleman Rate!!* آ کر سیل رک جاتی ہے۔ Sale Order میں بھی یہی چیک ہے۔ جن یوزرز کے نام Global Settings کی چھوٹ والی لسٹ میں ہوں، اُنہیں نہیں روکا جاتا۔ |
| **Fix Rate** | **Greater Than Fix** کمیشن کا پیمانہ۔ **Emp Commission Auto JV** چلتا ہے تو وہ کیش اور ادھار کی وہ ساری سیل لیتا ہے جو Fix Rate سے **اوپر** بِکی ہو (سیل ریٹرن منفی ہو جاتی ہے)، اُس سے اوپر والا مارجن نکالتا ہے (سیل کی رقم − Fix Rate × تعداد)، اور اُس مارجن کا Employee Commission % سیلزمین کو دیتا ہے (9%، جب تک اسکرین پر بدلا نہ جائے)۔ یہ صرف اُن ملازمین کو ملتا ہے جن پر **Greater Than Fix = Yes** ہو۔ **Fix/Halaf Rate Report** اور **Fix/Halaf Rate Summary** میں بھی سیل کو اِسی سے ملایا جا سکتا ہے، اور **Fix & Lock Rate Comparison** رپورٹوں میں بھی یہ استعمال ہوتا ہے۔ |
| **Halaf Rate** | سیل ہوتے وقت ہر سطر پر لکھ دیا جاتا ہے۔ Sale کی اسکرینوں پر آئٹم کے ریٹ والے حصے میں یہ **Star Fix** کے نام سے دکھتا ہے۔ **Fix/Halaf Rate Report** اور **Fix/Halaf Rate Summary** میں اِسے ملانے والا ریٹ چنا جا سکتا ہے (اِس سے اوپر / برابر / نیچے)۔ **Install. Item List** میں SM Rate والا خانہ Saleman Rate اور Halaf Rate میں سے بڑا دکھاتا ہے۔ نہ یہ سیل روکتا ہے، نہ کسی خودکار کمیشن میں جاتا ہے۔ |
| **Web Rate** اور **Web Discount** | **Web Price Sheet** سے لکھے جاتے ہیں۔ Web Price Sheet کی قیمتیں ویب سائٹ پر بھیجنے والا جاب **وہ سطر چھوڑ دیتا ہے جس کا Web Rate صفر یا اُس سے کم ہو**۔ اگر Web Discount صفر نہ ہو اور Web Rate سے کم ہو تو ویب سائٹ پر Web Discount قیمت بن کر آتا ہے اور Web Rate کٹا ہوا دکھتا ہے۔ |
| **Star Rate** | اِسے **SG SM Rate** یا **Star Group Rate** بھی کہتے ہیں۔ یہ Pricing Hub کی **Price Sheet**، **Price List Updation** اور **Local Price Sheet** سے لگتا ہے (شیٹ میں لکھ کر یا اپلوڈ کر کے)؛ Cost Sheet اور Commission Sheet اِسے نہیں بدلتیں۔ جس آئٹم کا **Saleman Rate اور Star Rate برابر** ہوں (اور Star Rate صفر نہ ہو)، وہ **Star Group** کا آئٹم مانا جاتا ہے: Price List، Price List HO، Cost Sheet List، BM Turnover List اور Price List HO کی **Item Price and Commissions Change History** والی ونڈو میں وہ الگ نمایاں ہوتا ہے، اور Item Status HO With Comm رپورٹ میں **Star Group = Yes** آتا ہے۔ یہ سیل کی سطر پر محفوظ نہیں ہوتا اور کسی حساب میں نہیں جاتا۔ |

Lock Rate، Fix Rate اور Halaf Rate سیل Save ہوتے وقت ہر سطر پر لکھ دیے جاتے ہیں، اور Greater Than Fix کمیشن Fix Rate اُسی سطر سے اٹھاتا ہے — اِس لیے بعد میں آئٹم کا Fix Rate بدلنے سے پچھلی سیل نہیں بدلتی۔ صرف Command قسم کی Cost Sheet اپنی تاریخوں کے اندر کی سیل کی سطروں پر یہ ریٹ دوبارہ لکھ دیتی ہے۔

نئے آئٹم پر Saleman Turnover اور Branch Manager Turnover کمپنی کی ایک default سیٹنگ سے آتے ہیں۔ یہ دونوں، اور Cash اور Fix Commission، ہر سیل کی سطر پر لکھے جاتے ہیں۔ **Emp Comm HO Auto JV** کمیشن سیل کی سطروں پر لکھے اِن چاروں سے نکالتا ہے؛ **Emp Commission Auto JV** سیل کی سطروں سے صرف Saleman Turnover اور Fix Commission لیتا ہے۔

### Settings

| فیلڈ | تفصیل |
|---|---|
| Item Type | **Regular Item** یا **Local Item**۔ Pricing Hub کی Cost Sheet اور Price Sheet صرف Regular آئٹم لیتی ہیں، اور Local آئٹم کی قیمت **Local Price Sheet** والی اسکرین سے لگتی ہے۔ Commission Sheet، Turnover Sheet، Web Price Sheet اور Price List Updation دونوں قسمیں لیتی ہیں۔ |
| Required Without Discount Amount Invoice Print | Yes یا No۔ لسٹ میں **MRP Print** والے کالم میں دکھتا ہے۔ اگر انوائس کے کسی بھی آئٹم پر یہ Yes ہو، تو گاہک والی کاپی پرانے فارمیٹ میں چھپتی ہے، جس میں رقم بغیر ڈسکاؤنٹ کے آتی ہے۔ |
| Serial Number Required | یہ آن ہو تو اِس آئٹم کے ہر پیس کا Serial Number خریداری، پرچیز ریٹرن، Issue، Receive، Movement، Sale اور Sale Return میں ڈالنا پڑتا ہے۔ برانچ پر یہ Showroom اسٹور کے لیے ہے۔ |
| Active Item | صرف Edit کرتے وقت دکھتا ہے۔ اِسے بند کریں تو آئٹم In-Active ہو جاتا ہے۔ اگر دائیں طرف اسٹاک دکھ رہا ہو تو Save پر پہلے *Item still has stock* پوچھا جاتا ہے — Deactivate یا Cancel۔ نیا آئٹم ہمیشہ Active Save ہوتا ہے۔ |

## بٹن اور شارٹ کٹ

- **Save** — یا **Alt + S** دبائیں۔ Save کے بعد فارم Save شدہ آئٹم کے ساتھ کھلا رہتا ہے۔
- **Return** (پیچھے والا تیر) — بغیر Save کیے لسٹ پر واپس۔
- **History** (گھڑی کا نشان) — کیا کیا بدلا، یہ صرف Admin اور Super Admin کو دکھتا ہے، اور تب جب آئٹم میں کوئی تبدیلی ریکارڈ ہو چکی ہو۔
- دائیں طرف آئٹم کی جھلک (قسم، Status، کوڈ، نام، Warranty، Serial، Tax)، مکمل ہونے کی پٹی اور Category، Company، Capacity دکھتی ہیں۔ Edit کرتے وقت آئٹم کا ہیڈ آفس کے ہر گودام اور ہر برانچ کا اسٹاک، آخری سیل اور خریداری، سال وار کام، اور ریٹ کی تبدیلیاں بھی دکھتی ہیں۔

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | کوئی ضروری خانہ خالی ہے۔ | خالی خانے نمایاں ہو جاتے ہیں؛ اوپر والے chips بتاتے ہیں کس حصے میں ہیں۔ |
| *The Code Already Exist!!* (Model Number سے نکلتے وقت) / *Code Already Exist!* (Save پر) | یہ کوڈ پہلے سے کسی اور آئٹم کا ہے، چاہے وہ Active ہو یا نہیں۔ | دوسرا کوڈ ڈالیں، یا لسٹ میں تلاش کریں — شاید آئٹم پہلے سے بنا ہوا ہے۔ |
| *Item Description Already Exist!* | بالکل یہی نام پہلے سے کسی آئٹم کا ہے۔ | نام میں فرق کریں، مثلاً ساتھ Capacity لکھ دیں۔ |
| *This item is currently in stock at the branch and cannot be marked as inactive.* | برانچ میں اِس آئٹم کا اسٹاک موجود ہے، اِس لیے In-Active نہیں ہو سکتا۔ | پہلے اسٹاک ختم کریں (بیچیں، واپس کریں یا ٹرانسفر کریں)، پھر In-Active کریں۔ |
| *This item is currently in stock at the Head Office and cannot be marked as inactive.* | یہی بات، مگر اسٹاک ہیڈ آفس میں ہے۔ | پہلے ہیڈ آفس کا اسٹاک ختم کروائیں۔ |
| *Item still has stock* | دائیں طرف اِس آئٹم کا اسٹاک دکھ رہا ہے اور آپ نے Active Item بند کیا۔ | Cancel کریں، یا Deactivate دبا کر کوشش کریں (اوپر والے اسٹاک میسج پھر بھی روک سکتے ہیں)۔ |
| *New Item Added Successfully!* / *Item Updated Successfully!* | آئٹم Save ہو گیا۔ | کچھ نہیں کرنا؛ فارم Save شدہ آئٹم کے ساتھ کھلا رہتا ہے۔ |
| *Item (undefined) Deleted Successfully!* | آئٹم Delete ہو گیا۔ بریکٹ میں ابھی کوڈ کی بجائے *undefined* آتا ہے۔ | یہ صرف Edit کا حق رکھنے والا Super Admin کر سکتا ہے۔ |

## حساب کیسے لگتا ہے

اِس اسکرین پر کوئی حساب نہیں ہوتا۔ البتہ In-Active کرتے وقت جو اسٹاک چیک ہوتا ہے، وہ اِس مالی سال کی وہ ساری ٹرانزیکشن جوڑ کر بنتا ہے جو pending نہ ہوں — سب برانچیں اکٹھی، اور ہیڈ آفس الگ: Sale، Purchase Return اور Issue اسٹاک کم کرتے ہیں، باقی سب بڑھاتے ہیں۔ جواب صفر نہ آئے تو آئٹم کا اسٹاک موجود ہے۔

**Install. Item List اپنا حساب خود لگاتی ہے** — وہ اِس اسکرین والا Installment Rate یا Installment % استعمال نہیں کرتی۔ آپ جو مدت چنیں (6 یا 9 مہینے):

> Base = آئٹم کا Fix Rate (اگر صفر ہو تو MRP)
> Installment Price = Base × 1.168 (6 مہینے) یا × 1.252 (9 مہینے)، قریب ترین 500 پر گول
> Advance = Base کا 30%
> ماہانہ قسط = (Installment Price − Advance) ÷ مہینوں کی تعداد

اگر کسی سطر میں یہ قیمت نہ آئے تو لسٹ Saleman Rate اور Halaf Rate میں سے بڑے کا 1.5 گنا، قریب ترین 1,000 پر گول، استعمال کرتی ہے۔ یہ سارے نمبر سافٹ ویئر میں پکے لکھے ہیں؛ کسی اسکرین سے بدلے نہیں جا سکتے۔

## عام سوالات

**آئٹم Sale کی اسکرین پر نظر نہیں آ رہا۔**
یہاں تین چیزیں دیکھیں: آئٹم Active ہے؟ **Visible On Branches** میں وہ برانچ شامل ہے؟ اور آئٹم بنا بھی ہے یا نہیں۔

**Sale Rate یہاں کیوں نہیں بدل سکتا؟**
قیمتیں قیمت اور کمیشن والی شیٹوں کی اسکرینوں سے لگتی ہیں، یہاں سے نہیں۔ یہاں صرف Installment % اور Installment Rate لکھے جا سکتے ہیں۔

**Regular اور Local آئٹم میں کیا فرق ہے؟**
فرق یہ ہے کہ کون سی شیٹ آئٹم کو اٹھاتی ہے۔ Pricing Hub کی Cost Sheet اور Price Sheet صرف Regular آئٹم لیتی ہیں؛ Local آئٹم کی قیمت **Local Price Sheet** والی اسکرین سے لگتی ہے۔ Commission Sheet، Turnover Sheet، Web Price Sheet اور Price List Updation دونوں لیتی ہیں۔

**Item Code کیوں نہیں بدل سکتا؟**
Item Code آئٹم کی پہچان (key) ہے، اور آئٹم کی ہر ٹرانزیکشن میں یہی کوڈ لکھا ہوتا ہے۔ آئٹم Save ہونے کے بعد اسکرین یہ خانہ بند کر دیتی ہے۔

**Health والا بٹن کس کام کا ہے؟**
یہ ڈیٹا کی غلطیاں پکڑتا ہے — ایک ہی کوڈ دو بار لکھا ہو، یا آئٹم بغیر نام کے Save ہو گیا ہو — تاکہ اُنہیں ٹھیک کیا جا سکے۔

## متعلقہ اسکرینیں

- Type، Company، Category، Capacity، Series Maintenance — یہ لسٹیں اِسی اسکرین کے کام آتی ہیں۔
- Price List Updation، Pricing Hub، Local Price Sheet، Turnover Sheet، Web Price Sheet — قیمتیں یہاں سے آتی ہیں۔
- Bulk Item Visibility — ایک ساتھ کئی آئٹم کی برانچ Visibility بدلنے کے لیے۔
- Item Stock Report (QNT)، Item Stock Report (AMT)، Item Ledger — آئٹم کی آمد و رفت دیکھنے کے لیے۔

## جن باتوں کی تصدیق باقی ہے (reviewer)

- اِسے **Halaf** Rate کیوں کہتے ہیں۔ سافٹ ویئر میں Sale کی اسکرینیں اِسے **Star Fix** لکھتی ہیں؛ دونوں ناموں کا مطلب کوڈ میں نہیں۔
- یہاں Add اور Edit کے حق کن ڈیپارٹمنٹس کو ملنے چاہئیں (لائیو سسٹم پر صرف Admin لیول اکاؤنٹس کے پاس ہیں)۔
- Delete کا میسج آئٹم کوڈ کی جگہ *undefined* دکھاتا ہے — کوڈ میں ٹھیک کرنا ہے؟
- **+** سے نیا Series بنانے کے بعد Series کی لسٹ میں کمپنیوں کے نام آ جاتے ہیں، جب تک صفحہ دوبارہ نہ کھولیں — کوڈ میں ٹھیک کرنا ہے؟
- خالی **Visible On Branches** "سب برانچیں" بن کر Save ہوتا ہے۔ کیا یہی چاہیے؟
- **Installment %** آگے Install. Item List کو جاتا ہے مگر وہاں کبھی دکھتا نہیں۔ کیا اِس کی ضرورت ہے؟
- جس آئٹم کا Tax Rate 0 ہو، وہ کھلنے پر default 18 دکھاتا ہے اور Save کرنے پر 18 لکھ دیتا ہے (لائیو سسٹم پر ایسے 189 آئٹم ہیں)۔ کیا یہی چاہیے؟
