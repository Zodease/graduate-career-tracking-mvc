using MezunKariyerTakip.Data;
using MezunKariyerTakip.Models;
using MezunKariyerTakip.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MezunKariyerTakip.Controllers;

/// <summary>
/// Admin tarafından mezun kayıtlarının yönetimi ve çoklu filtreleme işlemleri.
/// </summary>
[Authorize(Roles = AppConstants.RoleAdmin)]
public class GraduatesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;

    public GraduatesController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        _context = context;
        _userManager = userManager;
        _configuration = configuration;
    }

    // GET: Graduates
    public async Task<IActionResult> Index(
        string? searchName,
        string? department,
        string? sector,
        int? graduationYear,
        string? employmentStatus)
    {
        var query = _context.Graduates
            .AsNoTracking()
            .Include(g => g.CareerRecords)
                .ThenInclude(c => c.Company)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchName))
        {
            var term = searchName.Trim();
            query = query.Where(g =>
                g.FullName.Contains(term) ||
                g.StudentNumber.Contains(term) ||
                g.Email.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            query = query.Where(g => g.Department == department);
        }

        if (!string.IsNullOrWhiteSpace(sector))
        {
            query = query.Where(g => g.CareerRecords.Any(c => c.Company != null && c.Company.Sector == sector));
        }

        if (graduationYear.HasValue)
        {
            query = query.Where(g => g.GraduationYear == graduationYear.Value);
        }

        if (!string.IsNullOrWhiteSpace(employmentStatus))
        {
            query = query.Where(g => g.EmploymentStatus == employmentStatus);
        }

        var graduates = await query
            .OrderByDescending(g => g.GraduationYear)
            .ThenBy(g => g.FullName)
            .ToListAsync();

        var dbDepartments = await _context.Graduates
            .Select(g => g.Department)
            .Distinct()
            .ToListAsync();

        var dbSectors = await _context.Companies
            .Select(c => c.Sector)
            .Distinct()
            .ToListAsync();

        var dbYears = await _context.Graduates
            .Select(g => g.GraduationYear)
            .Distinct()
            .OrderByDescending(y => y)
            .ToListAsync();

        var model = new GraduateFilterViewModel
        {
            SearchName = searchName,
            Department = department,
            Sector = sector,
            GraduationYear = graduationYear,
            EmploymentStatus = employmentStatus,
            Graduates = graduates,
            Departments = AppConstants.Departments.Union(dbDepartments).Distinct().OrderBy(x => x).ToList(),
            Sectors = AppConstants.Sectors.Union(dbSectors).Distinct().OrderBy(x => x).ToList(),
            GraduationYears = dbYears,
            EmploymentStatuses = AppConstants.EmploymentStatuses.ToList()
        };

        return View(model);
    }

    // GET: Graduates/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var graduate = await _context.Graduates
            .AsNoTracking()
            .Include(g => g.CareerRecords.OrderByDescending(c => c.IsCurrentJob).ThenByDescending(c => c.StartDate))
                .ThenInclude(c => c.Company)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (graduate == null) return NotFound();

        return View(graduate);
    }

    // GET: Graduates/Create
    public IActionResult Create()
    {
        return View(new GraduateFormViewModel
        {
            GraduationYear = DateTime.Now.Year
        });
    }

    // POST: Graduates/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GraduateFormViewModel model)
    {
        model.StudentNumber = model.StudentNumber?.Trim() ?? string.Empty;
        model.Email = model.Email?.Trim() ?? string.Empty;
        model.FullName = model.FullName?.Trim() ?? string.Empty;

        if (await _context.Graduates.AnyAsync(g => g.StudentNumber == model.StudentNumber))
        {
            ModelState.AddModelError(nameof(model.StudentNumber), "Bu öğrenci numarası ile kayıtlı bir mezun zaten mevcut.");
        }

        if (await _userManager.FindByEmailAsync(model.Email) != null ||
            await _context.Graduates.AnyAsync(g => g.Email == model.Email))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi sistemde zaten kayıtlı.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var defaultPassword = _configuration["SeedSettings:DefaultGraduatePassword"] ?? "Mezun123!";
        var passwordToUse = string.IsNullOrWhiteSpace(model.InitialPassword) ? defaultPassword : model.InitialPassword;

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName,
            Role = AppConstants.RoleMezun,
            EmailConfirmed = true
        };

        var userResult = await _userManager.CreateAsync(user, passwordToUse);
        if (!userResult.Succeeded)
        {
            foreach (var error in userResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, AppConstants.RoleMezun);

        var graduate = new Graduate
        {
            UserId = user.Id,
            StudentNumber = model.StudentNumber,
            FullName = model.FullName,
            Email = model.Email,
            Department = model.Department,
            GraduationYear = model.GraduationYear,
            Phone = model.Phone.Trim(),
            EmploymentStatus = model.EmploymentStatus,
            City = model.City.Trim(),
            LinkedInUrl = string.IsNullOrWhiteSpace(model.LinkedInUrl) ? null : model.LinkedInUrl.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            _context.Graduates.Add(graduate);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = string.IsNullOrWhiteSpace(model.InitialPassword)
                ? $"{graduate.FullName} başarıyla eklendi. Mezun giriş şifresi varsayılan olarak '{defaultPassword}' atanmıştır."
                : $"{graduate.FullName} başarıyla eklendi ve kullanıcı hesabı oluşturuldu.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            // Mezun kaydı başarısız olursa oluşturulan kullanıcıyı geri al
            await _userManager.DeleteAsync(user);
            ModelState.AddModelError(string.Empty, "Mezun kaydı oluşturulurken veritabanı hatası oluştu. Öğrenci numarası veya e-posta benzersiz olmalıdır.");
            return View(model);
        }
    }

    // GET: Graduates/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var graduate = await _context.Graduates.FindAsync(id);
        if (graduate == null) return NotFound();

        var model = new GraduateFormViewModel
        {
            Id = graduate.Id,
            StudentNumber = graduate.StudentNumber,
            FullName = graduate.FullName,
            Email = graduate.Email,
            Department = graduate.Department,
            GraduationYear = graduate.GraduationYear,
            Phone = graduate.Phone,
            EmploymentStatus = graduate.EmploymentStatus,
            City = graduate.City,
            LinkedInUrl = graduate.LinkedInUrl
        };

        return View(model);
    }

    // POST: Graduates/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GraduateFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        var graduate = await _context.Graduates.FindAsync(id);
        if (graduate == null) return NotFound();

        model.StudentNumber = model.StudentNumber?.Trim() ?? string.Empty;
        model.Email = model.Email?.Trim() ?? string.Empty;
        model.FullName = model.FullName?.Trim() ?? string.Empty;

        if (await _context.Graduates.AnyAsync(g => g.StudentNumber == model.StudentNumber && g.Id != id))
        {
            ModelState.AddModelError(nameof(model.StudentNumber), "Bu öğrenci numarası başka bir mezuna aittir.");
        }

        var existingUserWithEmail = await _userManager.FindByEmailAsync(model.Email);
        if (existingUserWithEmail != null && existingUserWithEmail.Id != graduate.UserId)
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi başka bir kullanıcı tarafından kullanılıyor.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        graduate.StudentNumber = model.StudentNumber;
        graduate.FullName = model.FullName;
        graduate.Email = model.Email;
        graduate.Department = model.Department;
        graduate.GraduationYear = model.GraduationYear;
        graduate.Phone = model.Phone.Trim();
        graduate.EmploymentStatus = model.EmploymentStatus;
        graduate.City = model.City.Trim();
        graduate.LinkedInUrl = string.IsNullOrWhiteSpace(model.LinkedInUrl) ? null : model.LinkedInUrl.Trim();

        try
        {
            // İlişkili Identity kullanıcısını da güncelle
            var user = await _userManager.FindByIdAsync(graduate.UserId);
            if (user != null)
            {
                user.FullName = graduate.FullName;
                user.Email = graduate.Email;
                user.UserName = graduate.Email;
                var identityResult = await _userManager.UpdateAsync(user);
                if (!identityResult.Succeeded)
                {
                    foreach (var err in identityResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, err.Description);
                    }
                    return View(model);
                }

                // Opsiyonel şifre sıfırlama
                if (!string.IsNullOrWhiteSpace(model.InitialPassword))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    await _userManager.ResetPasswordAsync(user, token, model.InitialPassword);
                }
            }

            _context.Update(graduate);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{graduate.FullName} bilgileri başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Güncelleme sırasında bir veritabanı hatası oluştu.");
            return View(model);
        }
    }

    // POST: Graduates/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var graduate = await _context.Graduates.FindAsync(id);
        if (graduate == null)
        {
            TempData["ErrorMessage"] = "Silinmek istenen mezun kaydı bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var userId = graduate.UserId;
            var fullName = graduate.FullName;

            _context.Graduates.Remove(graduate);
            await _context.SaveChangesAsync();

            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }

            TempData["SuccessMessage"] = $"{fullName} adlı mezun ve ilişkili kayıtları başarıyla silindi.";
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "Mezun silinirken beklenmeyen bir hata oluştu.";
        }

        return RedirectToAction(nameof(Index));
    }
}
