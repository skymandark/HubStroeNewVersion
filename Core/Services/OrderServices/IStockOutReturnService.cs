using System.Collections.Generic;
using System.Threading.Tasks;
using Core.ViewModels.StockOutReturnViewModels;

namespace Core.Services.OrderServices
{
    public interface IStockOutReturnService
    {
        Task<int> CreateStockOutReturnRequest(StockOutReturnVm dto, string user);
        Task UpdateStockOutReturnRequest(StockOutReturnVm dto, string user);
        Task ApproveStockOutReturnRequest(int id, string user);
        Task DeleteStockOutReturnRequest(int id);
        Task<List<StockOutReturnIndexList>> GetStockOutReturns();
        Task<StockOutReturnVm> GetStockOutReturnHeaderById(int id);
        
        // Spec specific methods
        Task<List<StockOutDetailDto>> GetSoDetailForReturn(int orderId, string userId);
        Task<List<StockOutDetailDto>> GetStockOutForNewStockOutReturn(int clientId, int sellOrderId);
        Task<List<StockOutReturnDetailVm>> GetStockOutReturnRequestDetails(int id);
        
        // Helper for quantity calculation
        Task<int> GetAvailableQuantity(int itemId, int stockOutHeaderId);
    }
}