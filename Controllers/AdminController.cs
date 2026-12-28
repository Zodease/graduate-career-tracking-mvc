using MezunKariyerTakip.Data;
using MezunKariyerTakip.Models;
using MezunKariyerTakip.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MezunKariyerTakip.Controllers;

/// <summary>
/// Admin yönetim paneli ve istatistik/raporlama denetleyicisi.
/// </summary>
[Authorize(Roles = AppConstants.RoleAdmin)]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var graduates = await _context.Graduates
            .AsNoTracking()
            .ToListAsync();

        var totalGraduates = graduates.Count;
        var totalCompanies = await _context.Companies.CountAsync();
        var totalCareerRecords = await _context.CareerRecords.CountAsync();

        var employedCount = graduates.Count(g =>
            g.EmploymentStatus == "Çalışıyor" ||
            g.EmploymentStatus == "Serbest Çalışıyor");

        var jobSeekingCount = graduates.Count(g => g.EmploymentStatus == "İş Arıyor");

        var employmentRate = totalGraduates > 0
            ? Math.Round((double)employedCount / totalGraduates * 100, 1)
            : 0;

        // 1. Bölümlere göre mezun dağılımı
        var deptStats = graduates
            .GroupBy(g => g.Department)
            .Select(grp => new { Label = grp.Key, Count = grp.Count() })
            .OrderByDescending(x => x.Count)
            .ToList();

        // 2. Sektörlere göre çalışan mezun dağılımı (mevcut aktif iş kayıtları üzerinden tekil mezun)
        var activeSectorRecords = await _context.CareerRecords
            .AsNoTracking()
            .Where(c => c.IsCurrentJob && c.Company != null)
            .Select(c => new { c.GraduateId, Sector = c.Company!.Sector })
            .Distinct()
            .ToListAsync();

        var sectorStats = activeSectorRecords
            .GroupBy(x => x.Sector)
            .Select(grp => new { Label = grp.Key, Count = grp.Count() })
            .OrderByDescending(x => x.Count)
            .ToList();

        // 3. Yıllara göre mezun sayısı
        var yearStats = graduates
            .GroupBy(g => g.GraduationYear)
            .Select(grp => new { Year = grp.Key, Count = grp.Count() })
            .OrderBy(x => x.Year)
            .ToList();

        // 4. İstihdam durumuna göre mezun dağılımı
        var statusStats = graduates
            .GroupBy(g => g.EmploymentStatus)
            .Select(grp => new { Label = grp.Key, Count = grp.Count() })
            .OrderByDescending(x => x.Count)
            .ToList();

        // 5. Şehirlere göre mezun dağılımı
        var cityStats = graduates
            .GroupBy(g => string.IsNullOrWhiteSpace(g.City) ? "Belirtilmemiş" : g.City.Trim())
            .Select(grp => new { Label = grp.Key, Count = grp.Count() })
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Label)
            .ToList();

        // 6. En çok istihdam sağlayan ilk 5 şirket (aktif iş kayıtları üzerinden tekil mezun)
        var activeCompanyRecords = await _context.CareerRecords
            .AsNoTracking()
            .Where(c => c.IsCurrentJob && c.Company != null)
            .Select(c => new
            {
                c.GraduateId,
                c.CompanyId,
                CompanyName = c.Company!.CompanyName,
                Sector = c.Company.Sector,
                City = c.Company.City
            })
            .Distinct()
            .ToListAsync();

        var topCompanyStats = activeCompanyRecords
            .GroupBy(x => new { x.CompanyId, x.CompanyName, x.Sector, x.City })
            .Select(grp => new TopCompanySummary
            {
                Id = grp.Key.CompanyId,
                CompanyName = grp.Key.CompanyName,
                Sector = grp.Key.Sector,
                City = grp.Key.City,
                GraduateCount = grp.Count()
            })
            .OrderByDescending(x => x.GraduateCount)
            .ThenBy(x => x.CompanyName)
            .Take(5)
            .ToList();

        var recentGraduates = await _context.Graduates
            .AsNoTracking()
            .Include(g => g.CareerRecords)
                .ThenInclude(c => c.Company)
            .OrderByDescending(g => g.CreatedAt)
            .Take(8)
            .ToListAsync();

        var recentCareers = await _context.CareerRecords
            .AsNoTracking()
            .Include(c => c.Graduate)
            .Include(c => c.Company)
            .OrderByDescending(c => c.Id)
            .Take(5)
            .ToListAsync();

        var viewModel = new DashboardViewModel
        {
            TotalGraduates = totalGraduates,
            TotalCompanies = totalCompanies,
            TotalCareerRecords = totalCareerRecords,
            EmployedGraduates = employedCount,
            JobSeekingGraduates = jobSeekingCount,
            EmploymentRate = employmentRate,
            DepartmentLabels = deptStats.Select(x => x.Label).ToList(),
            DepartmentCounts = deptStats.Select(x => x.Count).ToList(),
            SectorLabels = sectorStats.Select(x => x.Label).ToList(),
            SectorCounts = sectorStats.Select(x => x.Count).ToList(),
            YearLabels = yearStats.Select(x => x.Year.ToString()).ToList(),
            YearCounts = yearStats.Select(x => x.Count).ToList(),
            StatusLabels = statusStats.Select(x => x.Label).ToList(),
            StatusCounts = statusStats.Select(x => x.Count).ToList(),
            CityLabels = cityStats.Select(x => x.Label).ToList(),
            CityCounts = cityStats.Select(x => x.Count).ToList(),
            TopCompanyLabels = topCompanyStats.Select(x => x.CompanyName).ToList(),
            TopCompanyCounts = topCompanyStats.Select(x => x.GraduateCount).ToList(),
            TopCompanies = topCompanyStats,
            RecentGraduates = recentGraduates,
            RecentCareerRecords = recentCareers
        };

        return View(viewModel);
    }
}
