DECLARE @defName NVARCHAR(200)

-- Drop existing composite unique constraint
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'UQ_PostingOrderNumberConfig_Type_Member' AND object_id = OBJECT_ID('dbo.PostingOrderNumberConfig'))
    EXEC('ALTER TABLE [dbo].[PostingOrderNumberConfig] DROP CONSTRAINT [UQ_PostingOrderNumberConfig_Type_Member]')

-- Add MemberTypeIds column if not exists
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PostingOrderNumberConfig') AND name = 'MemberTypeIds')
    EXEC('ALTER TABLE [dbo].[PostingOrderNumberConfig] ADD [MemberTypeIds] [nvarchar](500) NOT NULL DEFAULT ('''')')

-- Migrate existing MemberTypeId values into MemberTypeIds
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PostingOrderNumberConfig') AND name = 'MemberTypeId')
    EXEC('UPDATE [dbo].[PostingOrderNumberConfig] SET [MemberTypeIds] = CAST([MemberTypeId] AS nvarchar(10)) WHERE [MemberTypeIds] = ''''')

-- Drop default constraint on MemberTypeId
SELECT @defName = dc.name
FROM sys.default_constraints dc
JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
WHERE c.object_id = OBJECT_ID('dbo.PostingOrderNumberConfig') AND c.name = 'MemberTypeId'

IF @defName IS NOT NULL
    EXEC('ALTER TABLE [dbo].[PostingOrderNumberConfig] DROP CONSTRAINT [' + @defName + ']')

-- Drop old MemberTypeId column
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PostingOrderNumberConfig') AND name = 'MemberTypeId')
    EXEC('ALTER TABLE [dbo].[PostingOrderNumberConfig] DROP COLUMN [MemberTypeId]')
