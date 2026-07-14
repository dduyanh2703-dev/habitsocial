using HabitSocial.DAL.Interfaces;
using System;
using System.Threading.Tasks;

namespace HabitSocial.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly HabitSocialDbContext _context;
        private bool _disposed = false;

        public UnitOfWork(HabitSocialDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
