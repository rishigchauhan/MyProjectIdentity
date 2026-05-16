using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MyProjectIdentity.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class ManagerController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;

    public ManagerController(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users.ToListAsync();
        var userRoles = new List<(IdentityUser User, IList<string> Roles)>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            userRoles.Add((user, roles));
        }
        return View(userRoles);
    }
}
