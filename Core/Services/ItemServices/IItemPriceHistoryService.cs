using System;
using System.Collections.Generic;
using System.Linq;
using Core.ViewModels.ItemViewModels;

namespace Core.Services.ItemServices
{
    public interface IItemPriceHistoryService
    {
        /// <summary>
        /// Get item price history
        /// </summary>
        IQueryable<ItemPriceHistoryViewModel> GetItemPriceHistory(int itemId);

        /// <summary>
        /// Add new item price history entry
        /// </summary>
        void AddNewItemPriceHistory(int itemId, string priceType, decimal? oldPrice, decimal newPrice, 
            string reason, string userName, string ipAddress);

        /// <summary>
        /// Get price history for date range
        /// </summary>
        IList<ItemPriceHistoryViewModel> GetPriceHistoryByDateRange(int itemId, DateTime startDate, DateTime endDate);

        /// <summary>
        /// Get latest price change
        /// </summary>
        ItemPriceHistoryViewModel GetLatestPriceChange(int itemId);
    }
}
