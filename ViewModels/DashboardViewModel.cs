using MezunKariyerTakip.Models;

namespace MezunKariyerTakip.ViewModels;

/// <summary>
/// Admin Dashboard istatistik ve grafik verileri modeli.
/// </summary>
public class DashboardViewModel
{
    public int TotalGraduates { get; set; }
    public int TotalCompanies { get; set; }
    public int TotalCareerRecords { get; set; }
    public int EmployedGraduates { get; set; }
    public int JobSeekingGraduates { get; set; }
    public double EmploymentRate { get; set; }

    // Chart.js grafik verileri
    public List<string> DepartmentLabels { get; set; } = new();
    public List<int> DepartmentCounts { get; set; } = new();

    public List<string> SectorLabels { get; set; } = new();
    public List<int> SectorCounts { get; set; } = new();

    public List<string> YearLabels { get; set; } = new();
    public List<int> YearCounts { get; set; } = new();

    public List<string> StatusLabels { get; set; } = new();
    public List<int> StatusCounts { get; set; } = new();

    public List<string> CityLabels { get; set; } = new();
    public List<int> CityCounts { get; set; } = new();

    public List<string> TopCompanyLabels { get; set; } = new();
    public List<int> TopCompanyCounts { get; set; } = new();

    // Son eklenen kayıtlar
    public List<Graduate> RecentGraduates { get; set; } = new();
    public List<CareerRecord> RecentCareerRecords { get; set; } = new();
    public List<TopCompanySummary> TopCompanies { get; set; } = new();
}

public class TopCompanySummary
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int GraduateCount { get; set; }
}
