# شرح المشروع بالعربي — الجزء الأول

المشروع نظام حجز لشركة طيران داخلية اسمها NileWings: بحث عن رحلة، حجز وتذاكر، سعر بيتحسب من المسافة، نقاط مكافآت، ولوحة إدارة.
الجزء الأول اللي إحنا فيه دلوقتي هو **قاعدة البيانات والبنية الأساسية**: الجداول، والموديلز، والـDbContext، والـMigration، والـGeneric Repository، ونظام المستخدمين (Identity).

---

## 1) الـERD — رسمة قاعدة البيانات

**الملف:** مجلد `docs/erd` فيه 5 صور.

الرسمة بأسلوب Chen: المستطيل = جدول، البيضاوي = عمود، المعيّن = العلاقة، والأرقام على الخطوط (1 و N) بتقول العلاقة واحد لكام. العمود اللي تحته خط هو المفتاح الأساسي، واللي جنبه (FK) هو مفتاح خارجي.

الصفحة الأولى نظرة عامة على المسار الأساسي، وبعدها 4 صفحات فيها كل جدول بأعمدته:

1. المستخدمين ونقاط الولاء
2. المطارات والخطوط والتسعير
3. الطائرات والمقاعد والرحلات ومخزون المقاعد
4. الحجوزات والركاب والتذاكر والمدفوعات

**أهم فكرة في التصميم** (لو اتسألت عنها دي اللي بتفرق): المقعد الفيزيائي `Seat` موجود جوه الطيارة، لكن عشان تعرف المقعد ده محجوز ولا فاضي في رحلة معينة، لازم جدول تالت اسمه `FlightSeat`، وهو اللي فيه حالة المقعد ووقت الحجز المؤقت. ده اللي بيمنع اتنين يحجزوا نفس المقعد.

---

## 2) الموديلز — كل جدول بيتحول لكلاس

**الملف:** `NileWings.Web/Models`

14 كلاس للجداول، وكلاس `ApplicationUser` للمستخدم، وملف `Enums.cs` فيه كل القيم الثابتة (درجة المقعد، حالة الرحلة، حالة الحجز...).

مثال بسيط: جدول `Airports` بقى كلاس `Airport` فيه `Id`, `Code`, `Name`, `City`, `Country`, `Latitude`, `Longitude`, `TimeZoneId`, `IsActive`.
و`[Required]` و`[StringLength]` دي بيانات تحقق (validation) بتتطبق على الفورم قبل ما توصل لقاعدة البيانات.

الـEnums موجودة عشان الكود يبقى مقروء: بدل ما تخزن رقم 2 في حالة الحجز، بتخزن `BookingStatus.Confirmed`.

---

## 3) الـDbContext — اللي بيقول للـEF إنت شايف أنهي جداول

**الملف:** `NileWings.Web/Data/AppDbContext.cs`

- الكلاس بيورث `IdentityDbContext<ApplicationUser>` عشان جداول الـIdentity تتعمل مع جداول المشروع في نفس قاعدة البيانات.
- كل جدول ليه سطر `DbSet`: زي `public DbSet<Airport> Airports => Set<Airport>();`
- في `OnModelCreating` بنحدد الحاجات اللي الـDataAnnotations مش بتعرفها:
  - الفهارس الفريدة: كود المطار، رقم الذيل للطيارة، `(FlightId, SeatId)`، رقم الحجز PNR...
  - دقة الأرقام المالية: `HasPrecision(18, 2)` للمبالغ و`(8, 4)` لسعر الكيلومتر.
  - سلوك الحذف: `Cascade` (لما تمسح حجز يتمسح معاه ركابه وتذاكره)، و`NoAction` (ممنوع تمسح رحلة عليها حجوزات).
  - قيد على مستوى الجدول: مطار القيام لازم يختلف عن مطار الوصول.

---

## 4) الـMigration

**الملف:** `NileWings.Web/Migrations/20261216223630_InitialCreate.cs`

الـMigration ملف C# فيه أوامر إنشاء الجداول. الفكرة: الـEF بيقارن الموديلز باللي موجود في قاعدة البيانات، ويولّد الكود الناقص.

الأمر:

```
Add-Migration InitialCreate
```

وعشان تعرف إنت هتعمل إيه قبل ما تنفذ، ممكن تشوف سكريبت الـSQL بس من غير ما تنفذ:

```
Script-Migration
```

---

## 5) Update-Database

**الأمر:**

```
Update-Database
```

ده اللي بينفّذ الـMigration فعلاً على قاعدة البيانات، فبتتعمل 21 جدول: 14 جدول للمشروع و7 جداول للـIdentity.

بعد ما تخلص، شغّل المشروع: الصفحة الرئيسية بتعرض عدد الصفوف في كل جدول. لو الأرقام ظهرت يبقى القاعدة اتعملت والبيانات الأولية اتحطت.

في `appsettings.json` فيه سطر الاتصال:

```
Server=(localdb)\mssqllocaldb;Database=NileWingsDb;Trusted_Connection=True
```

