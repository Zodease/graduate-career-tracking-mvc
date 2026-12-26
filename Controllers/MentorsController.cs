using MezunKariyerTakip.Data;
using MezunKariyerTakip.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MezunKariyerTakip.Controllers;

/// <summary>
/// Mezun ağı ve gönüllü mentorluk rehberi.
/// </summary>
[Authorize]
public class MentorsController : Controller
{
    private readonly ApplicationDbContext _context;

    public MentorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, string? department, string? city)
    {
        var query = _context.Graduates
            .AsNoTracking()
            .Include(g => g.CareerRecords)
                .ThenInclude(c => c.Company)
            .Where(g => g.IsMentor);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(g =>
                g.FullName.Contains(term) ||
                (g.MentorTopics != null && g.MentorTopics.Contains(term)) ||
                g.CareerRecords.Any(c => c.IsCurrentJob && c.Company != null && c.Company.CompanyName.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            query = query.Where(g => g.Department == department);
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(g => g.City == city);
        }

        var mentors = await query
            .OrderBy(g => g.FullName)
            .ToListAsync();

        ViewBag.SearchTerm = searchTerm;
        ViewBag.Department = department;
        ViewBag.City = city;

        return View(mentors);
    }
}
