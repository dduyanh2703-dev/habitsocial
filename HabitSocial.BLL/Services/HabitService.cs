using HabitSocial.BLL.DTOs;
using HabitSocial.DAL.Entities;
using HabitSocial.DAL.Interfaces;
using HabitSocial.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace HabitSocial.BLL.Services
{
    public class HabitService : IHabitService
    {
        private readonly IGenericRepository<Habit> _habitRepository;
        private readonly IGenericRepository<CheckIn> _checkInRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly HabitSocialDbContext _dbContext;

        public HabitService(
            IGenericRepository<Habit> habitRepository,
            IGenericRepository<CheckIn> checkInRepository,
            IUnitOfWork unitOfWork,
            HabitSocialDbContext dbContext)
        {
            _habitRepository = habitRepository;
            _checkInRepository = checkInRepository;
            _unitOfWork = unitOfWork;
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Habit>> GetUserHabitsAsync(Guid userId)
        {
            return await _dbContext.Habits
                .Where(h => h.UserId == userId && h.Status == "active")
                .OrderByDescending(h => h.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> CreateHabitAsync(CreateHabitRequest request)
        {
            var habit = new Habit
            {
                UserId = request.UserId,
                Name = request.Name,
                Icon = request.Icon,
                Frequency = request.Frequency,
                GoalPerPeriod = (short)request.GoalPerPeriod,
                ReminderTime = TimeSpan.TryParse(request.ReminderTime, out var time) ? time : null,
                CurrentStreak = 0,
                LongestStreak = 0,
                Status = "active"
            };

            await _habitRepository.AddAsync(habit);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> CheckInHabitAsync(Guid habitId, string? note)
        {
            var habit = await _habitRepository.GetByIdAsync(habitId);
            if (habit == null || habit.Status != "active") return false;

            var today = DateTime.UtcNow.Date;

            // 1. Tạo bản ghi điểm danh mới
            var checkIn = new CheckIn
            {
                HabitId = habitId,
                CheckInDate = today,
                Note = note
            };
            await _checkInRepository.AddAsync(checkIn);

            // 2. Thuật toán xử lý Streak cơ bản (Dành cho tần suất Daily)
            // Lấy ngày check-in gần nhất trước đó (nếu có) để tính toán
            // Ở phiên bản MVP này, ta giả định người dùng check-in đều đặn mỗi ngày
            if (habit.CurrentStreak == 0)
            {
                habit.CurrentStreak = 1;
            }
            else
            {
                // Tăng streak nếu hôm nay là ngày tiếp theo của chuỗi
                habit.CurrentStreak += 1;
            }

            // Cập nhật kỷ lục chuỗi dài nhất nếu đạt mốc mới
            if (habit.CurrentStreak > habit.LongestStreak)
            {
                habit.LongestStreak = habit.CurrentStreak;
            }

            habit.UpdatedAt = DateTime.UtcNow;
            _habitRepository.Update(habit);

            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }
    }
}