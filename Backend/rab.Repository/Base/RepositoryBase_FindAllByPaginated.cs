using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Interfaces;
using ViewModels;

namespace Repository
{
    public partial class RepositoryBase<T> : IRepositoryBase<T> where T : class
    { 
        public List<T> FindAllPaginated(Pagination pg)
        {
            try
            {
                // Use count instead of blocking Count()
                var totalRecords = db.Set<T>().AsNoTracking().Count();
                
                // Use Math.Ceiling for cleaner pagination calculation
                var totalPages = (int)Math.Ceiling((double)totalRecords / pg.row_per_page);
                
                // Validate and adjust page number
                if (pg.page_no > totalPages)
                    pg.page_no = totalPages;
                else if (pg.page_no < 1)
                    pg.page_no = 1;

                // Update paging information
                Paging.pages = totalPages;
                Paging.rows = totalRecords;
                
                // Single optimized query with AsNoTracking for read-only operation
                var data = db.Set<T>()
                    .AsNoTracking()
                    .Skip((pg.page_no - 1) * pg.row_per_page)
                    .Take(pg.row_per_page)
                    .ToList();
                
                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<List<T>> FindAllByPaginated(Pagination pg)
        {
            try
            {
                // Use async count instead of blocking Count()
                var totalRecords = await db.Set<T>().AsNoTracking().CountAsync();
                
                // Use Math.Ceiling for cleaner pagination calculation
                var totalPages = (int)Math.Ceiling((double)totalRecords / pg.row_per_page);
                
                // Validate and adjust page number
                if (pg.page_no > totalPages)
                    pg.page_no = totalPages;
                else if (pg.page_no < 1)
                    pg.page_no = 1;

                // Update paging information
                Paging.pages = totalPages;
                Paging.rows = totalRecords;
                
                // Single optimized query with AsNoTracking for read-only operation
                var data = await db.Set<T>()
                    .AsNoTracking()
                    .Skip((pg.page_no - 1) * pg.row_per_page)
                    .Take(pg.row_per_page)
                    .ToListAsync();
                
                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

    }
}
