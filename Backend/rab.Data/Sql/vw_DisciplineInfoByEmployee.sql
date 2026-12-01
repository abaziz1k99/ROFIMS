-- View: Discipline Information by Employee
-- Exposes discipline records per employee with display names from CommonCode.
-- Query by EmployeeID: SELECT * FROM vw_DisciplineInfoByEmployee WHERE EmployeeID = @empId

CREATE OR ALTER VIEW [dbo].[vw_DisciplineInfoByEmployee] AS
SELECT
    d.[EmployeeId]                                 AS EmployeeID,
    d.[DisciplineId]                               AS Ser,
    d.[OffenseDate]                                AS OffenseDate,
    d.[OffenseType]                                AS OffenseTypeId,
    cc_offense.[CodeValueEN]                       AS OffenseType,
    cc_offense.[CodeValueBN]                       AS OffenseTypeBN,
    d.[BriefStatementOfOffenceId]                  AS BriefStatementOfOffenceId,
    cc_brief.[CodeValueEN]                         AS BriefStatementOfOffence,
    cc_brief.[CodeValueBN]                         AS BriefStatementOfOffenceBN,
    d.[OffenseDetails]                             AS OffenseDetails,
    d.[PunishmentTypeRAB]                          AS PunishmentTypeRABId,
    cc_pun_rab.[CodeValueEN]                       AS PunishmentTypeRAB,
    cc_pun_rab.[CodeValueBN]                      AS PunishmentTypeRABBN,
    d.[PunishmentDate]                             AS PunishmentDate,
    d.[PunishmentTypeMotherOrg]                    AS PunishmentTypeMotherOrgId,
    cc_pun_mo.[CodeValueEN]                        AS PunishmentTypeMotherOrg,
    cc_pun_mo.[CodeValueBN]                       AS PunishmentTypeMotherOrgBN,
    d.[PunishmentDateMotherOrg]                    AS PunishmentDateMotherOrg,
    d.[Action]                                     AS Action,
    d.[Auth]                                       AS Auth,
    d.[Remarks]                                    AS Remarks
FROM [dbo].[DisciplineInfo] d
LEFT JOIN [dbo].[CommonCode] cc_offense
    ON cc_offense.[CodeId] = d.[OffenseType]
   AND cc_offense.[CodeType] IN (N'OffenceType', N'OffenseType')
LEFT JOIN [dbo].[CommonCode] cc_brief
    ON cc_brief.[CodeId] = d.[BriefStatementOfOffenceId]
   AND cc_brief.[CodeType] = N'BriefStatementOfOffence'
LEFT JOIN [dbo].[CommonCode] cc_pun_rab
    ON cc_pun_rab.[CodeId] = d.[PunishmentTypeRAB]
   AND cc_pun_rab.[CodeType] = N'PunishmentType'
LEFT JOIN [dbo].[CommonCode] cc_pun_mo
    ON cc_pun_mo.[CodeId] = d.[PunishmentTypeMotherOrg]
   AND cc_pun_mo.[CodeType] = N'PunishmentType';

GO
