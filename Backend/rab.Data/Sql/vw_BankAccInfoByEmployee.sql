-- View: Bank Account Information by Employee
-- Exposes bank account records per employee: Ser, Bank Name, Branch Name, Account Name, Account Number, Remarks.
-- Query by EmployeeID: SELECT * FROM vw_BankAccInfoByEmployee WHERE EmployeeID = @empId

CREATE OR ALTER VIEW [dbo].[vw_BankAccInfoByEmployee] AS
SELECT
    b.[EmployeeId]                               AS EmployeeID,
    b.[BankInfoId]                               AS Ser,
    bank.[BankNameEN]                            AS BankName,
    bank.[BankNameBN]                            AS BankNameBN,
    br.[BranchNameEN]                            AS BranchName,
    br.[BranchNameBN]                            AS BranchNameBN,
    b.[AccountNameEN]                            AS AccountName,
    b.[AccountNameBN]                            AS AccountNameBN,
    b.[AccountNumber]                            AS AccountNumber,
    b.[Remarks]
FROM [dbo].[BankAccInfo] b
LEFT JOIN [dbo].[Bank] bank
    ON bank.[BankId] = b.[BankId]
LEFT JOIN [dbo].[BankBranch] br
    ON br.[BankBranchId] = b.[BranchId]
   AND br.[BankId] = b.[BankId];

GO
