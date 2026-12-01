-- ============================================================================
-- Sample data for Corps Office Setup (dbo.CorpsOffice + dbo.CorpsOfficeAssignedCorps).
--
-- Inserts 3 Corps Offices under one Mother Organization, with OVERLAPPING corps
-- so the same corps appears in 2-3 offices:
--     Alpha   -> { C1, C2 }
--     Bravo   -> { C2, C3 }
--     Charlie -> { C1, C2, C3 }
--   => C2 is shared by all 3, C1 by Alpha+Charlie, C3 by Bravo+Charlie.
--
-- Real OrgId / CorpsCodeId are resolved from existing data (CommonCode CodeType='Corps'),
-- so nothing is hard-coded. Corps are taken from the chosen org to stay consistent
-- with the frontend Mother-Org -> Corps cascade.
-- Safe to re-run: each office is skipped if its name already exists.
-- ============================================================================

BEGIN TRANSACTION;

-- ── Who to attribute the rows to (mirrors how the app stores CreatedBy) ──────
DECLARE @CreatedBy NVARCHAR(100) = (
    SELECT TOP (1) u.UserName
    FROM dbo.AspNetUsers u
    LEFT JOIN dbo.AspNetUserRoles ur ON ur.UserId = u.Id
    LEFT JOIN dbo.AspNetRoles r ON r.Id = ur.RoleId
    ORDER BY CASE WHEN r.Name = N'Admin' THEN 0 ELSE 1 END, u.UserName
);
IF @CreatedBy IS NULL SET @CreatedBy = N'system';

DECLARE @Now DATETIMEOFFSET(7) = SYSDATETIMEOFFSET();

-- ── Pick a Mother Org that has the most Corps (>= 2 so sharing is meaningful) ─
DECLARE @OrgId INT;
SELECT TOP (1) @OrgId = OrgId
FROM dbo.CommonCode
WHERE CodeType = N'Corps' AND ISNULL(Status, 0) = 1 AND OrgId IS NOT NULL
GROUP BY OrgId
HAVING COUNT(DISTINCT CodeId) >= 2
ORDER BY COUNT(DISTINCT CodeId) DESC, OrgId;

-- Fallback: any active Mother Org.
IF @OrgId IS NULL
    SELECT TOP (1) @OrgId = OrgId FROM dbo.MotherOrg WHERE ISNULL(Status, 0) = 1 ORDER BY OrgId;

IF @OrgId IS NULL
BEGIN
    RAISERROR('No Mother Organization found - seed a MotherOrg first.', 16, 1);
    ROLLBACK TRANSACTION; RETURN;
END

-- ── Pick up to 3 Corps codes (from that org if it has any, else any active Corps) ─
DECLARE @c1 INT, @c2 INT, @c3 INT;
;WITH corps AS (
    SELECT c.CodeId,
           ROW_NUMBER() OVER (ORDER BY ISNULL(c.SortOrder, 2147483647), c.CodeId) AS rn
    FROM dbo.CommonCode c
    WHERE c.CodeType = N'Corps' AND ISNULL(c.Status, 0) = 1
      AND ( c.OrgId = @OrgId
            OR NOT EXISTS (SELECT 1 FROM dbo.CommonCode x
                           WHERE x.CodeType = N'Corps' AND ISNULL(x.Status, 0) = 1 AND x.OrgId = @OrgId) )
)
SELECT @c1 = MAX(CASE WHEN rn = 1 THEN CodeId END),
       @c2 = MAX(CASE WHEN rn = 2 THEN CodeId END),
       @c3 = MAX(CASE WHEN rn = 3 THEN CodeId END)
FROM corps;

IF @c1 IS NULL OR @c2 IS NULL
BEGIN
    RAISERROR('Need at least 2 active Corps (CommonCode CodeType=''Corps'') to seed shared assignments.', 16, 1);
    ROLLBACK TRANSACTION; RETURN;
END
-- If only 2 corps exist, reuse C2 as C3 (assignment insert de-dupes below).
IF @c3 IS NULL SET @c3 = @c2;

DECLARE @id INT;

