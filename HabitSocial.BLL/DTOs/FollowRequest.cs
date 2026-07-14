using System;

namespace HabitSocial.BLL.DTOs
{
    public class FollowRequest
    {
        public Guid TargetUserId { get; set; } // ID của người bạn muốn theo dõi
    }
}