using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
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
        // MIÉRT: a SQLite nem tárolja a DateTime.Kind-ot, ezért visszaolvasáskor
        // Unspecified lesz belőle, és a JSON-válaszból lemarad a "Z" (UTC) jelölés.
        // Ez a konverter visszaállítja Utc-re íráskor és olvasáskor egyaránt.
        var utcConverter = new ValueConverter<DateTime, DateTime>(
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        builder.Entity<MeetingJob>().Property(x => x.CreatedAtUtc).HasConversion(utcConverter);
        builder.Entity<Tag>().Property(x => x.CreatedAtUtc).HasConversion(utcConverter);
        builder.Entity<MeetingJob>().HasIndex(x => x.OwnerId);
        builder.Entity<Tag>().HasIndex(x => new { x.OwnerId, x.Name }).IsUnique();
        builder.Entity<MeetingTag>().HasKey(x => new { x.MeetingId, x.TagId });
        builder.Entity<MeetingTag>().HasIndex(x => x.TagId);
    }
}
