using System;
using System.Collections.Generic;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.RoleMenuPermission;
using Queries.RoleMenuPermission;
using Queries.Menu;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]

    public class RoleMenuPermissionController : ControllerBase
    {
        private readonly rab.Api.Services.ProfileSpecialViewService profilePermissions;
        private IMediator mediator;
        public RoleMenuPermissionController(IMediator _mediator, rab.Api.Services.ProfileSpecialViewService profilePermissions)
        {
            mediator = _mediator;
            this.profilePermissions = profilePermissions;
        }

        [HttpGet]
        public async Task<IQueryable<RoleMenuPermission>> GetAll()
        {
            var data = new GetAllRoleMenuPermission();
            return await mediator.Send(data);
        }

        [HttpGet("{Id}")]
        public async Task<IQueryable<RoleMenuPermission>> GetFilteredByKeysAsyn(Int64 Id)
        {
            var data = new GetRoleMenuPermissionOnKeys(Id);
            return await mediator.Send(data);
        }

        [HttpGet("{roleId}")]
        public async Task<IQueryable<RoleMenuPermission>> GetByRoleId(string roleId)
        {
            var data = new GetRoleMenuPermissionByRoleId(roleId);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] RoleMenuPermission model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertRoleMenuPermission(model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpPut]
        public async Task<ResultViewModel> UpdateAsyn([FromBody] RoleMenuPermission model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateRoleMenuPermission(model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] RoleMenuPermission model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateRoleMenuPermission(x => x.RoleId == model.RoleId && x.MenuId == model.MenuId, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{Id}")]
        public async Task<ResultViewModel> DeleteAsyn(Int64 Id)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteRoleMenuPermission(Id);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyProfilePermissions()
        {
            Response.Headers.CacheControl = "no-store";
            return Ok(new { canSpecialView = await profilePermissions.CanViewAsync() });
        }

        [HttpGet("{roleId}")]
        public async Task<IActionResult> GetUserMenus(string roleId)
        {
            var allMenusQuery = await mediator.Send(new GetAllMenu());
            var allMenus = allMenusQuery.ToList();

            var permsQuery = await mediator.Send(new GetRoleMenuPermissionByRoleId(roleId));
            var permissions = permsQuery.ToList();

            var permMap = permissions.ToDictionary(p => p.MenuId);
            var permittedMenuIds = new HashSet<int>(
                permissions.Where(p => p.CanView).Select(p => p.MenuId)
            );

            // Include parent menus so the tree hierarchy is intact
            var menuLookup = allMenus.ToDictionary(m => m.Id);
            var includedIds = new HashSet<int>(permittedMenuIds);
            foreach (var menuId in permittedMenuIds)
            {
                var current = menuLookup.GetValueOrDefault(menuId);
                while (current?.ParentMenuId != null)
                {
                    if (!includedIds.Add(current.ParentMenuId.Value)) break;
                    current = menuLookup.GetValueOrDefault(current.ParentMenuId.Value);
                }
            }

            var result = allMenus
                .Where(m => m.IsActive && m.IsVisible && includedIds.Contains(m.Id))
                .OrderBy(m => m.SortOrder)
                .Select(m => new UserMenuViewModel
                {
                    MenuId = m.Id,
                    MenuNameEn = m.MenuNameEn,
                    MenuNameBangla = m.MenuNameBangla,
                    ParentMenuId = m.ParentMenuId,
                    IconName = m.IconName,
                    MenuType = m.MenuType,
                    RouterName = m.RouterName,
                    ExactMatch = m.ExactMatch,
                    IsExternal = m.IsExternal,
                    Url = m.Url,
                    Target = m.Target,
                    SortOrder = m.SortOrder,
                    PermissionKey = m.PermissionKey,
                    CanView = permMap.ContainsKey(m.Id) && permMap[m.Id].CanView,
                    CanInsert = permMap.ContainsKey(m.Id) && permMap[m.Id].CanInsert,
                    CanUpdate = permMap.ContainsKey(m.Id) && permMap[m.Id].CanUpdate,
                    CanDelete = permMap.ContainsKey(m.Id) && permMap[m.Id].CanDelete,
                    CanSpecialView = permMap.ContainsKey(m.Id) && permMap[m.Id].IsActive && permMap[m.Id].CanSpecialView
                })
                .ToList();

            return Ok(result);
        }
    }
}
