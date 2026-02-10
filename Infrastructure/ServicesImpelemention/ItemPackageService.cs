using System.Collections.Generic;
using System.Linq;
using Core.Domin;
using Core.Services.ItemServices;
using Core.ViewModels.ItemViewModels;
using Infrastructure.Data;

namespace Infrastructure.ServicesImpelemention
{
    public class ItemPackageService : IItemPackageService
    {
        private readonly ApplicationDbContext _context;

        public ItemPackageService(ApplicationDbContext context)
        {
            _context = context;
        }

        public void AddNewItemPackage(int itemId, int packageId, decimal quantity)
        {
            var itemPackage = new ItemPackage
            {
                ItemId = itemId,
                PackageId = packageId,
                PackageCount = (int?)quantity
            };

            _context.Set<ItemPackage>().Add(itemPackage);
            _context.SaveChanges();
        }

        public decimal QuantityOfItemPackageInLevel(int itemId, int packageId, int level)
        {
            var package = _context.Set<ItemPackage>()
                .FirstOrDefault(x => x.ItemId == itemId && x.PackageId == packageId);

            return package?.PackageCount ?? 0;
        }

        public decimal ToLowestPackage(int itemId, decimal quantity, int fromPackageLevel)
        {
            // Implementation for converting to lowest package
            // This would depend on your package hierarchy structure
            return quantity;
        }

        public decimal FromLowestPackage(int itemId, decimal quantity, int toPackageLevel)
        {
            // Implementation for converting from lowest package
            // This would depend on your package hierarchy structure
            return quantity;
        }

        public IList<ItemPackageViewModel> GetItemPackages(int itemId)
        {
            return _context.Set<ItemPackage>()
                .Where(x => x.ItemId == itemId)
                .Select(x => new ItemPackageViewModel
                {
                    ItemPackageId = x.ItemPackageId,
                    ItemId = x.ItemId,
                    ItemName = x.Item.NameEng,
                    PackageId = x.PackageId,
                    PackageName = x.Package.NameEng,
                    Quantity = x.PackageCount ?? 0
                })
                .ToList();
        }

        public void UpdateItemPackage(int itemId, int packageId, decimal newQuantity)
        {
            var itemPackage = _context.Set<ItemPackage>()
                .FirstOrDefault(x => x.ItemId == itemId && x.PackageId == packageId);

            if (itemPackage != null)
            {
                itemPackage.PackageCount = (int?)newQuantity;
                _context.SaveChanges();
            }
        }
    }
}
