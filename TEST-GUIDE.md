# دليل الاختبار الكامل - Test 1

## 🧪 الخطوة 1: اختبار الـ Backend

### 1. تشغيل الـ Backend:
```bash
cd RecruitmentERP.Api
~/.dotnet/dotnet run
```

✅ **المفروض يفتح على:** `https://localhost:5001`

### 2. افتح Swagger:
```
https://localhost:5001/swagger
```

### 3. اختبر الـ APIs:

**أ) Login:**
```
POST /api/auth/login
Body:
{
  "email": "admin@syralamal.com",
  "password": "admin123"
}
```
✅ **انسخ الـ Token** من الرد

**ب) Authorize في Swagger:**
- اضغط على زرار "Authorize" فوق
- اكتب: `Bearer [token اللي نسخته]`
- اضغط Authorize

**ج) جرب الـ APIs:**
```
GET /api/dashboard/stats  → لازم يرجع إحصائيات
GET /api/orders          → لازم يرجع 3 orders
GET /api/customers       → لازم يرجع 2 customers
GET /api/orders/1        → تفاصيل الطلب
```

---

## 🎨 الخطوة 2: اختبار الـ Frontend

### 1. في Terminal جديد:
```bash
cd recruitment-erp-frontend
npm run dev
```

✅ **المفروض يفتح على:** `http://localhost:5173`

### 2. اختبر الصفحات:

**Login:**
- Email: `admin@syralamal.com`
- Password: `admin123`

✅ لازم يدخلك على Dashboard

**Dashboard:**
- لازم تشوف 4 Cards بالإحصائيات
- لازم تشوف Charts للتوزيع

**Orders List:**
- اضغط "الطلبات" من الـ Navbar
- لازم تشوف 3 طلبات

**Order Details:**
- اضغط "التفاصيل" على أي طلب
- جرب تغير الحالة
- لازم تشوف سجل التغييرات

**Customers:**
- اضغط "العملاء"
- جرب البحث
- افتح تفاصيل عميل

**Create Order:**
- اضغط "إضافة طلب جديد"
- املأ البيانات
- احفظ

---

## 🧪 الخطوة 3: اختبار الصلاحيات

### 1. سجل دخول بـ Sales User:
```
Email: ahmad@syralamal.com
Password: ahmad123
```

✅ **المفروض:**
- يشوف طلباته فقط (Order 1001)
- مايقدرش يشوف طلبات غيره

### 2. سجل دخول بـ Operations:
```
Email: shahd@syralamal.com
Password: shahd123
```

✅ **المفروض:**
- يشوف الطلبات من Processing وما بعدها فقط

---

## ✅ Checklist النهائي:

- [ ] Backend شغال على https://localhost:5001
- [ ] Swagger يفتح ويشتغل
- [ ] Login API يرجع Token
- [ ] Dashboard API يرجع بيانات
- [ ] Orders API يرجع 3 orders
- [ ] Frontend شغال على http://localhost:5173
- [ ] Login Page تشتغل
- [ ] Dashboard يعرض الإحصائيات
- [ ] Orders List يعرض الطلبات
- [ ] Authorization شغال (Sales يشوف طلباته فقط)
- [ ] Create Order يشتغل
- [ ] Update Status يشتغل
- [ ] Customers List يشتغل
- [ ] Search يشتغل

---

## 🐛 المشاكل الشائعة:

### مشكلة: Backend مش شغال
**الحل:**
```bash
cd RecruitmentERP.Api
~/.dotnet/dotnet build
~/.dotnet/dotnet run
```

### مشكلة: Database Error
**الحل:**
- النظام بيعمل auto-create للـ Database
- لو في مشكلة، امسح Database واعمل run تاني

### مشكلة: CORS Error في Frontend
**الحل:**
- تأكد إن Backend شغال
- تأكد إن `.env` فيه الـ URL الصح

### مشكلة: npm modules missing
**الحل:**
```bash
cd recruitment-erp-frontend
npm install
npm run dev
```
