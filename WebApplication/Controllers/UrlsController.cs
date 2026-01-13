using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.Data;
using WebApplication.Models;

[Authorize]
public class UrlsController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public UrlsController(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }
    public async Task<IActionResult> Index(string search, int pg = 1)
    {
        var userId = _userManager.GetUserId(User);
        var query = _context.Urls.Where(u => u.UserId == userId);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(u => u.Title.Contains(search) || u.OriginalUrl.Contains(search));

        const int pageSize = 5;
        var totalItems = await query.CountAsync();
        var pager = new Pager(totalItems, pg, pageSize);
        var data = await query.Skip((pg - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.Pager = pager;
        ViewBag.Search = search;
        return View(data);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UrlItem model)
    {
        var userId = _userManager.GetUserId(User);

        if (await _context.Urls.CountAsync(u => u.UserId == userId) >= 5)
        {
            ModelState.AddModelError("", "Limit reached: You can only have 5 URLs.");
            return View(model);
        }
        model.UserId = userId;
        model.ShortCode = Guid.NewGuid().ToString().Substring(0, 6);
        model.CreatedAt = DateTime.Now;

        ModelState.Remove("UserId");
        ModelState.Remove("ShortCode");

        if (ModelState.IsValid)
        {
            _context.Urls.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index)); 
        }
        return View(model);
    }

    [AllowAnonymous]
    public async Task<IActionResult> RedirectToLong(string code)
    {
        var urlItem = await _context.Urls.FirstOrDefaultAsync(u => u.ShortCode == code);
        if (urlItem == null) return NotFound();

        return Redirect(urlItem.OriginalUrl);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var url = await _context.Urls.FindAsync(id);
        if (url != null && url.UserId == _userManager.GetUserId(User))
        {
            _context.Urls.Remove(url);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}