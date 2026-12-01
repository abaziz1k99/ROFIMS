-- View: Leave Information by Employee
-- Exposes leave records per employee: Ser, Type of Leave, Duration (From, To).
-- Query by EmployeeID: SELECT * FROM vw_LeaveInfoByEmployee WHERE EmployeeID = @empId

CREATE OR ALTER VIEW [dbo].[vw_LeaveInfoByEmployee] AS
SELECT
    l.[EmployeeId]                               AS EmployeeID,
    l.[LeaveId]                                  AS Ser,
    l.[LeaveTypeId]                              AS TypeOfLeaveId,
    cc_leave.[CodeValueEN]                       AS TypeOfLeave,
    cc_leave.[CodeValueBN]                       AS TypeOfLeaveBN,
    l.[FromDate]                                 AS DurationFrom,
    l.[ToDate]                                   AS DurationTo
FROM [dbo].[LeaveInfo] l
LEFT JOIN [dbo].[CommonCode] cc_leave
    ON cc_leave.[CodeId] = l.[LeaveTypeId]
   AND cc_leave.[CodeType] = N'LeaveType';

GO
