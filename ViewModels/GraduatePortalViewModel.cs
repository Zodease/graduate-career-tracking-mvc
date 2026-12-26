using System.ComponentModel.DataAnnotations;
using MezunKariyerTakip.Models;

namespace MezunKariyerTakip.ViewModels;

/// <summary>
/// Mezun kullanıcı paneli ana sayfa modeli.
/// </summary>
public class GraduatePortalViewModel
{
    public Graduate Graduate { get; set; } = new();
    public CareerRecord? CurrentCareer { get; set; }
    public List<CareerRecord> CareerHistory { get; set; } = new();
}

/// <summary>
/// Mezun kullanıcının kendi profilini düzenlemesi için form modeli.
/// </summary>
public class GraduateProfileEditViewModel
{
    public int Id { get; set; }

    [Display(Name = "Öğrenci Numarası")]
    public string StudentNumber { get; set; } = string.Empty;

    [Display(Name = "E-Posta")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Bölüm")]
    public string Department { get; set; } = string.Empty;

    [Display(Name = "Mezuniyet Yılı")]
    public int GraduationYear { get; set; }

    [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
    [StringLength(120, ErrorMessage = "Ad Soyad en fazla 120 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon numarası zorunludur.")]
    [RegularExpression(AppConstants.TurkishPhoneRegex, ErrorMessage = AppConstants.TurkishPhoneErrorMessage)]
    [StringLength(11, MinimumLength = 11, ErrorMessage = AppConstants.TurkishPhoneErrorMessage)]
    [Display(Name = "Telefon")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "İstihdam durumu zorunludur.")]
    [StringLength(50)]
    [Display(Name = "İstihdam Durumu")]
    public string EmploymentStatus { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şehir alanı zorunludur.")]
    [StringLength(80)]
    [Display(Name = "Şehir")]
    public string City { get; set; } = string.Empty;

    [Url(ErrorMessage = "Geçerli bir LinkedIn URL adresi giriniz.")]
    [StringLength(250)]
    [Display(Name = "LinkedIn Profili")]
    public string? LinkedInUrl { get; set; }

    [Display(Name = "Gönüllü Mentorluk Verebilirim")]
    public bool IsMentor { get; set; }

    [StringLength(250)]
    [Display(Name = "Mentorluk Alanları / Not")]
    public string? MentorTopics { get; set; }
}

/// <summary>
/// Kariyer kaydı ekleme ve güncelleme formu modeli.
/// </summary>
public class CareerRecordFormViewModel : IValidatableObject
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

    [Display(Name = "Halen Burada Çalışıyorum")]
    public bool IsCurrentJob { get; set; }

    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    [Display(Name = "Görev / Açıklama")]
    public string? Description { get; set; }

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
