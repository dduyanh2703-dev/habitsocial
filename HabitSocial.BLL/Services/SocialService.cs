using HabitSocial.BLL.DTOs;
using HabitSocial.DAL;
using HabitSocial.DAL.Entities;
using HabitSocial.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HabitSocial.BLL.Services
{
    public class SocialService : ISocialService
    {
        private readonly IGenericRepository<Follow> _followRepository;
        private readonly HabitSocialDbContext _dbContext;
        private readonly IUnitOfWork _unitOfWork;

        public SocialService(IGenericRepository<Follow> followRepository, HabitSocialDbContext dbContext, IUnitOfWork unitOfWork)
        {
            _followRepository = followRepository;
            _dbContext = dbContext;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> FollowUserAsync(Guid followerId, Guid targetUserId)
        {
            if (followerId == targetUserId) return false;

            var existingFollow = await _dbContext.Set<Follow>()
                .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.TargetUserId == targetUserId);
            
            if (existingFollow != null) return true; // Already following

            var follow = new Follow
            {
                FollowerId = followerId,
                TargetUserId = targetUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _followRepository.AddAsync(follow);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UnfollowUserAsync(Guid followerId, Guid targetUserId)
        {
            var follow = await _dbContext.Set<Follow>()
                .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.TargetUserId == targetUserId);

            if (follow == null) return false;

            _followRepository.Delete(follow);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        public async Task<IEnumerable<FeedResponse>> GetNewsfeedAsync(Guid userId)
        {
            var followingIds = await _dbContext.Set<Follow>()
                .Where(f => f.FollowerId == userId)
                .Select(f => f.TargetUserId)
                .ToListAsync();

            var feed = await (from c in _dbContext.CheckIns
                              join h in _dbContext.Habits on c.HabitId equals h.Id
                              join u in _dbContext.Users on h.UserId equals u.Id
                              where followingIds.Contains(u.Id)
                              orderby c.CreatedAt descending
                              select new FeedResponse
                              {
                                  CheckInId = c.Id,
                                  DisplayName = u.DisplayName,
                                  AvatarUrl = u.AvatarUrl ?? "",
                                  HabitName = h.Name,
                                  Icon = h.Icon ?? "",
                                  CheckInDate = c.CheckInDate,
                                  Note = c.Note,
                                  CurrentStreak = h.CurrentStreak
                              }).Take(50).ToListAsync();

            return feed;
        }
    }
}
