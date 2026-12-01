-- RAB ID Serial: Drop MaxId column (End To).
-- Run once. Removes the upper-bound range column; allocation now increments CurrentId without an upper cap.

IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[RABIdSerial]') AND name = N'MaxId'
)
BEGIN
    -- Drop any default constraint bound to MaxId (defensive — created implicitly in some envs)
    DECLARE @dfName sysname;
    SELECT @dfName = dc.name
    FROM sys.default_constraints dc
    INNER JOIN sys.columns c
        ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'[dbo].[RABIdSerial]')
      AND c.name = N'MaxId';

    IF @dfName IS NOT NULL
        EXEC('ALTER TABLE [dbo].[RABIdSerial] DROP CONSTRAINT [' + @dfName + ']');

    ALTER TABLE [dbo].[RABIdSerial] DROP COLUMN [MaxId];
END
GO
