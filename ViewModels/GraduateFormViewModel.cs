using System.ComponentModel.DataAnnotations;
using MezunKariyerTakip.Models;

namespace MezunKariyerTakip.ViewModels;

/// <summary>
/// Admin panelinden mezun ekleme ve güncelleme formu modeli.
/// </summary>
public class GraduateFormViewModel
{
    public int Id { get; set; }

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
    public int GraduationYear { get; set; } = DateTime.Now.Year;

    [Required(ErrorMessage = "Telefon numarası zorunludur.")]
    [RegularExpression(AppConstants.TurkishPhoneRegex, ErrorMessage = AppConstants.TurkishPhoneErrorMessage)]
    [StringLength(11, MinimumLength = 11, ErrorMessage = AppConstants.TurkishPhoneErrorMessage)]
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

    [Url(ErrorMessage = "Geçerli bir LinkedIn URL adresi giriniz.")]
    [StringLength(250)]
    [Display(Name = "LinkedIn Profili")]
    public string? LinkedInUrl { get; set; }

    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [Display(Name = "Giriş Şifresi (Opsiyonel)")]
    public string? InitialPassword { get; set; }
}
