#!/bin/bash

# Automated GitHub Deploy Script with Authentication
# For SyrAlamal ERP System

set -e  # Exit on error

echo "🚀 SyrAlamal ERP - Automated GitHub Deploy"
echo "==========================================="
echo ""

# Load credentials
if [ -f .env.github ]; then
    source .env.github
    echo "✅ Credentials loaded"
else
    echo "❌ Error: .env.github not found!"
    exit 1
fi

# Check if git is initialized
if [ ! -d .git ]; then
    echo "📦 Initializing Git repository..."
    git init
    git branch -M main
    echo "✅ Git initialized"
else
    echo "✅ Git already initialized"
fi

# Configure git user (if not configured)
if [ -z "$(git config user.name)" ]; then
    echo "⚙️  Configuring git user..."
    git config user.name "Mahmoud Talaat"
    git config user.email "mahmoud@tal3at.dev"
fi

# Add all files
echo ""
echo "📝 Adding files to git..."
git add .

# Check if there are changes to commit
if git diff --staged --quiet; then
    echo "⚠️  No changes to commit"
else
    # Commit
    COMMIT_MSG="feat: Complete ERP Recruitment System

- Backend: Clean Architecture + DDD with .NET 8
- Frontend: React + TypeScript with professional UI
- Features: Authentication, Customers, Orders, Dashboard
- Tests: 9 unit tests (100% passing)
- Documentation: Complete README and TEST-GUIDE"
    
    echo ""
    echo "💾 Committing changes..."
    git commit -m "$COMMIT_MSG"
    echo "✅ Committed"
fi

# Check if remote exists
if git remote | grep -q "origin"; then
    echo "🔗 Remote 'origin' already exists"
else
    echo ""
    echo "🔗 Adding GitHub remote..."
    git remote add origin "https://${GITHUB_TOKEN}@github.com/${GITHUB_USERNAME}/${REPO_NAME}.git"
    echo "✅ Remote added"
fi

# Push to GitHub
echo ""
echo "⬆️  Pushing to GitHub..."
git push -u origin main --force

echo ""
echo "✅ SUCCESS! Your code is now on GitHub"
echo "🔗 https://github.com/${GITHUB_USERNAME}/${REPO_NAME}"
echo ""
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo "📋 Next Steps:"
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo ""
echo "1. ✅ Code is on GitHub - DONE"
echo ""
echo "2. 🚀 Deploy Live Demo:"
echo "   • Backend: Railway.app"
echo "   • Frontend: Vercel.com"
echo "   • See GITHUB-SETUP.md for instructions"
echo ""
echo "3. 📝 Update README.md with demo URLs"
echo ""
echo "4. ✅ Test everything before interview"
echo ""
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
