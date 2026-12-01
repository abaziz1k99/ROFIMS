# nullable enable
namespace Identity.Models
{
    public class MenuItemDto
    {
        public string MenuId { get; set; } = string.Empty;  
        public string Title { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public string? Href { get; set; }
        public string? ParentId { get; set; }
        public List<MenuItemDto>? Children { get; set; }
    }
}
