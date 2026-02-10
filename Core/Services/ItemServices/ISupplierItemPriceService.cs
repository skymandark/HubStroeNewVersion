using System.Collections.Generic;
using System.Linq;
using Core.ViewModels.ItemViewModels;

namespace Core.Services.ItemServices
{
    public interface ISupplierItemPriceService
    {
        /// <summary>
        /// Get all supplier item prices
        /// </summary>
        IQueryable<SupplierItemPriceViewModel> GetAllSupplierItemPrices();

        /// <summary>
        /// Get items for specific supplier
        /// </summary>
        IQueryable<SupplierItemPriceViewModel> GetSupplierItems(int supplierId);

        /// <summary>
        /// Get supplier items for purchase order generation
        /// </summary>
        IQueryable<ItemPoViewModel> GetSupplierItemForPurchaseOrder(int supplierId);

        /// <summary>
        /// Add new supplier item price
        /// </summary>
        void AddNewSupplierPrice(int supplierId, int itemId, SupplierItemPriceViewModel priceDto);

        /// <summary>
        /// Get item and supplier prices
        /// </summary>
        IQueryable<SupplierItemPriceViewModel> GetItemAndSupplierPrices(int itemId);

        /// <summary>
        /// Add bulk supplier prices
        /// </summary>
        void AddBulkSupplierPrices(int supplierId, IList<SupplierItemPriceViewModel> prices);

        /// <summary>
        /// Update supplier price
        /// </summary>
        void UpdateSupplierPrice(int priceId, SupplierItemPriceViewModel priceDto);

        /// <summary>
        /// Get prices for supplier item
        /// </summary>
        SupplierItemPriceViewModel GetSupplierItemPrice(int supplierId, int itemId);
    }
}
