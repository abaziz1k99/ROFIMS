USE [ROFIMS];
GO

-- Add RoutingNumber to BankBranch (where it now lives)
IF COL_LENGTH('dbo.BankBranch', 'RoutingNumber') IS NULL
    ALTER TABLE [dbo].[BankBranch] ADD [RoutingNumber] NVARCHAR(255) NULL;
GO

-- Remove RoutingNumber from Bank (now mapped on BankBranch)
IF COL_LENGTH('dbo.Bank', 'RoutingNumber') IS NOT NULL
    ALTER TABLE [dbo].[Bank] DROP COLUMN [RoutingNumber];
GO

-- Remove BranchName from Bank (branches now live in BankBranch: BranchNameEN/BN)
IF COL_LENGTH('dbo.Bank', 'BranchName') IS NOT NULL
    ALTER TABLE [dbo].[Bank] DROP COLUMN [BranchName];
GO
