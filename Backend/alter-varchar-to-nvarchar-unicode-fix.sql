-- Fix Unicode support: Convert VARCHAR to NVARCHAR for columns that may store Bangla text
-- Run this on the database to match the EF model changes

ALTER TABLE [dbo].[EmployeeInfo]  ALTER COLUMN [TradeMark]          NVARCHAR(50)  NULL;
ALTER TABLE [dbo].[PersonalInfo]  ALTER COLUMN [IdentificationMark] NVARCHAR(50)  NULL;
ALTER TABLE [dbo].[PersonalInfo]  ALTER COLUMN [Awards]             NVARCHAR(50)  NULL;
ALTER TABLE [dbo].[MotherOrg]     ALTER COLUMN [ContactName]        NVARCHAR(100) NULL;
