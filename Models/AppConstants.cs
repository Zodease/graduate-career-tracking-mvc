namespace MezunKariyerTakip.Models;

/// <summary>
/// Sistem genelinde kullanılan sabit rol ve seçenek tanımları.
/// </summary>
public static class AppConstants
{
    public const string RoleAdmin = "Admin";
    public const string RoleMezun = "Mezun";

    public static readonly string[] EmploymentStatuses =
    [
        "Çalışıyor",
        "İş Arıyor",
        "Yüksek Lisans",
        "Serbest Çalışıyor"
    ];

    public static readonly string[] EmploymentTypes =
    [
        "Tam Zamanlı",
        "Yarı Zamanlı",
        "Staj",
        "Freelance",
        "Uzaktan"
    ];

    public static readonly string[] Departments =
    [
        "Bilgisayar Mühendisliği",
        "Yazılım Mühendisliği",
        "Elektrik-Elektronik Mühendisliği",
        "Endüstri Mühendisliği",
        "Makine Mühendisliği",
        "Yönetim Bilişim Sistemleri",
        "İşletme",
        "İktisat"
    ];

    public static readonly string[] Sectors =
    [
        "Yazılım ve Bilişim",
        "Finans ve Bankacılık",
        "Savunma Sanayi",
        "E-Ticaret",
        "Üretim ve Otomotiv",
        "Telekomünikasyon",
        "Danışmanlık",
        "Enerji",
        "Eğitim",
        "Sağlık"
    ];

    public static readonly string[] TurkishCities =
    [
        "Adana", "Ankara", "Antalya", "Bursa", "Diyarbakır", "Eskişehir",
        "Gaziantep", "İstanbul", "İzmir", "Kayseri", "Kocaeli", "Konya",
        "Mersin", "Samsun", "Trabzon", "Uzaktan"
    ];
}
