using System.ComponentModel.DataAnnotations;

namespace MezunKariyerTakip.ViewModels;

/// <summary>
/// Kullanıcı giriş formu modeli.
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "Lütfen giriş türünü (Admin veya Kullanıcı) seçiniz.")]
    [Display(Name = "Giriş Türü")]
    public string? SelectedRole { get; set; }

    [Required(ErrorMessage = "E-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "E-Posta Adresi")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre alanı zorunludur.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Beni Hatırla")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
