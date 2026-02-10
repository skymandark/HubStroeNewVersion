using System.Collections.Generic;
using System.Linq;
using Core.ViewModels.ItemViewModels;

namespace Core.Services.ItemServices
{
    public interface IItemActiveIngredientsService
    {
        /// <summary>
        /// Add new active ingredient to item
        /// </summary>
        void AddNewActiveIngredient(int itemId, ItemActiveIngredientViewModel ingredient);

        /// <summary>
        /// Get active ingredients for item
        /// </summary>
        IList<ItemActiveIngredientViewModel> GetItemActiveIngredientsByItemId(int itemId);

        /// <summary>
        /// Update active ingredient
        /// </summary>
        void UpdateActiveIngredient(int ingredientId, ItemActiveIngredientViewModel ingredient);

        /// <summary>
        /// Remove active ingredient
        /// </summary>
        void RemoveActiveIngredient(int ingredientId);

        /// <summary>
        /// Get all active ingredients
        /// </summary>
        IQueryable<ItemActiveIngredientViewModel> GetAllActiveIngredients();
    }
}
