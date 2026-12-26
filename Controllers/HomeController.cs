using System.Diagnostics;
using MezunKariyerTakip.Models;
using Microsoft.AspNetCore.Mvc;

namespace MezunKariyerTakip.Controllers;

/// <summary>
/// Ana yönlendirme ve hata denetleyicisi.
/// </summary>
public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole(AppConstants.RoleAdmin))
            {
                return RedirectToAction("Index", "Admin");
            }

            if (User.IsInRole(AppConstants.RoleMezun))
            {
                return RedirectToAction("Index", "GraduatePortal");
            }
        }

        return RedirectToAction("Login", "Account");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
