using System.Security.Claims;
using MezunKariyerTakip.Data;
using MezunKariyerTakip.Models;
using MezunKariyerTakip.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MezunKariyerTakip.Controllers;

/// <summary>
/// İş ve staj ilanları panosu (Admin yönetimi + Mezun görüntüleme ve başvuru).
/// </summary>
[Authorize]
public class JobPostingsController : Controller
{
    private readonly ApplicationDbContext _context;

    public JobPostingsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, string? department, string? city, string? employmentType)
    {
        var isAdmin = User.IsInRole(AppConstants.RoleAdmin);

        var query = _context.JobPostings
            .AsNoTracking()
            .Include(j => j.Company)
            .Include(j => j.Applications)
            .AsQueryable();

        if (!isAdmin)
        {
            query = query.Where(j => j.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(j =>
                j.Title.Contains(term) ||
                j.Description.Contains(term) ||
                (j.Company != null && j.Company.CompanyName.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            query = query.Where(j => j.Department == department);
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(j => j.City == city);
        }

        if (!string.IsNullOrWhiteSpace(employmentType))
        {
            query = query.Where(j => j.EmploymentType == employmentType);
        }

        var postings = await query
            .OrderByDescending(j => j.IsActive)
            .ThenByDescending(j => j.CreatedAt)
            .ToListAsync();

        var appliedIds = new HashSet<int>();
        if (!isAdmin)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var graduateId = await _context.Graduates
                .Where(g => g.UserId == userId)
                .Select(g => g.Id)
                .FirstOrDefaultAsync();

            if (graduateId > 0)
            {
                appliedIds = (await _context.JobApplications
                    .Where(a => a.GraduateId == graduateId)
                    .Select(a => a.JobPostingId)
                    .ToListAsync()).ToHashSet();
            }
        }

        return View(new JobPostingIndexViewModel
        {
            SearchTerm = searchTerm,
            Department = department,
            City = city,
            EmploymentType = employmentType,
            Postings = postings,
            AppliedPostingIds = appliedIds
        });
    }

    [HttpGet]
    [Authorize(Roles = AppConstants.RoleAdmin)]
    public async Task<IActionResult> Create()
    {
        var companies = await _context.Companies
            .OrderBy(c => c.CompanyName)
            .Select(c => new { c.Id, c.CompanyName })
            .ToListAsync();

        return View(new JobPostingCreateViewModel
        {
            Companies = new SelectList(companies, "Id", "CompanyName")
        });
    }

    [HttpPost]
    [Authorize(Roles = AppConstants.RoleAdmin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(JobPostingCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var companies = await _context.Companies
                .OrderBy(c => c.CompanyName)
                .Select(c => new { c.Id, c.CompanyName })
                .ToListAsync();
            model.Companies = new SelectList(companies, "Id", "CompanyName", model.CompanyId);
            return View(model);
        }

        var posting = new JobPosting
        {
            Title = model.Title.Trim(),
            CompanyId = model.CompanyId,
            Department = string.IsNullOrWhiteSpace(model.Department) ? null : model.Department,
            EmploymentType = model.EmploymentType,
            City = model.City,
            Description = model.Description.Trim(),
            ApplicationUrl = string.IsNullOrWhiteSpace(model.ApplicationUrl) ? null : model.ApplicationUrl.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
        };

        _context.JobPostings.Add(posting);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Yeni iş/staj ilanı başarıyla yayınlandı.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = AppConstants.RoleMezun)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(int id, string? note)
    {
        var posting = await _context.JobPostings.FirstOrDefaultAsync(j => j.Id == id && j.IsActive);
        if (posting == null)
        {
            TempData["ErrorMessage"] = "İlan bulunamadı veya yayından kaldırılmış.";
            return RedirectToAction(nameof(Index));
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var graduate = await _context.Graduates.FirstOrDefaultAsync(g => g.UserId == userId);
        if (graduate == null)
        {
            TempData["ErrorMessage"] = "Başvuru yapabilmek için mezun profiliniz bulunmalıdır.";
            return RedirectToAction(nameof(Index));
        }

        var alreadyApplied = await _context.JobApplications
            .AnyAsync(a => a.JobPostingId == id && a.GraduateId == graduate.Id);

        if (alreadyApplied)
        {
            TempData["ErrorMessage"] = "Bu ilana zaten başvurdunuz.";
            return RedirectToAction(nameof(Index));
        }

        _context.JobApplications.Add(new JobApplication
        {
            JobPostingId = id,
            GraduateId = graduate.Id,
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
            AppliedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"'{posting.Title}' ilanına başvurunuz alındı.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = AppConstants.RoleAdmin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var posting = await _context.JobPostings.FindAsync(id);
        if (posting != null)
        {
            posting.IsActive = !posting.IsActive;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = posting.IsActive ? "İlan tekrar yayına alındı." : "İlan pasife alındı.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = AppConstants.RoleAdmin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var posting = await _context.JobPostings.FindAsync(id);
        if (posting != null)
        {
            _context.JobPostings.Remove(posting);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "İlan silindi.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = AppConstants.RoleAdmin)]
    public async Task<IActionResult> Applications(int id)
    {
        var posting = await _context.JobPostings
            .AsNoTracking()
            .Include(j => j.Company)
            .Include(j => j.Applications)
                .ThenInclude(a => a.Graduate)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (posting == null) return NotFound();

        return View(posting);
    }
}
