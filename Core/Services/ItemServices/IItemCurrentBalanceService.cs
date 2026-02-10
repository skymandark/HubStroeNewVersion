using System.Linq;
using Core.ViewModels.ItemViewModels;

namespace Core.Services.ItemServices
{
    public interface IItemCurrentBalanceService
    {
        /// <summary>
        /// Get item current balances for stock reports
        /// </summary>
        IQueryable<ItemCurrentBalanceViewModel> GetItemCurrentBalancesForStockReport();

        /// <summary>
        /// Get item open balance for stock out operations
        /// </summary>
        IQueryable<ItemCurrentBalanceViewModel> GetItemOpenBalanceForStockOut();

        /// <summary>
        /// Update item balance
        /// </summary>
        void UpdateItemBalance(int itemId, int branchId, decimal quantity, decimal cost, decimal price);

        /// <summary>
        /// Update prices in current balance
        /// </summary>
        void UpdatePricesInCurrentBalance(int itemId, decimal newPrice, decimal newCost);

        /// <summary>
        /// Get balance for specific item
        /// </summary>
        ItemCurrentBalanceViewModel GetBalanceForItem(int itemId, int branchId);

        /// <summary>
        /// Deduct from balance
        /// </summary>
        void DeductFromBalance(int itemId, int branchId, decimal quantity);

        /// <summary>
        /// Transfer item balance between branches
        /// </summary>
        void TransferItemBalance(int itemId, int fromBranchId, int toBranchId, decimal quantity);
    }
}
