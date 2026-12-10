-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'RecruitmentERP')
BEGIN
    CREATE DATABASE RecruitmentERP;
END
GO

USE RecruitmentERP;
GO

-- Note: Run the application with 'dotnet ef database update' or use EnsureCreated() in code
-- This script is just a placeholder. The actual schema will be created by Entity Framework migrations.
