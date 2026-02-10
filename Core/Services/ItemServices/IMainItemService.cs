using System.Collections.Generic;
using System.Linq;
using Core.ViewModels.ItemViewModels;

namespace Core.Services.ItemServices
{
    public interface IMainItemService
    {
        /// <summary>
        /// Get all main items (subcategories)
        /// </summary>
        IQueryable<MainItemViewModel> GetMainItems();

        /// <summary>
        /// Add new main item
        /// </summary>
        void AddNewMainItem(MainItemViewModel mainItem);

        /// <summary>
        /// Update main item
        /// </summary>
        void UpdateMainItem(int id, MainItemViewModel mainItem);

        /// <summary>
        /// Get main item by ID
        /// </summary>
        MainItemViewModel GetMainItemById(int id);

        /// <summary>
        /// Get main items by section
        /// </summary>
        IList<MainItemViewModel> GetMainItemsBySection(int sectionId);

        /// <summary>
        /// Delete main item
        /// </summary>
        void DeleteMainItem(int id);
    }
}
