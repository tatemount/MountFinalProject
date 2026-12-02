using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MountFinalProject.Data;

namespace MountFinalProject.Controllers;

public class ResortsController : Controller
{
    private readonly SkiContext _context;

    public ResortsController(SkiContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var resorts = await _context.Resorts.OrderBy(r => r.Name).ToListAsync();
        return View(resorts);
    }

    public async Task<IActionResult> Details(int id)
    {
        var resort = await _context.Resorts.FindAsync(id);
        if (resort == null) return NotFound();
        return View(resort);
    }
}