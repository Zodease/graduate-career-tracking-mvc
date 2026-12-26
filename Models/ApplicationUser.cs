using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace MezunKariyerTakip.Models;

/// <summary>
/// ASP.NET Core Identity tabanlı sistem kullanıcısı.
/// </summary>
public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
    [StringLength(120, ErrorMessage = "Ad Soyad en fazla 120 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    [Display(Name = "Rol")]
    public string Role { get; set; } = AppConstants.RoleMezun;

    // Mezun profiliyle bire-bir ilişki
    public Graduate? Graduate { get; set; }
}
