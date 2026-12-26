using MezunKariyerTakip.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MezunKariyerTakip.Data;

/// <summary>
/// Entity Framework Core veritabanı bağlamı (Identity ve uygulama tabloları).
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Graduate> Graduates => Set<Graduate>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<CareerRecord> CareerRecords => Set<CareerRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Graduate yapılandırması
        builder.Entity<Graduate>(entity =>
        {
            // Öğrenci numarası benzersiz olmalıdır
            entity.HasIndex(g => g.StudentNumber)
                  .IsUnique();

            // Her kullanıcı hesabının en fazla bir mezun profili olabilir
            entity.HasIndex(g => g.UserId)
                  .IsUnique();

            entity.HasOne(g => g.User)
                  .WithOne(u => u.Graduate)
                  .HasForeignKey<Graduate>(g => g.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // CareerRecord yapılandırması
        builder.Entity<CareerRecord>(entity =>
        {
            entity.HasOne(c => c.Graduate)
                  .WithMany(g => g.CareerRecords)
                  .HasForeignKey(c => c.GraduateId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Şirket silinirken bağlı kariyer kayıtları varsa silmeyi engelle
            entity.HasOne(c => c.Company)
                  .WithMany(co => co.CareerRecords)
                  .HasForeignKey(c => c.CompanyId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
