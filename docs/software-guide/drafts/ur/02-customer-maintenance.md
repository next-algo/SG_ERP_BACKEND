---
screen: Customer Maintenance
area: Files
route: /files/customer-maintenance (add/edit opens at /files/add-customer and /files/edit-customer)
mcode: 01-013-000
status: draft
reviewed: no
---

# Customer Maintenance (کسٹمر مینٹیننس)

## یہ اسکرین کس کام کی ہے؟

یہاں **قسطوں والا گاہک** رجسٹر ہوتا ہے: اُس کی اپنی تفصیل، ضامن کی تفصیل، کون وصولی کرے گا، کس نے تصدیق کی، اور کون کون سے کاغذ اُس سے لینے ہیں۔

گاہک Save ہوتے ہی سسٹم خود اُس کا کھاتہ (Account) بھی کھول دیتا ہے، Installment والے Control کے نیچے۔ اِسی کھاتے پر آگے Installment Sale ہوتی ہے، Cash Receipt Voucher لگتا ہے اور وصولی کی رپورٹیں بنتی ہیں۔

اِس اسکرین کے کوڈ **14** سے شروع ہوتے ہیں — یہی قسطوں والی سیریز ہے۔

## کون استعمال کرتا ہے

جس کو اِس اسکرین کا View کا حق ملا ہو۔ نیا گاہک بنانے کے لیے Insert کا حق اور Edit کے لیے Edit کا حق چاہیے، اور Delete صرف اُس **Super Admin** کو دکھتا ہے جس کے پاس Edit کا حق بھی ہو۔

## شروع کرنے سے پہلے

گاہک کا شناختی کارڈ اور فون نمبر، ضامن کی تفصیل، اور وہ کاغذ جو گاہک سے لینے ہیں — یہ سب سامنے رکھیں۔

Area Manager، Collector اور Verified By کے ریکارڈ پہلے سے اپنی اپنی اسکرین میں بنے ہونے چاہئیں۔ Group کی کوئی اسکرین نہیں؛ فارم میں وہی گروپ آتے ہیں جو پہلے سے موجود ہیں (A، B، C، D، DD اور 006 DOCTOR SB.)۔

## لسٹ والا صفحہ

| بٹن | کیا کرتا ہے |
|---|---|
| Add New | نیا گاہک بنانے کا فارم کھولتا ہے (Insert کا حق چاہیے)۔ |
| Filters | برانچ بدلنے کے لیے۔ اوپر chip میں موجودہ برانچ دکھتی ہے۔ |
| All / Active / In-Active | لسٹ چھانٹتا ہے، ساتھ گنتی بھی۔ |
| Filter (قمع کا نشان) | Code، Name، CNIC اور Phone کے نیچے فلٹر باکس کھولتا ہے۔ یہ خانے صرف صفحے پر لوڈ ہوئے 100 گاہکوں میں سے چھانٹتے ہیں؛ پوری لسٹ میں نہیں ڈھونڈتے۔ |
| Refresh | لسٹ اور گنتی دوبارہ لوڈ کرتا ہے۔ |
| Search | لکھتے ہی Code، نام، فون، موبائل اور شناختی کارڈ میں تلاش کرتا ہے۔ |

**کالم:** Sr#، Code، Customer Name، CNIC #، Phone، Status، Action۔

لسٹ سرور پر صفحہ در صفحہ آتی ہے، ایک وقت میں 100 گاہک — یعنی برانچ، status chip اور تلاش کا خانہ سب سرور پر لگتے ہیں، پہلے سے لوڈ ہوئے صفحے پر نہیں۔ Delete کے لیے **Edit کا حق اور Super Admin** دونوں چاہئیں۔

