-- ============================================================================
-- Diagnose why the Corps Office অনুলিপি lines do / don't appear on a posting order.
-- The frontend rule is: for each employee -> Member Type must match the office's,
-- THEN the employee's corps must be in that office's assigned corps.
--
-- Set @OrderId to the PostingOrderMasterId. (?id=obFBYVg decodes to 3094.)
-- ============================================================================
DECLARE @OrderId INT = 3094;

-- ── CHECK 1: does the view expose the new columns? (re-run the view if this errors) ──
SELECT TOP (1) CorpsId, MemberTypeId, MotherOrgId
FROM dbo.vw_NewPostingOrderWithEmployees
WHERE PostingOrderMasterId = @OrderId;

-- ── CHECK 2: per employee — their member type + corps, and the offices that MATCH ──
-- MatchingOffices NULL  => no office matched (member type mismatch OR corps not assigned).
SELECT
    v.FullNameEN,
    v.MemberTypeId                 AS EmpMemberTypeId,
    mt.CodeValueEN                 AS EmpMemberType,
    v.CorpsId                      AS EmpCorpsId,
    cc.CodeValueEN                 AS EmpCorps,
    v.MotherOrgId                  AS EmpMotherOrgId,
    STUFF((
        SELECT N', ' + o.OfficeNameEN
        FROM dbo.CorpsOffice o
        JOIN dbo.CorpsOfficeAssignedCorps a ON a.CorpsOfficeId = o.CorpsOfficeId
        WHERE o.MemberTypeId = v.MemberTypeId      -- member type FIRST
          AND a.CorpsCodeId  = v.CorpsId           -- then corps
        ORDER BY o.OfficeNameEN
        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, N'') AS MatchingOffices
FROM dbo.vw_NewPostingOrderWithEmployees v
LEFT JOIN dbo.CommonCode mt ON mt.CodeId = v.MemberTypeId
LEFT JOIN dbo.CommonCode cc ON cc.CodeId = v.CorpsId
WHERE v.PostingOrderMasterId = @OrderId
ORDER BY v.FullNameEN;

-- ── CHECK 3: every Corps Office — is its Member Type set? (seed rows are NULL!) ──
-- Any office with MemberTypeId = NULL can NEVER match — open it in
-- /basic-setup/corps-office and set the Member Type.
SELECT o.CorpsOfficeId, o.OfficeNameEN, o.OrgId,
       o.MemberTypeId, mt.CodeValueEN AS MemberType,
       STUFF((SELECT N', ' + cc.CodeValueEN
              FROM dbo.CorpsOfficeAssignedCorps a
              JOIN dbo.CommonCode cc ON cc.CodeId = a.CorpsCodeId
              WHERE a.CorpsOfficeId = o.CorpsOfficeId
              ORDER BY cc.CodeValueEN
              FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, N'') AS AssignedCorps
FROM dbo.CorpsOffice o
LEFT JOIN dbo.CommonCode mt ON mt.CodeId = o.MemberTypeId
ORDER BY o.OfficeNameEN;
