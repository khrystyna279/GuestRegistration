using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GuestRegistration.Mvc.Controllers;
[AllowAnonymous]
public sealed class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();
    [ResponseCache(NoStore=true, Location=ResponseCacheLocation.None)]
    public IActionResult Error()
    { Response.StatusCode = StatusCodes.Status503ServiceUnavailable; return View(); }
}
