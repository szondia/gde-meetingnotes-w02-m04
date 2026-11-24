using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace MeetingNotesAPI.Identity;
public sealed class MeetingNotesAuthDbContext(DbContextOptions<MeetingNotesAuthDbContext> options)
    : IdentityDbContext<MeetingUser>(options)
{
    public DbSet<MeetingJob> MeetingJobs => Set<MeetingJob>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<MeetingTag> MeetingTags => Set<MeetingTag>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<MeetingJob>().HasIndex(x => x.OwnerId);
        builder.Entity<Tag>().HasIndex(x => new { x.OwnerId, x.Name }).IsUnique();
        builder.Entity<MeetingTag>().HasKey(x => new { x.MeetingId, x.TagId });
        builder.Entity<MeetingTag>().HasIndex(x => x.TagId);
    }
}
