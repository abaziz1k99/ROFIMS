-- View: Previous RAB Service Info with foreign key display names
-- Joins: PreviousRABServiceInfo, EmployeeInfo (FK_PreviousRABServiceInfo_EmployeeInfo),
--        CommonCode for RABUnit (FK_PreviousRABServiceInfo_CommonCode_RABUnit),
--        CommonCode for Appointment (FK_PreviousRABServiceInfo_CommonCode_Appointment)

CREATE OR ALTER VIEW [dbo].[vw_PreviousRABServiceInfo] AS
SELECT
    p.[EmployeeID],
    p.[PreviousRABServiceID],
    p.[RABUnitCodeId],
    p.[RABWingCodeId],
    p.[RABBranchCodeId],
    p.[RABSubBranchCodeId],
    p.[RABSectionCodeId],
    p.[RABSubSectionCodeId],
    p.[ServiceFrom],
    p.[ServiceTo],
    p.[ServiceFromPrecision],
    p.[ServiceToPrecision],
    p.[Appointment],
    p.[PostingAuth],
    p.[Remarks],
    p.[DocumentPath],
	p.IsCurrentlyActive,
    p.[FilesReferences],
    p.[CreatedBy],
    p.[CreatedDate],
    p.[LastUpdatedBy],
    p.[Lastupdate],
    -- FK_PreviousRABServiceInfo_EmployeeInfo
    e.[ServiceId]               AS EmployeeServiceId,
    e.[RABID]                   AS EmployeeRABID,
    e.[FullNameEN]              AS EmployeeFullNameEN,
    e.[FullNameBN]              AS EmployeeFullNameBN,
    -- FK_PreviousRABServiceInfo_CommonCode_RABUnit
    cc_rabunit.[CodeValueEN]    AS RABUnitName,
    cc_rabunit.[CodeValueBN]    AS RABUnitNameBN,
    -- Optional org-tree levels
    cc_wing.[CodeValueEN]       AS RABWingName,
    cc_wing.[CodeValueBN]       AS RABWingNameBN,
    cc_branch.[CodeValueEN]     AS RABBranchName,
    cc_branch.[CodeValueBN]     AS RABBranchNameBN,
    cc_subbranch.[CodeValueEN]  AS RABSubBranchName,
    cc_subbranch.[CodeValueBN]  AS RABSubBranchNameBN,
    cc_section.[CodeValueEN]    AS RABSectionName,
    cc_section.[CodeValueBN]    AS RABSectionNameBN,
    cc_subsection.[CodeValueEN] AS RABSubSectionName,
    cc_subsection.[CodeValueBN] AS RABSubSectionNameBN,
    -- FK_PreviousRABServiceInfo_CommonCode_Appointment
    cc_appointment.[CodeValueEN] AS AppointmentName,
    cc_appointment.[CodeValueBN] AS AppointmentNameBN
FROM [dbo].[PreviousRABServiceInfo] p
LEFT JOIN [dbo].[EmployeeInfo] e
    ON e.[EmployeeID] = p.[EmployeeID]
LEFT JOIN [dbo].[CommonCode] cc_rabunit
    ON cc_rabunit.[CodeId] = p.[RABUnitCodeId]
   AND cc_rabunit.[CodeType] = N'RabUnit'
LEFT JOIN [dbo].[CommonCode] cc_wing
    ON cc_wing.[CodeId] = p.[RABWingCodeId]
   AND cc_wing.[CodeType] = N'RabWing'
LEFT JOIN [dbo].[CommonCode] cc_branch
    ON cc_branch.[CodeId] = p.[RABBranchCodeId]
   AND cc_branch.[CodeType] = N'RabBranch'
LEFT JOIN [dbo].[CommonCode] cc_subbranch
    ON cc_subbranch.[CodeId] = p.[RABSubBranchCodeId]
   AND cc_subbranch.[CodeType] = N'RabSubBranch'
LEFT JOIN [dbo].[CommonCode] cc_section
    ON cc_section.[CodeId] = p.[RABSectionCodeId]
   AND cc_section.[CodeType] = N'RabSection'
LEFT JOIN [dbo].[CommonCode] cc_subsection
    ON cc_subsection.[CodeId] = p.[RABSubSectionCodeId]
   AND cc_subsection.[CodeType] = N'RabSubSection'
LEFT JOIN [dbo].[CommonCode] cc_appointment
    ON cc_appointment.[CodeId] = p.[Appointment]
   AND cc_appointment.[CodeType] = N'AppointmentCategory';

GO
