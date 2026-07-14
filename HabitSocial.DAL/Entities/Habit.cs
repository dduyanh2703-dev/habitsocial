using System;
using System.Collections.Generic;

namespace HabitSocial.DAL.Entities
{
    public class Habit
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public string Frequency { get; set; } = "daily";
        public short? CustomDaysMask { get; set; }
        public short GoalPerPeriod { get; set; } = 1;
        public string Status { get; set; } = "active";
        public int CurrentStreak { get; set; }
        public int LongestStreak { get; set; }
        public TimeSpan? ReminderTime { get; set; }
        public bool ShareOnMilestone { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public User User { get; set; } = null!;
        public ICollection<CheckIn> CheckIns { get; set; } = new List<CheckIn>();
    }
}