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
        "Yapay Zeka Mühendisliği",
        "Elektrik-Elektronik Mühendisliği",
        "Endüstri Mühendisliği",
        "Makine Mühendisliği",
        "İnşaat Mühendisliği",
        "Mekatronik Mühendisliği",
        "Kimya Mühendisliği",
        "Biyomedikal Mühendisliği",
        "Yönetim Bilişim Sistemleri",
        "İşletme",
        "İktisat",
        "Maliye",
        "Uluslararası Ticaret ve Lojistik",
        "Mimarlık",
        "İç Mimarlık",
        "Hukuk",
        "Psikoloji",
        "Hemşirelik"
    ];

    public static readonly string[] Sectors =
    [
        "Biyoteknoloji",
        "Danışmanlık",
        "Denizcilik",
        "E-Ticaret",
        "Eğitim",
        "Elektrik ve Elektronik",
        "Enerji",
        "Finans ve Bankacılık",
        "Gıda ve Tarım",
        "Havacılık ve Uzay",
        "Hukuk",
        "İnsan Kaynakları",
        "İnşaat ve Gayrimenkul",
        "Kamu ve Sivil Toplum",
        "Kimya ve İlaç",
        "Lojistik ve Taşımacılık",
        "Madencilik ve Metalurji",
        "Medya ve İletişim",
        "Mimarlık ve Mühendislik",
        "Oyun ve Eğlence",
        "Pazarlama ve Reklam",
        "Perakende ve Mağazacılık",
        "Sağlık",
        "Savunma Sanayi",
        "Siber Güvenlik",
        "Sigortacılık",
        "Tekstil ve Hazır Giyim",
        "Telekomünikasyon",
        "Turizm ve Otelcilik",
        "Üretim ve Otomotiv",
        "Yapay Zeka ve Veri Bilimi",
        "Yazılım ve Bilişim",
        "Diğer"
    ];

    public const string TurkishPhoneRegex = @"^05\d{9}$";
    public const string TurkishPhoneErrorMessage = "Telefon numarası 05 ile başlamalı ve 11 haneli olmalıdır (Örn: 05321234567).";

    public static readonly string[] TurkishCities =
    [
        "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Amasya", "Ankara", "Antalya", "Artvin",
        "Aydın", "Balıkesir", "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur", "Bursa",
        "Çanakkale", "Çankırı", "Çorum", "Denizli", "Diyarbakır", "Edirne", "Elazığ", "Erzincan",
        "Erzurum", "Eskişehir", "Gaziantep", "Giresun", "Gümüşhane", "Hakkari", "Hatay", "Isparta",
        "Mersin", "İstanbul", "İzmir", "Kars", "Kastamonu", "Kayseri", "Kırklareli", "Kırşehir",
        "Kocaeli", "Konya", "Kütahya", "Malatya", "Manisa", "Kahramanmaraş", "Mardin", "Muğla",
        "Muş", "Nevşehir", "Niğde", "Ordu", "Rize", "Sakarya", "Samsun", "Siirt",
        "Sinop", "Sivas", "Tekirdağ", "Tokat", "Trabzon", "Tunceli", "Şanlıurfa", "Uşak",
        "Van", "Yozgat", "Zonguldak", "Aksaray", "Bayburt", "Karaman", "Kırıkkale", "Batman",
        "Şırnak", "Bartın", "Ardahan", "Iğdır", "Yalova", "Karabük", "Kilis", "Osmaniye",
        "Düzce"
    ];
}