Action میں View (آنکھ)، Edit (پنسل)، اور صرف Super Admin کے لیے Delete (کوڑے دان) ہوتا ہے۔ View، Edit اور Add New گاہک کا فارم نئے browser tab میں کھولتے ہیں؛ View میں صرف دیکھ سکتے ہیں، Save کا بٹن نہیں ہوتا۔ Delete پوچھتا ہے *You want to delete this Customer* اور **Confirm** مانگتا ہے، پھر *Customer (…) Deleted Successfully!* آتا ہے۔ اِس سے صرف گاہک ہٹتا ہے: chart of accounts میں اُس کا Account ویسا ہی رہتا ہے، اور وہ کوڈ دوبارہ نہیں ملتا۔

## فیلڈز — کس کا کیا مطلب

فارم ایک ہی لمبا صفحہ ہے جس کے حصے یہ ہیں: **Identity**، **Contact**، **Account Setup** (chip پر Account لکھا ہے)، **Guarantor**، **Vehicle** اور **Notes**۔ اوپر والے chips سے کسی بھی حصے پر جا سکتے ہیں؛ **Documents** والا chip کاغذوں کا الگ پینل کھولتا ہے۔ زیادہ تر خانوں میں جو لکھیں وہ خود بڑے حروف (capital) میں بدل جاتا ہے، Email بھی۔

### Identity، Contact اور Account Setup

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Select Branch | ہاں | وہی برانچ آتی ہے جس میں آپ کام کر رہے ہیں؛ بدلی نہیں جا سکتی۔ |
| Customer Code | ہاں | فارم کھلتے ہی سسٹم خود ڈالتا ہے — اُس برانچ میں سب سے بڑے استعمال شدہ نمبر کے بعد والا، `00-00-000` کی شکل میں۔ ہاتھ سے نہیں لکھا جا سکتا۔ سبز نشان کا مطلب کوڈ آ گیا؛ سرخ نشان کا مطلب کوڈ نہیں مل سکا۔ |
| Customer Name | ہاں | 40 حروف تک۔ |
| Father Name | نہیں | 40 حروف تک۔ |
| Phone # | ہاں | پورا نمبر ہونا چاہیے، ادھورا نمبر قبول نہیں ہوتا۔ |
| Mobile # | نہیں | اگر لکھیں تو پورا لکھیں۔ |
| CNIC # | ہاں | پورا ہونا چاہیے۔ |
| Address | نہیں | 100 حروف تک۔ |
| Email | نہیں | صحیح ای میل کی شکل میں ہو۔ |
| Profession | نہیں | گاہک کا کام، 40 حروف تک۔ |
| Area | نہیں | ایریا مینیجر۔ **Installment Recovery** اور **Collector Perf Summary** میں اِس کا فلٹر لگتا ہے۔ |
| Mode | نہیں | Self، Bank یا Collector۔ یہ صرف محفوظ ہوتا ہے (اور preview card پر دکھتا ہے)؛ سافٹ ویئر میں اِس سے کچھ نہیں بدلتا۔ |
| Type | نہیں | Normal، Margin یا Risk۔ یہ بھی صرف ریکارڈ ہے۔ |
| Permanent Address | نہیں | 100 حروف تک۔ |
| Collector | ہاں | صرف Active کلکٹر لسٹ میں آتے ہیں۔ فارم اُس default پر کھلتا ہے جو Global Settings → Files Settings (*Customer — Collector*) میں لگا ہے، آج کل 013 (نام "013= NEW ACCOUNTS")۔ جس پرانے گاہک کا کلکٹر نہیں لگا، اُسے Edit کے لیے کھولیں تو یہی default آ جاتا ہے۔ |
| Employee | نہیں | اِسی برانچ کا کوئی ملازم۔ اُس کا نام Installment Ledger پر **C/O** میں آتا ہے۔ *Clear* سے ہٹایا جا سکتا ہے۔ |

### Guarantor اور Vehicle

خانوں کے نام یہ ہیں: *Guranter Name*، *Guranter Father Name*، *Guranter Profession*، *CNIC #*، *Phone #*، *Mobile #* اور *Address*۔ سسٹم اِن میں سے کوئی لازمی نہیں کرتا۔ نام، والد کا نام اور کام 40 حروف تک، پتہ 100 حروف تک۔ شناختی کارڈ، فون اور موبائل اگر لکھیں تو پورے لکھیں۔

