using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Threading.Tasks;
using Data.Entities;
using AICompare.ViewModels;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace AICompare.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoleController(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        // Display all roles
        public IActionResult Index()
        {
            var roles = _roleManager.Roles.ToList();
            return View(roles);
        }

        // Create role page
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Process create role request
        [HttpPost]
        public async Task<IActionResult> Create(CreateRoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                var identityRole = new IdentityRole
                {
                    Name = model.RoleName
                };

                var result = await _roleManager.CreateAsync(identityRole);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return View(model);
        }

        // Edit role page
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);

            if (role == null)
            {
                ViewBag.ErrorMessage = $"Role with ID {id} not found";
                return View("NotFound");
            }

            var model = new EditRoleViewModel
            {
                Id = role.Id,
                RoleName = role.Name
            };

            // Get all users in this role
            var allUsers = await _userManager.Users.ToListAsync();
            
            foreach (var user in allUsers)
            {
                if (await _userManager.IsInRoleAsync(user, role.Name))
                {
                    model.Users.Add(user.UserName);
                }
            }

            return View(model);
        }

        // Process edit role request
        [HttpPost]
        public async Task<IActionResult> Edit(EditRoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                var role = await _roleManager.FindByIdAsync(model.Id);

                if (role == null)
                {
                    ViewBag.ErrorMessage = $"Role with ID {model.Id} not found";
                    return View("NotFound");
                }
                else
                {
                    role.Name = model.RoleName;
                    var result = await _roleManager.UpdateAsync(role);

                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index");
                    }

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }

            return View(model);
        }

        // Display users list to add to role
        [HttpGet]
        public async Task<IActionResult> EditUsersInRole(string roleId, string id)
        {
            // 如果roleId为空但id不为空，使用id作为roleId
            if (string.IsNullOrEmpty(roleId) && !string.IsNullOrEmpty(id))
            {
                roleId = id;
            }
            
            ViewBag.RoleId = roleId;

            ViewBag.DebugRoleId = $"查询的角色ID是: {roleId}";
            var allRoles = _roleManager.Roles.ToList();
            var debugRoleInfo = new List<string>();
            foreach (var r in allRoles)
            {
                debugRoleInfo.Add($"角色ID: {r.Id}, 角色名: {r.Name}");
            }
            ViewBag.AllRoles = debugRoleInfo;
            
            var role = await _roleManager.FindByIdAsync(roleId);
            
            if (role == null)
            {
                role = await _roleManager.FindByNameAsync(roleId);
                
                if (role == null && allRoles.Any())
                {
                    foreach (var r in allRoles)
                    {
                        if (r.Id.Contains(roleId) || roleId.Contains(r.Id))
                        {
                            role = r;
                            break;
                        }
                    }
                }
            }
            
            if (role == null)
            {
                ViewBag.ErrorMessage = $"Role with ID {roleId} not found";
                return View("NotFound");
            }

            var model = new List<UserRoleViewModel>();
            var allUsers = await _userManager.Users.ToListAsync();

            foreach (var user in allUsers)
            {
                var userRoleViewModel = new UserRoleViewModel
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    IsSelected = await _userManager.IsInRoleAsync(user, role.Name)
                };

                model.Add(userRoleViewModel);
            }

            return View(model);
        }

        // Process user role changes
        [HttpPost]
        public async Task<IActionResult> EditUsersInRole(List<UserRoleViewModel> model, string roleId, string id)
        {
            // 如果roleId为空但id不为空，使用id作为roleId
            if (string.IsNullOrEmpty(roleId) && !string.IsNullOrEmpty(id))
            {
                roleId = id;
            }
            
            var role = await _roleManager.FindByIdAsync(roleId);
            
            // 如果找不到角色，尝试通过名称查找（可能URL中传递的是角色名称而不是ID）
            if (role == null)
            {
                // 尝试按角色名称查找
                role = await _roleManager.FindByNameAsync(roleId);
                
                // 尝试查找与传递的ID最相似的角色ID
                if (role == null)
                {
                    var allRoles = _roleManager.Roles.ToList();
                    if (allRoles.Any())
                    {
                        foreach (var r in allRoles)
                        {
                            if (r.Id.Contains(roleId) || roleId.Contains(r.Id))
                            {
                                role = r;
                                break;
                            }
                        }
                    }
                }
            }

            if (role == null)
            {
                ViewBag.ErrorMessage = $"Role with ID {roleId} not found";
                return View("NotFound");
            }

            for (int i = 0; i < model.Count; i++)
            {
                var user = await _userManager.FindByIdAsync(model[i].UserId);

                if (model[i].IsSelected && !(await _userManager.IsInRoleAsync(user, role.Name)))
                {
                    await _userManager.AddToRoleAsync(user, role.Name);
                }
                else if (!model[i].IsSelected && await _userManager.IsInRoleAsync(user, role.Name))
                {
                    await _userManager.RemoveFromRoleAsync(user, role.Name);
                }
            }

            return RedirectToAction("Edit", new { Id = roleId });
        }

        // Role deletion
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);

            if (role == null)
            {
                ViewBag.ErrorMessage = $"Role with ID {id} not found";
                return View("NotFound");
            }

            try
            {
                var result = await _roleManager.DeleteAsync(role);
                
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View("Index");
            }
            catch (System.Exception)
            {
                ViewBag.ErrorMessage = $"Role {role.Name} is in use and cannot be deleted";
                return View("Error");
            }
        }
    }
} 