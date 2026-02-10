using System.Collections.Generic;
using System.Linq;
using Core.ViewModels.ItemViewModels;

namespace Core.Services.ItemServices
{
    public interface ISubItemService
    {
        /// <summary>
        /// Get all sub items (item groups)
        /// </summary>
        IQueryable<SubItemViewModel> GetSubItems();

        /// <summary>
        /// Add new sub item
        /// </summary>
        void AddNewSubItem(SubItemViewModel subItem);

        /// <summary>
        /// Update sub item
        /// </summary>
        void UpdateSubItem(int id, SubItemViewModel subItem);

        /// <summary>
        /// Get sub item by ID
        /// </summary>
        SubItemViewModel GetSubItemById(int id);

        /// <summary>
        /// Get sub items by main item
        /// </summary>
        IList<SubItemViewModel> GetSubItemsByMainItem(int mainItemId);

        /// <summary>
        /// Delete sub item
        /// </summary>
        void DeleteSubItem(int id);
    }
}
