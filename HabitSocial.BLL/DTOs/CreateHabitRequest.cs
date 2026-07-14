using System;

namespace HabitSocial.BLL.DTOs
{
    public class CreateHabitRequest
    {
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Frequency { get; set; } = "daily"; // daily, weekly, custom
        public int GoalPerPeriod { get; set; } = 1;
        public string? ReminderTime { get; set; } // Định dạng "HH:mm"
    }
}