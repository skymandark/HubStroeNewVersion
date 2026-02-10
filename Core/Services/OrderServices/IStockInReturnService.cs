using System.Threading.Tasks;
using Core.Domin;

namespace Core.Services.OrderServices
{
    /// <summary>
    /// خدمة إدارة إرجاع المخزون للمورد
    /// </summary>
    public interface IStockInReturnService
    {
        /// <summary>
        /// إنشاء إيصال إرجاع
        /// </summary>
        Task<StockInReturnReceipt> CreateReceiptAsync(int stockInReturnHeaderId, string userId);

        /// <summary>
        /// تحديث المخزون بعد الإرجاع
        /// </summary>
        Task<bool> UpdateInventoryAsync(int stockInReturnReceiptId, string userId);

        /// <summary>
        /// إنشاء قيد محاسبي للإرجاع
        /// </summary>
        Task<int> CreateJournalEntryAsync(int stockInReturnReceiptId, string userId);

        /// <summary>
        /// إنشاء مطالبة للمورد
        /// </summary>
        Task<SupplierClaim> CreateSupplierClaimAsync(int stockInReturnHeaderId, int claimType, decimal claimAmount, string claimReason, string userId);

        /// <summary>
        /// تحديث حالة المطالبة
        /// </summary>
        Task<bool> UpdateClaimStatusAsync(int supplierClaimId, int newStatus, string response, decimal? approvedAmount, string userId);

        /// <summary>
        /// التحقق من إمكانية الإرجاع
        /// </summary>
        Task<(bool IsValid, string Message)> ValidateReturnAsync(int stockInReturnHeaderId);

        /// <summary>
        /// حساب الكميات المتاحة للإرجاع
        /// </summary>
        Task<decimal> GetAvailableReturnQuantityAsync(int stockInDetailId);
    }
}
