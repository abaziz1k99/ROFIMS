-- BankBranch table (defaults and FK applied to BankBranch, not Bank)
CREATE TABLE [dbo].[BankBranch](
    [BankBranchId] INT IDENTITY(1,1) PRIMARY KEY,
    [BankId] INT NOT NULL,
    [BranchNameEN] NVARCHAR(100) NULL,
    [BranchNameBN] NVARCHAR(100) NULL,
    [RoutingNumber] NVARCHAR(255) NULL,
    [Location] NVARCHAR(255) NULL,
    [CreatedBy] VARCHAR(100) NOT NULL,
    [CreatedDate] DATETIMEOFFSET(7) NOT NULL,
    [LastUpdatedBy] VARCHAR(100) NOT NULL,
    [Lastupdate] DATETIMEOFFSET(7) NOT NULL
);
GO

ALTER TABLE [dbo].[BankBranch] ADD CONSTRAINT [DF_BankBranch_CreatedDate] DEFAULT (sysdatetimeoffset()) FOR [CreatedDate];
GO

ALTER TABLE [dbo].[BankBranch] ADD CONSTRAINT [DF_BankBranch_Lastupdate] DEFAULT (sysdatetimeoffset()) FOR [Lastupdate];
GO

ALTER TABLE [dbo].[BankBranch]
ADD CONSTRAINT [FK_BankBranch_Bank]
FOREIGN KEY ([BankId])
REFERENCES [dbo].[Bank]([BankId]);
GO

USE [ROFIMS]
GO

