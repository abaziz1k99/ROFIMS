using System;

namespace ViewModels;

/// <summary>Filter criteria for leave application list (Search by ID, Leave Type, Date range).</summary>
public class LeaveApplicationFilterRequest
{
    public string RabId { get; set; }
    public string ServiceId { get; set; }
    public int? LeaveTypeId { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
}
