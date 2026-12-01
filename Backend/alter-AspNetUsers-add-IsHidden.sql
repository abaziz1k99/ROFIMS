-- Adds "hidden" flags to AspNetUsers for the /identity/user-create list.
--   IsHidden = 1 -> disabled user is kept out of the normal User List (shown under "Hidden users").
--   HiddenAt / HiddenBy = when and by whom (caller email).
-- Hidden users are always disabled; enabling a user clears all three columns.
--
-- Apply once, BEFORE restarting the API (ApplicationUser maps these columns).
-- Idempotent: skips if the column already exists.

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;   -- required: AspNetUsers has filtered indexes; sqlcmd defaults this OFF
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID(N'[dbo].[AspNetUsers]') AND name = N'IsHidden')
BEGIN
    ALTER TABLE [dbo].[AspNetUsers] ADD
        [IsHidden] BIT           NOT NULL CONSTRAINT DF_AspNetUsers_IsHidden DEFAULT 0,
        [HiddenAt] DATETIME2     NULL,
        [HiddenBy] NVARCHAR(256) NULL;
END
GO
