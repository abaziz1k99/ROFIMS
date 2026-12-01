-- Enforces unique e-mail and phone number on AspNetUsers (/identity/user-create).
--   * Disabling a user can clear both to NULL, so the unique indexes are filtered on NOT NULL:
--     any number of disabled users may have no e-mail / phone.
--   * Enabling a user requires a unique e-mail + phone (checked in IdentityService.ValidateContactAsync;
--     these indexes are the backstop against races).
--   * PhoneNumber becomes NVARCHAR(20) (was NVARCHAR(MAX), which can't be indexed).
--
-- Apply once, BEFORE restarting the API. Idempotent.
-- The script STOPS (no changes to indexes) if duplicates exist. Run the two SELECTs in step 2,
-- fix the listed users by hand (edit / disable+clear), then run the script again.

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;   -- required: AspNetUsers has filtered indexes; sqlcmd defaults this OFF
GO

-- 1. Tidy phone numbers the same way the API stores them (no spaces, dashes or brackets; blank -> NULL).
UPDATE [dbo].[AspNetUsers]
SET [PhoneNumber] = NULLIF(REPLACE(REPLACE(REPLACE(REPLACE(LTRIM(RTRIM([PhoneNumber])), N' ', N''), N'-', N''), N'(', N''), N')', N''), N'')
WHERE [PhoneNumber] IS NOT NULL;

UPDATE [dbo].[AspNetUsers] SET [Email] = NULL, [NormalizedEmail] = NULL
WHERE LTRIM(RTRIM(ISNULL([Email], N''))) = N'' AND [Email] IS NOT NULL;
GO

-- 2. Abort when duplicates (or over-long phone numbers) exist.
DECLARE @dupEmails INT = (SELECT COUNT(*) FROM (
    SELECT [NormalizedEmail] FROM [dbo].[AspNetUsers]
    WHERE [NormalizedEmail] IS NOT NULL GROUP BY [NormalizedEmail] HAVING COUNT(*) > 1) d);
DECLARE @dupPhones INT = (SELECT COUNT(*) FROM (
    SELECT [PhoneNumber] FROM [dbo].[AspNetUsers]
    WHERE [PhoneNumber] IS NOT NULL GROUP BY [PhoneNumber] HAVING COUNT(*) > 1) d);
DECLARE @longPhones INT = (SELECT COUNT(*) FROM [dbo].[AspNetUsers] WHERE LEN([PhoneNumber]) > 20);

IF @dupEmails > 0 OR @dupPhones > 0 OR @longPhones > 0
BEGIN
    SELECT N'Duplicate e-mail' AS Problem, u.[Id], u.[UserName], u.[Email], u.[PhoneNumber]
    FROM [dbo].[AspNetUsers] u
    WHERE u.[NormalizedEmail] IN (SELECT [NormalizedEmail] FROM [dbo].[AspNetUsers]
                                  WHERE [NormalizedEmail] IS NOT NULL GROUP BY [NormalizedEmail] HAVING COUNT(*) > 1)
    UNION ALL
    SELECT N'Duplicate phone', u.[Id], u.[UserName], u.[Email], u.[PhoneNumber]
    FROM [dbo].[AspNetUsers] u
    WHERE u.[PhoneNumber] IN (SELECT [PhoneNumber] FROM [dbo].[AspNetUsers]
                              WHERE [PhoneNumber] IS NOT NULL GROUP BY [PhoneNumber] HAVING COUNT(*) > 1)
    UNION ALL
    SELECT N'Phone longer than 20', u.[Id], u.[UserName], u.[Email], u.[PhoneNumber]
    FROM [dbo].[AspNetUsers] u WHERE LEN(u.[PhoneNumber]) > 20
    ORDER BY 1, 5, 4;

    RAISERROR(N'Fix the users listed above, then run this script again.', 16, 1);
    SET NOEXEC ON;   -- skip the remaining batches
END
GO

-- 3. PhoneNumber NVARCHAR(MAX) -> NVARCHAR(20) so it can be indexed.
IF EXISTS (SELECT 1 FROM sys.columns
           WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUsers]') AND name = N'PhoneNumber' AND max_length = -1)
    ALTER TABLE [dbo].[AspNetUsers] ALTER COLUMN [PhoneNumber] NVARCHAR(20) NULL;
GO

-- 4. Filtered unique indexes (NULLs allowed any number of times).
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUsers]') AND name = N'UX_AspNetUsers_NormalizedEmail')
    CREATE UNIQUE NONCLUSTERED INDEX [UX_AspNetUsers_NormalizedEmail]
        ON [dbo].[AspNetUsers] ([NormalizedEmail]) WHERE [NormalizedEmail] IS NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUsers]') AND name = N'UX_AspNetUsers_PhoneNumber')
    CREATE UNIQUE NONCLUSTERED INDEX [UX_AspNetUsers_PhoneNumber]
        ON [dbo].[AspNetUsers] ([PhoneNumber]) WHERE [PhoneNumber] IS NOT NULL;
GO

SET NOEXEC OFF;
GO
