-- View: Dynamic Report Long-Stay / Stay-After-Reliever
-- Per-employee view backing BOTH the "Stay over (N) Years" and "Stay After
-- Reliever Joined" reports' dynamic column pickers. Built on top of
-- vw_DynamicReportEmployeeBase (every employee/service/personal column for
-- free) joined 1:1 to vw_ReportLongStayNominalRoll for the reliever /
-- posted-out columns that view already resolves (latest PermanentPosting-
-- MORecord + the reliever-EmployeeInfo cascade).
--
-- The two reports differ only in their filter, applied in the repository:
--   • Long-Stay              → JoiningDate ≤ today − N (years|months).
--   • Stay-After-Reliever    → RelieverEmployeeIdInEmployeeInfo IS NOT NULL.
-- "Duration of Stay" is computed client-side from JoiningDate, so it is NOT a
-- column here (avoids SQL/C# date-math drift).
--
-- Cardinality: ONE ROW PER EMPLOYEE — both base views are per-employee and the
-- join key is EmployeeID, so no row multiplication.
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportLongStay] AS
SELECT
    b.*,
    -- Non-duplicate columns from the long-stay report view. (PresentUnit,
    -- MotherUnit, JoiningDate, Rank, Name, ServiceId already live on b.)
    ls.[PostedOutUnit]                  AS PostedOutUnit,
    ls.[PostedOutUnitBN]                AS PostedOutUnitBN,
    ls.[PostedOutUnitId]                AS PostedOutUnitId,
    ls.[IsTransferWithoutReliever]      AS IsTransferWithoutReliever,
    ls.[OrderFormat]                    AS OrderFormat,
    ls.[RelieverPostingStatus]          AS RelieverPostingStatus,
    ls.[PostedOutRecordId]              AS PostedOutRecordId,
    ls.[PostingOrderDate]               AS PostingOrderDate,
    ls.[PossibleReleaseDate]            AS PossibleReleaseDate,
    ls.[RelieverServiceId]              AS RelieverServiceId,
    ls.[RelieverJoiningDate]            AS RelieverJoiningDate,
    ls.[RelieverEmployeeIdInEmployeeInfo] AS RelieverEmployeeIdInEmployeeInfo,
    ls.[RelieverName]                   AS RelieverName,
    ls.[RelieverNameBN]                 AS RelieverNameBN,
    ls.[RelieverRank]                   AS RelieverRank,
    ls.[RelieverRankBN]                 AS RelieverRankBN,
    ls.[RelieverCorps]                  AS RelieverCorps,
    ls.[RelieverCorpsBN]                AS RelieverCorpsBN,
    ls.[RelieverTrade]                  AS RelieverTrade,
    ls.[RelieverTradeBN]                AS RelieverTradeBN,
    ls.[PossibleJoiningDate]            AS PossibleJoiningDate,
    ls.[JoineeEntryAdded]               AS JoineeEntryAdded,
    ls.[CurrentUnitFrom]                AS CurrentUnitFrom
FROM [dbo].[vw_DynamicReportEmployeeBase] b
INNER JOIN [dbo].[vw_ReportLongStayNominalRoll] ls
    ON ls.[EmployeeID] = b.[EmployeeID];
GO
