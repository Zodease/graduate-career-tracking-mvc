using System.ComponentModel.DataAnnotations;

namespace MezunKariyerTakip.ViewModels;

/// <summary>
/// Mezun (Kullanıcı) kayıt formu modeli.
/// </summary>
public class RegisterViewModel
{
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
    [StringLength(150, ErrorMessage = "E-posta adresi en fazla 150 karakter olabilir.")]
    [Display(Name = "E-Posta Adresi")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon numarası zorunludur.")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [RegularExpression(@"^[0-9\+\-\(\)\s]{10,20}$", ErrorMessage = "Telefon numarası 10-20 karakter arasında geçerli rakamlardan oluşmalıdır.")]
    [StringLength(20, ErrorMessage = "Telefon numarası en fazla 20 karakter olabilir.")]
    [Display(Name = "Telefon")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bölüm alanı zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Bölüm")]
    public string Department { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mezuniyet yılı zorunludur.")]
    [Range(1950, 2035, ErrorMessage = "Mezuniyet yılı 1950 ile 2035 arasında olmalıdır.")]
    [Display(Name = "Mezuniyet Yılı")]
    public int GraduationYear { get; set; } = DateTime.Now.Year;

    [Required(ErrorMessage = "İstihdam durumu zorunludur.")]
    [StringLength(50)]
    [Display(Name = "İstihdam Durumu")]
    public string EmploymentStatus { get; set; } = "İş Arıyor";

    [Required(ErrorMessage = "Şehir alanı zorunludur.")]
    [StringLength(80, ErrorMessage = "Şehir en fazla 80 karakter olabilir.")]
    [Display(Name = "Şehir")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre alanı zorunludur.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre tekrar alanı zorunludur.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Şifreler birbiriyle eşleşmiyor.")]
    [Display(Name = "Şifre Tekrar")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
