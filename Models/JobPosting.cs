using System.ComponentModel.DataAnnotations;

namespace MezunKariyerTakip.Models;

/// <summary>
/// Şirketler veya yöneticiler tarafından paylaşılan iş ve staj ilanı.
/// </summary>
public class JobPosting
{
    public int Id { get; set; }

    [Required(ErrorMessage = "İlan başlığı zorunludur.")]
    [StringLength(150)]
    [Display(Name = "İlan Başlığı")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şirket seçimi zorunludur.")]
    [Display(Name = "Şirket")]
    public int CompanyId { get; set; }
    public Company? Company { get; set; }

    [StringLength(100)]
    [Display(Name = "Hedef Bölüm")]
    public string? Department { get; set; }

    [Required(ErrorMessage = "Çalışma şekli zorunludur.")]
    [StringLength(40)]
    [Display(Name = "Çalışma Şekli")]
    public string EmploymentType { get; set; } = "Tam Zamanlı";

    [Required(ErrorMessage = "Şehir seçimi zorunludur.")]
    [StringLength(80)]
    [Display(Name = "Şehir")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "İlan açıklaması zorunludur.")]
    [StringLength(2000)]
    [Display(Name = "Açıklama & Gereksinimler")]
    public string Description { get; set; } = string.Empty;

    [Url(ErrorMessage = "Geçerli bir başvuru bağlantısı giriniz.")]
    [StringLength(300)]
    [Display(Name = "Harici Başvuru Linki (Opsiyonel)")]
    public string? ApplicationUrl { get; set; }

    [Display(Name = "Aktif İlan")]
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [StringLength(450)]
    public string? CreatedByUserId { get; set; }

    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}
