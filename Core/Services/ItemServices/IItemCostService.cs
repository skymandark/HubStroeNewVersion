using System.Collections.Generic;
using System.Linq;
using Core.ViewModels.ItemViewModels;

namespace Core.Services.ItemServices
{
    public interface IItemCostService
    {
        /// <summary>
        /// Get item cost value for stock in operations
        /// </summary>
        decimal GetItemCostValueIn(int itemId);

        /// <summary>
        /// Get item cost value for stock out operations
        /// </summary>
        decimal GetItemCostValueOut(int itemId);

        /// <summary>
        /// Update item costs
        /// </summary>
        void UpdateCost(int itemId, decimal directCost, decimal indirectCost, string costingMethod);

        /// <summary>
        /// Get all costs for an item
        /// </summary>
        IQueryable<ItemCostViewModel> GetItemCosts(int itemId);

        /// <summary>
        /// Calculate total cost
        /// </summary>
        decimal CalculateTotalCost(int itemId);
    }
}
