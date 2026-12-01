-- View: Dynamic Search Employee
-- Extends vw_ServingMemberFilter with additional PersonalInfo + EmployeeInfo
-- fields for the dynamic multi-column search feature.
CREATE OR ALTER VIEW [dbo].[vw_DynamicSearchEmployee] AS
SELECT
    sf.[EmployeeID],
    sf.[ServiceId],
    sf.[RABID],
    sf.[PrefixId],
    sf.[Prefix],
    sf.[NameEnglish],
    sf.[AppointmentId],
    sf.[Appointment],
    sf.[MemberTypeId],
    sf.[MemberType],
    sf.[MotherOrganizationId],
    sf.[MotherOrganization],
    sf.[ArmyRankId],
    sf.[ArmyRank],
    sf.[CorpsId],
    sf.[Corps],
    sf.[TradeId],
    sf.[Trade],
    sf.[TradeRemarks],
    sf.[GenderId],
    sf.[Gender],
    sf.[DateOfCommission],
    sf.[DateOfJoiningInServiceTraining],
    sf.[MotherUnitId],
    sf.[MotherUnit],
    sf.[Location],
    sf.[RABUnitId],
    sf.[RABUnit],
    sf.[RABWingCodeId],
    sf.[RABBranchCodeId],
    sf.[RABSubBranchCodeId],
    sf.[RABSectionCodeId],
    sf.[RABSubSectionCodeId],
    sf.[OrganogramPlacementCodeId],
    sf.[Status],
    sf.[PostingStatus],
    sf.[JoiningDate],
    sf.[PermanentDistrictType],
    sf.[PermanentDistrictTypeName],
    sf.[NameBangla],
    sf.[NID],
    sf.[WifePermanentDistrictType],
    sf.[WifePermanentDistrictTypeName],
    sf.[WifePermanentDistrictTypeNameBN],
    sf.[RABServiceFrom],
    sf.[RABServiceTo],
    p.[DOB],
    p.[Religion]                AS ReligionId,
    cc_rel.[CodeValueEN]        AS ReligionName,
    p.[BloodGroup],
    e.[MaritalStatus]           AS MaritalStatusId,
    cc_ms.[CodeValueEN]         AS MaritalStatusName,
    p.[MobileNo],
    p.[MobileNoOfficial],
    p.[Email],
    -- ---- Additional PersonalInfo fields ----
    p.[NidOld]                  AS NIDOld,
    p.[PassportNo],
    p.[IdentificationMark],
    p.[EmergencyContact],
    p.[Batch]                   AS PersonalBatch,
    p.[HasInvestigationExp],
    p.[InvestigationExpDetails],
    p.[ProfessionalQualification],
    p.[PersonalQualification],
    p.[Awards],
    p.[LastEducationalQualification],
    p.[MedicalCategory],
    p.[Tribal],
    p.[FreedomFighter],
    p.[Height],
    p.[Weight],
    p.[LeavingStatus],
    p.[DrivingLicenseNo],
    p.[ServiceIdCardNo],
    p.[PresentStatus],
    -- ---- Additional EmployeeInfo fields ----
    e.[OfficerType]             AS OfficerTypeId,
    e.[SpecialQualifications],
    -- JSON array of profile image ref(s): [{"FileId":3,"fileName":"photo.png"}].
    -- Surfaced so Dynamic Search can render a per-row thumbnail.
    e.[ProfileImages],
    e.[PhoneticKey]             AS NameEnglishPhonetic,
    -- RAB-equivalent rank: MotherOrgRank → RankEquivalent → EquivalentName CommonCode.
    -- RabRankId is the EquivalentName CodeId; its CommonCode.SortOrder is the
    -- cross-org RAB seniority ladder the Nominal Roll "Rank Seniority" order uses.
    rabrank.[EquivalentNameID]  AS RabRankId,
    cc_rabrank.[CodeValueEN]    AS RabRank,
    cc_rabrank.[CodeValueBN]    AS RabRankBN
FROM [dbo].[vw_ServingMemberFilter] sf
LEFT JOIN [dbo].[PersonalInfo] p
    ON p.[EmployeeID] = sf.[EmployeeID]
LEFT JOIN [dbo].[EmployeeInfo] e
    ON e.[EmployeeID] = sf.[EmployeeID]
LEFT JOIN [dbo].[CommonCode] cc_rel
    ON cc_rel.[CodeId] = p.[Religion]
   AND cc_rel.[CodeType] = N'Religion'
LEFT JOIN [dbo].[CommonCode] cc_ms
    ON cc_ms.[CodeId] = e.[MaritalStatus]
   AND cc_ms.[CodeType] = N'MaritalStatus'
-- RAB-equivalent rank: MotherOrgRank → RankEquivalent → EquivalentName CommonCode.
OUTER APPLY (
    SELECT TOP (1) re.[EquivalentNameID]
    FROM [dbo].[RankEquivalent] re
    WHERE re.[MotherOrgRankId] = sf.[ArmyRankId]
    ORDER BY re.[SortOrder], re.[EquivalentNameID]
) rabrank
LEFT JOIN [dbo].[CommonCode] cc_rabrank
    ON cc_rabrank.[CodeId]   = rabrank.[EquivalentNameID]
   AND cc_rabrank.[CodeType] = N'EquivalentName';
GO
