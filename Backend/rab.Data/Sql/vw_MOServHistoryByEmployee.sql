-- View: Service History in Mother Organization by Employee
-- Exposes MO service history per employee with organization, org unit, district and appointment names.
-- Query by EmployeeID: SELECT * FROM vw_MOServHistoryByEmployee WHERE EmployeeID = @empId

CREATE OR ALTER VIEW [dbo].[vw_MOServHistoryByEmployee] AS
SELECT
    m.[EmployeeID]                                 AS EmployeeID,
    m.[ServHisID]                                  AS Ser,
    m.[OrgId]                                      AS OrgId,
    mo.[OrgNameEN]                                 AS OrganizationName,
    mo.[OrgNameBN]                                 AS OrganizationNameBN,
    m.[OrgUnitId]                                  AS OrgUnitId,
    -- Org unit is a child row of MotherOrg (ParentOrg = OrgId), same source as the entry form.
    unit.[OrgNameEN]                               AS OrgUnitName,
    unit.[OrgNameBN]                               AS OrgUnitNameBN,
    -- District comes from CommonCode ('District'). Legacy rows only have the free-text
    -- LocationName, so fall back to it when DistrictId is not set.
    COALESCE(cc_dist.[CodeValueEN], m.[LocationName]) AS LocationName,
    cc_dist.[CodeValueBN]                          AS LocationNameBN,
    m.[DistrictId]                                 AS DistrictId,
    m.[ServiceFrom]                                AS ServiceFrom,
    m.[ServiceTo]                                  AS ServiceTo,
    m.[ServiceFromPrecision]                       AS ServiceFromPrecision,
    m.[ServiceToPrecision]                         AS ServiceToPrecision,
    m.[Auth]                                       AS Auth,
    -- Appointment is now free text (no CommonCode). AppointmentId kept as NULL for
    -- backward compatibility; AppointmentBN mirrors the typed text.
    CAST(NULL AS INT)                              AS AppointmentId,
    m.[Appointment]                                AS Appointment,
    m.[Appointment]                                AS AppointmentBN,
    m.[Remarks]                                    AS Remarks
FROM [dbo].[MOServHistory] m
LEFT JOIN [dbo].[MotherOrg] mo
    ON mo.[OrgId] = m.[OrgId]
LEFT JOIN [dbo].[MotherOrg] unit
    ON unit.[OrgId] = m.[OrgUnitId]
LEFT JOIN [dbo].[CommonCode] cc_dist
    ON cc_dist.[CodeId] = m.[DistrictId]
   AND cc_dist.[CodeType] = 'District';

GO
