using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.ViewModels;
using Core.ViewModels.ItemViewModels;
using Core.ViewModels.ValidationViewModels;

namespace Core.Services.ItemServices
{
    public interface IItemService
    {
        // Async Methods (existing)
        Task<ItemViewModel> CreateItemAsync(CreateItemViewModel itemDto);
        Task<ItemViewModel> UpdateItemAsync(int itemId, UpdateItemViewModel itemDto);
        Task<ItemViewModel> GetItemAsync(int itemId);
        Task<PaginatedResult<ItemViewModel>> GetItemsAsync(ItemFilterViewModel filters, PaginationViewModel pagination, int? defaultBranchId = null);
        Task<bool> DeleteItemAsync(int itemId);
        Task<ItemViewModel> GetItemByBarcodeAsync(string barcode, bool isInternal);
        Task<ItemViewModel> GetItemById(int itemId);
        Task<List<ItemViewModel>> SearchItemsByName(string term);
        Task<List<ItemViewModel>> SearchItemsByCode(string term);
        Task<ValidationResult> ValidateItemForMovementAsync(int itemId);

        // Synchronous methods from documentation
        /// <summary>
        /// Get all items with details
        /// </summary>
        IQueryable<ItemVm> GetAllItems();

        /// <summary>
        /// Get basic item information
        /// </summary>
        IQueryable<ItemVm> GetItemsBasics();

        /// <summary>
        /// Get items for index/dashboard
        /// </summary>
        List<ItemVm> GetItemsForIndex();

        /// <summary>
        /// Add new item
        /// </summary>
        SuccessMessageDto AddNewItem(ItemVm itemVm, string userName, string ipAddress);

        /// <summary>
        /// Get items for purchase order generation
        /// </summary>
        IQueryable<ItemPoVm> GetItemForPurchaseOrder();

        /// <summary>
        /// Get alternative items based on ingredients and form
        /// </summary>
        IQueryable<AlternativeSheetDto> GetAlternativesForItem(int activeIngredientId, int itemId, int medicineFormId);

        /// <summary>
        /// Update items from purchase order
        /// </summary>
        void UpdateItemsFromPurchaseOrder(object purchaseOrder, string userName, string userId, string ipAddress);

        /// <summary>
        /// Update item deficiency status
        /// </summary>
        void UpdateIsDeficient(List<object> details);

        /// <summary>
        /// Get items updated since specific date
        /// </summary>
        List<UpdateItemDto> GetUpdatedItem(DateTime lastUpdateDate);

        /// <summary>
        /// Update item price
        /// </summary>
        bool UpdatePrice(int itemId, decimal newPrice);

        /// <summary>
        /// Check item availability in stock
        /// </summary>
        bool IsItemAvailable(int itemId, int branchId);

        /// <summary>
        /// Get item details with relationships
        /// </summary>
        ItemDetailsDto GetItemDetails(int itemId);
    }
}
