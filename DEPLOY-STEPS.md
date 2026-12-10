# 🚀 خطوات رفع Assignment 1 على الإنترنت

## الخطوات (10 دقائق فقط!)

---

## 1️⃣ رفع Backend على Railway (5 دقائق)

### أ) سجل دخول:
1. اذهب إلى: **https://railway.app**
2. اضغط **Login** → اختر **Login with GitHub**
3. وافق على الصلاحيات

### ب) أنشئ Project:
1. اضغط **New Project**
2. اختر **Deploy from GitHub repo**
3. اختر: **syralamal-recruitment-erp**

### ج) أضف Database:
1. في نفس الـ Project، اضغط **+ New**
2. اختر **Database** → **Add PostgreSQL**
3. انتظر دقيقة (سيتم إنشاء database تلقائياً)

### د) ضبط Environment Variables:
1. اضغط على الـ service (syralamal-recruitment-erp)
2. اذهب لـ **Variables** tab
3. أضف المتغيرات التالية:

```
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://0.0.0.0:8080
JwtSettings__Secret=SyrAlamal2024SecureKeyForProductionUseOnly!@#$%^&*()
JwtSettings__Issuer=SyrAlamalERP
JwtSettings__Audience=SyrAlamalERPUsers
JwtSettings__ExpiryInMinutes=1440
```

### هـ) Deploy:
1. Railway سيبدأ Deploy تلقائياً
2. انتظر 2-3 دقائق
3. اضغط على **Settings** → **Generate Domain**
4. **احفظ الـ URL** (مثال: `syralamal-erp.up.railway.app`)

---

## 2️⃣ رفع Frontend على Vercel (5 دقائق)

### أ) سجل دخول:
1. اذهب إلى: **https://vercel.com**
2. اضغط **Sign Up** → اختر **Continue with GitHub**

### ب) Import Project:
1. اضغط **Add New** → **Project**
2. اختر **syralamal-recruitment-erp**
3. في **Configure Project**:
   - **Root Directory**: اضغط **Edit** → اختر `recruitment-erp-frontend`
   - **Framework Preset**: Vite
   - **Build Command**: `npm run build`
   - **Output Directory**: `dist`

### ج) أضف Environment Variable:
1. في **Environment Variables**:
   ```
   VITE_API_URL=https://your-railway-url.up.railway.app/api
   ```
   (استبدل `your-railway-url` بالـ URL من Railway)

### د) Deploy:
1. اضغط **Deploy**
2. انتظر دقيقة
3. سيظهر لك: **https://syralamal-erp.vercel.app**

---

## 3️⃣ اختبر الـ Live Demo! 🎉

1. افتح: `https://syralamal-erp.vercel.app`
2. سجل دخول:
   ```
   Email: admin@syralamal.com
   Password: admin123
   ```
3. جرب الـ Dashboard، Orders، Customers!

---

## 🐛 لو حصلت مشكلة:

### Backend مش شغال:
- افتح Railway → Deployments → شوف الـ Logs
- تأكد من الـ DATABASE_URL متصل
- جرب Redeploy

### Frontend مش شغال:
- تأكد من الـ VITE_API_URL صحيح
- تأكد إنه بيبدأ بـ `https://` مش `http://`
- جرب Redeploy

### CORS Error:
- Backend محتاج يضيف Frontend URL في CORS
- أنا هعملده لو لقيته

---

## 📝 بعد ما يخلص:

**ابعتلي الـ 2 URLs:**
- Backend: _________________
- Frontend: _________________

**عشان:**
1. أختبرهم معاك
2. أضيفهم في الـ README
3. Push التحديثات على GitHub

---

**يلا ابدأ! 💪**

في أي مشكلة، قولي وأنا هساعدك فوراً!
