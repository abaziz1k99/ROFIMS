namespace ViewModels;

public class EmployeeApprovedNoteSheetDto
{
    public int? NoteSheetId { get; set; }   // NULL → office order without a note sheet
    public string NoteSheetNo { get; set; }
    public string NoteSheetDate { get; set; }
    public string Subject { get; set; }
    public string FinalApprovalApprovedDate { get; set; }
    // Office Order info (null if not generated)
    public int? OfficeOrderId { get; set; }
    public string OfficeOrderLetterNo { get; set; }
    public string OfficeOrderLetterDate { get; set; }
    public string OfficeOrderStatus { get; set; }
}
