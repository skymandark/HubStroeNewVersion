using System;
using System.Collections.Generic;
using System.Linq;
using Core.Domin;
using Core.Services.ItemServices;
using Core.ViewModels.ItemViewModels;
using Infrastructure.Data;

namespace Infrastructure.ServicesImpelemention
{
    public class ItemCostService : IItemCostService
    {
        private readonly ApplicationDbContext _context;

        public ItemCostService(ApplicationDbContext context)
        {
            _context = context;
        }

        public decimal GetItemCostValueIn(int itemId)
        {
            var cost = _context.Set<ItemCost>()
                .Where(x => x.ItemId == itemId && !x.IsDeleted)
                .OrderByDescending(x => x.EffectiveDate)
                .Select(x => x.TotalCost ?? 0)
                .FirstOrDefault();

            return cost;
        }

        public decimal GetItemCostValueOut(int itemId)
        {
            return GetItemCostValueIn(itemId);
        }

        public void UpdateCost(int itemId, decimal directCost, decimal indirectCost, string costingMethod)
        {
            var totalCost = directCost + indirectCost;

            var itemCost = new ItemCost
            {
                ItemId = itemId,
                DirectCost = directCost,
                IndirectCost = indirectCost,
                TotalCost = totalCost,
                CostingMethod = costingMethod,
                EffectiveDate = DateTime.UtcNow,
                CreatedBy = "System",
                CreatedAt = DateTime.UtcNow
            };

            _context.Set<ItemCost>().Add(itemCost);
            _context.SaveChanges();
        }

        public IQueryable<ItemCostViewModel> GetItemCosts(int itemId)
        {
            return _context.Set<ItemCost>()
                .Where(x => x.ItemId == itemId && !x.IsDeleted)
                .OrderByDescending(x => x.EffectiveDate)
                .Select(x => new ItemCostViewModel
                {
                    ItemCostId = x.ItemCostId,
                    ItemId = x.ItemId,
                    ItemName = x.Item.NameEng,
                    DirectCost = x.DirectCost,
                    IndirectCost = x.IndirectCost,
                    TotalCost = x.TotalCost,
                    CostWithoutVat = x.CostWithoutVat,
                    StandardCost = x.StandardCost,
                    CostingMethod = x.CostingMethod,
                    EffectiveDate = x.EffectiveDate
                });
        }

        public decimal CalculateTotalCost(int itemId)
        {
            return GetItemCostValueIn(itemId);
        }
    }
}
