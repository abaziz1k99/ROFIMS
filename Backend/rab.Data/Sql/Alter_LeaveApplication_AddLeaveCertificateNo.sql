-- Adds LeaveCertificateNo (auto-generated on insert) to LeaveApplication.
IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE Name = N'LeaveCertificateNo'
      AND Object_ID = Object_ID(N'dbo.LeaveApplication')
)
BEGIN
    ALTER TABLE [dbo].[LeaveApplication]
    ADD [LeaveCertificateNo] [nvarchar](100) NULL;
END
GO
