using Microsoft.AspNetCore.Mvc;

namespace MountFinalProject.Controllers;

public class AboutController : Controller
{
    public IActionResult Skiing() => View();
    public IActionResult Me() => View();
    public IActionResult Memories() => View();
}