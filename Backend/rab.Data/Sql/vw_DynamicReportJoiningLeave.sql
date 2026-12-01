-- View: Dynamic Report Joining-Leave
-- Per-member view backing the "Members on Joining Leave" report (#15). Explodes
-- MovementInfo's JSON EmployeeIds array (one row per member) for movements
-- flagged IsJoiningLeave, joined to vw_DynamicReportEmployeeBase for every
-- employee/service column for free, and resolves:
--   • Present Bn/Wg  = MovementInfo.CurrentUnitId      (the unit being left),
--                      falling back to the member's serving RABUnit,
--   • Posted  Bn/Wg  = MovementInfo.DestinedRABUnitId  (the unit being joined),
-- both via CommonCode (CodeType 'RABUNIT'), plus the JoiningLeaveFrom /
-- JoiningLeaveTo dates. "Joining Date" on the report = JoiningLeaveTo (the date
-- the member joins the new unit after leave).
--
-- Cardinality: ONE ROW PER (movement × member). A member with several
-- joining-leave movements appears once per movement; RowKey keeps them distinct.
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportJoiningLeave] AS
SELECT
    b.*,

    -- Stable composite key (EmployeeID alone is not unique across movements).
    CONCAT(m.[MovementId], N'-', b.[EmployeeID]) AS RowKey,
    m.[MovementId]                      AS MovementId,

    -- Present Bn/Wg — unit being left (movement CurrentUnitId), else serving unit.
    COALESCE(cc_cur.[CodeValueEN], b.[RABUnit])   AS PresentBnWg,
    COALESCE(cc_cur.[CodeValueBN], b.[RABUnitBN]) AS PresentBnWgBN,

    -- Posted Bn/Wg — unit being joined.
    cc_dest.[CodeValueEN]               AS PostedBnWg,
    cc_dest.[CodeValueBN]               AS PostedBnWgBN,

    m.[JoiningLeaveFrom]                AS JoiningLeaveFrom,
    m.[JoiningLeaveTo]                  AS JoiningLeaveTo,
    -- Inclusive leave length in days (NULL when either bound is missing).
    CASE WHEN m.[JoiningLeaveFrom] IS NOT NULL AND m.[JoiningLeaveTo] IS NOT NULL
         THEN DATEDIFF(DAY, m.[JoiningLeaveFrom], m.[JoiningLeaveTo]) + 1
         END                            AS LeaveDurationDays,
    m.[Remarks]                         AS MovementRemarks
FROM [dbo].[MovementInfo] m
-- Members come from the normalized junction table (indexed) rather than the
-- JSON EmployeeIds array — keeps the join into the base view sargable.
INNER JOIN [dbo].[MovementEmployee] me
    ON me.[MovementId] = m.[MovementId]
INNER JOIN [dbo].[vw_DynamicReportEmployeeBase] b
    ON b.[EmployeeID] = me.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_cur
    ON cc_cur.[CodeId]   = m.[CurrentUnitId]
   AND cc_cur.[CodeType] = N'RABUNIT'
LEFT JOIN [dbo].[CommonCode] cc_dest
    ON cc_dest.[CodeId]   = m.[DestinedRABUnitId]
   AND cc_dest.[CodeType] = N'RABUNIT'
WHERE m.[IsJoiningLeave] = 1
  AND m.[Status] = 1;
GO
