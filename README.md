# Admin Listing APIs

## الدمج بالمشروع
1. انسخي المجلدات لأماكنها، وبدّلي `YourProject` و `AppDbContext` بأسماء مشروعك.
2. بـ `Program.cs` أضيفي: 

```csharp
builder.Services.AddScoped<IAdminListingRepository, AdminListingRepository>();
builder.Services.AddScoped<IAdminListingService, AdminListingService>();
```
3. الافتراضات: الـ Id نوعه `int` (لو `Guid` غيّري النوع و `{id:int}` إلى `{id:guid}`).
4. لو عندك Global Query Filter على `IsHiddenByAdmin`، عملية unhide رح ترجّع 404.

## تعديلات لازمة على كودك الحالي (مش موجودة بهالملفات)

قوائم المستخدمين للأنواع الثلاثة (بما فيها البحث):

```csharp
query = query
    .Where(x => !x.IsHiddenByAdmin && x.Status == ListingStatus.Active) // حسب شرط Status الموجود عندك
    .OrderByDescending(x => x.IsFeatured)
    .ThenByDescending(x => x.CreatedAt); // أو ترتيبك الحالي
```

- صفحة التفاصيل للمستخدم: الإعلان المخفي من الأدمن يرجّع 404. راجعي كمان المفضلة وأي endpoint ثاني بيعرض إعلانات.
- DTOs السكن (القائمة والتفاصيل): أضيفي الخاصيتين وعبّيهم بالـ mapping:

```csharp
public bool IsVerified { get; set; }
public DateTime? VerifiedAt { get; set; }
```

## الـ Endpoints (كلها PATCH، وللأدمن فقط)

المسارات تحت `/api/v1/admin`:

| المسار | النتيجة |
|---|---|
| `/housing-listings/{id}/feature`, `unfeature`, `hide`, `unhide` | 200 / 404 |
| `/shared-housing-listings/{id}/feature`, `unfeature`, `hide`, `unhide` | 200 / 404 |
| `/services/{id}/feature`, `unfeature`, `hide`, `unhide` | 200 / 404 |
| `/housing-listings/{id}/verify` | 200 / 400 / 404 |
| `/housing-listings/{id}/unverify` | 200 / 404 |

بدون توكن: 401، ومستخدم مش أدمن: 403.

## الـ Responses

نجاح (سكن مشترك وخدمات):
```json
{ "message": "تم تمييز الإعلان", "data": { "id": 1, "isFeatured": true, "isHiddenByAdmin": false } }
```

نجاح (سكن):
```json
{ "message": "تم توثيق الإعلان", "data": { "id": 1, "isFeatured": false, "isHiddenByAdmin": false, "isVerified": true, "verifiedAt": "2026-12-13T19:18:04Z" } }
```

موثّق مسبقًا: 200 بنفس `verifiedAt` الأول، والرسالة "الإعلان موثّق مسبقًا".

غير موجود (404):
```json
{ "message": "الإعلان غير موجود" }
```

رفض التوثيق (400):
```json
{ "message": "لا يمكن توثيق إعلان مخفي من الأدمن، قم بإرجاع الإعلان أولًا" }
```
```json
{ "message": "لا يمكن توثيق إعلان مخفي من صاحب السكن" }
```