**Vehicle** والا حصہ optional ہے: *Engine #*، *Chasis #* اور *Reg #*، ہر ایک 25 حروف تک۔

### Account Setup کا باقی حصہ، اور Notes

| فیلڈ | ضروری | تفصیل |
|---|---|---|
| Verified By | ہاں | صرف Active ریکارڈ لسٹ میں آتے ہیں۔ فارم اُس default پر کھلتا ہے جو Global Settings → Files Settings (*Customer — Verified By*) میں لگا ہے، آج کل 001 (نام "001= NEW ACCOUNT")۔ جس پرانے گاہک کا یہ خانہ خالی ہے، اُسے Edit کے لیے کھولیں تو یہی default آ جاتا ہے۔ |
| SMS | نہیں | YES یا NO۔ فارم Global Settings والے default (*Customer — SMS*) پر کھلتا ہے، آج کل YES۔ یہ صرف محفوظ ہوتا ہے (اور preview card پر دکھتا ہے)؛ سافٹ ویئر میں اور کہیں نہیں پڑھا جاتا، اِس لیے SMS جانے یا نہ جانے کا فیصلہ اِس سے نہیں ہوتا۔ |
| Group | نہیں | کوڈ اور نام کے ساتھ دکھتا ہے، جیسے *001 \| A*۔ گروپ یہ ہیں: A، B، C، D، DD اور 006 DOCTOR SB.۔ فارم Global Settings والے default (*Customer — Group*) پر کھلتا ہے، آج کل 001 (A)۔ گروپ کا فلٹر **Installment Recovery**، **Collector Collection Report**، **Collector Perf Summary**، **Verify By Perf Summary**، **Customer Search** اور **Cash Receipt Voucher** کی گاہک تلاش والی کھڑکی میں لگتا ہے۔ |
| Remarks | نہیں | 250 حروف تک۔ |
| Active Customer (toggle) | — | صرف پہلے سے بنے گاہک پر دکھتا ہے، اور Save صرف Edit سے ہوتا ہے۔ بند کرنے سے گاہک In-Active ہو جاتا ہے۔ chart of accounts میں اُس کا Account نہیں بدلتا۔ |

> **دھیان رہے:** رپورٹیں ہمیشہ گاہک کا **موجودہ** Area، Collector، Verified By اور Group لیتی ہیں۔ اِن میں سے کوئی بدلیں تو اُس گاہک کی ساری وصولی — پرانی تاریخوں والی بھی — اُن رپورٹوں میں نئے والے کے نیچے چلی جاتی ہے۔ پرانا اندراج صرف History میں رہتا ہے۔

### Documents

**Documents** والا chip **Required Documents** کا پینل کھولتا ہے۔ کاغذوں کی قسمیں **Lease Document Mainten** سے آتی ہیں۔

- **نیا گاہک:** پینل میں صرف یہ لکھا آتا ہے: *Please save the Customer first. You will be able to set Required Documents only after the Customer has been Saved.* Save کرنے پر Lease Document Mainten میں جن active کاغذوں پر Required لگا ہے، وہ خود گاہک کے ساتھ لگ جاتے ہیں۔ آج کل یہ ہیں: CUSTOMER CNIC، GUARANTER CNIC، CUSTOMER CHEQUE، WARRANTY CARD، REQUIRMENT PAPER اور ORIGINAL FORM۔ پہلی بار Save کے بعد گاہک دوبارہ کھول کر یہ لسٹ دیکھ لیں۔
- **Edit:** پینل میں وہ کاغذ آتے ہیں جو اِس گاہک کے لیے پہلے سے لازمی ہیں، ہر ایک کے ساتھ نشان کا خانہ۔ **Load New** باقی قسمیں بھی لے آتا ہے (Lease Document Mainten میں جن پر Required لگا ہے وہ نشان کے ساتھ آتی ہیں)۔ جو کاغذ اِس گاہک سے لینے ہیں اُن پر نشان لگائیں۔ جس کاغذ کا نشان ہٹائیں، Save پر وہ گاہک سے ہٹ جاتا ہے۔
- ہر لائن پر *Uploaded*، *Pending upload* یا *Not required* لکھا آتا ہے، اور اوپر گنتی آتی ہے کہ لازمی کاغذوں میں سے کتنے اپلوڈ ہو چکے۔ فائلیں اِس اسکرین سے نہیں بلکہ Installment Sale اور Installment Ledger سے اپلوڈ ہوتی ہیں۔
- جس کاغذ کی فائل اپلوڈ ہو جائے، اُس کا نشان پھر ہٹ نہیں سکتا۔ اُس پر ماؤس لے جائیں تو یہ لکھا آتا ہے: *The document has already been uploaded, so unfortunately, it cannot be unchecked or reverted to a previous state at this point.*
- اپلوڈ شدہ فائل کو دیکھا (تصویر ہو تو) یا ڈاؤن لوڈ کیا جا سکتا ہے۔
- Admin اور Super Admin کو اُس لائن پر History کا نشان دکھتا ہے جس میں کوئی تبدیلی ہوئی ہو۔

