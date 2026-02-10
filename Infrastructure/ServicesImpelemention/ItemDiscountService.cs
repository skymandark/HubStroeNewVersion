using System;
using System.Collections.Generic;
using System.Linq;
using Core.Domin;
using Core.Services.ItemServices;
using Core.ViewModels.ItemViewModels;
using Infrastructure.Data;

namespace Infrastructure.ServicesImpelemention
{
    public class ItemDiscountService : IItemDiscountService
    {
        private readonly ApplicationDbContext _context;

        public ItemDiscountService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<ItemDiscountViewModel> GetItemDiscounts(int itemId)
        {
            return _context.Set<ItemDiscount>()
                .Where(x => x.ItemId == itemId && !x.IsDeleted)
                .OrderByDescending(x => x.StartDate)
                .Select(x => new ItemDiscountViewModel
                {
                    ItemDiscountId = x.ItemDiscountId,
                    ItemId = x.ItemId,
                    ItemName = x.Item.NameEng,
                    NameArab = x.NameArab,
                    NameEng = x.NameEng,
                    DiscountPercentage = x.DiscountPercentage,
                    DiscountAmount = x.DiscountAmount,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    IsActive = x.IsActive,
                    Description = x.Description
                });
        }

        public void AddNewDiscount(int itemId, ItemDiscountViewModel discount)
        {
            var itemDiscount = new ItemDiscount
            {
                ItemId = itemId,
                NameArab = discount.NameArab,
                NameEng = discount.NameEng,
                DiscountPercentage = discount.DiscountPercentage,
                DiscountAmount = discount.DiscountAmount,
                StartDate = discount.StartDate,
                EndDate = discount.EndDate,
                IsActive = discount.IsActive,
                Description = discount.Description,
                CreatedBy = "System",
                CreatedAt = DateTime.UtcNow
            };

            _context.Set<ItemDiscount>().Add(itemDiscount);
            _context.SaveChanges();
        }

        public void UpdateDiscount(int discountId, ItemDiscountViewModel discount)
        {
            var itemDiscount = _context.Set<ItemDiscount>()
                .FirstOrDefault(x => x.ItemDiscountId == discountId && !x.IsDeleted);

            if (itemDiscount != null)
            {
                itemDiscount.NameArab = discount.NameArab;
                itemDiscount.NameEng = discount.NameEng;
                itemDiscount.DiscountPercentage = discount.DiscountPercentage;
                itemDiscount.DiscountAmount = discount.DiscountAmount;
                itemDiscount.StartDate = discount.StartDate;
                itemDiscount.EndDate = discount.EndDate;
                itemDiscount.IsActive = discount.IsActive;
                itemDiscount.Description = discount.Description;
                itemDiscount.ModifiedAt = DateTime.UtcNow;
                itemDiscount.ModifiedBy = "System";

                _context.SaveChanges();
            }
        }

        public void DeleteDiscount(int discountId)
        {
            var itemDiscount = _context.Set<ItemDiscount>()
                .FirstOrDefault(x => x.ItemDiscountId == discountId);

            if (itemDiscount != null)
            {
                itemDiscount.IsDeleted = true;
                itemDiscount.ModifiedAt = DateTime.UtcNow;
                _context.SaveChanges();
            }
        }

        public IList<ItemDiscountViewModel> GetActiveDiscounts(int itemId)
        {
            var now = DateTime.UtcNow;

            return GetItemDiscounts(itemId)
                .Where(x => x.IsActive &&
                       (x.StartDate == null || x.StartDate <= now) &&
                       (x.EndDate == null || x.EndDate >= now))
                .ToList();
        }

        public decimal CalculateDiscountAmount(int itemId, decimal price)
        {
            var activeDiscounts = GetActiveDiscounts(itemId);

            if (!activeDiscounts.Any())
                return 0;

            var totalDiscountPercentage = activeDiscounts.Sum(x => x.DiscountPercentage);
            return price * (totalDiscountPercentage / 100);
        }
    }
}
