using System;
using System.Collections.Generic;
using System.Linq;
using Core.Domin;
using Core.Services.ItemServices;
using Core.ViewModels.ItemViewModels;
using Infrastructure.Data;

namespace Infrastructure.ServicesImpelemention
{
    public class ItemActiveIngredientsService : IItemActiveIngredientsService
    {
        private readonly ApplicationDbContext _context;

        public ItemActiveIngredientsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public void AddNewActiveIngredient(int itemId, ItemActiveIngredientViewModel ingredient)
        {
            var activeIngred = new ItemActiveIngred
            {
                ItemId = itemId,
                IngredientNameArab = ingredient.IngredientNameArab,
                IngredientNameEng = ingredient.IngredientNameEng,
                Concentration = ingredient.Concentration,
                ConcentrationUnit = ingredient.ConcentrationUnit,
                ConcentrationFormat = ingredient.ConcentrationFormat,
                DisplayOrder = ingredient.DisplayOrder,
                IsActive = ingredient.IsActive,
                Description = ingredient.Description,
                CreatedBy = "System",
                CreatedAt = DateTime.UtcNow
            };

            _context.Set<ItemActiveIngred>().Add(activeIngred);
            _context.SaveChanges();
        }

        public IList<ItemActiveIngredientViewModel> GetItemActiveIngredientsByItemId(int itemId)
        {
            return GetAllActiveIngredients()
                .Where(x => x.ItemId == itemId)
                .ToList();
        }

        public void UpdateActiveIngredient(int ingredientId, ItemActiveIngredientViewModel ingredient)
        {
            var activeIngred = _context.Set<ItemActiveIngred>()
                .FirstOrDefault(x => x.ItemActiveIngredId == ingredientId);

            if (activeIngred != null)
            {
                activeIngred.IngredientNameArab = ingredient.IngredientNameArab;
                activeIngred.IngredientNameEng = ingredient.IngredientNameEng;
                activeIngred.Concentration = ingredient.Concentration;
                activeIngred.ConcentrationUnit = ingredient.ConcentrationUnit;
                activeIngred.ConcentrationFormat = ingredient.ConcentrationFormat;
                activeIngred.DisplayOrder = ingredient.DisplayOrder;
                activeIngred.IsActive = ingredient.IsActive;
                activeIngred.Description = ingredient.Description;
                activeIngred.ModifiedAt = DateTime.UtcNow;
                activeIngred.ModifiedBy = "System";

                _context.SaveChanges();
            }
        }

        public void RemoveActiveIngredient(int ingredientId)
        {
            var activeIngred = _context.Set<ItemActiveIngred>()
                .FirstOrDefault(x => x.ItemActiveIngredId == ingredientId);

            if (activeIngred != null)
            {
                activeIngred.IsDeleted = true;
                activeIngred.ModifiedAt = DateTime.UtcNow;
                _context.SaveChanges();
            }
        }

        public IQueryable<ItemActiveIngredientViewModel> GetAllActiveIngredients()
        {
            return _context.Set<ItemActiveIngred>()
                .Where(x => !x.IsDeleted)
                .Select(x => new ItemActiveIngredientViewModel
                {
                    ItemActiveIngredId = x.ItemActiveIngredId,
                    ItemId = x.ItemId,
                    IngredientNameArab = x.IngredientNameArab,
                    IngredientNameEng = x.IngredientNameEng,
                    Concentration = x.Concentration,
                    ConcentrationUnit = x.ConcentrationUnit,
                    ConcentrationFormat = x.ConcentrationFormat,
                    DisplayOrder = x.DisplayOrder,
                    IsActive = x.IsActive,
                    Description = x.Description
                });
        }
    }
}
