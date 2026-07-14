using HabitSocial.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HabitSocial.BLL.Services
{
    public interface ISocialService
    {
        Task<bool> FollowUserAsync(Guid followerId, Guid targetUserId);
        Task<bool> UnfollowUserAsync(Guid followerId, Guid targetUserId);
        Task<IEnumerable<FeedResponse>> GetNewsfeedAsync(Guid userId);
    }
}