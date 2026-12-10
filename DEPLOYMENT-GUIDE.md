# Deployment Guide - SyrAlamal Recruitment ERP

## Quick Deploy (5 minutes)

### Option 1: Render.com (Recommended - Easiest)

1. **Go to [Render.com](https://render.com)** and sign up/login
2. **Connect GitHub**: Link your GitHub account (Tal3at10/syralamal-recruitment-erp)
3. **Deploy with Blueprint**:
   - Click "New" → "Blueprint"
   - Select the repository: `Tal3at10/syralamal-recruitment-erp`
   - Branch: `main`
   - Render will automatically detect `render.yaml` and deploy both database and API
4. **Wait 5-10 minutes** for deployment to complete
5. **Get URLs**:
   - Backend API: `https://recruitment-erp-api.onrender.com`
   - Swagger: `https://recruitment-erp-api.onrender.com/swagger`
   - Health: `https://recruitment-erp-api.onrender.com/health`

### Option 2: Railway.app

1. **Go to [Railway.app](https://railway.app)** and sign up/login
2. **New Project** → "Deploy from GitHub repo"
3. **Select**: `Tal3at10/syralamal-recruitment-erp`
4. **Add PostgreSQL**:
   - Click "+ New" → "Database" → "PostgreSQL"
   - Copy the connection string
5. **Configure Service**:
   - Root Directory: `/`
   - Add environment variables:
     ```
     ConnectionStrings__DefaultConnection=<PostgreSQL connection string>
     Jwt__Secret=YourSuperSecretKeyForJWT2024RecruitmentERP!@#$
     Jwt__Issuer=RecruitmentERP.Api
     Jwt__ExpireMinutes=480
     ```
6. **Deploy** and get the URL (e.g., `https://recruitment-erp-api.up.railway.app`)

---

## Frontend Deployment (Vercel - 2 minutes)

1. **Go to [Vercel.com](https://vercel.com)** and sign up/login
2. **New Project** → Import Git Repository
3. **Select**: `Tal3at10/syralamal-recruitment-erp`
4. **Configure**:
   - Framework Preset: **Vite**
   - Root Directory: `recruitment-erp-frontend`
   - Build Command: `npm run build`
   - Output Directory: `dist`
5. **Environment Variables**:
   ```
   VITE_API_URL=https://recruitment-erp-api.onrender.com/api
   ```
   (Replace with your actual backend URL)
6. **Deploy**
7. **Get URL**: `https://recruitment-erp-frontend.vercel.app`

---

## Alternative: Netlify for Frontend

1. **Go to [Netlify.com](https://netlify.com)** and sign up/login
2. **New site from Git** → GitHub
3. **Select**: `Tal3at10/syralamal-recruitment-erp`
4. **Build settings**:
   - Base directory: `recruitment-erp-frontend`
   - Build command: `npm run build`
   - Publish directory: `recruitment-erp-frontend/dist`
5. **Environment Variables**:
   ```
   VITE_API_URL=https://recruitment-erp-api.onrender.com/api
   ```
6. **Deploy**

---

## Testing the Deployment

### 1. Backend Health Check
```bash
curl https://your-backend-url.onrender.com/health
```

Expected response:
```json
{
  "status": "healthy",
  "timestamp": "2024-12-10T..."
}
```

### 2. Swagger Documentation
Open in browser: `https://your-backend-url.onrender.com/swagger`

### 3. Test Login
```bash
curl -X POST https://your-backend-url.onrender.com/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@syralamal.com","password":"admin123"}'
```

### 4. Frontend
Open: `https://your-frontend-url.vercel.app`
- Try logging in with: `admin@syralamal.com` / `admin123`

---

## Troubleshooting

### Backend not starting
- Check logs in Render/Railway dashboard
- Verify database connection string is correct
- Ensure environment variables are set

### Frontend can't connect to backend
- Check CORS is enabled (already configured in Program.cs)
- Verify `VITE_API_URL` is correct in Vercel/Netlify
- Redeploy frontend after changing environment variable

### Database connection errors
- Render: Wait for database to fully provision (can take 2-3 minutes)
- Railway: Ensure connection string format is correct

---

## Expected URLs Format

After deployment, you should have:

✅ **Backend API**: `https://recruitment-erp-api.onrender.com`  
✅ **Swagger Docs**: `https://recruitment-erp-api.onrender.com/swagger`  
✅ **Frontend**: `https://recruitment-erp-frontend.vercel.app`

---

## For Interview

You can confidently share:
1. **Live Demo URL**: `https://recruitment-erp-frontend.vercel.app`
2. **API Documentation**: `https://recruitment-erp-api.onrender.com/swagger`
3. **GitHub Repository**: `https://github.com/Tal3at10/syralamal-recruitment-erp`
4. **Test Credentials**: `admin@syralamal.com` / `admin123`

---

## Important Notes

- **Free tier limitations**: Render.com services sleep after 15 minutes of inactivity. First request may take 30-60 seconds.
- **Keep services awake**: Visit the URLs 30 minutes before interview
- **Database**: PostgreSQL free tier on Render (1GB storage, sufficient for demo)
