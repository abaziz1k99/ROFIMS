-- Punishment Report + Discipline Info updates
-- Run this script on the ROFIMS database, then restart the API.

-- 1) Add IsRTU column to DisciplineInfo (if not already present)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.DisciplineInfo') AND name = 'IsRTU')
BEGIN
    ALTER TABLE [dbo].[DisciplineInfo]
    ADD [IsRTU] BIT NOT NULL CONSTRAINT [DF_DisciplineInfo_IsRTU] DEFAULT ((0));
END
GO

-- 2) Refresh vw_DynamicReportPunishment with discipline filter/report columns
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportPunishment] AS
SELECT
    b.*,

    CONCAT(d.[EmployeeId], N'-', d.[DisciplineId]) AS RowKey,
    d.[DisciplineId]                    AS DisciplineId,

    d.[OffenseDate]                     AS OffenseDate,
    d.[OffenseType]                     AS OffenseTypeId,
    cc_off.[CodeValueEN]                AS OffenseType,
    cc_off.[CodeValueBN]                AS OffenseTypeBN,
    d.[BriefStatementOfOffenceId]       AS BriefStatementOfOffenceId,
    cc_brief.[CodeValueEN]              AS BriefStatementOfOffence,
    cc_brief.[CodeValueBN]              AS BriefStatementOfOffenceBN,
    d.[OffenseDetails]                  AS OffenseDetails,
    d.[IsRTU]                           AS IsRTU,

    d.[PunishmentTypeRAB]               AS PunishmentTypeRABId,
    d.[PunishmentDate]                  AS PunishmentDateRAB,
    cc_pun_rab.[CodeValueEN]            AS PunishmentRAB,
    cc_pun_rab.[CodeValueBN]            AS PunishmentRABBN,

    d.[PunishmentTypeMotherOrg]         AS PunishmentTypeMotherOrgId,
    d.[PunishmentDateMotherOrg]         AS PunishmentDateMO,
    cc_pun_mo.[CodeValueEN]             AS PunishmentMO,
    cc_pun_mo.[CodeValueBN]             AS PunishmentMOBN,

    d.[Action]                          AS DisciplineAction,
    d.[Remarks]                         AS DisciplineRemarks
FROM [dbo].[DisciplineInfo] d
INNER JOIN [dbo].[vw_DynamicReportEmployeeBase] b
    ON b.[EmployeeID] = d.[EmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_off
    ON cc_off.[CodeId]   = d.[OffenseType]
   AND cc_off.[CodeType] IN (N'OffenceType', N'OffenseType')
LEFT JOIN [dbo].[CommonCode] cc_brief
    ON cc_brief.[CodeId]   = d.[BriefStatementOfOffenceId]
   AND cc_brief.[CodeType] = N'BriefStatementOfOffence'
LEFT JOIN [dbo].[CommonCode] cc_pun_rab
    ON cc_pun_rab.[CodeId]   = d.[PunishmentTypeRAB]
   AND cc_pun_rab.[CodeType] = N'PunishmentType'
LEFT JOIN [dbo].[CommonCode] cc_pun_mo
    ON cc_pun_mo.[CodeId]   = d.[PunishmentTypeMotherOrg]
   AND cc_pun_mo.[CodeType] = N'PunishmentType';
GO
