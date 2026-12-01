-- Add MemberTypeId column if not exists
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('PostingOrderNumberConfig') AND name = 'MemberTypeId')
BEGIN
    ALTER TABLE [dbo].[PostingOrderNumberConfig]
    ADD [MemberTypeId] [int] NOT NULL DEFAULT (0);
END
GO

-- Drop old unique constraint on PostingType alone
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'UQ_PostingOrderNumberConfig_Type' AND object_id = OBJECT_ID('PostingOrderNumberConfig'))
BEGIN
    ALTER TABLE [dbo].[PostingOrderNumberConfig] DROP CONSTRAINT [UQ_PostingOrderNumberConfig_Type];
END
GO

-- New unique constraint on (PostingType, MemberTypeId)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'UQ_PostingOrderNumberConfig_Type_Member' AND object_id = OBJECT_ID('PostingOrderNumberConfig'))
BEGIN
    ALTER TABLE [dbo].[PostingOrderNumberConfig]
    ADD CONSTRAINT [UQ_PostingOrderNumberConfig_Type_Member] UNIQUE ([PostingType], [MemberTypeId]);
END
GO
