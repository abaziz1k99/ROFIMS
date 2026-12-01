-- Function: fn_ToBanglaDigits
-- Converts the Latin digits 0-9 in a string to Bangla numerals ০-৯.
-- Used to render dates/numbers in Bangla (BN) report output. Non-digit
-- characters (separators, letters) are left untouched. NULL-safe.
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[fn_ToBanglaDigits](@s NVARCHAR(400))
RETURNS NVARCHAR(400)
AS
BEGIN
    IF @s IS NULL RETURN NULL;
    SET @s = REPLACE(@s, N'0', N'০');
    SET @s = REPLACE(@s, N'1', N'১');
    SET @s = REPLACE(@s, N'2', N'২');
    SET @s = REPLACE(@s, N'3', N'৩');
    SET @s = REPLACE(@s, N'4', N'৪');
    SET @s = REPLACE(@s, N'5', N'৫');
    SET @s = REPLACE(@s, N'6', N'৬');
    SET @s = REPLACE(@s, N'7', N'৭');
    SET @s = REPLACE(@s, N'8', N'৮');
    SET @s = REPLACE(@s, N'9', N'৯');
    RETURN @s;
END
GO
