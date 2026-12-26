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
    public DbSet<JobPosting> JobPostings => Set<JobPosting>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();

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

        builder.Entity<JobPosting>(entity =>
        {
            entity.HasOne(j => j.Company)
                  .WithMany()
                  .HasForeignKey(j => j.CompanyId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<JobApplication>(entity =>
        {
            entity.HasIndex(a => new { a.JobPostingId, a.GraduateId })
                  .IsUnique();

            entity.HasOne(a => a.JobPosting)
                  .WithMany(j => j.Applications)
                  .HasForeignKey(a => a.JobPostingId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.Graduate)
                  .WithMany()
                  .HasForeignKey(a => a.GraduateId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
