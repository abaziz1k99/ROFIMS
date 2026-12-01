-- ============================================================================
-- Add EmployeeInfo.PhoneticKey for Dynamic Search fuzzy name matching.
--
-- Bengali names romanized to English have many spellings of the same name
-- (Aziz/Ajij, Karim/Kareem, Khan/Kan, Mohammad/Mohamed, Nur/Noor). The
-- application maintains PhoneticKey at write time using a normalizer in C#;
-- this script:
--   1. Adds the column if missing.
--   2. Installs dbo.fn_NamePhoneticKey which mirrors the C# logic so the
--      DB can backfill (and so the column can be regenerated for any rows
--      written via raw SQL).
--   3. Backfills every existing row.
--   4. Creates a supporting index for prefix matching.
--
-- Safe to run multiple times.
-- ============================================================================

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE Name = N'PhoneticKey' AND Object_ID = Object_ID(N'dbo.EmployeeInfo')
)
BEGIN
    ALTER TABLE dbo.EmployeeInfo
        ADD PhoneticKey VARCHAR(120) NULL;
END
GO

-- ---------------------------------------------------------------------------
-- Phonetic-key UDF (mirrors NamePhoneticNormalizer.Normalize in C#).
-- Lowercase → strip non-letters → digraphs (kh,gh,sh,ph,ch,th,ck,wh,qu) →
-- single-letter equivalences (z→j, v→w, y→i) → all vowels to 'a' →
-- collapse adjacent duplicate letters.
-- ---------------------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_NamePhoneticKey(@input NVARCHAR(200))
RETURNS VARCHAR(120)
AS
BEGIN
    IF @input IS NULL OR LEN(LTRIM(RTRIM(@input))) = 0 RETURN '';

    -- Space-pad so whole-token replacements (Md/Mohd → Mohammad) are anchored
    -- by surrounding spaces. T-SQL has no regex word boundary, so this is the
    -- portable equivalent of \bmd\b in the C# normalizer.
    DECLARE @s VARCHAR(220) = ' ' + LOWER(LTRIM(RTRIM(@input))) + ' ';

    -- Normalize punctuation that commonly trails the honorific (Md. → Md ).
    SET @s = REPLACE(@s, '.', ' ');
    SET @s = REPLACE(@s, '  ', ' ');
    SET @s = REPLACE(@s, '  ', ' ');

    -- Whole-token aliases for the Mohammad honorific cluster.
    SET @s = REPLACE(@s, ' md ',        ' mohammad ');
    SET @s = REPLACE(@s, ' mohd ',      ' mohammad ');
    SET @s = REPLACE(@s, ' mohammed ',  ' mohammad ');
    SET @s = REPLACE(@s, ' muhammad ',  ' mohammad ');
    SET @s = REPLACE(@s, ' muhammed ',  ' mohammad ');
    SET @s = REPLACE(@s, ' mohamed ',   ' mohammad ');

    -- Strip everything except a-z (also drops the padding spaces).
    DECLARE @clean VARCHAR(220) = '';
    DECLARE @i INT = 1;
    DECLARE @len INT = LEN(@s);
    DECLARE @c CHAR(1);
    WHILE @i <= @len
    BEGIN
        SET @c = SUBSTRING(@s, @i, 1);
        IF @c >= 'a' AND @c <= 'z' SET @clean = @clean + @c;
        SET @i = @i + 1;
    END
    SET @s = @clean;
    IF LEN(@s) = 0 RETURN '';

    -- Aspirated digraphs. `ch` BEFORE `sh` so "chh" collapses naturally.
    SET @s = REPLACE(@s, 'kh', 'k');
    SET @s = REPLACE(@s, 'gh', 'g');
    SET @s = REPLACE(@s, 'ch', 's');
    SET @s = REPLACE(@s, 'sh', 's');
    SET @s = REPLACE(@s, 'ph', 'f');
    SET @s = REPLACE(@s, 'th', 't');
    SET @s = REPLACE(@s, 'dh', 'd');
    SET @s = REPLACE(@s, 'bh', 'b');
    SET @s = REPLACE(@s, 'jh', 'j');
    SET @s = REPLACE(@s, 'ck', 'k');
    SET @s = REPLACE(@s, 'wh', 'w');
    SET @s = REPLACE(@s, 'qu', 'k');

    -- Single-letter equivalences.
    -- p→f: Bengali has no native /f/, so f/p/ph all map together
    -- (Araf/Arap, Faruk/Paruk, Padma/Fadma).
    SET @s = REPLACE(@s, 'z', 'j');
    SET @s = REPLACE(@s, 'v', 'w');
    SET @s = REPLACE(@s, 'y', 'i');
    SET @s = REPLACE(@s, 'q', 'k');
    SET @s = REPLACE(@s, 'c', 'k');
    SET @s = REPLACE(@s, 'x', 'k');
    SET @s = REPLACE(@s, 'p', 'f');

    -- All vowels collapse to 'a'.
    SET @s = REPLACE(@s, 'e', 'a');
    SET @s = REPLACE(@s, 'i', 'a');
    SET @s = REPLACE(@s, 'o', 'a');
    SET @s = REPLACE(@s, 'u', 'a');

    -- Collapse adjacent duplicate letters.
    DECLARE @result VARCHAR(120) = '';
    DECLARE @prev CHAR(1) = '';
    DECLARE @ch CHAR(1);
    SET @i = 1;
    SET @len = LEN(@s);
    WHILE @i <= @len
    BEGIN
        SET @ch = SUBSTRING(@s, @i, 1);
        IF @ch <> @prev SET @result = @result + @ch;
        SET @prev = @ch;
        SET @i = @i + 1;
    END

    -- Drop trailing 'h' (Shah/Sha, Allah/Alla).
    IF LEN(@result) > 1 AND RIGHT(@result, 1) = 'h'
        SET @result = LEFT(@result, LEN(@result) - 1);

    RETURN @result;
END
GO

-- Backfill every row (also re-stamps existing keys so rows written via raw
-- SQL stay in sync with the C# normalizer).
UPDATE dbo.EmployeeInfo
SET PhoneticKey = dbo.fn_NamePhoneticKey(FullNameEN)
WHERE FullNameEN IS NOT NULL;
GO

-- Supporting index: helps prefix matches (LIKE 'foo%'). Full-substring
-- Contains (LIKE '%foo%') can't use it but the column is short enough
-- that table scans are cheap.
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_EmployeeInfo_PhoneticKey'
      AND object_id = OBJECT_ID(N'dbo.EmployeeInfo')
)
BEGIN
    CREATE INDEX IX_EmployeeInfo_PhoneticKey ON dbo.EmployeeInfo(PhoneticKey);
END
GO

PRINT '✓ EmployeeInfo.PhoneticKey ready (column + fn_NamePhoneticKey + backfill + index)';
GO
