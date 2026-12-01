-- View: Dynamic Report Near-Home / Posted-Near-Home-District
-- Per-employee view backing the "Members Posted Near Home / Wife District"
-- report (report #10). Built on top of vw_DynamicReportEmployeeBase (every
-- employee/service/personal column for free, including the member's own
-- PermanentDistrictType = home district) and joined to:
--   • the wife's PERMANENT/home-address district (AddressInfo LocationType
--     'SpousePermanent' / 'WifePermanent') — the "Wife Home District", and
--   • the member's currently-serving RAB unit AOR district list
--     (RABUnitAOR.DistrictIds — comma-separated CommonCode District CodeIds).
--
-- A member is "posted near home" when their serving unit's AOR district list
-- contains EITHER their own home district OR their wife's present district.
-- The two match flags are exposed here; the OR filter is applied in the repo
-- (RunNearHomeAsync) so the report can stay flag-driven.
--
-- "Date of Joining in Bn/Wg" (CurrentUnitFrom) comes from the active
-- PreviousRABServiceInfo placement, mirroring vw_ServingMemberFilter.
--
-- Cardinality: ONE ROW PER EMPLOYEE — base view is per-employee, every join
-- below is keyed/aggregated to EmployeeID, so no row multiplication.
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportNearHome] AS
SELECT
    b.*,

    -- Own home (permanent) district — Bangla label (EN already on b as
    -- PermanentDistrictTypeName).
    cc_own.[CodeValueBN]                AS PermanentDistrictTypeNameBN,

    -- Spouse's PERMANENT/home-address district (the "Spouse Home District").
    addr_wife.[DistrictType]            AS SpousePermanentDistrictType,
    cc_wife.[CodeValueEN]               AS SpousePermanentDistrictTypeName,
    cc_wife.[CodeValueBN]               AS SpousePermanentDistrictTypeNameBN,

    -- Date of joining in the present Bn/Wg (active placement ServiceFrom).
    rab_curr.[ServiceFrom]              AS CurrentUnitFrom,

    -- Serving unit's AOR district CodeIds (comma-separated, aggregated across
    -- any active AOR rows for the unit).
    aor.[DistrictIds]                   AS AorDistrictIds,

    -- Match flags. A district CodeId matches when it is a comma-bounded member
    -- of the unit's AOR district CSV.
    CAST(CASE
        WHEN b.[PermanentDistrictType] IS NOT NULL
         AND aor.[DistrictIds] IS NOT NULL
         AND N',' + aor.[DistrictIds] + N',' LIKE N'%,' + CAST(b.[PermanentDistrictType] AS NVARCHAR(12)) + N',%'
        THEN 1 ELSE 0 END AS BIT)      AS OwnDistrictMatch,
    CAST(CASE
        WHEN addr_wife.[DistrictType] IS NOT NULL
         AND aor.[DistrictIds] IS NOT NULL
         AND N',' + aor.[DistrictIds] + N',' LIKE N'%,' + CAST(addr_wife.[DistrictType] AS NVARCHAR(12)) + N',%'
        THEN 1 ELSE 0 END AS BIT)      AS SpouseDistrictMatch
FROM [dbo].[vw_DynamicReportEmployeeBase] b
LEFT JOIN [dbo].[CommonCode] cc_own
    ON cc_own.[CodeId]   = b.[PermanentDistrictType]
   AND cc_own.[CodeType] = N'District'
OUTER APPLY (
    SELECT TOP 1 [ServiceFrom]
    FROM [dbo].[PreviousRABServiceInfo] pr
    WHERE pr.[EmployeeID] = b.[EmployeeID]
      AND pr.[IsCurrentlyActive] = 1
    ORDER BY pr.[PreviousRABServiceID] DESC
) rab_curr
OUTER APPLY (
    SELECT TOP 1 [DistrictType]
    FROM [dbo].[AddressInfo]
    WHERE [EmployeeID] = b.[EmployeeID]
      AND [LocationType] IN (N'SpousePermanent', N'WifePermanent')
      AND [Active] = 1
    ORDER BY [AddressId] DESC
) addr_wife
LEFT JOIN [dbo].[CommonCode] cc_wife
    ON cc_wife.[CodeId]   = addr_wife.[DistrictType]
   AND cc_wife.[CodeType] = N'District'
OUTER APPLY (
    SELECT STRING_AGG(a.[DistrictIds], N',') AS DistrictIds
    FROM [dbo].[RABUnitAOR] a
    WHERE a.[RABUnitId] = b.[RABUnitId]
      AND a.[Status] = 1
      AND a.[DistrictIds] IS NOT NULL
      AND a.[DistrictIds] <> N''
) aor;
GO
