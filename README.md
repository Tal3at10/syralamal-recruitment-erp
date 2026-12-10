# Recruitment ERP System - Technical Assessment

## نظام إدارة عمليات الاستقدام (ERP Recruitment)

نظام مبني بـ **Clean Architecture** لإدارة عمليات الاستقدام مع صلاحيات متقدمة وتتبع كامل لحالات الطلبات.

---

## 🔗 روابط المشروع

- **GitHub Repository**: [https://github.com/Tal3at10/syralamal-recruitment-erp](https://github.com/Tal3at10/syralamal-recruitment-erp)
- **Live Demo**: 🚀 Ready for deployment - See [DEPLOY-NOW.md](./DEPLOY-NOW.md)
- **API Documentation**: Available via Swagger after deployment
- **Frontend Demo**: React + TypeScript + Vite application

### 🎯 Quick Deploy (10 Minutes)

For immediate deployment to production:
1. Follow [DEPLOY-NOW.md](./DEPLOY-NOW.md) for step-by-step guide
2. Use Render.com Blueprint for backend (automatic PostgreSQL + API)
3. Use Vercel for frontend (one-click deployment)
4. See [DEPLOYMENT-GUIDE.md](./DEPLOYMENT-GUIDE.md) for detailed options

**After deployment, your URLs will be**:
- Backend API: `https://recruitment-erp-api.onrender.com`
- Swagger Docs: `https://recruitment-erp-api.onrender.com/swagger`
- Frontend App: `https://recruitment-erp-frontend.vercel.app`

---

## 🎯 Assignment Details

**Company**: سير الأعمال للاستقدام (SyrAlamal Recruitment)  
**Position**: Senior Full-Stack Developer  
**Assignment**: Technical Test #1 - ERP Recruitment System  
**Duration**: 3 Hours  
**Completion Date**: December 2024

---

## 🏗️ المعمارية (Architecture)

المشروع مبني على **Domain-Driven Design (DDD)** و **Clean Architecture**:

```
RecruitmentERP/
├── RecruitmentERP.Domain/          # الكيانات الأساسية والقواعد التجارية
│   ├── Entities/                   # Customer, User, Order, etc.
│   ├── Enums/                      # OrderStatus, UserRole
│   └── Common/                     # BaseEntity
├── RecruitmentERP.Application/     # واجهات الخدمات والـ DTOs
│   ├── Interfaces/                 # IRepository, IUnitOfWork, IAuthService
│   └── DTOs/                       # Data Transfer Objects
├── RecruitmentERP.Infrastructure/  # الوصول للبيانات والخدمات الخارجية
│   ├── Data/                       # AppDbContext + Seed Data
│   ├── Repositories/               # Repository Pattern + UnitOfWork
│   └── Services/                   # AuthService (JWT + BCrypt)
├── RecruitmentERP.Api/            # طبقة العرض (Controllers)
│   └── Controllers/                # REST API Endpoints
└── RecruitmentERP.Tests/          # الاختبارات الآلية
    └── UserAuthorizationTests.cs   # Authorization & Business Rules Tests
```

---

## ⚙️ التقنيات المستخدمة

- **.NET 8** - Backend Framework
- **Entity Framework Core 8** - ORM
- **SQL Server** - Database
- **JWT (JSON Web Tokens)** - Authentication
- **BCrypt** - Password Hashing
- **Swagger/OpenAPI** - API Documentation
- **xUnit** - Unit Testing

---

## 🚀 خطوات التشغيل

### 1. المتطلبات
- .NET 8 SDK
- SQL Server (LocalDB أو SQL Server Express)

### 2. إعداد قاعدة البيانات

افتح ملف `appsettings.json` وعدل الـ Connection String حسب الإعداد عندك:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=RecruitmentERP;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

**ملحوظة:** النظام سيقوم بإنشاء قاعدة البيانات تلقائياً عند أول تشغيل.

### 3. تشغيل المشروع

```bash
cd RecruitmentERP.Api
dotnet run
```

البرنامج سيفتح على: `https://localhost:5001` أو `http://localhost:5000`

Swagger UI: `https://localhost:5001/swagger`

---

## 🔐 بيانات الاختبار (Test Users)

النظام يأتي مع 4 مستخدمين جاهزين:

| الاسم | البريد الإلكتروني | كلمة المرور | الدور | الصلاحيات |
|------|-------------------|-------------|-------|-----------|
| Admin User | admin@syralamal.com | admin123 | Admin | يشاهد ويعدل كل شيء |
| أحمد | ahmad@syralamal.com | ahmad123 | Sales | ينشئ العملاء والطلبات ويشاهد طلباته فقط |
| خالد | khaled@syralamal.com | khaled123 | Sales | ينشئ العملاء والطلبات ويشاهد طلباته فقط |
| شهد | shahd@syralamal.com | shahd123 | Operations | يشاهد الطلبات من مرحلة "تحت الإجراء" فقط |

### الطلبات الموجودة:
- **1001** - أحمد محمد - إثيوبيا - عاملة منزلية - **تحت الإجراء** (مكتب A)
- **1002** - خالد عبدالله - الفلبين - عاملة منزلية - **تم التعاقد** (مكتب B)
- **1003** - أحمد محمد - بنغلاديش - سائق خاص - **تم حجز الرحلة** (مكتب C)

---

## 📡 واجهة برمجية (API Endpoints)

### Authentication
```
POST /api/auth/login
Body: { "email": "admin@syralamal.com", "password": "admin123" }
Response: { "token": "...", "userId": 1, "name": "Admin User", "role": "Admin" }
```

### Customers
```
GET    /api/customers              # عرض كل العملاء (مع البحث)
GET    /api/customers/{id}          # تفاصيل عميل
GET    /api/customers/{id}/orders   # طلبات عميل
POST   /api/customers              # إضافة عميل جديد (Admin, Sales)
PUT    /api/customers/{id}          # تعديل بيانات عميل (Admin, Sales)
```

### Orders
```
GET    /api/orders                 # عرض الطلبات (حسب الصلاحيات)
GET    /api/orders/{id}             # تفاصيل طلب
GET    /api/orders/{id}/logs        # سجل تغييرات حالة الطلب
POST   /api/orders                 # إنشاء طلب جديد (Admin, Sales)
PUT    /api/orders/{id}/status      # تحديث حالة طلب
PUT    /api/orders/{id}/assign      # إعادة إسناد طلب لموظف آخر (Admin only)
```

### Dashboard
```
GET    /api/dashboard/stats        # إحصائيات الطلبات والتوزيع
```

---

## 🧪 تشغيل الاختبارات

```bash
cd RecruitmentERP.Tests
dotnet test
```

الاختبارات تغطي:
- ✅ صلاحيات Admin (يصل لكل الطلبات)
- ✅ صلاحيات Sales (يصل لطلباته فقط)
- ✅ صلاحيات Operations (يصل لطلبات Processing+)
- ✅ قواعد تحديث الحالات حسب الدور
- ✅ سجل التغييرات (Audit Log)
- ✅ منع تحديث الحالة لنفس القيمة

---

## 🔒 نظام الصلاحيات (Authorization)

### المستويات:

1. **Admin (المدير)**
   - يشاهد **جميع الطلبات**
   - يستطيع تعديل وإسناد الطلبات
   - يستطيع تحديث أي حالة

2. **Sales (المبيعات)**
   - ينشئ العملاء والطلبات
   - يشاهد **الطلبات المصرح له بها فقط** (assigned to him)
   - يستطيع تحديث الحالات حتى "اختيار السيرة الذاتية" فقط

3. **Operations (العمليات)**
   - يشاهد **الطلبات من مرحلة Processing** وما بعدها
   - يستطيع تحديث حالات الإجراءات (Processing → Flight → Arrived → Completed)

### الحماية على مستوى Backend:
- جميع الصلاحيات مطبقة في الـ **Controllers** وليس الواجهة فقط
- محاولة الوصول لطلب غير مصرح به تعطي `403 Forbidden`
- تعديل `id` يدوياً في الطلب لا يعمل

---

## 📊 مراحل الطلب (Order Status)

```
1. New (طلب جديد)
2. Contracted (تم التعاقد)
3. CV Selected (اختيار السيرة الذاتية)
4. Foreign Office (لدى المكتب الخارجي)
5. Processing (تحت الإجراء)
6. Flight Booked (تم حجز الرحلة)
7. Arrived (وصلت العمالة)
8. Completed (مكتمل)
```

كل تغيير في الحالة يُسجل في `OrderStatusLog` مع:
- الحالة القديمة والجديدة
- المستخدم الذي قام بالتغيير
- تاريخ ووقت التغيير

---

## 🎯 النقاط المميزة في التنفيذ

### 1. Clean Architecture
- **فصل كامل** بين الطبقات (Domain → Application → Infrastructure → API)
- **Domain Entities** تحتوي على Business Logic (Factory Methods, Validation)
- **Repository Pattern** + **Unit of Work** للتعامل مع البيانات

### 2. Domain-Driven Design
- **Rich Domain Models** (ليست Anemic)
- **Factory Methods** للتحقق من صحة البيانات عند الإنشاء
- **Business Rules** داخل الـ Entities نفسها

### 3. Security Best Practices
- **JWT Authentication** مع توقيع آمن
- **BCrypt** لتشفير كلمات المرور
- **Role-Based Authorization** على مستوى Backend
- **Claims-Based Security** في JWT

### 4. Audit Trail
- سجل كامل لتغييرات الحالات مع المستخدم والتاريخ
- لا يمكن حذف أو تعديل السجلات (Immutable Audit Log)

### 5. Seed Data
- بيانات جاهزة للاختبار (Users, Customers, Orders, Offices)
- تُنشأ تلقائياً عند أول تشغيل

---

## 📝 ملاحظات للتطوير المستقبلي

للانتقال للنسخة الإنتاجية، يُنصح بـ:

1. **استخدام Migrations** بدلاً من `EnsureCreated()`
2. **CQRS Pattern** مع MediatR لفصل القراءة والكتابة
3. **Global Exception Handling** Middleware
4. **Logging** باستخدام Serilog
5. **Response Wrapping** لتوحيد شكل الاستجابات
6. **FluentValidation** للتحقق من المدخلات
7. **AutoMapper** للتحويل بين Entities و DTOs
8. **Integration Tests** للـ Controllers

---

## 👨‍💻 المطور

**Mahmoud Talaat**
- Email: mahmoudtalaat@example.com

---

## 📄 الرخصة

هذا المشروع لأغراض تعليمية واختبارية فقط.
