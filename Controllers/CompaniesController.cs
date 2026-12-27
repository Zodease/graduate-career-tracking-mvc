using MezunKariyerTakip.Data;
using MezunKariyerTakip.Models;
using MezunKariyerTakip.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MezunKariyerTakip.Controllers;

/// <summary>
/// Admin tarafından şirket kayıtlarının yönetimi ve filtreleme işlemleri.
/// </summary>
[Authorize(Roles = AppConstants.RoleAdmin)]
public class CompaniesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CompaniesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Companies
    public async Task<IActionResult> Index(string? searchName, string? sector, string? city)
    {
        var query = _context.Companies
            .AsNoTracking()
            .Include(c => c.CareerRecords)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchName))
        {
            var term = searchName.Trim();
            query = query.Where(c => c.CompanyName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(sector))
        {
            query = query.Where(c => c.Sector == sector);
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(c => c.City == city);
        }

        var companies = await query
            .OrderBy(c => c.CompanyName)
            .ToListAsync();

        var dbSectors = await _context.Companies
            .Select(c => c.Sector)
            .Distinct()
            .ToListAsync();

        var dbCities = await _context.Companies
            .Select(c => c.City)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        var trComparer = StringComparer.Create(new System.Globalization.CultureInfo("tr-TR"), false);

        var model = new CompanyFilterViewModel
        {
            SearchName = searchName,
            Sector = sector,
            City = city,
            Companies = companies,
            Sectors = AppConstants.Sectors.Union(dbSectors).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().OrderBy(x => x, trComparer).ToList(),
            Cities = AppConstants.TurkishCities.Union(dbCities).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().OrderBy(x => x, trComparer).ToList()
        };

        return View(model);
    }

    // GET: Companies/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var company = await _context.Companies
            .AsNoTracking()
            .Include(c => c.CareerRecords.OrderByDescending(cr => cr.IsCurrentJob).ThenByDescending(cr => cr.StartDate))
                .ThenInclude(cr => cr.Graduate)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (company == null) return NotFound();

        return View(company);
    }

    // GET: Companies/Create
    public IActionResult Create()
    {
        return View(new Company());
    }

    // POST: Companies/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Company company)
    {
        if (!ModelState.IsValid)
        {
            return View(company);
        }

        company.CompanyName = company.CompanyName.Trim();
        company.City = company.City.Trim();
        company.Website = string.IsNullOrWhiteSpace(company.Website) ? null : company.Website.Trim();

        try
        {
            _context.Companies.Add(company);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{company.CompanyName} şirketi başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Şirket kaydedilirken bir veritabanı hatası oluştu.");
            return View(company);
        }
    }

    // GET: Companies/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var company = await _context.Companies.FindAsync(id);
        if (company == null) return NotFound();

        return View(company);
    }

    // POST: Companies/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Company company)
    {
        if (id != company.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            return View(company);
        }

        var existing = await _context.Companies.FindAsync(id);
        if (existing == null) return NotFound();

        existing.CompanyName = company.CompanyName.Trim();
        existing.Sector = company.Sector;
        existing.City = company.City.Trim();
        existing.Website = string.IsNullOrWhiteSpace(company.Website) ? null : company.Website.Trim();
        existing.Description = company.Description?.Trim();

        try
        {
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{existing.CompanyName} bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Şirket güncellenirken bir hata oluştu.");
            return View(company);
        }
    }

    // POST: Companies/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var company = await _context.Companies.FindAsync(id);
        if (company == null)
        {
            TempData["ErrorMessage"] = "Silinmek istenen şirket bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        // İlişkili kariyer kaydı kontrolü
        if (await _context.CareerRecords.AnyAsync(c => c.CompanyId == id))
        {
            TempData["ErrorMessage"] = $"'{company.CompanyName}' şirketine bağlı kariyer kayıtları olduğu için silinemez. Önce ilgili kariyer kayıtlarını silin veya başka bir şirkete taşıyın.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{company.CompanyName} şirketi başarıyla silindi.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = "Şirket silinirken veritabanı hatası oluştu.";
        }

        return RedirectToAction(nameof(Index));
    }
}
