using System.ComponentModel.DataAnnotations;

namespace MezunKariyerTakip.Models;

/// <summary>
/// Mezunların çalıştığı şirketlerin varlık modeli.
/// </summary>
public class Company
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Şirket adı zorunludur.")]
    [StringLength(150, ErrorMessage = "Şirket adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Şirket Adı")]
    public string CompanyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sektör alanı zorunludur.")]
    [StringLength(100, ErrorMessage = "Sektör en fazla 100 karakter olabilir.")]
    [Display(Name = "Sektör")]
    public string Sector { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şehir alanı zorunludur.")]
    [StringLength(80, ErrorMessage = "Şehir en fazla 80 karakter olabilir.")]
    [Display(Name = "Şehir")]
    public string City { get; set; } = string.Empty;

    [Url(ErrorMessage = "Geçerli bir web sitesi adresi giriniz (örn. https://www.sirket.com).")]
    [StringLength(250)]
    [Display(Name = "Web Sitesi")]
    public string? Website { get; set; }

    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    // Navigation Property
    public ICollection<CareerRecord> CareerRecords { get; set; } = new List<CareerRecord>();
}
