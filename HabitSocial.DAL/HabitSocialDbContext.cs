using HabitSocial.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace HabitSocial.DAL
{
    public class HabitSocialDbContext : DbContext
    {
        public HabitSocialDbContext(DbContextOptions<HabitSocialDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Habit> Habits { get; set; } = null!;
        public DbSet<CheckIn> CheckIns { get; set; } = null!;
        public DbSet<Follow> Follows { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Cấu hình bảng Users
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users", "dbo");
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(256).IsRequired();
                entity.Property(e => e.PasswordHash).HasColumnName("password_hash").HasMaxLength(512).IsRequired();
                entity.Property(e => e.DisplayName).HasColumnName("display_name").HasMaxLength(100).IsRequired();
                entity.Property(e => e.AvatarUrl).HasColumnName("avatar_url").HasMaxLength(512);
                entity.Property(e => e.Bio).HasColumnName("bio").HasMaxLength(300);
                entity.Property(e => e.PrivacyMode).HasColumnName("privacy_mode").HasMaxLength(20).HasDefaultValue("public");
                entity.Property(e => e.IsEmailVerified).HasColumnName("is_email_verified");
                entity.Property(e => e.Xp).HasColumnName("xp");
                entity.Property(e => e.Level).HasColumnName("level").HasDefaultValue(1);
                entity.Property(e => e.DefaultReminderTime).HasColumnName("default_reminder_time");
                entity.Property(e => e.IsLocked).HasColumnName("is_locked");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("SYSUTCDATETIME()");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("SYSUTCDATETIME()");

                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.DisplayName);
            });

            // 2. Cấu hình bảng Habits
            modelBuilder.Entity<Habit>(entity =>
            {
                entity.ToTable("habits", "dbo", tb => tb.HasTrigger("trg_habits_updated"));
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
                entity.Property(e => e.Icon).HasColumnName("icon").HasMaxLength(50);
                entity.Property(e => e.Frequency).HasColumnName("frequency").HasMaxLength(20).HasDefaultValue("daily");
                entity.Property(e => e.CustomDaysMask).HasColumnName("custom_days_mask");
                entity.Property(e => e.GoalPerPeriod).HasColumnName("goal_per_period").HasDefaultValue(1);
                entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("active");
                entity.Property(e => e.CurrentStreak).HasColumnName("current_streak");
                entity.Property(e => e.LongestStreak).HasColumnName("longest_streak");
                entity.Property(e => e.ReminderTime).HasColumnName("reminder_time");
                entity.Property(e => e.ShareOnMilestone).HasColumnName("share_on_milestone").HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("SYSUTCDATETIME()");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("SYSUTCDATETIME()");

                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => new { e.UserId, e.Status });

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Habits)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // 3. Cấu hình bảng CheckIns
            modelBuilder.Entity<CheckIn>(entity =>
            {
                entity.ToTable("check_ins", "dbo");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.HabitId).HasColumnName("habit_id");
                entity.Property(e => e.CheckInDate).HasColumnName("check_in_date").HasColumnType("date").IsRequired();
                entity.Property(e => e.Note).HasColumnName("note").HasMaxLength(500);
                entity.Property(e => e.ImageUrl).HasColumnName("image_url").HasMaxLength(512);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("SYSUTCDATETIME()");

                entity.HasIndex(e => new { e.HabitId, e.CheckInDate }).IsUnique();

                entity.HasOne(d => d.Habit)
                    .WithMany(p => p.CheckIns)
                    .HasForeignKey(d => d.HabitId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // 4. Cấu hình bảng Follows
            modelBuilder.Entity<Follow>(entity =>
            {
                entity.ToTable("follows", "dbo");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FollowerId).HasColumnName("follower_id");
                entity.Property(e => e.TargetUserId).HasColumnName("target_user_id");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("SYSUTCDATETIME()");

                entity.HasOne(d => d.Follower)
                    .WithMany()
                    .HasForeignKey(d => d.FollowerId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(d => d.TargetUser)
                    .WithMany()
                    .HasForeignKey(d => d.TargetUserId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
        }
    }
}