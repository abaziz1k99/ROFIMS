-- Apply to the identity database BEFORE deploying/restarting the API.
-- NULL means unrestricted; existing accounts keep their current access.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF COL_LENGTH(N'dbo.AspNetUsers', N'IpAddress') IS NULL
BEGIN
    ALTER TABLE [dbo].[AspNetUsers] ADD [IpAddress] NVARCHAR(15) NULL;
END
GO
