using System;

namespace HabitSocial.DAL.Entities
{
    public class CheckIn
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid HabitId { get; set; }
        public DateTime CheckInDate { get; set; } // Map với kiểu DATE trong SQL
        public string? Note { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation property
        public Habit Habit { get; set; } = null!;
    }
}