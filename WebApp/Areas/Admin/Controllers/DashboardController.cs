using Microsoft.AspNetCore.Mvc;
using WebApp.Middleware;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    private readonly RequestStats _stats;
    private readonly IBookService _books;
    private readonly PublisherReportRepository _publisherReport;

    public DashboardController(RequestStats stats, IBookService books, PublisherReportRepository publisherReport)
    {
        _stats = stats;
        _books = books;
        _publisherReport = publisherReport;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.BooksCount = await _books.GetCountAsync();
        ViewBag.AuthorsCount = AuthorStoreMemory.Authors.Count;
        ViewBag.TotalRequests = _stats.Total;
        ViewBag.TopPaths = _stats.GetTopPaths(5);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MergePublishers(int fromId, int toId)
    {
        try
        {
            int moved = await _publisherReport.MergePublishersAsync(fromId, toId);
            TempData["Success"] = $"Scalono wydawcę #{fromId} do #{toId}. Przeniesiono książek: {moved}.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
