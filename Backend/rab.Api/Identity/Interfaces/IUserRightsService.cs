using Identity.Models;

namespace Identity.Interfaces
{
    public interface IUserRightsService
    {
        Task<List<MenuItemDto>> GetMenuTree(string Email);
    }
}
