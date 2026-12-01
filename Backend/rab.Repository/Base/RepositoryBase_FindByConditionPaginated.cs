using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Interfaces;
using ViewModels;

namespace Repository
{
    public partial class RepositoryBase<T> : IRepositoryBase<T> where T : class
    { 
        public async Task<List<T>> FindByConditionPaginated(Expression<Func<T, bool>> expression, Pagination pg)
        {
            try
            {
                // Build the base query with expression and AsNoTracking
                var baseQuery = db.Set<T>()
                    .AsNoTracking()
                    .Where(expression);
                
                // Use async count instead of blocking Count()
                var totalRecords = await baseQuery.CountAsync();

                if (totalRecords == 0)
                {
                    Paging.pages = 0;
                    Paging.rows = 0;
                    return new List<T>();
                }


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
                
                // Execute filtered and paginated query
                var data = await baseQuery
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
