using System;

namespace HabitSocial.BLL.DTOs
{
    public class FeedResponse
    {
        public Guid CheckInId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public string HabitName { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public string? Note { get; set; }
        public int CurrentStreak { get; set; }
    }
}