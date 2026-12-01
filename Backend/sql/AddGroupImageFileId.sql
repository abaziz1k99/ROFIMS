-- Adds GroupImageFileId to ChatGroup so admins can set a group avatar.
-- Nullable long pointing to FileInformation.FileID (the same store used for direct/group message attachments
-- and employee profile photos). Run once against the target database.

IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE Name = N'GroupImageFileId'
      AND Object_ID = Object_ID(N'dbo.ChatGroup')
)
BEGIN
    ALTER TABLE dbo.ChatGroup
        ADD GroupImageFileId BIGINT NULL;
END;
GO
