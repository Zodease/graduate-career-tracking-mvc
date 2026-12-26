using MezunKariyerTakip.Data;
using MezunKariyerTakip.Models;
using MezunKariyerTakip.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MezunKariyerTakip.Controllers;

/// <summary>
/// Giriş, kayıt, çıkış ve yetkisiz erişim işlemlerini yöneten denetleyici.
/// </summary>
public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null, string? role = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        var registeredEmail = TempData["RegisteredEmail"] as string;

        return View(new LoginViewModel
        {
            ReturnUrl = returnUrl,
            SelectedRole = ResolveInitialRole(returnUrl, role),
            Email = registeredEmail ?? string.Empty
        });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        var isKnownRole = model.SelectedRole == AppConstants.RoleAdmin ||
                          model.SelectedRole == AppConstants.RoleMezun;

        if (!isKnownRole)
        {
            model.SelectedRole = null;
            ModelState.AddModelError(string.Empty, "Lütfen giriş yapmak için Admin veya Kullanıcı portalını seçiniz.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "E-posta adresi veya şifre hatalı.");
            return View(model);
        }

        var passwordCheck = await _signInManager.CheckPasswordSignInAsync(
            user,
            model.Password,
            lockoutOnFailure: false);

        if (!passwordCheck.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "E-posta adresi veya şifre hatalı.");
            return View(model);
        }

        var selectedRole = model.SelectedRole!;
        if (!await _userManager.IsInRoleAsync(user, selectedRole))
        {
            var mismatchMessage = selectedRole == AppConstants.RoleAdmin
                ? "Bu hesap Yönetici (Admin) yetkisine sahip değildir. Mezun hesabıyla girmek için 'Kullanıcı Girişi' seçeneğini kullanınız."
                : "Bu hesap Kullanıcı (Mezun) rolünde değildir. Yönetici hesabıyla girmek için 'Admin Girişi' seçeneğini kullanınız.";

            ModelState.AddModelError(string.Empty, mismatchMessage);
            return View(model);
        }

        await _signInManager.SignInAsync(user, model.RememberMe);

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        if (selectedRole == AppConstants.RoleAdmin)
        {
            return RedirectToAction("Index", "Admin");
        }

        if (selectedRole == AppConstants.RoleMezun)
        {
            return RedirectToAction("Index", "GraduatePortal");
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new RegisterViewModel
        {
            GraduationYear = DateTime.Now.Year
        });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        model.StudentNumber = model.StudentNumber?.Trim() ?? string.Empty;
        model.FullName = model.FullName?.Trim() ?? string.Empty;
        model.Email = model.Email?.Trim() ?? string.Empty;
        model.Phone = model.Phone?.Trim() ?? string.Empty;
        model.City = model.City?.Trim() ?? string.Empty;

        if (!AppConstants.Departments.Contains(model.Department))
        {
            ModelState.AddModelError(nameof(model.Department), "Geçerli bir bölüm seçiniz.");
        }

        if (!AppConstants.EmploymentStatuses.Contains(model.EmploymentStatus))
        {
            ModelState.AddModelError(nameof(model.EmploymentStatus), "Geçerli bir istihdam durumu seçiniz.");
        }

        if (!string.IsNullOrEmpty(model.StudentNumber) &&
            await _context.Graduates.AnyAsync(g => g.StudentNumber == model.StudentNumber))
        {
            ModelState.AddModelError(nameof(model.StudentNumber), "Bu öğrenci numarası ile kayıtlı bir mezun zaten mevcut.");
        }

        if (!string.IsNullOrEmpty(model.Email) &&
            (await _userManager.FindByEmailAsync(model.Email) != null ||
             await _context.Graduates.AnyAsync(g => g.Email == model.Email)))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi sistemde zaten kayıtlı.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName,
            Role = AppConstants.RoleMezun,
            EmailConfirmed = true
        };

        var userResult = await _userManager.CreateAsync(user, model.Password);
        if (!userResult.Succeeded)
        {
            foreach (var error in userResult.Errors)
            {
                ModelState.AddModelError(string.Empty, TranslateIdentityError(error));
            }

            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, AppConstants.RoleMezun);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            ModelState.AddModelError(string.Empty, "Kullanıcı rolü atanırken bir hata oluştu. Lütfen tekrar deneyiniz.");
            return View(model);
        }

        var graduate = new Graduate
        {
            UserId = user.Id,
            StudentNumber = model.StudentNumber,
            FullName = model.FullName,
            Email = model.Email,
            Department = model.Department,
            GraduationYear = model.GraduationYear,
            Phone = model.Phone,
            EmploymentStatus = model.EmploymentStatus,
            City = model.City,
            LinkedInUrl = null,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            _context.Graduates.Add(graduate);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Kaydınız başarıyla oluşturuldu. Şimdi e-posta ve şifrenizle giriş yapabilirsiniz.";
            TempData["RegisteredEmail"] = model.Email;

            return RedirectToAction(nameof(Login), new { role = AppConstants.RoleMezun });
        }
        catch (DbUpdateException)
        {
            await _userManager.DeleteAsync(user);
            ModelState.AddModelError(string.Empty, "Kayıt oluşturulurken bir veritabanı hatası oluştu. Öğrenci numarası ve e-posta benzersiz olmalıdır.");
            return View(model);
        }
    }

    private static string TranslateIdentityError(IdentityError error)
    {
        return error.Code switch
        {
            "PasswordTooShort" => "Şifre en az 6 karakter olmalıdır.",
            "PasswordRequiresDigit" => "Şifre en az bir rakam (0-9) içermelidir.",
            "PasswordRequiresLower" => "Şifre en az bir küçük harf (a-z) içermelidir.",
            "PasswordRequiresUpper" => "Şifre en az bir büyük harf (A-Z) içermelidir.",
            "DuplicateEmail" or "DuplicateUserName" => "Bu e-posta adresi sistemde zaten kayıtlı.",
            _ => error.Description
        };
    }

    private static string? ResolveInitialRole(string? returnUrl, string? role)
    {
        if (string.Equals(role, AppConstants.RoleAdmin, StringComparison.OrdinalIgnoreCase))
        {
            return AppConstants.RoleAdmin;
        }

        if (string.Equals(role, AppConstants.RoleMezun, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(role, "User", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(role, "Kullanici", StringComparison.OrdinalIgnoreCase))
        {
            return AppConstants.RoleMezun;
        }

        if (!string.IsNullOrWhiteSpace(returnUrl))
        {
            if (returnUrl.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase) ||
                returnUrl.StartsWith("/Graduates", StringComparison.OrdinalIgnoreCase) ||
                returnUrl.StartsWith("/Companies", StringComparison.OrdinalIgnoreCase) ||
                returnUrl.StartsWith("/CareerRecords", StringComparison.OrdinalIgnoreCase))
            {
                return AppConstants.RoleAdmin;
            }

            if (returnUrl.StartsWith("/GraduatePortal", StringComparison.OrdinalIgnoreCase))
            {
                return AppConstants.RoleMezun;
            }
        }

        return null;
    }

    [HttpGet]
    [Authorize]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction(nameof(Login));
        }

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, TranslateIdentityError(error));
            }
            return View(model);
        }

        await _signInManager.RefreshSignInAsync(user);
        TempData["SuccessMessage"] = "Şifreniz başarıyla güncellendi.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Bu e-posta adresi ile kayıtlı bir kullanıcı bulunamadı.");
            return View(model);
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, TranslateIdentityError(error));
            }
            return View(model);
        }

        TempData["SuccessMessage"] = "Şifreniz başarıyla sıfırlandı. Yeni şifrenizle giriş yapabilirsiniz.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        TempData["SuccessMessage"] = "Sistemden güvenli şekilde çıkış yaptınız.";
        return RedirectToAction("Login", "Account");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
