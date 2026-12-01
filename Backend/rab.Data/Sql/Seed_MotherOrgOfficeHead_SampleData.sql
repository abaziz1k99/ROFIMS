-- ============================================================================
-- Sample data for Mother Organization Office Head.
-- Creates 3 office-head setups under ONE mother org, with OVERLAPPING units so
-- the same unit belongs to 2-3 setups:
--     Head 1 -> { U1, U2 }
--     Head 2 -> { U1, U3 }
--     Head 3 -> { U1, U2, U3 }   => U1 in all 3, U2 in setups 1&3, U3 in 2&3.
-- (Onulipi text is NOT stored here — it is generated on the fly in the posting
--  office order from the units actually involved.)
-- Dynamically resolves a mother org + 3 of its units (no hardcoded ids).
-- Safe to re-run: each head is inserted only if that (MotherOrg, name) is absent.
-- Run AFTER MotherOrgOfficeHead.sql (tables must exist).
-- ============================================================================

BEGIN TRANSACTION;

-- Attribute rows to a real user (prefer an Admin), matching the app's CreatedBy.
DECLARE @CreatedBy NVARCHAR(100) = (
    SELECT TOP (1) u.UserName
    FROM dbo.AspNetUsers u
    LEFT JOIN dbo.AspNetUserRoles ur ON ur.UserId = u.Id
    LEFT JOIN dbo.AspNetRoles r ON r.Id = ur.RoleId
    ORDER BY CASE WHEN r.Name = N'Admin' THEN 0 ELSE 1 END, u.UserName
);
IF @CreatedBy IS NULL SET @CreatedBy = N'system';

DECLARE @Now DATETIMEOFFSET(7) = SYSDATETIMEOFFSET();

-- Pick the mother org (ParentOrg IS NULL) that has the most active units.
DECLARE @MotherOrgId INT;
SELECT TOP (1) @MotherOrgId = m.OrgId
FROM dbo.MotherOrg m
WHERE m.ParentOrg IS NULL AND m.Status = 1
ORDER BY (SELECT COUNT(*) FROM dbo.MotherOrg c WHERE c.ParentOrg = m.OrgId AND c.Status = 1) DESC, m.OrgId;

-- Grab 3 of its active units.
DECLARE @U1 INT, @U2 INT, @U3 INT;
;WITH units AS (
    SELECT OrgId, ROW_NUMBER() OVER (ORDER BY ISNULL(SortOrder, 2147483647), OrgId) AS rn
    FROM dbo.MotherOrg
    WHERE ParentOrg = @MotherOrgId AND Status = 1
)
SELECT @U1 = MAX(CASE WHEN rn = 1 THEN OrgId END),
       @U2 = MAX(CASE WHEN rn = 2 THEN OrgId END),
       @U3 = MAX(CASE WHEN rn = 3 THEN OrgId END)
FROM units;

IF @MotherOrgId IS NULL OR @U1 IS NULL OR @U2 IS NULL OR @U3 IS NULL
BEGIN
    PRINT 'Skipped: no mother org with at least 3 active units was found. Add units first, then re-run.';
END
ELSE
BEGIN
    DECLARE @id INT;

    -- ── Head 1: units U1, U2 ─────────────────────────────────────────────────
    IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrgOfficeHead
                   WHERE MotherOrgId = @MotherOrgId AND HeadNameEN = 'Army Head')
    BEGIN
        INSERT INTO dbo.MotherOrgOfficeHead
            (MotherOrgId, HeadNameEN, HeadNameBN, Status, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
        VALUES (@MotherOrgId, 'Army Head', N'সেনা প্রধান', 1, @CreatedBy, @Now, @CreatedBy, @Now);
        SET @id = CAST(SCOPE_IDENTITY() AS INT);
        INSERT INTO dbo.MotherOrgOfficeHeadUnit (OrgHeadId, UnitOrgId) VALUES (@id, @U1), (@id, @U2);
    END

    -- ── Head 2: units U1, U3 ─────────────────────────────────────────────────
    IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrgOfficeHead
                   WHERE MotherOrgId = @MotherOrgId AND HeadNameEN = 'Additional Army Head')
    BEGIN
        INSERT INTO dbo.MotherOrgOfficeHead
            (MotherOrgId, HeadNameEN, HeadNameBN, Status, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
        VALUES (@MotherOrgId, 'Additional Army Head', N'অতিরিক্ত সেনা প্রধান', 1, @CreatedBy, @Now, @CreatedBy, @Now);
        SET @id = CAST(SCOPE_IDENTITY() AS INT);
        INSERT INTO dbo.MotherOrgOfficeHeadUnit (OrgHeadId, UnitOrgId) VALUES (@id, @U1), (@id, @U3);
    END

    -- ── Head 3: units U1, U2, U3 ─────────────────────────────────────────────
    IF NOT EXISTS (SELECT 1 FROM dbo.MotherOrgOfficeHead
                   WHERE MotherOrgId = @MotherOrgId AND HeadNameEN = 'Deputy Army Head')
    BEGIN
        INSERT INTO dbo.MotherOrgOfficeHead
            (MotherOrgId, HeadNameEN, HeadNameBN, Status, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
        VALUES (@MotherOrgId, 'Deputy Army Head', N'উপ সেনা প্রধান', 1, @CreatedBy, @Now, @CreatedBy, @Now);
        SET @id = CAST(SCOPE_IDENTITY() AS INT);
        INSERT INTO dbo.MotherOrgOfficeHeadUnit (OrgHeadId, UnitOrgId) VALUES (@id, @U1), (@id, @U2), (@id, @U3);
    END
END

COMMIT;

-- ── Verify: heads with assigned units ────────────────────────────────────────
SELECT h.OrgHeadId,
       mo.OrgNameEN AS MotherOrg,
       h.HeadNameEN,
       h.HeadNameBN,
       STRING_AGG(u.OrgNameEN, ', ') AS Units,
       h.Status
FROM dbo.MotherOrgOfficeHead h
JOIN dbo.MotherOrg mo               ON mo.OrgId = h.MotherOrgId
JOIN dbo.MotherOrgOfficeHeadUnit hu ON hu.OrgHeadId = h.OrgHeadId
JOIN dbo.MotherOrg u                ON u.OrgId = hu.UnitOrgId
GROUP BY h.OrgHeadId, mo.OrgNameEN, h.HeadNameEN, h.HeadNameBN, h.Status
ORDER BY h.OrgHeadId;
