namespace ViewModels;

public class ServingMemberPaginatedFilterRequest
{
    public Pagination Pagination { get; set; }
    public ServingMemberFilterRequest Filter { get; set; }
}
