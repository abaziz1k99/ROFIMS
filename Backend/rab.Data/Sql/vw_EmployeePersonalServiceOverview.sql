-- View: Employee Personal Service Overview
-- Extends vw_EmployeeServiceOverview with "Other Personal Information" fields:
-- Course/Batch, Education Qualification, Professional Qualification, Gallantry Awards/Decoration,
-- Personal Qualification, Blood Group, NID, Mobile No, Email, Emergency Contact No, Date of Birth,
-- Religion, Passport No, Marital Status, Height, Weight, Medical Category, Identification Mark.
-- Base view already provides: Date of Commission, Date of Join in Service, Joining Date.
CREATE
	OR

ALTER VIEW [dbo].[vw_EmployeePersonalServiceOverview]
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
	-- RABUnit = the full hierarchy chain (unit, wing, branch, sub-branch, section,
	-- sub-section) of the employee's CURRENT (active) RAB service record. Falls back
	-- to the plain unit when there is no active record.
	,COALESCE(rab_curr.[ChainEN], v.[RABUnit])   AS RABUnit
	,COALESCE(rab_curr.[ChainBN], v.[RABUnitBN]) AS RABUnitBN
	,v.[Status]
	,v.[PostingStatus]
	,v.[JoiningDate]
	,v.[PermanentDistrictType]
	,v.[PermanentDistrictTypeName]
	,v.[PermanentDistrictTypeNameBN]
	,
	-- Other Personal Information (from picture)
	p.[NID]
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
	,(
	    SELECT STUFF(
	        (SELECT N', ' + CAST(cc_d.[CodeValueEN] AS NVARCHAR(MAX))
	         FROM STRING_SPLIT(CAST(ISNULL(p.[Awards], '') AS NVARCHAR(MAX)), ',') AS aw
	         INNER JOIN [dbo].[CommonCode] cc_d
	             ON cc_d.[CodeId] = TRY_CAST(LTRIM(RTRIM(aw.value)) AS INT)
	             AND cc_d.[CodeType] = N'Decoration'
	         WHERE LTRIM(RTRIM(aw.value)) <> ''
	         FOR XML PATH(''), TYPE
	        ).value('.', 'NVARCHAR(MAX)'),
	        1, 2, N''
	    )
	) AS GallantryAwardsDecoration
	,(
	    SELECT STUFF(
	        (SELECT N', ' + CAST(cc_d.[CodeValueBN] AS NVARCHAR(MAX))
	         FROM STRING_SPLIT(CAST(ISNULL(p.[Awards], '') AS NVARCHAR(MAX)), ',') AS aw
	         INNER JOIN [dbo].[CommonCode] cc_d
	             ON cc_d.[CodeId] = TRY_CAST(LTRIM(RTRIM(aw.value)) AS INT)
	             AND cc_d.[CodeType] = N'Decoration'
	         WHERE LTRIM(RTRIM(aw.value)) <> ''
	         FOR XML PATH(''), TYPE
	        ).value('.', 'NVARCHAR(MAX)'),
	        1, 2, N''
	    )
	) AS GallantryAwardsDecorationBN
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
	,(
	    SELECT STUFF(
	        (SELECT N', ' + CAST(cc_p.[CodeValueEN] AS NVARCHAR(MAX))
	         FROM STRING_SPLIT(CAST(ISNULL(p.[ProfessionalQualification], '') AS NVARCHAR(MAX)), ',') AS pq
	         INNER JOIN [dbo].[CommonCode] cc_p
	             ON cc_p.[CodeId] = TRY_CAST(LTRIM(RTRIM(pq.value)) AS INT)
	             AND cc_p.[CodeType] = N'ProfessionalQualification'
	         WHERE LTRIM(RTRIM(pq.value)) <> ''
	         FOR XML PATH(''), TYPE
	        ).value('.', 'NVARCHAR(MAX)'),
	        1, 2, N''
	    )
	) AS ProfessionalQualification
	,(
	    SELECT STUFF(
	        (SELECT N', ' + CAST(cc_p.[CodeValueBN] AS NVARCHAR(MAX))
	         FROM STRING_SPLIT(CAST(ISNULL(p.[ProfessionalQualification], '') AS NVARCHAR(MAX)), ',') AS pq
	         INNER JOIN [dbo].[CommonCode] cc_p
	             ON cc_p.[CodeId] = TRY_CAST(LTRIM(RTRIM(pq.value)) AS INT)
	             AND cc_p.[CodeType] = N'ProfessionalQualification'
	         WHERE LTRIM(RTRIM(pq.value)) <> ''
	         FOR XML PATH(''), TYPE
	        ).value('.', 'NVARCHAR(MAX)'),
	        1, 2, N''
	    )
	) AS ProfessionalQualificationBN
	,p.[PersonalQualification] AS PersonalQualificationId
	,(
	    SELECT STUFF(
	        (SELECT N', ' + CAST(cc_pe.[CodeValueEN] AS NVARCHAR(MAX))
	         FROM STRING_SPLIT(CAST(ISNULL(p.[PersonalQualification], '') AS NVARCHAR(MAX)), ',') AS peq
	         INNER JOIN [dbo].[CommonCode] cc_pe
	             ON cc_pe.[CodeId] = TRY_CAST(LTRIM(RTRIM(peq.value)) AS INT)
	             AND cc_pe.[CodeType] = N'PersonalQualification'
	         WHERE LTRIM(RTRIM(peq.value)) <> ''
	         FOR XML PATH(''), TYPE
	        ).value('.', 'NVARCHAR(MAX)'),
	        1, 2, N''
	    )
	) AS PersonalQualification
	,(
	    SELECT STUFF(
	        (SELECT N', ' + CAST(cc_pe.[CodeValueBN] AS NVARCHAR(MAX))
	         FROM STRING_SPLIT(CAST(ISNULL(p.[PersonalQualification], '') AS NVARCHAR(MAX)), ',') AS peq
	         INNER JOIN [dbo].[CommonCode] cc_pe
	             ON cc_pe.[CodeId] = TRY_CAST(LTRIM(RTRIM(peq.value)) AS INT)
	             AND cc_pe.[CodeType] = N'PersonalQualification'
	         WHERE LTRIM(RTRIM(peq.value)) <> ''
	         FOR XML PATH(''), TYPE
	        ).value('.', 'NVARCHAR(MAX)'),
	        1, 2, N''
	    )
	) AS PersonalQualificationBN
	,p.[MedicalCategory] AS MedicalCategoryId
	,cc_med.[CodeValueEN] AS MedicalCategory
	,cc_med.[CodeValueBN] AS MedicalCategoryBN
	,e.[ProfileImages]
	,p.HasInvestigationExp
	,p.InvestigationExpDetails
