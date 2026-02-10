using System;
using System.Collections.Generic;
using System.Linq;
using Core.Domin;
using Core.Services.ItemServices;
using Core.ViewModels.ItemViewModels;
using Infrastructure.Data;

namespace Infrastructure.ServicesImpelemention
{
    public class SupplierItemPriceService : ISupplierItemPriceService
    {
        private readonly ApplicationDbContext _context;

        public SupplierItemPriceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<SupplierItemPriceViewModel> GetAllSupplierItemPrices()
        {
            // Assuming there's a SupplierItemPrice entity in the database
            // Adjust this based on your actual entity structure
            return _context.Set<SupplierItemPrice>()
                .Where(x => x.IsActive)
                .Select(x => new SupplierItemPriceViewModel
                {
                    SupplierItemPriceId = x.SupplierItemPriceId,
                    SupplierId = x.SupplierId,
                    SupplierName = x.Supplier.Name,
                    ItemId = x.ItemId,
                    ItemName = x.Item.NameEng,
                    Price = x.Price,
                    Discount = x.DiscountPercent,
                    Tax = null,
                    EffectiveDate = x.ValidFrom,
                    ExpiryDate = x.ValidTo,
                    MinOrderQuantity = 1,
                    Currency = "SAR"
                });
        }

        public IQueryable<SupplierItemPriceViewModel> GetSupplierItems(int supplierId)
        {
            return GetAllSupplierItemPrices()
                .Where(x => x.SupplierId == supplierId);
        }

        public IQueryable<ItemPoViewModel> GetSupplierItemForPurchaseOrder(int supplierId)
        {
            return GetSupplierItems(supplierId)
                .Select(x => new ItemPoViewModel
                {
                    ItemId = x.ItemId,
                    ItemName = x.ItemName,
                    Price = x.Price,
                    MinimumOrderQuantity = x.MinOrderQuantity
                });
        }

        public void AddNewSupplierPrice(int supplierId, int itemId, SupplierItemPriceViewModel priceDto)
        {
            var supplierPrice = new SupplierItemPrice
            {
                SupplierId = supplierId,
                ItemId = itemId,
                Price = priceDto.Price,
                DiscountPercent = priceDto.Discount ?? 0,
                ValidFrom = priceDto.EffectiveDate,
                ValidTo = priceDto.ExpiryDate,
                IsActive = true,
                CreatedBy = "System",
                CreatedAt = DateTime.UtcNow
            };

            _context.Set<SupplierItemPrice>().Add(supplierPrice);
            _context.SaveChanges();
        }

        public IQueryable<SupplierItemPriceViewModel> GetItemAndSupplierPrices(int itemId)
        {
            return GetAllSupplierItemPrices()
                .Where(x => x.ItemId == itemId);
        }

        public void AddBulkSupplierPrices(int supplierId, IList<SupplierItemPriceViewModel> prices)
        {
            foreach (var price in prices)
            {
                AddNewSupplierPrice(supplierId, price.ItemId, price);
            }
        }

        public void UpdateSupplierPrice(int priceId, SupplierItemPriceViewModel priceDto)
        {
            var supplierPrice = _context.Set<SupplierItemPrice>()
                .FirstOrDefault(x => x.SupplierItemPriceId == priceId);

            if (supplierPrice != null)
            {
                supplierPrice.Price = priceDto.Price;
                supplierPrice.DiscountPercent = priceDto.Discount ?? 0;
                supplierPrice.ValidFrom = priceDto.EffectiveDate;
                supplierPrice.ValidTo = priceDto.ExpiryDate;
                supplierPrice.ModifiedAt = DateTime.UtcNow;
                supplierPrice.ModifiedBy = "System";

                _context.SaveChanges();
            }
        }

        public SupplierItemPriceViewModel GetSupplierItemPrice(int supplierId, int itemId)
        {
            return GetSupplierItems(supplierId)
                .FirstOrDefault(x => x.ItemId == itemId);
        }
    }
}
