using System.Collections.Generic;
using System.Linq;
using Core.ViewModels.ItemViewModels;

namespace Core.Services.ItemServices
{
    public interface IItemPackageService
    {
        /// <summary>
        /// Add new item package
        /// </summary>
        void AddNewItemPackage(int itemId, int packageId, decimal quantity);

        /// <summary>
        /// Get quantity of item in package level
        /// </summary>
        decimal QuantityOfItemPackageInLevel(int itemId, int packageId, int level);

        /// <summary>
        /// Convert quantity to lowest package level
        /// </summary>
        decimal ToLowestPackage(int itemId, decimal quantity, int fromPackageLevel);

        /// <summary>
        /// Convert quantity from lowest package level
        /// </summary>
        decimal FromLowestPackage(int itemId, decimal quantity, int toPackageLevel);

        /// <summary>
        /// Get all packages for item
        /// </summary>
        IList<ItemPackageViewModel> GetItemPackages(int itemId);

        /// <summary>
        /// Update item package
        /// </summary>
        void UpdateItemPackage(int itemId, int packageId, decimal newQuantity);
    }
}
