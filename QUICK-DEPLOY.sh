#!/bin/bash

# Quick Deploy Script for SyrAlamal ERP System
# This script helps you quickly push to GitHub

echo "🚀 SyrAlamal ERP - Quick GitHub Deploy"
echo "======================================"
echo ""

# Check if git is initialized
if [ ! -d .git ]; then
    echo "📦 Initializing Git repository..."
    git init
    echo "✅ Git initialized"
else
    echo "✅ Git already initialized"
fi

# Add .gitignore if not exists
if [ ! -f .gitignore ]; then
    echo "⚠️  Warning: .gitignore not found!"
else
    echo "✅ .gitignore found"
fi

# Ask for GitHub username
echo ""
read -p "Enter your GitHub username: " github_username

# Ask for repository name
echo ""
read -p "Enter repository name [syralamal-recruitment-erp]: " repo_name
repo_name=${repo_name:-syralamal-recruitment-erp}

# Add all files
echo ""
echo "📝 Adding files to git..."
git add .

# Commit
echo ""
read -p "Enter commit message [Initial commit: ERP System]: " commit_msg
commit_msg=${commit_msg:-"Initial commit: ERP Recruitment System with Clean Architecture + DDD"}
git commit -m "$commit_msg"

# Check if remote exists
if git remote | grep -q "origin"; then
    echo "⚠️  Remote 'origin' already exists. Removing..."
    git remote remove origin
fi

# Add remote
echo ""
echo "🔗 Adding GitHub remote..."
git remote add origin "https://github.com/$github_username/$repo_name.git"

# Push
echo ""
echo "⬆️  Pushing to GitHub..."
git branch -M main
git push -u origin main

echo ""
echo "✅ Done! Your code is now on GitHub"
echo "🔗 https://github.com/$github_username/$repo_name"
echo ""
echo "Next steps:"
echo "1. Test locally (see TEST-GUIDE.md)"
echo "2. Deploy live demo (see GITHUB-SETUP.md)"
echo "3. Update README.md with demo URLs"
echo ""
