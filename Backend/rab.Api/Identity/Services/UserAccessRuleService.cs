#nullable disable
using Data;
using Identity.Interfaces;
using Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ViewModels;

namespace Services
{
    /// <summary>
    /// Single source of truth for user-management permissions (see USER-MANAGEMENT-ACCESS-PLAN.md).
    /// Strict: no rule = no access. Registered scoped, so a caller's rules are loaded at most once per request.
    /// </summary>
    public class UserAccessRuleService : IUserAccessRuleService
    {
        /// <summary>Menu RouterName of the Roles page (stored with a leading slash).</summary>
        private const string RolesPageRoute = "/identity/roles";

        private readonly ApplicationDbContext _db;
        private readonly rab.Models.Entity _entity;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly Dictionary<string, ApplicationRole> _callerRoles = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<RoleUserAccessRule>> _callerRules = new(StringComparer.OrdinalIgnoreCase);

        public UserAccessRuleService(ApplicationDbContext db, rab.Models.Entity entity, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _db = db;
            _entity = entity;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        private async Task<ApplicationRole> LoadCallerRoleAsync(string callerEmail)
        {
            if (string.IsNullOrWhiteSpace(callerEmail)) return null;
            if (_callerRoles.TryGetValue(callerEmail, out var cached)) return cached;

            ApplicationRole role = null;
            var caller = await _userManager.FindByEmailAsync(callerEmail);
            if (caller != null && !string.IsNullOrWhiteSpace(caller.RoleName))
            {
                role = await _roleManager.FindByNameAsync(caller.RoleName);
            }
            _callerRoles[callerEmail] = role;
            return role;
        }

        private async Task<List<RoleUserAccessRule>> LoadCallerRulesAsync(string callerEmail)
        {
            if (string.IsNullOrWhiteSpace(callerEmail)) return new List<RoleUserAccessRule>();
            if (_callerRules.TryGetValue(callerEmail, out var cached)) return cached;

            var rules = new List<RoleUserAccessRule>();
            var role = await LoadCallerRoleAsync(callerEmail);
            if (role != null)
            {
                rules = await _db.RoleUserAccessRules.AsNoTracking()
                    .Where(r => r.RoleId == role.Id)
                    .ToListAsync();
            }
            _callerRules[callerEmail] = rules;
            return rules;
        }

        public async Task<(bool CanView, bool CanInsert, bool CanUpdate)> GetRolesPagePermissionAsync(string callerEmail)
        {
            var role = await LoadCallerRoleAsync(callerEmail);
            if (role == null) return (false, false, false);

            // Same page the sidebar/route guard use; tolerate the RouterName being stored with or without slashes.
            var menuIds = await _entity.Menu.AsNoTracking()
                .Where(m => m.IsActive &&
                    (m.RouterName == RolesPageRoute || m.RouterName == "identity/roles" || m.RouterName == RolesPageRoute + "/"))
                .Select(m => m.Id)
                .ToListAsync();
            if (menuIds.Count == 0) return (false, false, false);

            var flags = await _entity.RoleMenuPermission.AsNoTracking()
                .Where(p => p.RoleId == role.Id && menuIds.Contains(p.MenuId) && p.IsActive)
                .Select(p => new { p.CanView, p.CanInsert, p.CanUpdate })
                .ToListAsync();
            return (flags.Any(f => f.CanView), flags.Any(f => f.CanInsert), flags.Any(f => f.CanUpdate));
        }

        public async Task<bool> CanAsync(string callerEmail, string targetRoleName, UserAccessAction action)
        {
            var rules = await LoadCallerRulesAsync(callerEmail);
            if (rules.Count == 0) return false;
            if (rules.Any(r => r.TargetRoleId == RoleUserAccessRule.AllRoles && r.Allows(action))) return true;

            if (string.IsNullOrWhiteSpace(targetRoleName)) return false;
            var target = await _roleManager.FindByNameAsync(targetRoleName);
            return target != null && rules.Any(r => r.TargetRoleId == target.Id && r.Allows(action));
        }

        public async Task<bool> CanForUserIdAsync(string callerEmail, string targetUserId, params UserAccessAction[] anyOf)
        {
            if (string.IsNullOrWhiteSpace(targetUserId) || anyOf == null || anyOf.Length == 0) return false;
            var user = await _userManager.FindByIdAsync(targetUserId);
            if (user == null) return false;
            foreach (var action in anyOf)
            {
                if (await CanAsync(callerEmail, user.RoleName, action)) return true;
            }
            return false;
        }

        public async Task<bool> HasFullAccessAsync(string callerEmail)
        {
            var rules = await LoadCallerRulesAsync(callerEmail);
            return rules.Any(r => r.IsFullAccess);
        }

        public async Task<HashSet<string>> GetRoleNamesWithAsync(string callerEmail, UserAccessAction action)
        {
            var rules = await LoadCallerRulesAsync(callerEmail);
            if (rules.Any(r => r.TargetRoleId == RoleUserAccessRule.AllRoles && r.Allows(action))) return null;

            var ids = rules
                .Where(r => r.TargetRoleId != RoleUserAccessRule.AllRoles && r.Allows(action))
                .Select(r => r.TargetRoleId)
                .ToList();
            if (ids.Count == 0) return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var names = await _roleManager.Roles
                .Where(r => ids.Contains(r.Id))
                .Select(r => r.Name)
                .ToListAsync();
            return new HashSet<string>(names, StringComparer.OrdinalIgnoreCase);
        }

        public async Task<MyUserAccessRulesModel> GetRulesForCallerAsync(string callerEmail)
        {
            var rules = await LoadCallerRulesAsync(callerEmail);
            return new MyUserAccessRulesModel
            {
                HasFullUserAccess = rules.Any(r => r.IsFullAccess),
                Rules = rules.Select(UserAccessRuleModel.From).ToList()
            };
        }

        public async Task<List<RoleUserAccessRulesModel>> GetAllRulesAsync()
        {
            var rows = await _db.RoleUserAccessRules.AsNoTracking().ToListAsync();
            return rows
                .GroupBy(r => r.RoleId)
                .Select(g => new RoleUserAccessRulesModel
                {
                    RoleId = g.Key,
                    Rules = g.Select(UserAccessRuleModel.From).ToList()
                })
                .ToList();
        }

        public async Task<Responses> ReplaceRulesAsync(string roleId, IEnumerable<UserAccessRuleModel> rules, string callerEmail)
        {
            var knownRoleIds = (await _roleManager.Roles.Select(r => r.Id).ToListAsync()).ToHashSet();
            if (string.IsNullOrWhiteSpace(roleId) || !knownRoleIds.Contains(roleId))
            {
                return Fail("404", "Role not found.");
            }

            // Normalise: drop unknown targets, merge duplicates, any action implies View, drop empty rows.
            var merged = new Dictionary<string, RoleUserAccessRule>();
            foreach (var m in rules ?? Enumerable.Empty<UserAccessRuleModel>())
            {
                var target = m?.TargetRoleId?.Trim();
                if (string.IsNullOrEmpty(target)) continue;
                if (target != RoleUserAccessRule.AllRoles && !knownRoleIds.Contains(target)) continue;

                if (!merged.TryGetValue(target, out var row))
                {
                    row = new RoleUserAccessRule { RoleId = roleId, TargetRoleId = target };
                    merged[target] = row;
                }
                row.CanView |= m.CanView;
                row.CanCreate |= m.CanCreate;
                row.CanEdit |= m.CanEdit;
                row.CanDisable |= m.CanDisable;
                row.CanResetPassword |= m.CanResetPassword;
                row.CanForceLogout |= m.CanForceLogout;
            }
            foreach (var row in merged.Values)
            {
                if (row.CanCreate || row.CanEdit || row.CanDisable || row.CanResetPassword || row.CanForceLogout)
                    row.CanView = true;
            }
            var wanted = merged.Values.Where(r => r.CanView).ToList();

            // Upsert in place (avoids delete+insert ordering issues on the unique RoleId+TargetRoleId index).
            var existing = await _db.RoleUserAccessRules.Where(r => r.RoleId == roleId).ToListAsync();
            var now = DateTime.UtcNow;
            foreach (var old in existing.Where(e => !merged.ContainsKey(e.TargetRoleId) || !merged[e.TargetRoleId].CanView))
            {
                _db.RoleUserAccessRules.Remove(old);
            }
            foreach (var w in wanted)
            {
                var old = existing.FirstOrDefault(e => e.TargetRoleId == w.TargetRoleId);
                if (old == null)
                {
                    w.UpdatedBy = callerEmail;
                    w.UpdatedAt = now;
                    _db.RoleUserAccessRules.Add(w);
                    continue;
                }
                if (old.CanView != w.CanView || old.CanCreate != w.CanCreate || old.CanEdit != w.CanEdit ||
                    old.CanDisable != w.CanDisable || old.CanResetPassword != w.CanResetPassword || old.CanForceLogout != w.CanForceLogout)
                {
                    old.CanView = w.CanView;
                    old.CanCreate = w.CanCreate;
                    old.CanEdit = w.CanEdit;
                    old.CanDisable = w.CanDisable;
                    old.CanResetPassword = w.CanResetPassword;
                    old.CanForceLogout = w.CanForceLogout;
                    old.UpdatedBy = callerEmail;
                    old.UpdatedAt = now;
                }
            }
            await _db.SaveChangesAsync();
            _callerRules.Clear();

            return new Responses
            {
                IsSuccess = true,
                ReturnCode = "200",
                Message = "User management access saved.",
                Success = "Successful"
            };
        }

        private static Responses Fail(string code, string message) => new()
        {
            IsSuccess = false,
            ReturnCode = code,
            Message = message,
            Success = "Failed"
        };
    }
}
