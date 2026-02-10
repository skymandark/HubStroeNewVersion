using System;
using System.Collections.Generic;
using System.Linq;
using Core.Domin;
using Core.Services.ItemServices;
using Core.ViewModels.ItemViewModels;
using Infrastructure.Data;

namespace Infrastructure.ServicesImpelemention
{
    public class ItemFlagService : IItemFlagService
    {
        private readonly ApplicationDbContext _context;

        public ItemFlagService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<ItemFlagViewModel> GetItemFlags()
        {
            return _context.Set<ItemFlag>()
                .Where(x => !x.IsDeleted)
                .Select(x => new ItemFlagViewModel
                {
                    ItemFlagId = x.ItemFlagId,
                    ItemId = x.ItemId,
                    FlagId = x.FlagId,
                    CreatedAt = x.CreatedAt
                });
        }

        public IList<ItemFlagViewModel> GetItemFlagsForItem(int itemId)
        {
            return GetItemFlags()
                .Where(x => x.ItemId == itemId)
                .ToList();
        }

        public void AddNewFlag(int itemId, int flagMasterId)
        {
            var itemFlag = new ItemFlag
            {
                ItemId = itemId,
                FlagId = flagMasterId,
                CreatedBy = "System",
                CreatedAt = DateTime.UtcNow
            };

            _context.Set<ItemFlag>().Add(itemFlag);
            _context.SaveChanges();
        }

        public void RemoveFlag(int itemId, int flagMasterId)
        {
            var itemFlag = _context.Set<ItemFlag>()
                .FirstOrDefault(x => x.ItemId == itemId && x.FlagId == flagMasterId && !x.IsDeleted);

            if (itemFlag != null)
            {
                itemFlag.IsDeleted = true;
                itemFlag.ModifiedAt = DateTime.UtcNow;
                _context.SaveChanges();
            }
        }

        public void AddNewDetail(int flagDefId, ItemFlagDetailViewModel detail)
        {
            var flagDetail = new ItemFlagDetail
            {
                ItemFlagDefId = flagDefId,
                NameArab = detail.NameArab,
                NameEng = detail.NameEng,
                Description = detail.Description,
                Value = detail.Value,
                DisplayOrder = detail.DisplayOrder,
                IsActive = detail.IsActive,
                CreatedBy = "System",
                CreatedAt = DateTime.UtcNow
            };

            _context.Set<ItemFlagDetail>().Add(flagDetail);
            _context.SaveChanges();
        }

        public void AddMasterFlag(ItemFlagMasterViewModel flagMaster)
        {
            var master = new ItemFlagMaster
            {
                ItemFlagDefId = flagMaster.ItemFlagDefId,
                NameArab = flagMaster.NameArab,
                NameEng = flagMaster.NameEng,
                Description = flagMaster.Description,
                IsActive = flagMaster.IsActive,
                CreatedBy = "System",
                CreatedAt = DateTime.UtcNow
            };

            _context.Set<ItemFlagMaster>().Add(master);
            _context.SaveChanges();
        }

        public bool ItemHasFlag(int itemId, int flagMasterId)
        {
            return _context.Set<ItemFlag>()
                .Any(x => x.ItemId == itemId && x.FlagId == flagMasterId && !x.IsDeleted);
        }

        public IList<ItemFlagMasterViewModel> GetAllAvailableFlags()
        {
            return _context.Set<ItemFlagMaster>()
                .Where(x => x.IsActive && !x.IsDeleted)
                .Select(x => new ItemFlagMasterViewModel
                {
                    ItemFlagMasterId = x.ItemFlagMasterId,
                    ItemFlagDefId = x.ItemFlagDefId,
                    NameArab = x.NameArab,
                    NameEng = x.NameEng,
                    Description = x.Description,
                    IsActive = x.IsActive
                })
                .ToList();
        }
    }
}
