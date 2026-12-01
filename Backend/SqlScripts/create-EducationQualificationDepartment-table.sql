-- EducationQualificationDepartment: join table mapping an EducationQualification
-- CommonCode row to one or more EducationalDepartment CommonCode rows.
-- The shared CommonCode table is NOT modified. Run once.

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = N'EducationQualificationDepartment')
BEGIN
    CREATE TABLE [dbo].[EducationQualificationDepartment]
    (
        [Id]                  INT                IDENTITY(1,1) NOT NULL,
        [QualificationCodeId] INT                NOT NULL,
        [DepartmentCodeId]    INT                NOT NULL,
        [OrgId]               INT                NOT NULL DEFAULT(0),
        [Status]              BIT                NOT NULL DEFAULT(1),
        [CreatedBy]           VARCHAR(100)       NOT NULL DEFAULT(''),
        [CreatedDate]         DATETIMEOFFSET(7)  NOT NULL DEFAULT(SYSDATETIMEOFFSET()),
        [LastUpdatedBy]       VARCHAR(100)       NOT NULL DEFAULT(''),
        [Lastupdate]          DATETIMEOFFSET(7)  NOT NULL DEFAULT(SYSDATETIMEOFFSET()),
        CONSTRAINT [PK_EducationQualificationDepartment] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UQ_EduQualDept_Qualification_Department] UNIQUE ([QualificationCodeId], [DepartmentCodeId])
    );

    -- Optional FKs to CommonCode.CodeId (both ends are CommonCode rows).
    -- Enable only if CommonCode.CodeId is the PK and you want referential integrity.
    -- ALTER TABLE [dbo].[EducationQualificationDepartment]
    --     ADD CONSTRAINT [FK_EduQualDept_Qualification] FOREIGN KEY ([QualificationCodeId]) REFERENCES [dbo].[CommonCode]([CodeId]);
    -- ALTER TABLE [dbo].[EducationQualificationDepartment]
    --     ADD CONSTRAINT [FK_EduQualDept_Department]    FOREIGN KEY ([DepartmentCodeId])    REFERENCES [dbo].[CommonCode]([CodeId]);

    CREATE INDEX [IX_EduQualDept_QualificationCodeId] ON [dbo].[EducationQualificationDepartment]([QualificationCodeId]);
END
GO
