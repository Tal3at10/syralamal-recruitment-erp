# ✅ Deployment Checklist - قبل المقابلة

## 🎯 الهدف
تجهيز Assignment 1 (ERP System) للعرض في المقابلة غداً الساعة 4 عصراً

---

## 📋 Checklist

### 1. اختبار محلي (Local Testing)
- [ ] Backend يعمل على `https://localhost:5001`
- [ ] Frontend يعمل على `http://localhost:5173`
- [ ] تسجيل دخول بـ Admin يعمل (admin@syralamal.com / admin123)
- [ ] Dashboard يعرض الإحصائيات صحيح
- [ ] Orders List يعرض الطلبات
- [ ] Customers List يعرض العملاء
- [ ] إنشاء Order جديد يعمل
- [ ] إنشاء Customer جديد يعمل
- [ ] Authorization يعمل (Sales لا يمكنه حذف)

**كيف تختبر؟** شوف `TEST-GUIDE.md`

---

### 2. رفع على GitHub
- [ ] Repository جديد تم إنشاؤه على GitHub
- [ ] الكود تم رفعه بنجاح
- [ ] `.gitignore` موجود (لا ترفع bin, obj, node_modules)
- [ ] README.md محدث

**كيف ترفع؟** شغل:
```bash
./QUICK-DEPLOY.sh
```
أو شوف `GITHUB-SETUP.md`

---

### 3. Live Demo Deployment

#### خيار سريع (موصى به): Railway + Vercel

**Backend (Railway):**
- [ ] حساب Railway تم إنشاؤه
- [ ] Project تم إنشاؤه من GitHub
- [ ] PostgreSQL Database تم إضافتها
- [ ] Environment Variables تم ضبطها
- [ ] Deploy نجح
- [ ] Backend URL تم حفظه: `________________`
- [ ] `/health` endpoint يعمل
- [ ] Swagger docs تعمل: `________________/swagger`

**Frontend (Vercel):**
- [ ] حساب Vercel تم إنشاؤه
- [ ] Project تم إنشاؤه من GitHub
- [ ] `VITE_API_URL` تم ضبطه
- [ ] Deploy نجح
- [ ] Frontend URL تم حفظه: `________________`
- [ ] الموقع يفتح ويعرض Login

**اختبار النهائي للـ Demo:**
- [ ] تسجيل دخول من Live Demo يعمل
- [ ] Dashboard يعرض بيانات من Live Backend
- [ ] لا توجد CORS errors في Console

---

### 4. التوثيق (Documentation)

- [ ] README.md في Backend محدث برابط الـ Demo
- [ ] README.md في Frontend محدث برابط الـ Demo
- [ ] TEST-GUIDE.md موجود
- [ ] أسماء المستخدمين والباسورد موثقة
- [ ] Architecture Diagram (اختياري لكن مفيد)

---

### 5. تجهيز العرض للمقابلة

**قبل المقابلة بـ 1 ساعة:**
- [ ] افتح Live Demo وتأكد أنه يعمل
- [ ] افتح GitHub Repo في Tab
- [ ] افتح Swagger Docs في Tab
- [ ] جهز نقاط الحديث:
  - [ ] Clean Architecture + DDD
  - [ ] Entity Framework Core + SQL Server (أو PostgreSQL)
  - [ ] JWT Authentication
  - [ ] Authorization (Role-Based)
  - [ ] React + TypeScript
  - [ ] 9 Unit Tests
  - [ ] Seed Data للتجربة السريعة

**URLs للمقابلة:**
```
GitHub Repository: ____________________________
Backend API (Live): ____________________________
Swagger Docs: ____________________________
Frontend Demo (Live): ____________________________

Test Users:
- Admin: admin@syralamal.com / admin123
- Sales: ahmad@syralamal.com / ahmad123
- Operations: shahd@syralamal.com / shahd123
```

---

## 🚨 مشاكل محتملة وحلول سريعة

### مشكلة: Backend على Railway لا يعمل
**الحل:**
1. تحقق من Logs في Railway Dashboard
2. تأكد من `ASPNETCORE_ENVIRONMENT=Production`
3. تأكد من Connection String للـ PostgreSQL
4. شغل Migrations من Railway CLI

### مشكلة: Frontend لا يتصل بـ Backend
**الحل:**
1. تحقق من `VITE_API_URL` في Vercel
2. تحقق من CORS في Backend `Program.cs`
3. افتح Browser Console وشوف الـ Errors

### مشكلة: Database فارغة بعد Deploy
**الحل:**
```bash
# من Railway Console
dotnet ef database update
```
أو شغل Backend مرة واحدة، الـ Seed Data سيتم إضافته تلقائياً

---

## 📞 جاهز؟

عند الانتهاء من كل الـ Checklist، املأ هذا:

```
✅ Assignment 1 Status: READY FOR INTERVIEW

GitHub: _________________________________
Live Demo: _________________________________
Backend API: _________________________________

Tested: ✅
Deployed: ✅
Documented: ✅

Ready for interview on: [DATE] at 4:00 PM
```

---

## ⏭️ بعد الانتهاء

إذا كان عندك وقت:
- [ ] ابدأ Assignment 2 (WhatsApp Business API Platform)
- [ ] حضر إجابات للأسئلة التقنية المتوقعة
- [ ] راجع Clean Architecture & DDD concepts

---

**ملاحظة:** احتفظ بهذا الملف مفتوح أثناء التجهيز وقم بتحديث الـ checkboxes ✅

Good luck! 🚀
