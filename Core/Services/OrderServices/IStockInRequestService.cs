using System.Collections.Generic;
using System.Threading.Tasks;
using Core.ViewModels;

namespace Core.Services.OrderServices
{
    public interface IStockInRequestService
    {
        // Main CRUD Operations
        Task<int> CreateStockInRequest(StockInRequestVm model, string userId, string userName, string ipAddress);
        Task<int> UpdateStockInRequest(StockInRequestVm model, string userId, string userName, string ipAddress);
        Task DeleteStockInRequest(int id, string userId);
        Task<StockInRequestVm> GetStockInRequest(int id);
        Task<List<StockInResultVm>> GetStockInRequests(string userId);

        // Purchase Order Operations
        Task<List<PoDetailIStockIn>> GetPurchaseOrderDetails(int purchaseOrderId);
        Task<List<dynamic>> GetPurchaseOrdersForSupplier(int supplierId);
        Task<List<dynamic>> GetAllPurchaseOrders();

        // Transfer Order Operations
        Task<List<StockInTransferDetails>> GetTransferOrderDetails(int transferOrderId);

        // Supplier Operations
        Task<List<dynamic>> SearchSupplierByName(string term);
        Task<dynamic> GetSupplierById(int supplierId);

        // Validation
        Task<bool> ValidateStockInRequest(StockInRequestVm model);
        Task<bool> CheckUserFlag(string userId, int flagId);
    }
}