/****** Object:  Table [dbo].[BankAccInfo]    Script Date: 2/4/2026 1:01:51 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
Drop Table[BankAccInfo]
CREATE TABLE [dbo].[BankAccInfo](
	[EmployeeId] [int] NOT NULL,
	[BankInfoId] [int] IDENTITY(1,1) NOT NULL,
	[BankId] [int] NOT NULL,
	[BranchId] [int] NOT NULL,
	[AccountNumber] [varchar](50) NOT NULL,
	[AccountNameEN] [varchar](50) NOT NULL,
	[AccountNameBN] [nvarchar](100) NULL,
	[Remarks] [nvarchar](450) NULL,
	[CreatedBy] [varchar](100) NOT NULL,
	[CreatedDate] [datetimeoffset](7) NOT NULL,
	[LastUpdatedBy] [varchar](100) NOT NULL,
	[Lastupdate] [datetimeoffset](7) NOT NULL,
 CONSTRAINT [PK_BankAccInfo] PRIMARY KEY CLUSTERED 
(
	[EmployeeId] ASC,
	[BankInfoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[BankAccInfo] ADD  CONSTRAINT [DF_BankAccInfo_CreatedDate]  DEFAULT (sysdatetimeoffset()) FOR [CreatedDate]
GO

ALTER TABLE [dbo].[BankAccInfo] ADD  CONSTRAINT [DF_BankAccInfo_Lastupdate]  DEFAULT (sysdatetimeoffset()) FOR [Lastupdate]
GO

ALTER TABLE [dbo].[BankAccInfo]  WITH CHECK ADD  CONSTRAINT [FK_BankAccInfo_Bank] FOREIGN KEY([BankId])
REFERENCES [dbo].[Bank] ([BankId])
GO

ALTER TABLE [dbo].[BankAccInfo] CHECK CONSTRAINT [FK_BankAccInfo_Bank]
GO

ALTER TABLE [dbo].[BankAccInfo]  WITH CHECK ADD  CONSTRAINT [FK_BankAccInfo_BankBranch] FOREIGN KEY([BranchId])
REFERENCES [dbo].[BankBranch] ([BankBranchId])
GO

ALTER TABLE [dbo].[BankAccInfo] CHECK CONSTRAINT [FK_BankAccInfo_BankBranch]
GO


USE [ROFIMS]
GO

/****** Object:  Table [dbo].[EducationInfo]    Script Date: 2/4/2026 1:02:27 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

Drop Table [EducationInfo]

CREATE TABLE [dbo].[EducationInfo](
	[EmployeeId] [int] NOT NULL,
	[EducationId] [int] IDENTITY(1,1) NOT NULL,
	[ExamName] [int] NULL,
	[InstituteType] [int] NULL,
	[InstituteName] [int] NULL,
	[DepartmentName] [int] NULL,
	[SubjectName] [int] NULL,
	[DateFrom] [date] NULL,
	[DateTo] [date] NULL,
	[PassingYear] [int] NULL,
	[Grade] [int] NULL,
	[Remarks] [nvarchar](450) NULL,
	[CreatedBy] [varchar](100) NOT NULL,
	[CreatedDate] [datetimeoffset](7) NOT NULL,
	[LastUpdatedBy] [varchar](100) NOT NULL,
	[Lastupdate] [datetimeoffset](7) NOT NULL,
	[GradePoint] [nvarchar](50) NULL,
 CONSTRAINT [PK_EducationInfo] PRIMARY KEY CLUSTERED 
(
	[EmployeeId] ASC,
	[EducationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[EducationInfo] ADD  CONSTRAINT [DF_EducationInfo_CreatedDate]  DEFAULT (sysdatetimeoffset()) FOR [CreatedDate]
GO

ALTER TABLE [dbo].[EducationInfo] ADD  CONSTRAINT [DF_EducationInfo_Lastupdate]  DEFAULT (sysdatetimeoffset()) FOR [Lastupdate]
GO

ALTER TABLE [dbo].[EducationInfo]  WITH CHECK ADD  CONSTRAINT [FK_EducationInfo_CommonCode] FOREIGN KEY([InstituteType])
REFERENCES [dbo].[CommonCode] ([CodeId])
GO

ALTER TABLE [dbo].[EducationInfo] CHECK CONSTRAINT [FK_EducationInfo_CommonCode]
GO

ALTER TABLE [dbo].[EducationInfo]  WITH CHECK ADD  CONSTRAINT [FK_EducationInfo_CommonCode1] FOREIGN KEY([ExamName])
REFERENCES [dbo].[CommonCode] ([CodeId])
GO

ALTER TABLE [dbo].[EducationInfo] CHECK CONSTRAINT [FK_EducationInfo_CommonCode1]
GO

ALTER TABLE [dbo].[EducationInfo]  WITH CHECK ADD  CONSTRAINT [FK_EducationInfo_CommonCode2] FOREIGN KEY([DepartmentName])
REFERENCES [dbo].[CommonCode] ([CodeId])
GO

ALTER TABLE [dbo].[EducationInfo] CHECK CONSTRAINT [FK_EducationInfo_CommonCode2]
GO

ALTER TABLE [dbo].[EducationInfo]  WITH CHECK ADD  CONSTRAINT [FK_EducationInfo_CommonCode3] FOREIGN KEY([SubjectName])
REFERENCES [dbo].[CommonCode] ([CodeId])
GO

ALTER TABLE [dbo].[EducationInfo] CHECK CONSTRAINT [FK_EducationInfo_CommonCode3]
GO

ALTER TABLE [dbo].[EducationInfo]  WITH CHECK ADD  CONSTRAINT [FK_EducationInfo_CommonCode4] FOREIGN KEY([InstituteName])
REFERENCES [dbo].[CommonCode] ([CodeId])
GO

ALTER TABLE [dbo].[EducationInfo] CHECK CONSTRAINT [FK_EducationInfo_CommonCode4]
GO

ALTER TABLE [dbo].[EducationInfo]  WITH CHECK ADD  CONSTRAINT [FK_EducationInfo_EmployeeInfo] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[EmployeeInfo] ([EmployeeID])
GO

ALTER TABLE [dbo].[EducationInfo] CHECK CONSTRAINT [FK_EducationInfo_EmployeeInfo]
GO



USE [ROFIMS]
GO

/****** Object:  Table [dbo].[CourseInfo]    Script Date: 2/4/2026 1:03:01 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

Drop TABLE [CourseInfo]

CREATE TABLE [dbo].[CourseInfo](
	[EmployeeId] [int] NOT NULL,
	[CourseId] [int] IDENTITY(1,1) NOT NULL,
	[CourseType] [int] NULL,
	[CourseName] [int] NULL,
	[TrainingInstitueName] [int] NULL,
	[Country] [int] NULL,
	[Location] [int] NULL,
	[DateFrom] [date] NULL,
	[DateTo] [date] NULL,
	[Result] [varchar](50) NULL,
	[Auth] [varchar](50) NULL,
	[Remarks] [nvarchar](450) NULL,
	[CreatedBy] [varchar](100) NOT NULL,
	[CreatedDate] [datetimeoffset](7) NOT NULL,
	[LastUpdatedBy] [varchar](100) NOT NULL,
	[Lastupdate] [datetimeoffset](7) NOT NULL,
 CONSTRAINT [PK_CourseInfo] PRIMARY KEY CLUSTERED 
(
	[EmployeeId] ASC,
	[CourseId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[CourseInfo] ADD  CONSTRAINT [DF_CourseInfo_CreatedDate]  DEFAULT (sysdatetimeoffset()) FOR [CreatedDate]
GO

ALTER TABLE [dbo].[CourseInfo] ADD  CONSTRAINT [DF_CourseInfo_Lastupdate]  DEFAULT (sysdatetimeoffset()) FOR [Lastupdate]
GO

ALTER TABLE [dbo].[CourseInfo]  WITH CHECK ADD  CONSTRAINT [FK_CourseInfo_CommonCodeCountry] FOREIGN KEY([Country])
REFERENCES [dbo].[CommonCode] ([CodeId])
GO

ALTER TABLE [dbo].[CourseInfo] CHECK CONSTRAINT [FK_CourseInfo_CommonCodeCountry]
GO

ALTER TABLE [dbo].[CourseInfo]  WITH CHECK ADD  CONSTRAINT [FK_CourseInfo_CommonCodeCourseName] FOREIGN KEY([CourseName])
REFERENCES [dbo].[CommonCode] ([CodeId])
GO

ALTER TABLE [dbo].[CourseInfo] CHECK CONSTRAINT [FK_CourseInfo_CommonCodeCourseName]
GO

ALTER TABLE [dbo].[CourseInfo]  WITH CHECK ADD  CONSTRAINT [FK_CourseInfo_CommonCodeCourseType] FOREIGN KEY([CourseType])
REFERENCES [dbo].[CommonCode] ([CodeId])
GO

ALTER TABLE [dbo].[CourseInfo] CHECK CONSTRAINT [FK_CourseInfo_CommonCodeCourseType]
GO

ALTER TABLE [dbo].[CourseInfo]  WITH CHECK ADD  CONSTRAINT [FK_CourseInfo_CommonCodeLocation] FOREIGN KEY([Location])
REFERENCES [dbo].[CommonCode] ([CodeId])
GO

ALTER TABLE [dbo].[CourseInfo] CHECK CONSTRAINT [FK_CourseInfo_CommonCodeLocation]
GO