FROM [dbo].[vw_EmployeeServiceOverview] v
LEFT JOIN [dbo].[EmployeeInfo] e ON e.[EmployeeID] = v.[EmployeeID]
LEFT JOIN [dbo].[PersonalInfo] p ON p.[EmployeeID] = v.[EmployeeID]
-- Current (active) RAB posting hierarchy chain — comma-joined, NULL levels skipped.
OUTER APPLY (
    SELECT TOP 1
        CONCAT_WS(N', ', u.[CodeValueEN], w.[CodeValueEN], b.[CodeValueEN], sb.[CodeValueEN], s.[CodeValueEN], ss.[CodeValueEN]) AS ChainEN,
        CONCAT_WS(N', ',
            COALESCE(u.[CodeValueBN],  u.[CodeValueEN]),
            COALESCE(w.[CodeValueBN],  w.[CodeValueEN]),
            COALESCE(b.[CodeValueBN],  b.[CodeValueEN]),
            COALESCE(sb.[CodeValueBN], sb.[CodeValueEN]),
            COALESCE(s.[CodeValueBN],  s.[CodeValueEN]),
            COALESCE(ss.[CodeValueBN], ss.[CodeValueEN])) AS ChainBN
    FROM [dbo].[PreviousRABServiceInfo] pr
    LEFT JOIN [dbo].[CommonCode] u  ON u.[CodeId]  = pr.[RABUnitCodeId]       AND u.[CodeType]  = N'RabUnit'
    LEFT JOIN [dbo].[CommonCode] w  ON w.[CodeId]  = pr.[RABWingCodeId]       AND w.[CodeType]  = N'RabWing'
    LEFT JOIN [dbo].[CommonCode] b  ON b.[CodeId]  = pr.[RABBranchCodeId]     AND b.[CodeType]  = N'RabBranch'
    LEFT JOIN [dbo].[CommonCode] sb ON sb.[CodeId] = pr.[RABSubBranchCodeId]  AND sb.[CodeType] = N'RabSubBranch'
    LEFT JOIN [dbo].[CommonCode] s  ON s.[CodeId]  = pr.[RABSectionCodeId]    AND s.[CodeType]  = N'RabSection'
    LEFT JOIN [dbo].[CommonCode] ss ON ss.[CodeId] = pr.[RABSubSectionCodeId] AND ss.[CodeType] = N'RabSubSection'
    WHERE pr.[EmployeeID] = v.[EmployeeID] AND pr.[IsCurrentlyActive] = 1
    ORDER BY pr.[PreviousRABServiceID] DESC
) rab_curr
LEFT JOIN [dbo].[CommonCode] cc_religion ON cc_religion.[CodeId] = p.[Religion]
	AND cc_religion.[CodeType] = N'Religion'
LEFT JOIN [dbo].[CommonCode] cc_marital ON cc_marital.[CodeId] = e.[MaritalStatus]
	AND cc_marital.[CodeType] = N'MaritalStatus'
LEFT JOIN [dbo].[CommonCode] cc_edu ON cc_edu.[CodeId] = p.[LastEducationalQualification]
	AND cc_edu.[CodeType] = N'EducationQualification'
LEFT JOIN [dbo].[CommonCode] cc_med ON cc_med.[CodeId] = p.[MedicalCategory]
	AND cc_med.[CodeType] = N'MedicalCategoryType'
LEFT JOIN [dbo].[CommonCode] cc_batch ON cc_batch.[CodeId] = e.[Batch]
	AND cc_batch.[CodeType] = N'Batch'
LEFT JOIN [dbo].[CommonCode] cc_last_unit_district ON cc_last_unit_district.[CodeId] = e.[LastMotherUnitDistrictId]
	AND cc_last_unit_district.[CodeType] = N'District';
GO