-- ── Office 1: Alpha -> { C1, C2 } ────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM dbo.CorpsOffice WHERE OfficeNameEN = N'Corps Office - Alpha')
BEGIN
    INSERT INTO dbo.CorpsOffice (OrgId, [Authorization], OfficeNameEN, OfficeNameBN, Status,
                                 CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    VALUES (@OrgId, 120, N'Corps Office - Alpha', N'কোর অফিস - আলফা', 1,
            @CreatedBy, @Now, @CreatedBy, @Now);
    SET @id = CAST(SCOPE_IDENTITY() AS INT);

    INSERT INTO dbo.CorpsOfficeAssignedCorps (CorpsOfficeId, CorpsCodeId)
    SELECT @id, v.CorpsCodeId FROM (VALUES (@c1), (@c2)) v(CorpsCodeId) GROUP BY v.CorpsCodeId;
END

-- ── Office 2: Bravo -> { C2, C3 } ────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM dbo.CorpsOffice WHERE OfficeNameEN = N'Corps Office - Bravo')
BEGIN
    INSERT INTO dbo.CorpsOffice (OrgId, [Authorization], OfficeNameEN, OfficeNameBN, Status,
                                 CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    VALUES (@OrgId, 85, N'Corps Office - Bravo', N'কোর অফিস - ব্রাভো', 1,
            @CreatedBy, @Now, @CreatedBy, @Now);
    SET @id = CAST(SCOPE_IDENTITY() AS INT);

    INSERT INTO dbo.CorpsOfficeAssignedCorps (CorpsOfficeId, CorpsCodeId)
    SELECT @id, v.CorpsCodeId FROM (VALUES (@c2), (@c3)) v(CorpsCodeId) GROUP BY v.CorpsCodeId;
END

-- ── Office 3: Charlie -> { C1, C2, C3 } ──────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM dbo.CorpsOffice WHERE OfficeNameEN = N'Corps Office - Charlie')
BEGIN
    INSERT INTO dbo.CorpsOffice (OrgId, [Authorization], OfficeNameEN, OfficeNameBN, Status,
                                 CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
    VALUES (@OrgId, 150, N'Corps Office - Charlie', N'কোর অফিস - চার্লি', 1,
            @CreatedBy, @Now, @CreatedBy, @Now);
    SET @id = CAST(SCOPE_IDENTITY() AS INT);

    INSERT INTO dbo.CorpsOfficeAssignedCorps (CorpsOfficeId, CorpsCodeId)
    SELECT @id, v.CorpsCodeId FROM (VALUES (@c1), (@c2), (@c3)) v(CorpsCodeId) GROUP BY v.CorpsCodeId;
END

COMMIT;

-- ── Verify: offices with their assigned corps (names) ────────────────────────
-- Uses FOR XML PATH aggregation (works on all SQL Server versions / compat levels,
-- unlike STRING_AGG which needs a recent version + compatibility level >= 110).
SELECT o.CorpsOfficeId, mo.OrgNameEN AS MotherOrg, o.OfficeNameEN, o.OfficeNameBN,
       o.[Authorization], o.Status,
       STUFF((
           SELECT N', ' + cc.CodeValueEN
           FROM dbo.CorpsOfficeAssignedCorps a
           JOIN dbo.CommonCode cc ON cc.CodeId = a.CorpsCodeId
           WHERE a.CorpsOfficeId = o.CorpsOfficeId
           ORDER BY cc.CodeValueEN
           FOR XML PATH(''), TYPE
       ).value('.', 'NVARCHAR(MAX)'), 1, 2, N'') AS AssignedCorps
FROM dbo.CorpsOffice o
JOIN dbo.MotherOrg mo ON mo.OrgId = o.OrgId
WHERE o.OfficeNameEN IN (N'Corps Office - Alpha', N'Corps Office - Bravo', N'Corps Office - Charlie')
ORDER BY o.OfficeNameEN;

-- ── Verify: how many offices each corps is shared across ─────────────────────
SELECT cc.CodeValueEN AS Corps, COUNT(DISTINCT a.CorpsOfficeId) AS SharedAcrossOffices
FROM dbo.CorpsOfficeAssignedCorps a
JOIN dbo.CommonCode cc ON cc.CodeId = a.CorpsCodeId
JOIN dbo.CorpsOffice o ON o.CorpsOfficeId = a.CorpsOfficeId
WHERE o.OfficeNameEN IN (N'Corps Office - Alpha', N'Corps Office - Bravo', N'Corps Office - Charlie')
GROUP BY cc.CodeValueEN
ORDER BY SharedAcrossOffices DESC, Corps;
