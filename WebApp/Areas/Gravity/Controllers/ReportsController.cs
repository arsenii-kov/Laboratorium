using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.Areas.Gravity.Controllers;

[Area("Gravity")]
public class ReportsController : Controller
{
    private readonly PublisherReportRepository _repo;

    public ReportsController(PublisherReportRepository repo)
    {
        _repo = repo;
    }

    public async Task<IActionResult> Index(string? search = null, int top = 20)
    {
        var stats = await _repo.GetStatsAsync(search, top);
        ViewBag.Search = search;
        ViewBag.Top = Math.Clamp(top, 1, 500);
        return View(stats);
    }
}
