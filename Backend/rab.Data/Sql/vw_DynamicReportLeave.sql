-- View: Dynamic Report Leave (leave-application / history)
-- Per-application view backing the "Members on Leave" report. One row per
-- APPROVED LeaveApplication, joined to vw_DynamicReportEmployeeBase on the
-- applicant for every employee/service column for free, and resolves:
--   • Leave Type   = LeaveApplication.LeaveTypeId via CommonCode (CodeType 'LeaveType'),
--   • Leave From / To = the summary FromDate / ToDate carried on the application,
--   • Reliever     = the optional reliever's name/service id (via the base view).
-- Only Approved applications (LeaveApplicationStatusId = 3) are exposed; the
-- on-leave / leave-window filter is applied in the repo (RunLeaveAsync).
--
-- Cardinality: ONE ROW PER LeaveApplication. Keyed by LeaveApplicationId.
CREATE OR ALTER VIEW [dbo].[vw_DynamicReportLeave] AS
SELECT
    b.*,

    la.[LeaveApplicationId]             AS LeaveApplicationId,

    la.[LeaveTypeId]                    AS LeaveTypeId,
    cc_lt.[CodeValueEN]                 AS LeaveType,
    cc_lt.[CodeValueBN]                 AS LeaveTypeBN,

    la.[FromDate]                       AS LeaveFrom,
    la.[ToDate]                         AS LeaveTo,
    -- Inclusive leave length in days (NULL when either bound is missing).
    CASE WHEN la.[FromDate] IS NOT NULL AND la.[ToDate] IS NOT NULL
         THEN DATEDIFF(DAY, la.[FromDate], la.[ToDate]) + 1
         END                            AS LeaveDays,

    la.[LeaveCertificateNo]             AS LeaveCertificateNo,
    la.[AddressDuringLeave]             AS AddressDuringLeave,

    rel.[NameEnglish]                   AS RelieverName,
    rel.[NameBangla]                    AS RelieverNameBN,
    rel.[ServiceId]                     AS RelieverServiceId,

    la.[Remarks]                        AS LeaveRemarks
FROM [dbo].[LeaveApplication] la
INNER JOIN [dbo].[vw_DynamicReportEmployeeBase] b
    ON b.[EmployeeID] = la.[ApplicantEmployeeId]
LEFT JOIN [dbo].[CommonCode] cc_lt
    ON cc_lt.[CodeId]   = la.[LeaveTypeId]
   AND cc_lt.[CodeType] = N'LeaveType'
LEFT JOIN [dbo].[vw_DynamicReportEmployeeBase] rel
    ON rel.[EmployeeID] = la.[RelieverEmployeeId]
WHERE la.[LeaveApplicationStatusId] = 3;
GO
