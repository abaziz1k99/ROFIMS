using System.Collections.Generic;

namespace ViewModels
{
    /// <summary>Read DTO for the NoteSheetSubject basic-setup grid / dropdowns.</summary>
    public class NoteSheetSubjectDto
    {
        public int Id { get; set; }
        public string NoteSheetType { get; set; }
        public string SubjectEN { get; set; }
        public string SubjectBN { get; set; }
        public bool Status { get; set; }
        public string SubjectCategory { get; set; }
    }

    /// <summary>Paged result for the NoteSheetSubject grid.</summary>
    public class PagedNoteSheetSubjectResult
    {
        public List<NoteSheetSubjectDto> Items { get; set; } = new();
        public int Total { get; set; }
    }
}
