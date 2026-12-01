using System.Linq.Expressions;
using Interfaces;
using Logger;
using ViewModels;

namespace Repository
{
    public partial class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        public async Task<ResultViewModel> SaveUpdateAsync(Expression<Func<T, bool>> expression,T entity)
        {
            CustomLog.FunctionName = this.ToString();
            CustomLog.CorrelationId = null;
            var result = new ResultViewModel();
            try
            {
                var data = await FindByConditionAsync(expression);
                if (data.Any())
                {
                    var ExData = data.First();
                    db.Entry(ExData).CurrentValues.SetValues(entity);
                    await db.SaveChangesAsync();

                    CustomLog.Message = "Data Update Successfully";
                    CustomLog.Properties = ExData;
                    result.StatusCode = 200;
                    result.Description = $"{this.ToString()} Data Updated Successfully";
                    result.Data = ExData;

                    Logger.Information(CustomLog);
                }
                else
                {
                    db.Set<T>().Add(entity);
                    await db.SaveChangesAsync();

                    CustomLog.Message = "Data Saved Successfully";
                    CustomLog.Properties = entity;
                    result.StatusCode = 200;
                    result.Description = $"{this.ToString()} Data Saved Successfully";
                    result.Data = entity;

                    Logger.Information(CustomLog);
                }
                return result;
            }
            catch (Exception ex)
            {
                CustomLog.Message = ex.ToString();
                Logger.Error(CustomLog);
                var isDuplicate = IsDuplicateKeyException(ex);
                result.StatusCode = isDuplicate ? 409 : 500;
                result.Description = isDuplicate
                    ? "A record with this combination already exists. Please use a different combination or update the existing record."
                    : $"{this.ToString()} Failed to save data. {ex.Message}";
                if (!isDuplicate && ex.InnerException != null)
                    result.Description += " " + ex.InnerException.Message;
                return result;
            }
        }
    }
}
