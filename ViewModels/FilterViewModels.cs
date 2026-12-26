using MezunKariyerTakip.Models;

namespace MezunKariyerTakip.ViewModels;

/// <summary>
/// Mezun listeleme ve çoklu filtreleme görünüm modeli.
/// </summary>
public class GraduateFilterViewModel
{
    public string? SearchName { get; set; }
    public string? Department { get; set; }
    public string? Sector { get; set; }
    public int? GraduationYear { get; set; }
    public string? EmploymentStatus { get; set; }

    public List<Graduate> Graduates { get; set; } = new();

    public List<string> Departments { get; set; } = new();
    public List<string> Sectors { get; set; } = new();
    public List<int> GraduationYears { get; set; } = new();
    public List<string> EmploymentStatuses { get; set; } = new();
}

/// <summary>
/// Şirket listeleme ve filtreleme görünüm modeli.
/// </summary>
public class CompanyFilterViewModel
{
    public string? SearchName { get; set; }
    public string? Sector { get; set; }
    public string? City { get; set; }

    public List<Company> Companies { get; set; } = new();

    public List<string> Sectors { get; set; } = new();
    public List<string> Cities { get; set; } = new();
}
