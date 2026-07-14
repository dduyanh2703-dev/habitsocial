using System;
using System.Collections.Generic;

namespace HabitSocial.DAL.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string? Bio { get; set; }
        public string PrivacyMode { get; set; } = "public";
        public bool IsEmailVerified { get; set; }
        public int Xp { get; set; }
        public int Level { get; set; } = 1;
        public TimeSpan? DefaultReminderTime { get; set; }
        public bool IsLocked { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Quan hệ hệ thống (Navigation properties)
        public ICollection<Habit> Habits { get; set; } = new List<Habit>();
    }
}