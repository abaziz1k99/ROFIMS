-- View: Dynamic Report Unit Duration Nominal Roll
-- Per-stint view backing the "Unit Durations" report's dynamic column picker.
-- One row per PreviousRABServiceInfo stint, joined to vw_DynamicReportEmployee-
-- Base for the full employee/service/personal field set. The stint's own RAB
-- Unit + service window are exposed for the report's required-unit + overlap
-- filters (applied in the repository).
--
-- Cardinality: ONE ROW PER (employee × posting stint). The INNER JOIN to the
-- per-employee base view multiplies base rows by each employee's stint count —
-- which is exactly the intended per-stint roster.
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportUnitDuration] AS
SELECT
    p.[PreviousRABServiceID]    AS PreviousRABServiceID,
    b.*,
    p.[RABUnitCodeId]           AS StintUnitId,
    cu.[CodeValueEN]            AS StintUnit,
    cu.[CodeValueBN]            AS StintUnitBN,
    p.[ServiceFrom]             AS StintServiceFrom,
    p.[ServiceTo]               AS StintServiceTo,
    p.[IsCurrentlyActive]       AS StintIsActive,
    -- Reliever / posted-out columns resolved per-employee by the long-stay view.
    ls.[RelieverServiceId]      AS RelieverServiceId,
    ls.[RelieverJoiningDate]    AS RelieverJoiningDate,
    ls.[RelieverName]           AS RelieverName,
    ls.[RelieverNameBN]         AS RelieverNameBN,
    ls.[RelieverRank]           AS RelieverRank,
    ls.[RelieverRankBN]         AS RelieverRankBN,
    ls.[RelieverCorps]          AS RelieverCorps,
    ls.[RelieverCorpsBN]        AS RelieverCorpsBN,
    ls.[RelieverTrade]          AS RelieverTrade,
    ls.[RelieverTradeBN]        AS RelieverTradeBN,
    ls.[PossibleJoiningDate]    AS PossibleJoiningDate
FROM [dbo].[PreviousRABServiceInfo] p
INNER JOIN [dbo].[vw_DynamicReportEmployeeBase] b
    ON b.[EmployeeID] = p.[EmployeeID]
LEFT JOIN [dbo].[CommonCode] cu
    ON cu.[CodeId] = p.[RABUnitCodeId]
   AND (cu.[CodeType] = N'RABUNIT' OR cu.[CodeType] = N'RabUnit')
LEFT JOIN [dbo].[vw_ReportLongStayNominalRoll] ls
    ON ls.[EmployeeID] = p.[EmployeeID];
GO
