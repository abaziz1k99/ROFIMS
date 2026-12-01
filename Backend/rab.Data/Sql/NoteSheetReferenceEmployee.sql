-- Table: NoteSheetReferenceEmployee
-- Stores reference employees tagged to a general notesheet (many-to-many).
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NoteSheetReferenceEmployee')
BEGIN
    CREATE TABLE [dbo].[NoteSheetReferenceEmployee](
        [Id]             [int] IDENTITY(1,1) NOT NULL,
        [NoteSheetId]    [int] NOT NULL,
        [EmployeeId]     [int] NOT NULL,
        [CreatedBy]      [varchar](100) NOT NULL,
        [CreatedDate]    [datetimeoffset](7) NOT NULL,
        [LastUpdatedBy]  [varchar](100) NOT NULL,
        [Lastupdate]     [datetimeoffset](7) NOT NULL,
        CONSTRAINT [PK_NoteSheetReferenceEmployee] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_NoteSheetRefEmp_NoteSheet] FOREIGN KEY ([NoteSheetId]) REFERENCES [dbo].[NoteSheetInfo]([NoteSheetId]),
        CONSTRAINT [FK_NoteSheetRefEmp_Employee] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeInfo]([EmployeeID])
    );
    ALTER TABLE [dbo].[NoteSheetReferenceEmployee] ADD CONSTRAINT [DF_NoteSheetRefEmp_CreatedDate] DEFAULT (sysdatetimeoffset()) FOR [CreatedDate];
    ALTER TABLE [dbo].[NoteSheetReferenceEmployee] ADD CONSTRAINT [DF_NoteSheetRefEmp_Lastupdate] DEFAULT (sysdatetimeoffset()) FOR [Lastupdate];
    CREATE NONCLUSTERED INDEX [IX_NoteSheetRefEmp_NoteSheetId] ON [dbo].[NoteSheetReferenceEmployee]([NoteSheetId]);
    CREATE UNIQUE NONCLUSTERED INDEX [UX_NoteSheetRefEmp_Sheet_Emp] ON [dbo].[NoteSheetReferenceEmployee]([NoteSheetId], [EmployeeId]);
    PRINT 'Table NoteSheetReferenceEmployee created.';
END
ELSE
    PRINT 'Table NoteSheetReferenceEmployee already exists.';
GO
