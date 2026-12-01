-- Re-create vw_EmployeePersonalServiceOverview to expose the RAB Orientation
-- Training (RFTS) columns on the member profile page:
--   - e.IsRFTSComplted (0 = No, 1 = Yes, 2 = Not Applicable, NULL = not set)
--   - e.RftsRemark     (why the member was marked Not Applicable)
--
-- Prereqs, in order:
--   1. EmployeeInfo_Widen_IsRFTSComplted.sql  (BIT -> INT, so 2 fits)
--   2. EmployeeInfo_Add_RftsRemark.sql        (adds the remark column)
--
-- Supersedes alter-vw_EmployeePersonalServiceOverview-add-NidOld-MobileNoOfficial.sql
-- (this definition includes those columns too).
--
-- Safe to run multiple times (CREATE OR ALTER VIEW). Reads only — no data change.

USE [ROFIMS]
GO

CREATE OR ALTER VIEW [dbo].[vw_EmployeePersonalServiceOverview]
AS
SELECT v.[EmployeeID]
    ,v.[ServiceId]
    ,v.[RABID]
    ,v.[PrefixId]
    ,v.[Prefix]
    ,v.[PrefixBN]
    ,v.[NameEnglish]
    ,v.[NameBN]
    ,v.[AppointmentId]
    ,v.[Appointment]
    ,v.[AppointmentBN]
    ,v.[MemberTypeId]
    ,v.[MemberType]
    ,v.[MemberTypeBN]
    ,v.[MotherOrganizationId]
    ,v.[MotherOrganization]
    ,v.[MotherOrganizationBN]
    ,v.[ArmyRankId]
    ,v.[ArmyRank]
    ,v.[ArmyRankBN]
    ,v.[CorpsId]
    ,v.[Corps]
    ,v.[CorpsBN]
    ,v.[TradeId]
    ,v.[Trade]
    ,v.[TradeBN]
    ,v.[TradeRemarks]
    ,v.[GenderId]
    ,v.[Gender]
    ,v.[GenderBN]
    ,v.[DateOfCommission]
    ,v.[DateOfJoiningInServiceTraining]
    ,v.[MotherUnitId]
    ,v.[MotherUnit]
    ,v.[MotherUnitBN]
    ,COALESCE(cc_last_unit_district.[CodeValueEN], v.[Location]) AS Location
    ,COALESCE(cc_last_unit_district.[CodeValueBN], v.[LocationBN]) AS LocationBN
    ,v.[RABUnitId]
    ,v.[RABUnit]
    ,v.[RABUnitBN]
    ,v.[Status]
    ,v.[PostingStatus]
    ,v.[JoiningDate]
    ,v.[PermanentDistrictType]
    ,v.[PermanentDistrictTypeName]
    ,v.[PermanentDistrictTypeNameBN]
    -- Other Personal Information (from picture)
    ,p.[NID]
    ,p.[NidOld]
    ,CAST(e.[Batch] AS VARCHAR(20)) AS CourseBatch
    ,cc_batch.CodeValueEN AS Batch
    ,cc_batch.CodeValueBN AS BatchBN
    ,e.[SpecialQualifications] AS SpecialQualificationIds
    ,(
        SELECT STUFF(
            (SELECT N', ' + CAST(cc_sq.[CodeValueEN] AS NVARCHAR(MAX))
             FROM STRING_SPLIT(CAST(ISNULL(e.[SpecialQualifications], '') AS NVARCHAR(MAX)), ',') AS sq
             INNER JOIN [dbo].[CommonCode] cc_sq
                 ON cc_sq.[CodeId] = TRY_CAST(LTRIM(RTRIM(sq.value)) AS INT)
                 AND cc_sq.[CodeType] = N'SpecialQualification'
             WHERE LTRIM(RTRIM(sq.value)) <> ''
             FOR XML PATH(''), TYPE
            ).value('.', 'NVARCHAR(MAX)'),
            1, 2, N''
        )
    ) AS SpecialQualifications
    ,(
        SELECT STUFF(
            (SELECT N', ' + CAST(cc_sq.[CodeValueBN] AS NVARCHAR(MAX))
             FROM STRING_SPLIT(CAST(ISNULL(e.[SpecialQualifications], '') AS NVARCHAR(MAX)), ',') AS sq
             INNER JOIN [dbo].[CommonCode] cc_sq
                 ON cc_sq.[CodeId] = TRY_CAST(LTRIM(RTRIM(sq.value)) AS INT)
                 AND cc_sq.[CodeType] = N'SpecialQualification'
             WHERE LTRIM(RTRIM(sq.value)) <> ''
             FOR XML PATH(''), TYPE
            ).value('.', 'NVARCHAR(MAX)'),
            1, 2, N''
        )
    ) AS SpecialQualificationsBN
    ,p.[DOB] AS DateOfBirth
    ,p.[BloodGroup]
    ,p.[MobileNo]
    ,p.[MobileNoOfficial]
    ,p.[Email] AS EmailAddress
    ,p.[EmergencyContact] AS EmergencyContactNo
    ,p.[PassportNo]
    ,p.[IdentificationMark]
    ,p.[Height]
    ,p.[Weight]
    ,p.[Awards] AS GallantryAwardsDecorationId
    ,cc_decoration.[CodeValueEN] AS GallantryAwardsDecoration
    ,cc_decoration.[CodeValueBN] AS GallantryAwardsDecorationBN
    ,p.[Religion] AS ReligionId
    ,cc_religion.[CodeValueEN] AS Religion
    ,cc_religion.[CodeValueBN] AS ReligionBN
    ,e.[MaritalStatus] AS MaritalStatusId
    ,cc_marital.[CodeValueEN] AS MaritalStatus
    ,cc_marital.[CodeValueBN] AS MaritalStatusBN
    ,p.[LastEducationalQualification] AS EducationQualificationId
    ,cc_edu.[CodeValueEN] AS EducationQualification
    ,cc_edu.[CodeValueBN] AS EducationQualificationBN
    ,p.[ProfessionalQualification] AS ProfessionalQualificationId
    ,cc_prof.[CodeValueEN] AS ProfessionalQualification
    ,cc_prof.[CodeValueBN] AS ProfessionalQualificationBN
    ,p.[PersonalQualification] AS PersonalQualificationId
    ,cc_pers.[CodeValueEN] AS PersonalQualification
    ,cc_pers.[CodeValueBN] AS PersonalQualificationBN
    ,p.[MedicalCategory] AS MedicalCategoryId
    ,cc_med.[CodeValueEN] AS MedicalCategory
    ,cc_med.[CodeValueBN] AS MedicalCategoryBN
    ,e.[ProfileImages]
    ,p.HasInvestigationExp
    ,p.InvestigationExpDetails
    -- RAB Orientation Training (RFTS)
    ,e.[IsRFTSComplted]
    ,e.[RftsRemark]
