using HabitSocial.BLL.DTOs;
using HabitSocial.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HabitSocial.BLL.Services
{
    public interface IHabitService
    {
        Task<bool> CreateHabitAsync(CreateHabitRequest request);
        Task<bool> CheckInHabitAsync(Guid habitId, string? note);
        Task<IEnumerable<Habit>> GetUserHabitsAsync(Guid userId);
    }
}