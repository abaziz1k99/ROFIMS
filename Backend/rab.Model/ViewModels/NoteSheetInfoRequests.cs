namespace ViewModels;

public class SubmitForApprovalRequest
{
    public int    NoteSheetId   { get; set; }
    public string LastUpdatedBy { get; set; }
}

public class ApproveDeclineBackRequest
{
    public int    NoteSheetId   { get; set; }
    public int    EmployeeId    { get; set; }
    public string Remark        { get; set; }
    public string LastUpdatedBy { get; set; }
}