FROM [dbo].[vw_EmployeeServiceOverview] v
LEFT JOIN [dbo].[EmployeeInfo] e ON e.[EmployeeID] = v.[EmployeeID]
LEFT JOIN [dbo].[PersonalInfo] p ON p.[EmployeeID] = v.[EmployeeID]
LEFT JOIN [dbo].[CommonCode] cc_religion ON cc_religion.[CodeId] = p.[Religion]
    AND cc_religion.[CodeType] = N'Religion'
LEFT JOIN [dbo].[CommonCode] cc_marital ON cc_marital.[CodeId] = e.[MaritalStatus]
    AND cc_marital.[CodeType] = N'MaritalStatus'
LEFT JOIN [dbo].[CommonCode] cc_edu ON cc_edu.[CodeId] = p.[LastEducationalQualification]
    AND cc_edu.[CodeType] = N'EducationQualification'
LEFT JOIN [dbo].[CommonCode] cc_prof ON cc_prof.[CodeId] = p.[ProfessionalQualification]
    AND cc_prof.[CodeType] = N'ProfessionalQualification'
LEFT JOIN [dbo].[CommonCode] cc_pers ON cc_pers.[CodeId] = p.[PersonalQualification]
    AND cc_pers.[CodeType] = N'PersonalQualification'
LEFT JOIN [dbo].[CommonCode] cc_med ON cc_med.[CodeId] = p.[MedicalCategory]
    AND cc_med.[CodeType] = N'MedicalCategoryType'
LEFT JOIN [dbo].[CommonCode] cc_batch ON cc_batch.[CodeId] = e.[Batch]
    AND cc_batch.[CodeType] = N'Batch'
LEFT JOIN [dbo].[CommonCode] cc_decoration ON cc_decoration.[CodeId] = p.[Awards]
    AND cc_decoration.[CodeType] = N'Decoration'
LEFT JOIN [dbo].[CommonCode] cc_last_unit_district ON cc_last_unit_district.[CodeId] = e.[LastMotherUnitDistrictId]
    AND cc_last_unit_district.[CodeType] = N'District';
GO
