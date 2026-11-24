using System.ComponentModel.DataAnnotations;
namespace MeetingNotesAPI.Identity;
public sealed class MeetingTag
{
    [Required] [MaxLength(32)] public string MeetingId { get; set; } = "";
    [Required] [MaxLength(32)] public string TagId { get; set; } = "";
}
