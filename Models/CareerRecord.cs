using System.ComponentModel.DataAnnotations;

namespace MezunKariyerTakip.Models;

/// <summary>
/// Mezunların iş deneyimi ve kariyer geçmişi varlık modeli.
/// </summary>
public class CareerRecord : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Mezun seçimi zorunludur.")]
    [Display(Name = "Mezun")]
    public int GraduateId { get; set; }

    [Required(ErrorMessage = "Şirket seçimi zorunludur.")]
    [Display(Name = "Şirket")]
    public int CompanyId { get; set; }

    [Required(ErrorMessage = "Pozisyon / Unvan alanı zorunludur.")]
    [StringLength(120, ErrorMessage = "Pozisyon en fazla 120 karakter olabilir.")]
    [Display(Name = "Pozisyon / Unvan")]
    public string JobTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Çalışma türü zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Çalışma Türü")]
    public string EmploymentType { get; set; } = "Tam Zamanlı";

    [Required(ErrorMessage = "Başlangıç tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Başlangıç Tarihi")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Bitiş Tarihi")]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Halen Çalışıyor")]
    public bool IsCurrentJob { get; set; }

    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    // Navigation Properties
    public Graduate? Graduate { get; set; }
    public Company? Company { get; set; }

    /// <summary>
    /// Sunucu taraflı tarih tutarlılığı doğrulaması.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!IsCurrentJob && EndDate.HasValue && EndDate.Value.Date < StartDate.Date)
        {
            yield return new ValidationResult(
                "Bitiş tarihi, başlangıç tarihinden önce olamaz.",
                new[] { nameof(EndDate) });
        }
    }
}
