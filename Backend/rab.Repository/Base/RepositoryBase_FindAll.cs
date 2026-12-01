using Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public partial class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        public IQueryable<T> FindAll()
        {
            try
            {
                return db.Set<T>().AsNoTracking();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

    }
}
