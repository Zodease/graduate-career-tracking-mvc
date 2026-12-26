using MezunKariyerTakip.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MezunKariyerTakip.Data;

/// <summary>
/// Uygulama ilk çalıştırıldığında rolleri, başlangıç Admin hesabını ve örnek test verilerini oluşturur.
/// </summary>
public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var configuration = services.GetRequiredService<IConfiguration>();

        // Bekleyen migration varsa uygula
        await context.Database.MigrateAsync();

        // 1. Rolleri oluştur
        string[] roles = [AppConstants.RoleAdmin, AppConstants.RoleMezun];
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // 2. Başlangıç Admin kullanıcısını oluştur
        var adminEmail = configuration["SeedSettings:AdminEmail"] ?? "admin@universite.edu.tr";
        var adminFullName = configuration["SeedSettings:AdminFullName"] ?? "Sistem Yöneticisi";
        var adminPassword = configuration["SeedSettings:AdminPassword"] ?? "Admin123!";
        var defaultGradPassword = configuration["SeedSettings:DefaultGraduatePassword"] ?? "Mezun123!";

        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = adminFullName,
                Role = AppConstants.RoleAdmin,
                EmailConfirmed = true
            };

            var createAdminResult = await userManager.CreateAsync(adminUser, adminPassword);
            if (createAdminResult.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, AppConstants.RoleAdmin);
            }
        }
        else if (!await userManager.IsInRoleAsync(adminUser, AppConstants.RoleAdmin))
        {
            await userManager.AddToRoleAsync(adminUser, AppConstants.RoleAdmin);
        }

        // 3. Örnek Şirketler (Alanlara göre gerçek şirketler - eksik olanları ekle)
        var realCompanies = new List<Company>
        {
            // Savunma Sanayi
            new() { CompanyName = "ASELSAN", Sector = "Savunma Sanayi", City = "Ankara", Website = "https://www.aselsan.com", Description = "Savunma elektroniği, haberleşme ve radar sistemleri alanında lider teknoloji şirketi." },
            new() { CompanyName = "TUSAŞ", Sector = "Savunma Sanayi", City = "Ankara", Website = "https://www.tusas.com", Description = "Havacılık ve uzay sistemleri tasarım, geliştirme ve üretim merkezi." },
            new() { CompanyName = "ROKETSAN", Sector = "Savunma Sanayi", City = "Ankara", Website = "https://www.roketsan.com.tr", Description = "Roket ve füze sistemleri tasarım ve üretim şirketi." },
            new() { CompanyName = "HAVELSAN", Sector = "Savunma Sanayi", City = "Ankara", Website = "https://www.havelsan.com.tr", Description = "Komuta kontrol, simülasyon ve siber güvenlik çözümleri." },
            new() { CompanyName = "STM", Sector = "Savunma Sanayi", City = "Ankara", Website = "https://www.stm.com.tr", Description = "Savunma teknolojileri mühendislik ve danışmanlık şirketi." },

            // Yazılım ve Bilişim
            new() { CompanyName = "SoftTech A.Ş.", Sector = "Yazılım ve Bilişim", City = "İstanbul", Website = "https://www.softtech.com.tr", Description = "Kurumsal yazılım geliştirme, mobil uygulamalar ve bulut dönüşüm projeleri." },
            new() { CompanyName = "Logo Yazılım", Sector = "Yazılım ve Bilişim", City = "Kocaeli", Website = "https://www.logo.com.tr", Description = "Kurumsal kaynak planlama (ERP) ve iş yazılımları geliştiricisi." },
            new() { CompanyName = "Insider", Sector = "Yazılım ve Bilişim", City = "İstanbul", Website = "https://useinsider.com", Description = "Yapay zeka destekli çok kanallı müşteri deneyimi platformu." },
            new() { CompanyName = "Peak Games", Sector = "Yazılım ve Bilişim", City = "İstanbul", Website = "https://peak.com", Description = "Küresel ölçekte mobil oyun geliştirme şirketi." },
            new() { CompanyName = "OBSS Teknoloji", Sector = "Yazılım ve Bilişim", City = "İstanbul", Website = "https://obss.tech", Description = "Kurumsal yazılım, yapay zeka ve bulut çözümleri." },

            // E-Ticaret
            new() { CompanyName = "Trendyol Tech", Sector = "E-Ticaret", City = "İstanbul", Website = "https://tech.trendyol.com", Description = "Yüksek ölçekli e-ticaret altyapısı ve yapay zeka çözümleri geliştiren teknoloji merkezi." },
            new() { CompanyName = "Hepsiburada", Sector = "E-Ticaret", City = "İstanbul", Website = "https://www.hepsiburada.com", Description = "Türkiye'nin önde gelen e-ticaret ve teknoloji platformu." },
            new() { CompanyName = "Getir", Sector = "E-Ticaret", City = "İstanbul", Website = "https://getir.com", Description = "Hızlı teslimat ve perakende teknolojileri şirketi." },
            new() { CompanyName = "Sahibinden.com", Sector = "E-Ticaret", City = "İstanbul", Website = "https://www.sahibinden.com", Description = "Online ilan ve e-ticaret platformu." },

            // Finans ve Bankacılık
            new() { CompanyName = "Garanti BBVA Teknoloji", Sector = "Finans ve Bankacılık", City = "İstanbul", Website = "https://www.garantibbvateknoloji.com.tr", Description = "Dijital bankacılık, ödeme sistemleri ve finansal yazılım çözümleri." },
            new() { CompanyName = "Akbank Teknoloji", Sector = "Finans ve Bankacılık", City = "Kocaeli", Website = "https://www.akbank.com", Description = "Yeni nesil bankacılık ve finansal teknoloji geliştirme merkezi." },
            new() { CompanyName = "İş Bankası (İşTech)", Sector = "Finans ve Bankacılık", City = "İstanbul", Website = "https://www.isbank.com.tr", Description = "Kurumsal bankacılık ve dijital finans altyapıları." },
            new() { CompanyName = "Yapı Kredi Teknoloji", Sector = "Finans ve Bankacılık", City = "İstanbul", Website = "https://www.yapikrediteknoloji.com.tr", Description = "Finansal yazılım, mobil bankacılık ve veri analitiği." },

            // Telekomünikasyon
            new() { CompanyName = "Turkcell Teknoloji", Sector = "Telekomünikasyon", City = "İstanbul", Website = "https://www.turkcell.com.tr", Description = "Telekomünikasyon, bulut bilişim ve büyük veri mühendisliği hizmetleri." },
            new() { CompanyName = "Türk Telekom", Sector = "Telekomünikasyon", City = "Ankara", Website = "https://www.turktelekom.com.tr", Description = "Sabit, mobil iletişim ve fiber altyapı hizmetleri." },
            new() { CompanyName = "Vodafone Türkiye", Sector = "Telekomünikasyon", City = "İstanbul", Website = "https://www.vodafone.com.tr", Description = "Mobil iletişim ve dijital kurumsal çözümler." },

            // Üretim ve Otomotiv
            new() { CompanyName = "Ford Otosan", Sector = "Üretim ve Otomotiv", City = "Kocaeli", Website = "https://www.fordotosan.com.tr", Description = "Ticari araç üretimi, Ar-Ge ve otonom sürüş teknolojileri." },
            new() { CompanyName = "TOFAŞ", Sector = "Üretim ve Otomotiv", City = "Bursa", Website = "https://www.tofas.com.tr", Description = "Otomotiv üretimi ve mühendislik geliştirme merkezi." },
            new() { CompanyName = "Arçelik", Sector = "Üretim ve Otomotiv", City = "İstanbul", Website = "https://www.arcelikglobal.com", Description = "Küresel beyaz eşya, elektronik ve akıllı ev teknolojileri." },
            new() { CompanyName = "Vestel", Sector = "Üretim ve Otomotiv", City = "Manisa", Website = "https://www.vestel.com.tr", Description = "Tüketici elektroniği, beyaz eşya ve mobilite çözümleri." },

            // Enerji
            new() { CompanyName = "Enerjisa Üretim", Sector = "Enerji", City = "İzmir", Website = "https://www.enerjisauretim.com", Description = "Yenilenebilir enerji santralleri ve akıllı şebeke yönetimi." },
            new() { CompanyName = "TÜPRAŞ", Sector = "Enerji", City = "Kocaeli", Website = "https://www.tupras.com.tr", Description = "Enerji üretimi, rafinaj ve sürdürülebilir yakıt teknolojileri." },
            new() { CompanyName = "Zorlu Enerji", Sector = "Enerji", City = "İstanbul", Website = "https://www.zorluenerji.com.tr", Description = "Jeotermal, rüzgar ve elektrikli araç şarj ağı çözümleri." },

            // Danışmanlık
            new() { CompanyName = "Deloitte Türkiye", Sector = "Danışmanlık", City = "İstanbul", Website = "https://www2.deloitte.com/tr", Description = "Denetim, vergi, kurumsal finansman ve teknoloji danışmanlığı." },
            new() { CompanyName = "PwC Türkiye", Sector = "Danışmanlık", City = "İstanbul", Website = "https://www.pwc.com.tr", Description = "Bağımsız denetim, yönetim ve strateji danışmanlığı." },
            new() { CompanyName = "EY Türkiye", Sector = "Danışmanlık", City = "İstanbul", Website = "https://www.ey.com/tr_tr", Description = "Kurumsal dönüşüm, risk ve finans danışmanlığı." },

            // Eğitim
            new() { CompanyName = "Bahçeşehir Üniversitesi", Sector = "Eğitim", City = "İstanbul", Website = "https://bau.edu.tr", Description = "Yükseköğretim, akademik araştırma ve teknoloji geliştirme." },
            new() { CompanyName = "BilgeAdam Akademi", Sector = "Eğitim", City = "İstanbul", Website = "https://www.bilgeadam.com", Description = "Yazılım, veri bilimi ve kurumsal bilişim eğitimleri." },

            // Sağlık
            new() { CompanyName = "Acıbadem Sağlık Grubu", Sector = "Sağlık", City = "İstanbul", Website = "https://www.acibadem.com.tr", Description = "Özel sağlık hizmetleri ve medikal teknoloji yönetimi." },
            new() { CompanyName = "Memorial Sağlık Grubu", Sector = "Sağlık", City = "İstanbul", Website = "https://www.memorial.com.tr", Description = "Hastane işletmeciliği ve sağlık bilişimi." }
        };

        var existingCompanyNames = await context.Companies
            .Select(c => c.CompanyName)
            .ToListAsync();
        var existingSet = new HashSet<string>(existingCompanyNames, StringComparer.OrdinalIgnoreCase);
        var missingCompanies = realCompanies
            .Where(c => !existingSet.Contains(c.CompanyName))
            .ToList();

        if (missingCompanies.Count > 0)
        {
            context.Companies.AddRange(missingCompanies);
            await context.SaveChangesAsync();
        }

        // 4. Örnek Mezunlar ve Kullanıcı Hesapları
        if (!await context.Graduates.AnyAsync())
        {
            var sampleGraduates = new[]
            {
                new
                {
                    StudentNumber = "2019010101",
                    FullName = "Ahmet Yılmaz",
                    Email = "ahmet.yilmaz@mezun.edu.tr",
                    Department = "Bilgisayar Mühendisliği",
                    GraduationYear = 2023,
                    Phone = "05321112233",
                    EmploymentStatus = "Çalışıyor",
                    City = "İstanbul",
                    LinkedInUrl = "https://www.linkedin.com/in/ahmet-yilmaz-demo"
                },
                new
                {
                    StudentNumber = "2019010102",
                    FullName = "Zeynep Kaya",
                    Email = "zeynep.kaya@mezun.edu.tr",
                    Department = "Yazılım Mühendisliği",
                    GraduationYear = 2023,
                    Phone = "05332223344",
                    EmploymentStatus = "Çalışıyor",
                    City = "Ankara",
                    LinkedInUrl = "https://www.linkedin.com/in/zeynep-kaya-demo"
                },
                new
                {
                    StudentNumber = "2018010205",
                    FullName = "Mehmet Demir",
                    Email = "mehmet.demir@mezun.edu.tr",
                    Department = "Elektrik-Elektronik Mühendisliği",
                    GraduationYear = 2022,
                    Phone = "05353334455",
                    EmploymentStatus = "Çalışıyor",
                    City = "Ankara",
                    LinkedInUrl = "https://www.linkedin.com/in/mehmet-demir-demo"
                },
                new
                {
                    StudentNumber = "2020010310",
                    FullName = "Elif Şahin",
                    Email = "elif.sahin@mezun.edu.tr",
                    Department = "Endüstri Mühendisliği",
                    GraduationYear = 2024,
                    Phone = "05364445566",
                    EmploymentStatus = "İş Arıyor",
                    City = "İzmir",
                    LinkedInUrl = "https://www.linkedin.com/in/elif-sahin-demo"
                },
                new
                {
                    StudentNumber = "2017010118",
                    FullName = "Caner Öztürk",
                    Email = "caner.ozturk@mezun.edu.tr",
                    Department = "Bilgisayar Mühendisliği",
                    GraduationYear = 2021,
                    Phone = "05375556677",
                    EmploymentStatus = "Çalışıyor",
                    City = "İstanbul",
                    LinkedInUrl = "https://www.linkedin.com/in/caner-ozturk-demo"
                },
                new
                {
                    StudentNumber = "2020010412",
                    FullName = "Selin Arslan",
                    Email = "selin.arslan@mezun.edu.tr",
                    Department = "Yönetim Bilişim Sistemleri",
                    GraduationYear = 2024,
                    Phone = "05386667788",
                    EmploymentStatus = "Çalışıyor",
                    City = "İstanbul",
                    LinkedInUrl = "https://www.linkedin.com/in/selin-arslan-demo"
                },
                new
                {
                    StudentNumber = "2019010509",
                    FullName = "Burak Çelik",
                    Email = "burak.celik@mezun.edu.tr",
                    Department = "Makine Mühendisliği",
                    GraduationYear = 2023,
                    Phone = "05397778899",
                    EmploymentStatus = "Yüksek Lisans",
                    City = "İzmir",
                    LinkedInUrl = "https://www.linkedin.com/in/burak-celik-demo"
                },
                new
                {
                    StudentNumber = "2021010220",
                    FullName = "Deniz Aydın",
                    Email = "deniz.aydin@mezun.edu.tr",
                    Department = "Yazılım Mühendisliği",
                    GraduationYear = 2025,
                    Phone = "05418889900",
                    EmploymentStatus = "İş Arıyor",
                    City = "Kocaeli",
                    LinkedInUrl = "https://www.linkedin.com/in/deniz-aydin-demo"
                },
                new
                {
                    StudentNumber = "2018010604",
                    FullName = "Merve Yıldız",
                    Email = "merve.yildiz@mezun.edu.tr",
                    Department = "İşletme",
                    GraduationYear = 2022,
                    Phone = "05429990011",
                    EmploymentStatus = "Serbest Çalışıyor",
                    City = "İstanbul",
                    LinkedInUrl = "https://www.linkedin.com/in/merve-yildiz-demo"
                }
            };

            var createdGraduates = new List<Graduate>();

            foreach (var item in sampleGraduates)
            {
                var user = await userManager.FindByEmailAsync(item.Email);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = item.Email,
                        Email = item.Email,
                        FullName = item.FullName,
                        Role = AppConstants.RoleMezun,
                        EmailConfirmed = true
                    };
                    var result = await userManager.CreateAsync(user, defaultGradPassword);
                    if (!result.Succeeded) continue;
                    await userManager.AddToRoleAsync(user, AppConstants.RoleMezun);
                }

                var graduate = new Graduate
                {
                    UserId = user.Id,
                    StudentNumber = item.StudentNumber,
                    FullName = item.FullName,
                    Email = item.Email,
                    Department = item.Department,
                    GraduationYear = item.GraduationYear,
                    Phone = item.Phone,
                    EmploymentStatus = item.EmploymentStatus,
                    City = item.City,
                    LinkedInUrl = item.LinkedInUrl,
                    CreatedAt = DateTime.UtcNow.AddDays(-Random.Shared.Next(5, 180))
                };

                context.Graduates.Add(graduate);
                createdGraduates.Add(graduate);
            }

            await context.SaveChangesAsync();

            // 5. Örnek Kariyer Kayıtları
            var companies = await context.Companies.ToListAsync();
            Company? FindCompany(string namePart) =>
                companies.FirstOrDefault(c => c.CompanyName.Contains(namePart, StringComparison.OrdinalIgnoreCase));

            Graduate? FindGrad(string studentNo) =>
                createdGraduates.FirstOrDefault(g => g.StudentNumber == studentNo);

            var careerSeed = new List<CareerRecord>();

            var ahmet = FindGrad("2019010101");
            var trendyol = FindCompany("Trendyol");
            var softtech = FindCompany("SoftTech");
            if (ahmet != null && trendyol != null && softtech != null)
            {
                careerSeed.Add(new CareerRecord
                {
                    GraduateId = ahmet.Id,
                    CompanyId = softtech.Id,
                    JobTitle = "Yazılım Geliştirme Stajyeri",
                    EmploymentType = "Staj",
                    StartDate = new DateTime(2022, 7, 1),
                    EndDate = new DateTime(2022, 9, 15),
                    IsCurrentJob = false,
                    Description = "ASP.NET Core ve SQL Server ile kurumsal iç portal geliştirme."
                });
                careerSeed.Add(new CareerRecord
                {
                    GraduateId = ahmet.Id,
                    CompanyId = trendyol.Id,
                    JobTitle = "Backend Yazılım Mühendisi",
                    EmploymentType = "Tam Zamanlı",
                    StartDate = new DateTime(2023, 8, 1),
                    EndDate = null,
                    IsCurrentJob = true,
                    Description = "Sipariş ve lojistik mikroservislerinin geliştirilmesi ve performans optimizasyonu."
                });
            }

            var zeynep = FindGrad("2019010102");
            var aselsan = FindCompany("ASELSAN");
            if (zeynep != null && aselsan != null)
            {
                careerSeed.Add(new CareerRecord
                {
                    GraduateId = zeynep.Id,
                    CompanyId = aselsan.Id,
                    JobTitle = "Gömülü Sistem Yazılım Mühendisi",
                    EmploymentType = "Tam Zamanlı",
                    StartDate = new DateTime(2023, 9, 1),
                    EndDate = null,
                    IsCurrentJob = true,
                    Description = "Gerçek zamanlı haberleşme sistemleri için C++ ve C# arayüz geliştirme."
                });
            }

            var mehmet = FindGrad("2018010205");
            var tusas = FindCompany("TUSAŞ");
            if (mehmet != null && tusas != null)
            {
                careerSeed.Add(new CareerRecord
                {
                    GraduateId = mehmet.Id,
                    CompanyId = tusas.Id,
                    JobTitle = "Aviyonik Sistem Mühendisi",
                    EmploymentType = "Tam Zamanlı",
                    StartDate = new DateTime(2022, 10, 1),
                    EndDate = null,
                    IsCurrentJob = true,
                    Description = "Aviyonik test donanımları ve sinyal işleme doğrulama süreçleri."
                });
            }

            var caner = FindGrad("2017010118");
            var garanti = FindCompany("Garanti");
            var logo = FindCompany("Logo");
            if (caner != null && garanti != null && logo != null)
            {
                careerSeed.Add(new CareerRecord
                {
                    GraduateId = caner.Id,
                    CompanyId = logo.Id,
                    JobTitle = "Junior .NET Developer",
                    EmploymentType = "Tam Zamanlı",
                    StartDate = new DateTime(2021, 7, 15),
                    EndDate = new DateTime(2023, 3, 1),
                    IsCurrentJob = false,
                    Description = "ERP modülleri için REST API ve raporlama geliştirme."
                });
                careerSeed.Add(new CareerRecord
                {
                    GraduateId = caner.Id,
                    CompanyId = garanti.Id,
                    JobTitle = "Kıdemli Yazılım Uzmanı",
                    EmploymentType = "Tam Zamanlı",
                    StartDate = new DateTime(2023, 4, 1),
                    EndDate = null,
                    IsCurrentJob = true,
                    Description = "Açık bankacılık API servisleri ve güvenlik mimarisi."
                });
            }

            var selin = FindGrad("2020010412");
            var turkcell = FindCompany("Turkcell");
            if (selin != null && turkcell != null)
            {
                careerSeed.Add(new CareerRecord
                {
                    GraduateId = selin.Id,
                    CompanyId = turkcell.Id,
                    JobTitle = "İş Analisti",
                    EmploymentType = "Tam Zamanlı",
                    StartDate = new DateTime(2024, 7, 1),
                    EndDate = null,
                    IsCurrentJob = true,
                    Description = "CRM dijital dönüşüm projelerinde gereksinim analizi ve ürün yönetimi."
                });
            }

            var elif = FindGrad("2020010310");
            var enerjisa = FindCompany("Enerjisa");
            if (elif != null && enerjisa != null)
            {
                careerSeed.Add(new CareerRecord
                {
                    GraduateId = elif.Id,
                    CompanyId = enerjisa.Id,
                    JobTitle = "Operasyon Planlama Stajyeri",
                    EmploymentType = "Staj",
                    StartDate = new DateTime(2024, 2, 1),
                    EndDate = new DateTime(2024, 6, 15),
                    IsCurrentJob = false,
                    Description = "Santral bakım süreçleri ve veri analitiği raporlaması."
                });
            }

            var merve = FindGrad("2018010604");
            if (merve != null && softtech != null)
            {
                careerSeed.Add(new CareerRecord
                {
                    GraduateId = merve.Id,
                    CompanyId = softtech.Id,
                    JobTitle = "Dijital Pazarlama Danışmanı",
                    EmploymentType = "Freelance",
                    StartDate = new DateTime(2023, 1, 10),
                    EndDate = null,
                    IsCurrentJob = true,
                    Description = "B2B teknoloji ürünleri için büyüme stratejileri ve marka yönetimi."
                });
            }

            if (careerSeed.Count > 0)
            {
                context.CareerRecords.AddRange(careerSeed);
                await context.SaveChangesAsync();
            }
        }

        // 6. Örnek Mentorlar (Henüz mentor yoksa örnek mezunları mentor olarak işaretle)
        if (!await context.Graduates.AnyAsync(g => g.IsMentor))
        {
            var mentorMap = new Dictionary<string, string>
            {
                ["2019010101"] = "Backend Geliştirme (.NET), Mikroservisler ve Teknik Mülakat Hazırlığı",
                ["2019010102"] = "Gömülü Sistemler, Savunma Sanayi Staj ve Kariyer Yolculuğu",
                ["2017010118"] = "Finans Teknolojileri, Açık Bankacılık ve Kıdemli Yazılım Kariyeri"
            };

            var candidates = await context.Graduates
                .Where(g => mentorMap.Keys.Contains(g.StudentNumber))
                .ToListAsync();

            foreach (var grad in candidates)
            {
                grad.IsMentor = true;
                grad.MentorTopics = mentorMap[grad.StudentNumber];
            }

            if (candidates.Count > 0)
            {
                await context.SaveChangesAsync();
            }
        }

        // 7. Örnek İş ve Staj İlanları
        if (!await context.JobPostings.AnyAsync())
        {
            var allCompanies = await context.Companies.ToListAsync();
            Company? GetCo(string namePart) =>
                allCompanies.FirstOrDefault(c => c.CompanyName.Contains(namePart, StringComparison.OrdinalIgnoreCase));

            var trendyolCo = GetCo("Trendyol");
            var aselsanCo = GetCo("ASELSAN");
            var softtechCo = GetCo("SoftTech");
            var garantiCo = GetCo("Garanti");

            var sampleJobs = new List<JobPosting>();
            if (trendyolCo != null)
            {
                sampleJobs.Add(new JobPosting
                {
                    Title = "Junior Backend Developer (.NET / Go)",
                    CompanyId = trendyolCo.Id,
                    Department = "Bilgisayar Mühendisliği",
                    EmploymentType = "Tam Zamanlı",
                    City = "İstanbul",
                    Description = "Yüksek trafikli e-ticaret mikroservislerinde çalışacak, veri yapıları ve API geliştirme konusunda hevesli yeni mezun takım arkadaşları arıyoruz.",
                    IsActive = true
                });
            }
            if (aselsanCo != null)
            {
                sampleJobs.Add(new JobPosting
                {
                    Title = "Aday Mühendis / Uzun Dönem Stajyer",
                    CompanyId = aselsanCo.Id,
                    Department = "Elektrik-Elektronik Mühendisliği",
                    EmploymentType = "Staj",
                    City = "Ankara",
                    Description = "Savunma elektroniği ve haberleşme sistemleri Ar-Ge projelerinde görev alacak son sınıf öğrencisi ve yeni mezunlar.",
                    IsActive = true
                });
            }
            if (softtechCo != null)
            {
                sampleJobs.Add(new JobPosting
                {
                    Title = "Full-Stack Yazılım Uzmanı (ASP.NET Core)",
                    CompanyId = softtechCo.Id,
                    Department = "Yazılım Mühendisliği",
                    EmploymentType = "Uzaktan",
                    City = "İstanbul",
                    Description = "Kurumsal web uygulamaları, EF Core ve modern frontend teknolojileri ile ürün geliştirme süreçlerinde yer alacak mezunlar.",
                    IsActive = true
                });
            }
            if (garantiCo != null)
            {
                sampleJobs.Add(new JobPosting
                {
                    Title = "Veri Analitiği ve İş Zekası Uzman Yardımcısı",
                    CompanyId = garantiCo.Id,
                    Department = "Yönetim Bilişim Sistemleri",
                    EmploymentType = "Tam Zamanlı",
                    City = "İstanbul",
                    Description = "Bankacılık veri ambarı, SQL raporlama ve iş zekası panelleri üzerine çalışacak yeni mezunlar.",
                    IsActive = true
                });
            }

            if (sampleJobs.Count > 0)
            {
                context.JobPostings.AddRange(sampleJobs);
                await context.SaveChangesAsync();
            }
        }
    }
}
