using System.Collections.Generic;
using System.Linq;
using Core.ViewModels.ItemViewModels;

namespace Core.Services.ItemServices
{
    public interface IItemFlagService
    {
        /// <summary>
        /// Get all item flags
        /// </summary>
        IQueryable<ItemFlagViewModel> GetItemFlags();

        /// <summary>
        /// Get flags for specific item
        /// </summary>
        IList<ItemFlagViewModel> GetItemFlagsForItem(int itemId);

        /// <summary>
        /// Add new item flag
        /// </summary>
        void AddNewFlag(int itemId, int flagMasterId);

        /// <summary>
        /// Remove flag from item
        /// </summary>
        void RemoveFlag(int itemId, int flagMasterId);

        /// <summary>
        /// Add new flag detail
        /// </summary>
        void AddNewDetail(int flagDefId, ItemFlagDetailViewModel detail);

        /// <summary>
        /// Add master flag
        /// </summary>
        void AddMasterFlag(ItemFlagMasterViewModel flagMaster);

        /// <summary>
        /// Check if item has flag
        /// </summary>
        bool ItemHasFlag(int itemId, int flagMasterId);

        /// <summary>
        /// Get all available flags
        /// </summary>
        IList<ItemFlagMasterViewModel> GetAllAvailableFlags();
    }
}
