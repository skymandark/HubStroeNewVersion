using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Domin;
using Core.ViewModels;

namespace Core.Services.OrderServices
{
    public interface IDirectTempDataService
    {
        Task<int> SaveTempData(DirectTempDataVm data, string userId, string userName);
        Task<List<DirectTempData>> GetTempData(string userId);
        Task<bool> DeleteTempData(int tempOrder, string userId);
        Task<bool> ClearTempData(string userId);
        Task<bool> CheckTempDataExists(string userId);
        Task<int> GetTempDataCount(string userId);
    }
}
