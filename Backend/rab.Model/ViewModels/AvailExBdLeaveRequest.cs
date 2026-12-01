namespace ViewModels;

public class AvailExBdLeaveRequest
{
    public int ExBdLeaveApplicationId { get; set; }
    public string AvailStatus { get; set; }
    public string AvailStartDate { get; set; }
    public string AvailEndDate { get; set; }
    public string Remarks { get; set; }
    public string CurrentUser { get; set; }
}
