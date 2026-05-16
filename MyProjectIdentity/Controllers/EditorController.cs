using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MyProjectIdentity.Controllers;

[Authorize(Roles = "Admin,Manager,Editor")]
public class EditorController : Controller
{
    public IActionResult Content()
    {
        return View();
    }
}
