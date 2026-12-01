namespace ViewModels;

public class MovementInfoPaginatedFilterRequest
{
    public Pagination Pagination { get; set; }
    public MovementInfoFilterRequest Filter { get; set; }
}
