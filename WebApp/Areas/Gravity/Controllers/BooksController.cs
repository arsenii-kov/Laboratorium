using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApp.Gravity.Data;
using WebApp.Gravity.Models;
using WebApp.Models;

namespace WebApp.Areas.Gravity.Controllers;

[Area("Gravity")]
public class BooksController : Controller
{
    private readonly GravityContext _context;

    public BooksController(GravityContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int page = 1, string? search = null)
    {
        const int pageSize = 20;
        IQueryable<WebApp.Gravity.Models.Book> q = _context.Books.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            q = q.Where(b => EF.Functions.Like(b.Title!, pattern) ||
                             b.Authors.Any(a => EF.Functions.Like(a.AuthorName!, pattern)));
        }

        var total = await q.CountAsync();
        page = Math.Clamp(page, 1, Math.Max(1, (int)Math.Ceiling(total / (double)pageSize)));
        var items = await q
            .Include(b => b.Language)
            .Include(b => b.Publisher)
            .Include(b => b.Authors)
            .OrderBy(b => b.Title)
            .ThenBy(b => b.BookId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsSplitQuery()
            .ToListAsync();

        ViewBag.Search = search;
        return View(new PagedResult<WebApp.Gravity.Models.Book>(items, page, pageSize, total));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var book = await _context.Books
            .AsNoTrackingWithIdentityResolution()
            .Include(b => b.Language)
            .Include(b => b.Publisher)
            .Include(b => b.Authors).ThenInclude(a => a.Books)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.BookId == id);
        if (book == null)
        {
            return NotFound();
        }

        var orderStats = await _context.OrderLines
            .Where(ol => ol.BookId == id)
            .GroupBy(ol => ol.BookId)
            .Select(g => new { Count = g.Count(), AvgPrice = g.Average(ol => ol.Price) })
            .FirstOrDefaultAsync();
        ViewBag.OrderCount = orderStats?.Count ?? 0;
        ViewBag.AvgOrderPrice = orderStats?.AvgPrice;

        return View(book);
    }

    public IActionResult Create()
    {
        PopulateSelectLists();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Isbn13,LanguageId,NumPages,PublicationDate,PublisherId")] WebApp.Gravity.Models.Book book)
    {
        if (ModelState.IsValid)
        {
            _context.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        PopulateSelectLists(book.LanguageId, book.PublisherId);
        return View(book);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var book = await _context.Books
            .Include(b => b.Authors)
            .FirstOrDefaultAsync(b => b.BookId == id);
        if (book == null)
        {
            return NotFound();
        }
        PopulateSelectLists(book.LanguageId, book.PublisherId);
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("BookId,Title,Isbn13,LanguageId,NumPages,PublicationDate,PublisherId")] WebApp.Gravity.Models.Book book)
    {
        if (id != book.BookId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(book);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(book.BookId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        PopulateSelectLists(book.LanguageId, book.PublisherId);
        book.Authors = await _context.Books
            .Where(b => b.BookId == id)
            .SelectMany(b => b.Authors)
            .ToListAsync();
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAuthor(int bookId, int authorId)
    {
        var book = await _context.Books
            .Include(b => b.Authors)
            .FirstOrDefaultAsync(b => b.BookId == bookId);
        if (book == null)
        {
            return NotFound();
        }

        var author = book.Authors.FirstOrDefault(a => a.AuthorId == authorId);
        if (author != null)
        {
            book.Authors.Remove(author);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Odpięto autora „{author.AuthorName}”.";
        }

        return RedirectToAction(nameof(Edit), new { id = bookId });
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var book = await _context.Books
            .Include(b => b.Language)
            .Include(b => b.Publisher)
            .FirstOrDefaultAsync(m => m.BookId == id);
        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _context.Books
            .Include(b => b.Authors)
            .FirstOrDefaultAsync(b => b.BookId == id);
        if (book == null)
        {
            return NotFound();
        }

        book.Authors.Clear();
        _context.Books.Remove(book);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = $"Nie można usunąć książki „{book.Title}” – występuje w zamówieniach.";
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["Success"] = $"Usunięto książkę „{book.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    private void PopulateSelectLists(int? languageId = null, int? publisherId = null)
    {
        ViewData["LanguageId"] = new SelectList(
            _context.BookLanguages.AsNoTracking().OrderBy(l => l.LanguageName),
            "LanguageId", "LanguageName", languageId);
        ViewData["PublisherId"] = new SelectList(
            _context.Publishers.AsNoTracking().OrderBy(p => p.PublisherName),
            "PublisherId", "PublisherName", publisherId);
    }

    private bool BookExists(int id)
    {
        return _context.Books.Any(e => e.BookId == id);
    }
}
