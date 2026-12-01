namespace ViewModels;

public class AllocateRabIdRequest
{
    public List<int> EmployeeIds { get; set; }
}

public class AllocateRabIdResultItem
{
    public int EmployeeId { get; set; }
    public string RABID { get; set; }
    public string ErrorMessage { get; set; }
}