## بٹن اور شارٹ کٹ

- **Save** — یا **Alt + S**۔ پہلے گاہک محفوظ ہوتا ہے، پھر کاغذوں کی لسٹ۔
- **Return** — یا **Alt + R**۔ لسٹ پر واپس۔
- **History** (گھڑی کا نشان) — کیا کیا بدلا۔ Admin اور Super Admin کو دکھتا ہے، جب گاہک میں کم از کم ایک بار کوئی تبدیلی ہو چکی ہو۔

## سسٹم کیا چیک کرتا ہے

| میسج | مطلب | کیا کریں |
|---|---|---|
| *Mandatory Fields Required!* | کوئی ضروری خانہ خالی ہے، کوئی نمبر یا شناختی کارڈ ادھورا ہے (optional والا بھی)، کوئی لکھائی حد سے لمبی ہے، یا ای میل صحیح نہیں۔ | جن خانوں کے نیچے سرخ میسج ہے اُنہیں ٹھیک کریں۔ |
| *Code Already Exist! -* | فارم بھرتے دوران اِسی برانچ میں اِسی کوڈ کا Account بن گیا — مثلاً کسی اور نے اُسی وقت گاہک Save کر دیا۔ | فارم بند کریں، دوبارہ **Add New** دبائیں تاکہ نیا کوڈ آئے، اور گاہک پھر سے ڈالیں۔ |
| *LIMITE EXCEED!* | فارم کھلتے ہی آتا ہے: برانچ کی قسطوں والی سیریز کے سارے کوڈ استعمال ہو چکے ہیں (آخری کوڈ 14-99-999 ہے)۔ | ہیڈ آفس کو بتائیں۔ جب تک یہ حل نہ ہو، اِس برانچ میں نیا گاہک نہیں بن سکتا۔ |
| *New Customer Added Successfully!* | گاہک اور اُس کا کھاتہ بن گیا۔ | اب اِس پر Installment Sale ہو سکتی ہے۔ |
| *Customer (…) Updated Successfully!* | تبدیلی محفوظ ہو گئی۔ | — |
| *No data found to update.* | پرانے گاہک کو ایسے Save کیا کہ کسی کاغذ پر نشان نہیں تھا۔ گاہک کی تفصیل محفوظ ہو گئی، کاغذوں کی لسٹ نہیں بدلی۔ | کم از کم ایک کاغذ پر نشان لگائیں، یا لسٹ ویسی ہی رہنے دیں۔ |
| *Access Denied* | اِس اسکرین کا View کا حق نہیں، یا اسکرین مینیو کے بغیر کھولی گئی۔ | View کا حق دلوائیں۔ |
| *You are Not Allowed to Copy the Content!* | لسٹ والے صفحے پر Ctrl + C دبایا جبکہ Print یا Excel میں سے کوئی ایک حق نہیں تھا (ایک کا نہ ہونا بھی کافی ہے)۔ Right-click بھی بند ہوتا ہے۔ | — |

