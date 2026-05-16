using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MyProjectIdentity.Controllers;

[Authorize]
public class ViewerController : Controller
{
    public IActionResult Reports()
    {
        return View();
    }
}
