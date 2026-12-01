-- View: Promotion Information by Employee
-- Exposes promotion records per employee: Ser, Previous Rank, Promoted Rank, Promoted Date, Auth, Remarks, etc.
-- Query by EmployeeID: SELECT * FROM vw_PromotionInfoByEmployee WHERE EmployeeID = @empId
-- Ranks are decoded from CommonCode (MotherOrgRank).

CREATE OR ALTER VIEW [dbo].[vw_PromotionInfoByEmployee] AS
SELECT
    p.[EmployeeID]                                AS EmployeeID,
    p.[PromotionID]                               AS Ser,
    p.[PreviousRank]                              AS PreviousRankId,
    cc_prev.[CodeValueEN]                         AS PreviousRank,
    cc_prev.[CodeValueBN]                         AS PreviousRankBN,
    p.[PromotedRank]                              AS PromotedRankId,
    cc_prom.[CodeValueEN]                         AS PromotedRank,
    cc_prom.[CodeValueBN]                         AS PromotedRankBN,
    p.[PromotedDate]                              AS PromotedDate,
    p.[Auth]                                      AS Auth,
    p.[Remarks]                                   AS Remarks,
    p.[ProbationaryPeriod]                        AS ProbationaryPeriod,
    p.[FromDate]                                  AS FromDate,
    p.[ToDate]                                    AS ToDate,
    p.[IsActive]                                  AS IsActive
FROM [dbo].[PromotionInfo] p
LEFT JOIN [dbo].[CommonCode] cc_prev
    ON cc_prev.[CodeId] = p.[PreviousRank]
   AND cc_prev.[CodeType] = N'MotherOrgRank'
LEFT JOIN [dbo].[CommonCode] cc_prom
    ON cc_prom.[CodeId] = p.[PromotedRank]
   AND cc_prom.[CodeType] = N'MotherOrgRank';

GO
