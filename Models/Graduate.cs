using System.ComponentModel.DataAnnotations;

namespace MezunKariyerTakip.Models;

/// <summary>
/// Üniversite mezun kaydı varlık modeli.
/// </summary>
public class Graduate
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Öğrenci numarası zorunludur.")]
    [StringLength(20, ErrorMessage = "Öğrenci numarası en fazla 20 karakter olabilir.")]
    [Display(Name = "Öğrenci Numarası")]
    public string StudentNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
    [StringLength(120, ErrorMessage = "Ad Soyad en fazla 120 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [StringLength(150)]
    [Display(Name = "E-Posta")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bölüm alanı zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Bölüm")]
    public string Department { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mezuniyet yılı zorunludur.")]
    [Range(1950, 2035, ErrorMessage = "Mezuniyet yılı 1950 ile 2035 arasında olmalıdır.")]
    [Display(Name = "Mezuniyet Yılı")]
    public int GraduationYear { get; set; }

    [Required(ErrorMessage = "Telefon numarası zorunludur.")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [RegularExpression(@"^[0-9\+\-\(\)\s]{10,20}$", ErrorMessage = "Telefon numarası 10-20 karakter arasında geçerli rakamlardan oluşmalıdır.")]
    [StringLength(20)]
    [Display(Name = "Telefon")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "İstihdam durumu zorunludur.")]
    [StringLength(50)]
    [Display(Name = "İstihdam Durumu")]
    public string EmploymentStatus { get; set; } = "İş Arıyor";

    [Required(ErrorMessage = "Şehir alanı zorunludur.")]
    [StringLength(80)]
    [Display(Name = "Şehir")]
    public string City { get; set; } = string.Empty;

    [Url(ErrorMessage = "Geçerli bir LinkedIn URL adresi giriniz (örn. https://linkedin.com/in/kullanici).")]
    [StringLength(250)]
    [Display(Name = "LinkedIn Profili")]
    public string? LinkedInUrl { get; set; }

    [Display(Name = "Mentor Olmak İstiyorum")]
    public bool IsMentor { get; set; } = false;

    [StringLength(300)]
    [Display(Name = "Mentorluk Konuları")]
    public string? MentorTopics { get; set; }

    [Display(Name = "Kayıt Tarihi")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public ApplicationUser? User { get; set; }
    public ICollection<CareerRecord> CareerRecords { get; set; } = new List<CareerRecord>();
}
