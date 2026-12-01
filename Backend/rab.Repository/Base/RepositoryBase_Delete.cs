using System.Linq.Expressions;
using Interfaces;
using Logger;
using ViewModels;

namespace Repository
{
    public partial class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        public ResultViewModel Delete(Expression<Func<T, bool>> expression)
        {
            CustomLog.FunctionName = ToString();
            CustomLog.CorrelationId = null;
            var result = new ResultViewModel();
            try
            {
                // Use FirstOrDefault directly instead of FindByCondition().Any().First()
                var entityToDelete = db.Set<T>().FirstOrDefault(expression);
                
                if (entityToDelete != null)
                {
                    db.Set<T>().Remove(entityToDelete);
                    db.SaveChanges();

                    CustomLog.Message = "Data Delete Successfully";
                    CustomLog.Properties = entityToDelete;
                    Logger.Information(CustomLog);
                    result.StatusCode = 200;
                    result.Description = $"{ToString()}Data Delete Successfully";
                }
                else
                {
                    result.StatusCode = 404;
                    result.Description = $"{ToString()}Data Not Found";
                }
                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Description = $"{ex.ToString()} Data Delete Failed";

                CustomLog.Message = ex.ToString();
                Logger.Error(CustomLog);
                return result;
            }
        }
    }
}
