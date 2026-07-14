using System;

namespace HabitSocial.DAL.Entities
{
    public class Follow
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid FollowerId { get; set; }
        public Guid TargetUserId { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual User Follower { get; set; } = null!;
        public virtual User TargetUser { get; set; } = null!;
    }
}
