using MezunKariyerTakip.Data;
using MezunKariyerTakip.Models;
using MezunKariyerTakip.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MezunKariyerTakip.Controllers;

/// <summary>
/// Admin tarafından mezun kariyer kayıtlarının yönetimi.
/// </summary>
[Authorize(Roles = AppConstants.RoleAdmin)]
public class CareerRecordsController : Controller
{
    private readonly ApplicationDbContext _context;

    public CareerRecordsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CareerRecords
    public async Task<IActionResult> Index(int? graduateId, int? companyId, string? employmentType)
    {
        var query = _context.CareerRecords
            .AsNoTracking()
            .Include(c => c.Graduate)
            .Include(c => c.Company)
            .AsQueryable();

        if (graduateId.HasValue)
        {
            query = query.Where(c => c.GraduateId == graduateId.Value);
        }

        if (companyId.HasValue)
        {
            query = query.Where(c => c.CompanyId == companyId.Value);
        }

        if (!string.IsNullOrWhiteSpace(employmentType))
        {
            query = query.Where(c => c.EmploymentType == employmentType);
        }

        var records = await query
            .OrderByDescending(c => c.IsCurrentJob)
            .ThenByDescending(c => c.StartDate)
            .ToListAsync();

        await PopulateDropdownsAsync(graduateId, companyId);
        ViewBag.SelectedEmploymentType = employmentType;
        ViewBag.SelectedGraduateId = graduateId;
        ViewBag.SelectedCompanyId = companyId;

        return View(records);
    }

    // GET: CareerRecords/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var record = await _context.CareerRecords
            .AsNoTracking()
            .Include(c => c.Graduate)
            .Include(c => c.Company)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (record == null) return NotFound();

        return View(record);
    }

    // GET: CareerRecords/Create
    public async Task<IActionResult> Create(int? graduateId)
    {
        await PopulateDropdownsAsync(graduateId, null);
        return View(new CareerRecordFormViewModel
        {
            GraduateId = graduateId ?? 0,
            StartDate = DateTime.Today
        });
    }

    // POST: CareerRecords/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CareerRecordFormViewModel model)
    {
        if (!await _context.Graduates.AnyAsync(g => g.Id == model.GraduateId))
        {
            ModelState.AddModelError(nameof(model.GraduateId), "Geçerli bir mezun seçiniz.");
        }

        if (!await _context.Companies.AnyAsync(c => c.Id == model.CompanyId))
        {
            ModelState.AddModelError(nameof(model.CompanyId), "Geçerli bir şirket seçiniz.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model.GraduateId, model.CompanyId);
            return View(model);
        }

        var record = new CareerRecord
        {
            GraduateId = model.GraduateId,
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

            // Aktif iş eklendiyse ve mezun "İş Arıyor" durumundaysa durumu otomatik "Çalışıyor" yap
            if (record.IsCurrentJob)
            {
                var graduate = await _context.Graduates.FindAsync(record.GraduateId);
                if (graduate != null && graduate.EmploymentStatus == "İş Arıyor")
                {
                    graduate.EmploymentStatus = "Çalışıyor";
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Kariyer kaydı başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Kariyer kaydı eklenirken bir veritabanı hatası oluştu.");
            await PopulateDropdownsAsync(model.GraduateId, model.CompanyId);
            return View(model);
        }
    }

    // GET: CareerRecords/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var record = await _context.CareerRecords.FindAsync(id);
        if (record == null) return NotFound();

        var model = new CareerRecordFormViewModel
        {
            Id = record.Id,
            GraduateId = record.GraduateId,
            CompanyId = record.CompanyId,
            JobTitle = record.JobTitle,
            EmploymentType = record.EmploymentType,
            StartDate = record.StartDate,
            EndDate = record.EndDate,
            IsCurrentJob = record.IsCurrentJob,
            Description = record.Description
        };

        await PopulateDropdownsAsync(model.GraduateId, model.CompanyId);
        return View(model);
    }

    // POST: CareerRecords/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CareerRecordFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        var record = await _context.CareerRecords.FindAsync(id);
        if (record == null) return NotFound();

        if (!await _context.Graduates.AnyAsync(g => g.Id == model.GraduateId))
        {
            ModelState.AddModelError(nameof(model.GraduateId), "Geçerli bir mezun seçiniz.");
        }

        if (!await _context.Companies.AnyAsync(c => c.Id == model.CompanyId))
        {
            ModelState.AddModelError(nameof(model.CompanyId), "Geçerli bir şirket seçiniz.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model.GraduateId, model.CompanyId);
            return View(model);
        }

        record.GraduateId = model.GraduateId;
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
            TempData["SuccessMessage"] = "Kariyer kaydı başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Kariyer kaydı güncellenirken veritabanı hatası oluştu.");
            await PopulateDropdownsAsync(model.GraduateId, model.CompanyId);
            return View(model);
        }
    }

    // POST: CareerRecords/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var record = await _context.CareerRecords.FindAsync(id);
        if (record == null)
        {
            TempData["ErrorMessage"] = "Silinmek istenen kariyer kaydı bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.CareerRecords.Remove(record);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Kariyer kaydı başarıyla silindi.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = "Kariyer kaydı silinirken hata oluştu.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync(int? selectedGraduateId, int? selectedCompanyId)
    {
        var graduates = await _context.Graduates
            .AsNoTracking()
            .OrderBy(g => g.FullName)
            .Select(g => new { g.Id, Display = $"{g.FullName} ({g.StudentNumber})" })
            .ToListAsync();

        var companies = await _context.Companies
            .AsNoTracking()
            .OrderBy(c => c.CompanyName)
            .Select(c => new { c.Id, Display = $"{c.CompanyName} - {c.City}" })
            .ToListAsync();

        ViewBag.Graduates = new SelectList(graduates, "Id", "Display", selectedGraduateId);
        ViewBag.Companies = new SelectList(companies, "Id", "Display", selectedCompanyId);
    }
}
