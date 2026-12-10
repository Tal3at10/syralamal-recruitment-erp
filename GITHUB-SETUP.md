# GitHub Setup & Deployment Guide

## 📦 رفع المشروع على GitHub

### الخطوة 1: إنشاء Repository جديد

1. اذهب إلى [GitHub](https://github.com)
2. اضغط على "New Repository"
3. اسم الـ Repository: `syralamal-recruitment-erp`
4. اجعله Public أو Private (حسب رغبتك)
5. **لا** تضيف README أو .gitignore (عندنا بالفعل)
6. اضغط "Create Repository"

### الخطوة 2: رفع الكود

افتح Terminal في مجلد المشروع:

```bash
cd "/run/media/mahmoudtalaat/ MESSI/Projects/SyrAlamal-Interview-Prep/Technical-Tests"

# إنشاء Git Repository
git init

# إضافة جميع الملفات
git add .

# أول Commit
git commit -m "Initial commit: ERP Recruitment System with Clean Architecture + DDD"

# ربط مع GitHub (استبدل USERNAME باسمك)
git remote add origin https://github.com/USERNAME/syralamal-recruitment-erp.git

# رفع الكود
git branch -M main
git push -u origin main
```

---

## 🚀 Live Demo Deployment

### Option A: Backend على Railway + Frontend على Vercel (موصى به)

#### 1. Backend على Railway.app

**الخطوات:**

1. اذهب إلى [Railway.app](https://railway.app) وسجل دخول بـ GitHub
2. اضغط "New Project" → "Deploy from GitHub repo"
3. اختر `syralamal-recruitment-erp`
4. Railway سيكتشف .NET تلقائياً
5. أضف Environment Variables:
   ```
   ASPNETCORE_ENVIRONMENT=Production
   ConnectionStrings__DefaultConnection=<سيتم توليدها تلقائياً>
   JwtSettings__Secret=YourProductionSecretKeyHere123!@#$
   JwtSettings__Issuer=SyrAlamalERP
   JwtSettings__Audience=SyrAlamalERPUsers
   JwtSettings__ExpiryInMinutes=1440
   ```

6. أضف PostgreSQL Database:
   - في نفس المشروع، اضغط "+ New"
   - اختر "Database" → "Add PostgreSQL"
   - Railway سيربطها تلقائياً

7. انتظر Deploy وسجل الـ URL (مثال: `https://your-app.up.railway.app`)

**ملاحظة مهمة:** Railway يستخدم PostgreSQL، تحتاج تعديل بسيط:

```bash
# أضف PostgreSQL package
cd RecruitmentERP.Infrastructure
~/.dotnet/dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```

عدل في `Program.cs`:
```csharp
// استبدل
services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

// بـ
services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
```

#### 2. Frontend على Vercel

**الخطوات:**

1. اذهب إلى [Vercel.com](https://vercel.com) وسجل دخول بـ GitHub
2. اضغط "Add New Project"
3. اختر `syralamal-recruitment-erp`
4. ضبط Settings:
   - Framework Preset: **Vite**
   - Root Directory: `recruitment-erp-frontend`
   - Build Command: `npm run build`
   - Output Directory: `dist`

5. أضف Environment Variable:
   ```
   VITE_API_URL=https://your-railway-backend-url.up.railway.app
   ```

6. اضغط "Deploy"
7. انتظر Deploy وسجل الـ URL (مثال: `https://syralamal-erp.vercel.app`)

---

### Option B: الكل على Azure (Professional)

#### 1. Backend + Database على Azure

**المتطلبات:**
- حساب Azure (free tier متاح)
- Azure CLI installed

**الخطوات:**

```bash
# تسجيل دخول
az login

# إنشاء Resource Group
az group create --name SyrAlamalERP --location "East US"

# إنشاء SQL Database
az sql server create --name syralamal-erp-server --resource-group SyrAlamalERP \
  --location "East US" --admin-user sqladmin --admin-password YourPassword123!

az sql db create --resource-group SyrAlamalERP --server syralamal-erp-server \
  --name RecruitmentDB --service-objective Basic

# إنشاء App Service
az appservice plan create --name SyrAlamalPlan --resource-group SyrAlamalERP \
  --sku FREE --is-linux

az webapp create --resource-group SyrAlamalERP --plan SyrAlamalPlan \
  --name syralamal-erp-api --runtime "DOTNET|8.0"

# Deploy
cd RecruitmentERP.Api
~/.dotnet/dotnet publish -c Release
cd bin/Release/net8.0/publish
zip -r deploy.zip .
az webapp deployment source config-zip --resource-group SyrAlamalERP \
  --name syralamal-erp-api --src deploy.zip
```

#### 2. Frontend على Azure Static Web Apps

```bash
# إنشاء Static Web App
az staticwebapp create --name syralamal-erp-frontend \
  --resource-group SyrAlamalERP --location "East US" \
  --source https://github.com/USERNAME/syralamal-recruitment-erp \
  --branch main --app-location "recruitment-erp-frontend" \
  --output-location "dist"
```

---

### Option C: سريع للتجربة - Render.com (Free)

#### Backend + Database

1. اذهب إلى [Render.com](https://render.com)
2. "New +" → "Web Service"
3. اربط GitHub واختر الـ repo
4. Settings:
   - Environment: **Docker** أو **.NET**
   - Build Command: `dotnet publish -c Release -o out`
   - Start Command: `dotnet out/RecruitmentERP.Api.dll`
5. أضف PostgreSQL من Render Dashboard
6. Deploy

#### Frontend

1. "New +" → "Static Site"
2. اختر نفس الـ repo
3. Settings:
   - Root Directory: `recruitment-erp-frontend`
   - Build Command: `npm run build`
   - Publish Directory: `dist`
4. Environment Variable: `VITE_API_URL`
5. Deploy

---

## 📋 Checklist قبل المقابلة

- [ ] الكود مرفوع على GitHub
- [ ] README.md محدث برابط الـ Live Demo
- [ ] Backend Demo يعمل (اختبر `/health` endpoint)
- [ ] Frontend Demo يعمل (اختبر Login)
- [ ] Test Users جاهزين (admin@syralamal.com / admin123)
- [ ] سجل الـ URLs في ملف للرجوع إليها:
  - GitHub Repo: _______________
  - Backend API: _______________
  - Frontend Demo: _______________
  - Swagger Docs: _______________/swagger

---

## 🎯 نصائح للمقابلة

1. **افتح الـ Demo قبل المقابلة بـ 5 دقائق** للتأكد أنه يعمل
2. **جهز شرح سريع للـ Architecture** (Clean + DDD)
3. **اشرح قرارات التصميم**:
   - لماذا Entity Framework Core؟
   - لماذا JWT Authentication؟
   - لماذا Factory Methods في Domain؟
4. **جهز إجابات للأسئلة المتوقعة**:
   - كيف تتعامل مع الـ Validation؟
   - كيف تضمن الـ Authorization؟
   - كيف تتعامل مع الـ Concurrency؟

---

## 🆘 مشاكل محتملة وحلولها

### مشكلة: Backend لا يتصل بـ Database

**الحل:**
- تأكد من Connection String صحيح
- تأكد من Firewall يسمح بالاتصالات
- شغل Migrations: `dotnet ef database update`

### مشكلة: CORS Errors في Frontend

**الحل:**
عدل `Program.cs` في Backend:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy
            .WithOrigins("https://your-vercel-url.vercel.app")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials());
});
```

### مشكلة: Environment Variables لا تعمل

**الحل:**
- تأكد من إعادة Deploy بعد إضافة Variables
- في Frontend، تأكد أن المتغيرات تبدأ بـ `VITE_`
- في Backend، تأكد من `ASPNETCORE_ENVIRONMENT=Production`

---

## 📞 جاهز للمقابلة؟

بعد ما تخلص الـ Deployment، ارجع لي وقولي:
- ✅ GitHub URL
- ✅ Backend API URL
- ✅ Frontend Demo URL

وأنا هراجع معاك كل حاجة قبل المقابلة! 🚀
