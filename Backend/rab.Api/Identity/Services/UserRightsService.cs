using Identity.Interfaces;
using Identity.Models;
using Microsoft.EntityFrameworkCore;


namespace Identity.Services
{
    public class UserRightsService : IUserRightsService
    {
        private readonly IdentityDB _context;
        public UserRightsService(IdentityDB context)
        {
            _context = context;
        }
        public async Task<List<MenuItemDto>> GetMenuTree(string Email)
        {
            var userRoles = _context.UserRoles.Where(x => x.Email == Email).First();
            var userRights = await _context.UserRights
                .Where(x => x.GroupName.ToUpper() == userRoles.RoleName.ToUpper() && x.IsEnabled == true)
                .OrderBy(x => x.FirstLevel)
                .ThenBy(x => x.SecondLevel)
                .ThenBy(x => x.ThirdLevel)
                .Select(x => new MenuItemDto
                {
                    MenuId = x.MenuId,
                    Title = x.MenuObjectName,
                    Href = x.UrlLink,
                    Icon = x.Icon,
                    ParentId = x.ParentId
                })
                .ToListAsync();
            var MenuTree = BuildTree(userRights,"");
            return MenuTree;
        }
        protected List<MenuItemDto> BuildTree(List<MenuItemDto> items, string parentId = null)
        {
            return items
                .Where(item => item.ParentId == parentId)
                .Select(item => new MenuItemDto
                {
                    MenuId = item.MenuId,
                    Title = item.Title,
                    Icon = item.Icon,
                    Href = item.Href,
                    ParentId = item.ParentId,
                    // Recursive call to get children of the current node
                    Children = BuildTree(items, item.MenuId)
                })
                .ToList();
        }

    }
}
