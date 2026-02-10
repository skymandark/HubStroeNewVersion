using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Domin;
using Core.ViewModels.StockOutRequestViewModels;
using Core.ViewModels.CommonViewModels;

namespace Core.Services.OrderServices
{
    public interface IStockOutService
    {
        // CRUD Operations
        Task<SuccessMessageDto> CreateStockOutRequest(StockOutHeaderVm model, string userId);
        Task<SuccessMessageDto> UpdateStockOutRequest(StockOutHeaderVm model, string userId);
        Task<SuccessMessageDto> DeleteStockOutRequest(int stockOutHeaderId, string userId);
        Task<SuccessMessageDto> ApproveStockOutRequest(int stockOutHeaderId, string userId);
        Task<SuccessMessageDto> CancelStockOut(int stockOutHeaderId, string userId);

        // Data Retrieval
        Task<List<StockOutRequestListDto>> GetStockOutList();
        Task<StockOutHeaderVm> GetStockOutRequestDetails(int id);
        Task<List<CoDetailIStockOut>> GetCoDetailForStockOut(int sellOrderId, string userId, int branchId);
        Task<List<StockOutHeaderVm>> GetSellOrdersForStockOut(int clientId);
        Task<List<StockOutDetailVm>> GetSellOrderDetails(int sellOrderId);
        Task<List<StockOutDetailVm>> GetTransferOrderDetails(int transferOrderId);

        // Balance and Validation
        Task<decimal> GetItemBalance(int itemId, int branchId);
        Task<bool> CheckAvailableBalance(int itemId, int branchId, decimal requestedQuantity);
        Task<SuccessMessageDto> ValidateStockOutRequest(StockOutHeaderVm model);

        // Review and Comparison
        Task<SuccessMessageDto> UpdateReviewId(List<StockOutCompare> stockOutReviews, string userId);
        Task<List<StockOutCompare>> GetStockOutComparison(int stockOutHeaderId);

        // Financial Calculations
        decimal CalculateTotalValue(decimal quantity, decimal price);
        decimal CalculateDiscountValue(decimal totalValue, decimal discountPercent);
        decimal CalculateVatValue(decimal valueAfterDiscount, decimal vatPercent, bool isVatExempt = false);
        decimal CalculateNetValue(decimal valueAfterDiscount, decimal vatValue);
        void CalculateStockOutTotals(StockOutHeaderVm model);

        // Inventory Management
        Task<SuccessMessageDto> UpdateItemBalanceOnStockOut(int itemId, int branchId, decimal quantity, string userId);
        Task<SuccessMessageDto> RevertItemBalanceOnCancel(int itemId, int branchId, decimal quantity, string userId);

        // Integration
        Task<SuccessMessageDto> CreateInvoiceFromStockOut(int stockOutHeaderId, string userId);
        Task<bool> IsStockOutLinkedToInvoice(int stockOutHeaderId);
    }
}