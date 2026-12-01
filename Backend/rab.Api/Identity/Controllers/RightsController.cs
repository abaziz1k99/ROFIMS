using Data;
using Identity.Interfaces;
using Identity.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class RightsController : ControllerBase
    {
        private readonly IUserRightsService db;
        public RightsController(IUserRightsService _db) 
        {
            db = _db;
        }
        [HttpGet("{Email}")]
        public async Task<List<MenuItemDto>> GetUserMenu(string Email)
        {
            try
            {
                var data = await db.GetMenuTree(Email);
                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
