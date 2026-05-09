# SecureAuth — ASP.NET Core MVC

## خطوات التشغيل

### 1. المتطلبات
- .NET 8 SDK
- SQL Server (LocalDB أو Express أو Full)
- Visual Studio 2022 أو VS Code

### 2. إعداد قاعدة البيانات

**الطريقة أ — SQL Script (الأسهل):**
1. افتح SQL Server Management Studio
2. افتح ملف `database_setup.sql`
3. نفّذه (F5)

**الطريقة ب — EF Core Migrations:**
```bash
cd SecureAuthApp
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 3. Connection String

في `appsettings.json` غيّر حسب الـ SQL Server عندك:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SecureAuthDb;Trusted_Connection=True;"
```

أو لو عندك SQL Server Express:
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=SecureAuthDb;Trusted_Connection=True;"
```

### 4. تشغيل المشروع
```bash
dotnet run
```
افتح المتصفح على: `https://localhost:5001`

---

## هيكل المشروع

```
SecureAuthApp/
├── Controllers/
│   ├── AuthController.cs        ← Register / Login / Logout / Reset / Change
│   ├── EncryptionController.cs  ← Encrypt / Decrypt / Delete
│   └── HomeController.cs        ← Dashboard
├── Models/
│   ├── User.cs
│   ├── EncryptedText.cs
│   └── ViewModels.cs            ← جميع الـ ViewModels
├── Data/
│   └── AppDbContext.cs
├── Services/
│   ├── HashingService.cs        ← MD5
│   ├── EncryptionService.cs     ← AES-256
│   └── CaptchaService.cs        ← Custom CAPTCHA
├── Views/
│   ├── Auth/                    ← Login / Register / Reset / Change
│   ├── Encryption/              ← Index / Encrypt
│   ├── Home/                    ← Dashboard
│   └── Shared/_Layout.cshtml
├── database_setup.sql
└── appsettings.json
```

---

## المميزات المُطبَّقة

| المتطلب | الحالة |
|---------|--------|
| تسجيل المستخدم + MD5 | ✅ |
| التحقق من تفرد الإيميل | ✅ |
| تسجيل الدخول + التحقق من الهاش | ✅ |
| قفل الحساب بعد 3 محاولات (دقيقة واحدة) | ✅ |
| إعادة تعيين كلمة المرور | ✅ |
| تغيير كلمة المرور (بعد التحقق) | ✅ |
| تشفير AES-256 + تخزين المفتاح | ✅ |
| فك التشفير | ✅ |
| CAPTCHA مخصص (Bonus) | ✅ |
