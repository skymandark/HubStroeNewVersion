using System;
using System.Collections.Generic;
using System.Linq;
using Core.Domin;
using Core.Services.ItemServices;
using Core.ViewModels.ItemViewModels;
using Infrastructure.Data;

namespace Infrastructure.ServicesImpelemention
{
    public class ItemPriceHistoryService : IItemPriceHistoryService
    {
        private readonly ApplicationDbContext _context;

        public ItemPriceHistoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<ItemPriceHistoryViewModel> GetItemPriceHistory(int itemId)
        {
            return _context.Set<ItemPriceHistory>()
                .Where(x => x.ItemId == itemId && !x.IsDeleted)
                .OrderByDescending(x => x.EffectiveDate)
                .Select(x => new ItemPriceHistoryViewModel
                {
                    ItemPriceHistoryId = x.ItemPriceHistoryId,
                    ItemId = x.ItemId,
                    ItemName = x.Item.NameEng,
                    OldPrice = x.OldPrice,
                    NewPrice = x.NewPrice,
                    OldCost = x.OldCost,
                    NewCost = x.NewCost,
                    PriceType = x.PriceType,
                    EffectiveDate = x.EffectiveDate,
                    Reason = x.Reason,
                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy
                });
        }

        public void AddNewItemPriceHistory(int itemId, string priceType, decimal? oldPrice, decimal newPrice,
            string reason, string userName, string ipAddress)
        {
            var history = new ItemPriceHistory
            {
                ItemId = itemId,
                PriceType = priceType,
                OldPrice = oldPrice,
                NewPrice = newPrice,
                Reason = reason,
                EffectiveDate = DateTime.UtcNow,
                CreatedBy = userName,
                IpAddress = ipAddress,
                CreatedAt = DateTime.UtcNow
            };

            _context.Set<ItemPriceHistory>().Add(history);
            _context.SaveChanges();
        }

        public IList<ItemPriceHistoryViewModel> GetPriceHistoryByDateRange(int itemId, DateTime startDate, DateTime endDate)
        {
            return GetItemPriceHistory(itemId)
                .Where(x => x.EffectiveDate >= startDate && x.EffectiveDate <= endDate)
                .ToList();
        }

        public ItemPriceHistoryViewModel GetLatestPriceChange(int itemId)
        {
            return GetItemPriceHistory(itemId).FirstOrDefault();
        }
    }
}
