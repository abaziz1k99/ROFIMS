-- Pure SQL regression cases; no application records are written.
SET NOCOUNT ON;
DECLARE @approved datetimeoffset = '2026-08-31T12:00:01+00:00';
DECLARE @cases table (Label varchar(80), ServiceFrom date, CreatedDate datetimeoffset, Expected bit);
INSERT INTO @cases VALUES
    ('Earlier service entered after approval', '2026-01-15', '2026-09-07T05:22:11+00:00', 1),
    ('Later service entered before approval', '2026-09-05', '2026-08-01T00:00:00+00:00', 0),
    ('Later service entered after approval', '2026-09-05', '2026-09-07T00:00:00+00:00', 0),
    ('Unknown start entered before approval', NULL, '2026-08-01T00:00:00+00:00', 1),
    ('Unknown start entered after approval', NULL, '2026-09-07T00:00:00+00:00', 0),
    ('Approval day service', '2026-08-31', '2026-09-07T00:00:00+00:00', 1);
IF EXISTS (
    SELECT 1 FROM @cases
    WHERE CASE WHEN ServiceFrom <= CONVERT(date, SWITCHOFFSET(@approved, '+06:00'))
        OR (ServiceFrom IS NULL AND CreatedDate <= @approved) THEN 1 ELSE 0 END <> Expected
)
    THROW 51000, 'Inter-posting history cutoff regression failed.', 1;
PRINT 'Passed all 6 inter-posting history cutoff cases.';
GO
