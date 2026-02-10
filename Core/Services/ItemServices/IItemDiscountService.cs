using System.Collections.Generic;
using System.Linq;
using Core.ViewModels.ItemViewModels;

namespace Core.Services.ItemServices
{
    public interface IItemDiscountService
    {
        /// <summary>
        /// Get all discounts for item
        /// </summary>
        IQueryable<ItemDiscountViewModel> GetItemDiscounts(int itemId);

        /// <summary>
        /// Add new discount
        /// </summary>
        void AddNewDiscount(int itemId, ItemDiscountViewModel discount);

        /// <summary>
        /// Update discount
        /// </summary>
        void UpdateDiscount(int discountId, ItemDiscountViewModel discount);

        /// <summary>
        /// Delete discount
        /// </summary>
        void DeleteDiscount(int discountId);

        /// <summary>
        /// Get active discounts for item
        /// </summary>
        IList<ItemDiscountViewModel> GetActiveDiscounts(int itemId);

        /// <summary>
        /// Calculate discount amount
        /// </summary>
        decimal CalculateDiscountAmount(int itemId, decimal price);
    }
}
