using MezunKariyerTakip.Data;
using MezunKariyerTakip.Models;
using MezunKariyerTakip.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MezunKariyerTakip.Controllers;

/// <summary>
/// Mezun kullanıcıların yalnızca kendi profil ve kariyer bilgilerini yönetebildiği portal denetleyicisi.
/// </summary>
[Authorize(Roles = AppConstants.RoleMezun)]
public class GraduatePortalController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public GraduatePortalController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    private async Task<Graduate?> GetCurrentGraduateAsync(bool includeCareers = false)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return null;

        var query = _context.Graduates.AsQueryable();
        if (includeCareers)
        {
            query = query
                .Include(g => g.CareerRecords.OrderByDescending(c => c.IsCurrentJob).ThenByDescending(c => c.StartDate))
                .ThenInclude(c => c.Company);
        }

        return await query.FirstOrDefaultAsync(g => g.UserId == userId);
    }

    // GET: GraduatePortal
    public async Task<IActionResult> Index()
    {
        var graduate = await GetCurrentGraduateAsync(includeCareers: true);
        if (graduate == null)
        {
            TempData["ErrorMessage"] = "Hesabınıza tanımlı bir mezun profili bulunamadı. Lütfen yönetici ile iletişime geçin.";
            return RedirectToAction("AccessDenied", "Account");
        }

        var currentCareer = graduate.CareerRecords.FirstOrDefault(c => c.IsCurrentJob);

        var model = new GraduatePortalViewModel
        {
            Graduate = graduate,
            CurrentCareer = currentCareer,
            CareerHistory = graduate.CareerRecords.ToList()
        };

        return View(model);
    }

    // POST: GraduatePortal/UpdateEmploymentStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateEmploymentStatus(string employmentStatus)
    {
        var graduate = await GetCurrentGraduateAsync();
        if (graduate == null) return Forbid();

        if (!AppConstants.EmploymentStatuses.Contains(employmentStatus))
        {
            TempData["ErrorMessage"] = "Geçersiz istihdam durumu seçimi.";
            return RedirectToAction(nameof(Index));
        }

        graduate.EmploymentStatus = employmentStatus;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"İstihdam durumunuz '{employmentStatus}' olarak güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: GraduatePortal/EditProfile
    public async Task<IActionResult> EditProfile()
    {
        var graduate = await GetCurrentGraduateAsync();
        if (graduate == null) return Forbid();

        var model = new GraduateProfileEditViewModel
        {
            Id = graduate.Id,
            StudentNumber = graduate.StudentNumber,
            Email = graduate.Email,
            Department = graduate.Department,
            GraduationYear = graduate.GraduationYear,
            FullName = graduate.FullName,
            Phone = graduate.Phone,
            EmploymentStatus = graduate.EmploymentStatus,
            City = graduate.City,
            LinkedInUrl = graduate.LinkedInUrl,
            IsMentor = graduate.IsMentor,
            MentorTopics = graduate.MentorTopics
        };

        return View(model);
    }

    // POST: GraduatePortal/EditProfile
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(GraduateProfileEditViewModel model)
    {
        var graduate = await GetCurrentGraduateAsync();
        if (graduate == null) return Forbid();

        // Salt okunur alanları sunucudan geri yükle
        model.Id = graduate.Id;
        model.StudentNumber = graduate.StudentNumber;
        model.Email = graduate.Email;
        model.Department = graduate.Department;
        model.GraduationYear = graduate.GraduationYear;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        graduate.FullName = model.FullName.Trim();
        graduate.Phone = model.Phone.Trim();
        graduate.EmploymentStatus = model.EmploymentStatus;
        graduate.City = model.City.Trim();
        graduate.LinkedInUrl = string.IsNullOrWhiteSpace(model.LinkedInUrl) ? null : model.LinkedInUrl.Trim();
        graduate.IsMentor = model.IsMentor;
        graduate.MentorTopics = string.IsNullOrWhiteSpace(model.MentorTopics) ? null : model.MentorTopics.Trim();

        try
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                user.FullName = graduate.FullName;
                await _userManager.UpdateAsync(user);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Profil bilgileriniz başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Profil güncellenirken bir hata oluştu.");
            return View(model);
        }
    }

    // GET: GraduatePortal/AddCareer
    public async Task<IActionResult> AddCareer()
    {
        var graduate = await GetCurrentGraduateAsync();
        if (graduate == null) return Forbid();

        await PopulateCompaniesAsync();
        return View(new CareerRecordFormViewModel
        {
            GraduateId = graduate.Id,
            StartDate = DateTime.Today
        });
    }

    // POST: GraduatePortal/AddCareer
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCareer(CareerRecordFormViewModel model)
    {
        var graduate = await GetCurrentGraduateAsync();
        if (graduate == null) return Forbid();

        // Güvenlik: GraduateId formdan değil, oturum açan kullanıcıdan alınır
        model.GraduateId = graduate.Id;

        if (!await _context.Companies.AnyAsync(c => c.Id == model.CompanyId))
        {
            ModelState.AddModelError(nameof(model.CompanyId), "Geçerli bir şirket seçiniz.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateCompaniesAsync(model.CompanyId);
            return View(model);
        }

        var record = new CareerRecord
        {
            GraduateId = graduate.Id,
            CompanyId = model.CompanyId,
            JobTitle = model.JobTitle.Trim(),
            EmploymentType = model.EmploymentType,
            StartDate = model.StartDate,
            EndDate = model.IsCurrentJob ? null : model.EndDate,
            IsCurrentJob = model.IsCurrentJob,
            Description = model.Description?.Trim()
        };

        try
        {
            _context.CareerRecords.Add(record);

            if (record.IsCurrentJob && graduate.EmploymentStatus == "İş Arıyor")
            {
                graduate.EmploymentStatus = "Çalışıyor";
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Kariyer geçmişinize yeni kayıt eklendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Kariyer kaydı eklenirken bir hata oluştu.");
            await PopulateCompaniesAsync(model.CompanyId);
            return View(model);
        }
    }

    // GET: GraduatePortal/EditCareer/5
    public async Task<IActionResult> EditCareer(int? id)
    {
        if (id == null) return NotFound();

        var graduate = await GetCurrentGraduateAsync();
        if (graduate == null) return Forbid();

        var record = await _context.CareerRecords
            .FirstOrDefaultAsync(c => c.Id == id && c.GraduateId == graduate.Id);

        if (record == null)
        {
            return Forbid();
        }

        var model = new CareerRecordFormViewModel
        {
            Id = record.Id,
            GraduateId = graduate.Id,
            CompanyId = record.CompanyId,
            JobTitle = record.JobTitle,
            EmploymentType = record.EmploymentType,
            StartDate = record.StartDate,
            EndDate = record.EndDate,
            IsCurrentJob = record.IsCurrentJob,
            Description = record.Description
        };

        await PopulateCompaniesAsync(model.CompanyId);
        return View(model);
    }

    // POST: GraduatePortal/EditCareer/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCareer(int id, CareerRecordFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        var graduate = await GetCurrentGraduateAsync();
        if (graduate == null) return Forbid();

        var record = await _context.CareerRecords
            .FirstOrDefaultAsync(c => c.Id == id && c.GraduateId == graduate.Id);

        if (record == null)
        {
            return Forbid();
        }

        model.GraduateId = graduate.Id;

        if (!await _context.Companies.AnyAsync(c => c.Id == model.CompanyId))
        {
            ModelState.AddModelError(nameof(model.CompanyId), "Geçerli bir şirket seçiniz.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateCompaniesAsync(model.CompanyId);
            return View(model);
        }

        record.CompanyId = model.CompanyId;
        record.JobTitle = model.JobTitle.Trim();
        record.EmploymentType = model.EmploymentType;
        record.StartDate = model.StartDate;
        record.EndDate = model.IsCurrentJob ? null : model.EndDate;
        record.IsCurrentJob = model.IsCurrentJob;
        record.Description = model.Description?.Trim();

        try
        {
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Kariyer kaydınız başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Kariyer kaydı güncellenirken bir hata oluştu.");
            await PopulateCompaniesAsync(model.CompanyId);
            return View(model);
        }
    }

    // POST: GraduatePortal/DeleteCareer/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCareer(int id)
    {
        var graduate = await GetCurrentGraduateAsync();
        if (graduate == null) return Forbid();

        var record = await _context.CareerRecords
            .FirstOrDefaultAsync(c => c.Id == id && c.GraduateId == graduate.Id);

        if (record == null)
        {
            return Forbid();
        }

        try
        {
            _context.CareerRecords.Remove(record);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Kariyer kaydınız silindi.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = "Kariyer kaydı silinirken hata oluştu.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCompaniesAsync(int? selectedCompanyId = null)
    {
        var companies = await _context.Companies
            .AsNoTracking()
            .OrderBy(c => c.CompanyName)
            .Select(c => new { c.Id, Display = $"{c.CompanyName} ({c.Sector} - {c.City})" })
            .ToListAsync();

        ViewBag.Companies = new SelectList(companies, "Id", "Display", selectedCompanyId);
    }
}
