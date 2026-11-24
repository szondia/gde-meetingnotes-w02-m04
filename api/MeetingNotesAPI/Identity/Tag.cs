using System.ComponentModel.DataAnnotations;
namespace MeetingNotesAPI.Identity;
public sealed class Tag
{
    [Key] [MaxLength(32)] public string Id { get; set; } = "";
    [Required] [MaxLength(450)] public string OwnerId { get; set; } = "";
    [Required] [MaxLength(30)] public string Name { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
