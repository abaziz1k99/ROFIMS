-- NoteSheetSubject
-- Master list of note-sheet subjects, maintained per note-sheet type
-- (General / NewPosting / InterPosting). The identity Id doubles as the
-- per-type serial. Ex-BD Leave keeps its own CommonCode 'SubjectType' source.
-- NOTE: auto-migration is disabled (Program.cs); run this script manually.

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NoteSheetSubject')
BEGIN
    CREATE TABLE [dbo].[NoteSheetSubject] (
        [Id]                INT IDENTITY(1,1) NOT NULL,
        [NoteSheetType]     NVARCHAR(30)  NOT NULL,            -- General | NewPosting | InterPosting
        [SubjectEN]         NVARCHAR(500) NOT NULL,
        [SubjectBN]         NVARCHAR(500) NOT NULL,
        [Status]            BIT NOT NULL DEFAULT (1),          -- active / inactive

        -- Audit
        [IsDeleted]         BIT NOT NULL DEFAULT (0),
        [CreatedBy]         NVARCHAR(100) NOT NULL,
        [CreatedDate]       DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        [LastUpdatedBy]     NVARCHAR(100) NULL,
        [Lastupdate]        DATETIMEOFFSET NULL,

        CONSTRAINT [PK_NoteSheetSubject] PRIMARY KEY CLUSTERED ([Id])
    );
    CREATE INDEX [IX_NoteSheetSubject_Type_Id] ON [dbo].[NoteSheetSubject]([NoteSheetType], [Id]);
    CREATE INDEX [IX_NoteSheetSubject_Status] ON [dbo].[NoteSheetSubject]([Status]);
END
GO
