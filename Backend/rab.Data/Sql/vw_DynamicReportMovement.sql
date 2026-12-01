-- View: Dynamic Report Movement (Members on Movement)
-- Per-member view backing the "Members on Movement" report. Explodes
-- MovementInfo's JSON EmployeeIds array (one row per member) for every
-- movement (Status = 1), joined to vw_DynamicReportEmployeeBase for every
-- employee/service column for free, and resolves:
--   • Movement Type  = MovementInfo.MovementType  (1 Permanent | 2 Temporary),
--   • Order Type     = MovementInfo.MoveOrderType  (1 CC | 2 MO | 3 Art.47 Handover | 4 Art.47 Takeover),
--   • Reason         = MovementInfo.MovementReasonId via CommonCode (CodeType 'MovementReason'),
--   • Current Unit   = MovementInfo.CurrentUnitId   via CommonCode (RABUNIT), else serving unit,
--   • Destined Unit  = MovementInfo.DestinedRABUnitId via CommonCode (RABUNIT),
--                      else MovementInfo.DestinedMotherUnitId via MotherOrg.
-- Date columns (DateOfRelease / DateOfReduce / Takeover / Handover / Return)
-- plus the IsReturned flag are exposed for display + filtering. The
-- on-movement (IsReturned) default + the DateOfRelease window filter are
-- applied in the repo (RunMovementAsync).
--
-- Cardinality: ONE ROW PER (movement × member). A member with several
-- movements appears once per movement; RowKey keeps them distinct.
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportMovement] AS
SELECT
    b.*,

    -- Stable composite key (EmployeeID alone is not unique across movements).
    CONCAT(m.[MovementId], N'-', b.[EmployeeID]) AS RowKey,
    m.[MovementId]                      AS MovementId,

    m.[MovementType]                    AS MovementTypeId,
    CASE m.[MovementType]
         WHEN 1 THEN N'Permanent'
         WHEN 2 THEN N'Temporary'
         END                            AS MovementType,
    CASE m.[MovementType]
         WHEN 1 THEN N'স্থায়ী'
         WHEN 2 THEN N'অস্থায়ী'
         END                            AS MovementTypeBN,

    m.[MoveOrderType]                   AS MoveOrderTypeId,
    CASE m.[MoveOrderType]
         WHEN 1 THEN N'CC'
         WHEN 2 THEN N'MO'
         WHEN 3 THEN N'Article 47 (Handover)'
         WHEN 4 THEN N'Article 47 (Takeover)'
         END                            AS MoveOrderType,
    CASE m.[MoveOrderType]
         WHEN 1 THEN N'সিসি'
         WHEN 2 THEN N'এমও'
         WHEN 3 THEN N'৪৭ ধারা (হস্তান্তর)'
         WHEN 4 THEN N'৪৭ ধারা (গ্রহণ)'
         END                            AS MoveOrderTypeBN,

    m.[MovementReasonId]                AS MovementReasonId,
    cc_rsn.[CodeValueEN]                AS MovementReason,
    cc_rsn.[CodeValueBN]                AS MovementReasonBN,

    -- Present/current unit — unit being left (movement CurrentUnitId), else serving unit.
    COALESCE(cc_cur.[CodeValueEN], b.[RABUnit])   AS CurrentUnit,
    COALESCE(cc_cur.[CodeValueBN], b.[RABUnitBN]) AS CurrentUnitBN,

    -- Destined unit — RAB unit being joined, else destined mother unit.
    m.[DestinedRABUnitId]               AS DestinedRABUnitId,
    COALESCE(cc_dest.[CodeValueEN], mo_dest.[OrgNameEN]) AS DestinedUnit,
    COALESCE(cc_dest.[CodeValueBN], mo_dest.[OrgNameBN]) AS DestinedUnitBN,

    m.[DateOfRelease]                   AS DateOfRelease,
    m.[DateOfReduce]                    AS DateOfReduce,
    m.[TakeoverDate]                    AS TakeoverDate,
    m.[HandoverDate]                    AS HandoverDate,

    m.[IsReturned]                      AS IsReturned,
    m.[ReturnDate]                      AS ReturnDate,

    m.[Remarks]                         AS MovementRemarks
FROM [dbo].[MovementInfo] m
-- Members come from the normalized junction table (one indexed row per
-- movement x member) instead of exploding the JSON EmployeeIds array. The
-- PK (MovementId, EmployeeId) lets the optimizer seek per movement, and the
-- EmployeeID join into the base view stays sargable.
INNER JOIN [dbo].[MovementEmployee] me
    ON me.[MovementId] = m.[MovementId]
INNER JOIN [dbo].[vw_DynamicReportEmployeeBase] b
    ON b.[EmployeeID] = me.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_rsn
    ON cc_rsn.[CodeId]   = m.[MovementReasonId]
   AND cc_rsn.[CodeType] = N'MovementReason'
LEFT JOIN [dbo].[CommonCode] cc_cur
    ON cc_cur.[CodeId]   = m.[CurrentUnitId]
   AND cc_cur.[CodeType] = N'RABUNIT'
LEFT JOIN [dbo].[CommonCode] cc_dest
    ON cc_dest.[CodeId]   = m.[DestinedRABUnitId]
   AND cc_dest.[CodeType] = N'RABUNIT'
LEFT JOIN [dbo].[MotherOrg] mo_dest
    ON mo_dest.[OrgId]    = m.[DestinedMotherUnitId]
WHERE m.[Status] = 1;
GO
