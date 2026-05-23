using System.Configuration;
using Microsoft.EntityFrameworkCore;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.DataAccess;

public class TutorSearchDbContext : DbContext
{
    public TutorSearchDbContext()
    {
    }

    public TutorSearchDbContext(DbContextOptions<TutorSearchDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tutor> Tutors => Set<Tutor>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ScheduleSlot> ScheduleSlots => Set<ScheduleSlot>();
    public DbSet<TutorWithdrawal> TutorWithdrawals => Set<TutorWithdrawal>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
            return;

        var cs = DatabaseInitializer.GetConnectionString();

        if (bool.TryParse(ConfigurationManager.AppSettings["EfEnableDetailedErrors"], out var detailed) && detailed)
            optionsBuilder.EnableDetailedErrors();

        if (bool.TryParse(ConfigurationManager.AppSettings["EfEnableSensitiveDataLogging"], out var sensitive) && sensitive)
            optionsBuilder.EnableSensitiveDataLogging();

        int? timeoutSeconds = null;
        if (int.TryParse(ConfigurationManager.AppSettings["EfCommandTimeoutSeconds"], out var timeoutValue))
            timeoutSeconds = timeoutValue;

        optionsBuilder.UseSqlServer(cs, sql =>
        {
            if (timeoutSeconds.HasValue)
                sql.CommandTimeout(timeoutSeconds.Value);
        });
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tutor>(e =>
        {
            e.ToTable("Tutors", tableBuilder => tableBuilder.HasTrigger("TR_Tutors_UpdatedAt"));
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.ImagePathsJson).HasColumnName("ImagePaths");
            e.Property(x => x.SubjectsJson).HasColumnName("Subjects");
        });

        modelBuilder.Entity<Client>(e =>
        {
            e.ToTable("Clients", tableBuilder => tableBuilder.HasTrigger("TR_Clients_UpdatedAt"));
            e.HasKey(x => x.Id);
        });

        modelBuilder.Entity<Booking>(e =>
        {
            e.ToTable("Bookings");
            e.HasKey(x => x.Id);

            e.HasOne(b => b.Tutor)
                .WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TutorId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(b => b.Slot)
                .WithMany()
                .HasForeignKey(b => b.SlotId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(b => b.Client)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ScheduleSlot>(e =>
        {
            e.ToTable("ScheduleSlots");
            e.HasKey(x => x.Id);

            e.HasOne(s => s.Tutor)
                .WithMany(t => t.ScheduleSlots)
                .HasForeignKey(s => s.TutorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Review>(e =>
        {
            e.ToTable("Reviews");
            e.HasKey(x => x.Id);

            e.HasOne(r => r.Tutor)
                .WithMany(t => t.Reviews)
                .HasForeignKey(r => r.TutorId);

            e.HasOne(r => r.Client)
                .WithMany(c => c.Reviews)
                .HasForeignKey(r => r.ClientId);
        });

        modelBuilder.Entity<Favorite>(e =>
        {
            e.ToTable("Favorites");
            e.HasKey(x => x.Id);

            e.HasIndex(x => new { x.ClientId, x.TutorId }).IsUnique();

            e.HasOne(f => f.Client)
                .WithMany(c => c.Favorites)
                .HasForeignKey(f => f.ClientId);

            e.HasOne(f => f.Tutor)
                .WithMany(t => t.Favorites)
                .HasForeignKey(f => f.TutorId);
        });

        modelBuilder.Entity<TutorWithdrawal>(e =>
        {
            e.ToTable("TutorWithdrawals");
            e.HasKey(x => x.Id);

            e.HasOne(w => w.Tutor)
                .WithMany(t => t.TutorWithdrawals)
                .HasForeignKey(w => w.TutorId);
        });

        modelBuilder.Entity<ChatMessage>(e =>
        {
            e.ToTable("ChatMessages");
            e.HasKey(x => x.Id);
            e.Property(x => x.SenderEmail).HasMaxLength(256);
            e.Property(x => x.Text).HasMaxLength(4000);
            e.HasIndex(x => new { x.ClientId, x.TutorId });

            e.HasOne(m => m.Client)
                .WithMany(c => c.ChatMessages)
                .HasForeignKey(m => m.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(m => m.Tutor)
                .WithMany(t => t.ChatMessages)
                .HasForeignKey(m => m.TutorId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
