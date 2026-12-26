using System.ComponentModel.DataAnnotations;

namespace MezunKariyerTakip.Models;

/// <summary>
/// Mezunun bir iş veya staj ilanına yaptığı başvuru kaydı.
/// </summary>
public class JobApplication
{
    public int Id { get; set; }

    public int JobPostingId { get; set; }
    public JobPosting? JobPosting { get; set; }

    public int GraduateId { get; set; }
    public Graduate? Graduate { get; set; }

    [StringLength(500)]
    [Display(Name = "Başvuru Notu")]
    public string? Note { get; set; }

    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
}
