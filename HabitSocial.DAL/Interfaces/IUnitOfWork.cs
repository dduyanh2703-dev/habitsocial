using System;
using System.Threading.Tasks;

namespace HabitSocial.DAL.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        Task<int> SaveChangesAsync();
    }
}