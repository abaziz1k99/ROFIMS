using System;
using System.Threading.Tasks;
using Interfaces;
using Logger;
using ViewModels;

namespace Repository
{
    public partial class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        private static bool IsDuplicateKeyException(Exception ex)
        {
            for (var e = ex; e != null; e = e.InnerException)
            {
                var msg = e.Message ?? string.Empty;
                if (msg.IndexOf("PRIMARY KEY", StringComparison.OrdinalIgnoreCase) >= 0
                    || msg.IndexOf("duplicate key", StringComparison.OrdinalIgnoreCase) >= 0
                    || msg.IndexOf("Violation of ", StringComparison.OrdinalIgnoreCase) >= 0
                    || msg.IndexOf("PK_", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }
        public async Task<ResultViewModel> SaveAsync(T entity)
        {
            CustomLog.FunctionName = ToString();
            CustomLog.CorrelationId = null;
            var result = new ResultViewModel();
            try
            {
                db.Set<T>().Add(entity);
                await db.SaveChangesAsync();

                CustomLog.Message = "Data Saved Successfully";
                CustomLog.Properties = entity;
                result.StatusCode = 200;
                result.Description = $"{ToString()} Data Saved Successfully";
                result.Data = entity;

                Logger.Information(CustomLog);
            }
            catch (Exception ex)
            {
                CustomLog.Message = ex.ToString();
                CustomLog.Properties = entity;
                var isDuplicate = IsDuplicateKeyException(ex);
                // 409 rather than 500: a unique-index violation means another request won the
                // race, which the caller can report as "already exists" instead of a server error.
                result.StatusCode = isDuplicate ? 409 : 500;
                result.Description = isDuplicate
                    ? "A record with this combination already exists. Please use a different combination or update the existing record."
                    : $"{ToString()} Data Save Failed. {ex.Message}";
                if (!isDuplicate && ex.InnerException != null)
                    result.Description += " Inner: " + ex.InnerException.Message;
                Logger.Error(CustomLog);
            }
            return result;
        }
    }
}