`(localdb)` دي نسخة SQL Server خفيفة بتتثبت مع Visual Studio، مش محتاجة تثبيت سيرفر.

---

## 6) الـGeneric Repository

**الملفات:** `NileWings.Web/Repositories/IGenericRepository.cs` و`GenericRepository.cs`

المشكلة: لو كتبت `Add`, `GetById`, `GetAll`, `Update`, `Delete` في كل Repository لكل جدول، هتكرر نفس الكود 14 مرة.

الحل: كلاس واحد `GenericRepository<T>` شغال مع أي جدول، والـ`T` بيتحدد وقت الاستخدام:

```csharp
var airportRepo = serviceProvider.GetService<IGenericRepository<Airport>>();
var all = await airportRepo.GetAllAsync();
```

التسجيل في `Program.cs` بسطر واحد يغطي كل الجداول:

```csharp
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
```

نقطة مهمة: `GetByIdAsync(params object[] keyValues)` بتاخد المفتاح بأي نوع، عشان تشتغل مع `int` زي `Airport` ومع `string` زي `AspNetUsers`.

---

## 7) الـIdentity — المستخدمين والأدوار

**الملفات:**
- الإعداد: `Program.cs` (قسم `AddIdentity`)
- الصفحات: `NileWings.Web/Areas/Identity/Pages` — 40 صفحة (تسجيل، دخول، خروج، إدارة الحساب، تغيير كلمة السر...)
- الحسابات الأولية: `Data/DbSeeder.cs`

إيه اللي اتعمل:

- 3 أدوار: `Admin` و`BookingAgent` و`Customer`.
- `ApplicationUser` بيورث `IdentityUser` وزوّدنا عليه 3 أعمدة: `FullName`, `IsActive`, `CreatedAt`.
- أي حد يسجل من صفحة التسجيل بيتحط له دور `Customer` تلقائي، وبيتسجل اسمه الكامل.
- الدخول بيستخدم Cookie، ولو حاولت تفتح صفحة محتاجة تسجيل دخول هيتحوّلك لصفحة الـLogin.
- البيانات الأولية: 3 حسابات جاهزة للتجربة (الإيميلات وكلمات السر في الـREADME).

---

## أسئلة متوقعة وإجاباتها

**ليه `FlightSeat` و`Seat` جدولين؟**
`Seat` هو المقعد جوه الطيارة، ثابت لكل الرحلات. `FlightSeat` هو نفس المقعد في رحلة معينة وليه حالة، وهو اللي بيتحجز. لو حجزنا على `Seat` مباشرة، أي رحلة بنفس الطيارة هتبان محجوزة.

**إزاي بتمنع الحجز المزدوج؟**
فهرس فريد على `(FlightId, SeatId)`، وعمود `RowVersion` للـconcurrency: لو اتنين حاولوا يحجزوا نفس المقعد في نفس اللحظة، واحد بس بينجح والتاني بياخد خطأ يتعامل معاه.

**السعر بيتحسب إزاي؟**
`DistanceKm × RatePerKm + BaseFee`، وبشرط ما ينزلش تحت `MinFare`. القاعدة مخزنة في `PricingRules` لكل خط ولكل درجة، فالمدير يقدر يعدلها من غير ما يلمس الكود.

**ليه النقاط جدولين؟**
`LoyaltyAccount` فيه الرصيد الحالي، و`PointTransaction` فيه كل حركة (كسبت كام، صرفت كام، اتنتهت إمتى). الرصيد لوحده مش كفاية لأن النقاط ليها تاريخ انتهاء وبتستهلك بالأقدم.

**ليه الـMigration ملف C# مش SQL؟**
عشان يبقى مستقل عن نوع قاعدة البيانات، والـEF هو اللي يترجمه لـSQL حسب المزوّد (SQL Server هنا). وكمان بيتحفظ في الكود مع المشروع في git.

**إزاي الـGeneric Repository بيشتغل مع جداول مختلفة؟**
الـ`T` هو نوع الكيان، و`Set<T>()` بترجع الجدول المخصص له. التسجيل المفتوح `typeof(IGenericRepository<>)` بيخلي الـDI ينشئ نسخة لكل كيان تلقائي.

**إيه اللي ناقص (الجزء التاني)؟**
البحث عن الرحلات، خريطة المقاعد والحجز المؤقت 15 دقيقة، الدفع، حساب النقاط، ولوحة الإدارة، والـCRUD للمدير.

---

## الأوامر اللي هتحتاجها

```powershell
Update-Database              # ينشئ قاعدة البيانات من الـMigration
Script-Migration             # يعرض سكريبت SQL من غير تنفيذ
Add-Migration اسم_التعديل     # لو غيرت الموديلز
Remove-Migration             # يلغي آخر Migration (قبل التنفيذ)
```

لو شغال من الترمنال بدل Visual Studio:

```bash
dotnet ef database update --project NileWings.Web
dotnet run --project NileWings.Web
```