## حساب کیسے لگتا ہے

**کوڈ کیسے بنتا ہے۔** سسٹم اُس برانچ کے chart of accounts میں 14 سے شروع ہونے والا سب سے بڑا کوڈ دیکھ کر ایک آگے بڑھا دیتا ہے (ڈیلیٹ ہوئے گاہکوں کے Account بھی گنے جاتے ہیں)۔ ترتیب ایسے چلتی ہے: `14-01-001`، `14-01-002` … اور `999` کے بعد درمیان والا حصہ آگے بڑھ جاتا ہے، یعنی `14-02-001`۔ جس برانچ میں ایسا کوئی Account نہ ہو وہاں `14-01-001` سے شروع ہوتا ہے۔ بیچ میں چھوٹے ہوئے نمبر دوبارہ استعمال نہیں ہوتے۔

**کھاتہ۔** Save کرتے ہی اُسی برانچ میں، اِسی کوڈ اور نام سے، Installment والے Control کے نیچے، موجودہ financial year کے لیے کھاتہ بن جاتا ہے۔

**نام بدلنے سے کھاتے کا نام بھی بدل جاتا ہے۔** گاہک Update ہوتے وقت سسٹم نیا نام اُس کھاتے پر بھی لکھ دیتا ہے، تاکہ Ledger میں صحیح نام آتا رہے۔ البتہ کھاتے کا **Status نہیں بدلتا** — گاہک کو In-Active کرنے سے اُس کا کھاتہ ویسا ہی رہتا ہے۔ گاہک Delete کرنے سے بھی کھاتہ ویسا ہی رہتا ہے۔

## عام سوالات

**اپنی مرضی کا کوڈ ڈال سکتے ہیں؟**
نہیں۔ سسٹم برانچ کا اگلا نمبر خود ڈالتا ہے۔ کوڈ صرف ایک برانچ کے اندر الگ ہوتا ہے: ایک ہی کوڈ (جیسے 14-01-001) بہت سی برانچوں میں ہے، ہر برانچ میں الگ گاہک کا۔

**نام غلط لکھا گیا، ٹھیک ہو سکتا ہے؟**
ہاں، Edit کر کے Save کر دیں۔ تبدیلی History میں محفوظ ہو جاتی ہے۔

**گاہک Installment Sale کی اسکرین پر نہیں آ رہا۔**
Sale والی اسکرین گاہک کو اُس برانچ کے chart of accounts میں اُس کے Account سے ڈھونڈتی ہے جہاں سے آپ بیچ رہے ہیں، اور صرف تب جب وہ **Account** Active ہو۔ برانچ چیک کریں۔ اِس اسکرین پر گاہک کو In-Active کرنے سے Account نہیں بدلتا، اِس لیے گاہک وہاں سے غائب نہیں ہوتا۔

**کاغذ کا نشان کیوں نہیں ہٹ رہا؟**
کیونکہ اُس کی فائل اپلوڈ ہو چکی ہے، اور اُس کے بعد اسکرین یہ نشان بند کر دیتی ہے۔ نشان ہٹانے سے وہ لائن ہی ہٹ جاتی جس میں اپلوڈ شدہ فائل جڑی ہے۔

## متعلقہ اسکرینیں

- Area Manager Maintenance، Collector Maintenance، Verified By Maintenance، Lease Document Mainten — وہ لسٹیں جو یہ اسکرین استعمال کرتی ہے۔ Global Settings → Files Settings — Collector، Verified By، Group اور SMS کی شروع والی قیمت۔
- Installment Sale (I-) — اِسی گاہک پر سیل ہوتی ہے۔
- Cash Receipt Voucher — قسط یہاں وصول ہوتی ہے۔
- Installment Recovery، Installment Ledger — وصولی دیکھنے کے لیے۔ کاغذوں کی فائلیں بھی Installment Sale اور Installment Ledger سے اپلوڈ ہوتی ہیں۔
