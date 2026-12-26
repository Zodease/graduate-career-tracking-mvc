using System.ComponentModel.DataAnnotations;
using MezunKariyerTakip.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MezunKariyerTakip.ViewModels;

public class JobPostingIndexViewModel
{
    public string? SearchTerm { get; set; }
    public string? Department { get; set; }
    public string? City { get; set; }
    public string? EmploymentType { get; set; }

    public List<JobPosting> Postings { get; set; } = new();
    public HashSet<int> AppliedPostingIds { get; set; } = new();
}

public class JobPostingCreateViewModel
{
    [Required(ErrorMessage = "İlan başlığı zorunludur.")]
    [StringLength(150)]
    [Display(Name = "İlan Başlığı")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şirket seçimi zorunludur.")]
    [Display(Name = "Şirket")]
    public int CompanyId { get; set; }

    [StringLength(100)]
    [Display(Name = "Hedef Bölüm (Opsiyonel)")]
    public string? Department { get; set; }

    [Required(ErrorMessage = "Çalışma şekli zorunludur.")]
    [Display(Name = "Çalışma Şekli")]
    public string EmploymentType { get; set; } = "Tam Zamanlı";

    [Required(ErrorMessage = "Şehir seçimi zorunludur.")]
    [Display(Name = "Şehir")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "İlan açıklaması zorunludur.")]
    [StringLength(2000)]
    [Display(Name = "Açıklama & Gereksinimler")]
    public string Description { get; set; } = string.Empty;

    [Url(ErrorMessage = "Geçerli bir URL giriniz.")]
    [StringLength(300)]
    [Display(Name = "Harici Başvuru Linki (Opsiyonel)")]
    public string? ApplicationUrl { get; set; }

    public SelectList? Companies { get; set; }
}
