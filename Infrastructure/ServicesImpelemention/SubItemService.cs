using System;
using System.Collections.Generic;
using System.Linq;
using Core.Domin;
using Core.Services.ItemServices;
using Core.ViewModels.ItemViewModels;
using Infrastructure.Data;

namespace Infrastructure.ServicesImpelemention
{
    public class SubItemService : ISubItemService
    {
        private readonly ApplicationDbContext _context;

        public SubItemService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<SubItemViewModel> GetSubItems()
        {
            return _context.Set<SubItem>()
                .Where(x => !x.IsDeleted)
                .Select(x => new SubItemViewModel
                {
                    SubItemId = x.SubItemId,
                    NameArab = x.NameArab,
                    NameEng = x.NameEng,
                    MainItemId = x.MainItemId,
                    MainItemName = x.MainItem.NameArab,
                    Description = x.Description,
                    IsActive = x.IsActive,
                    CreatedAt = x.CreatedAt
                });
        }

        public void AddNewSubItem(SubItemViewModel subItem)
        {
            var item = new SubItem
            {
                NameArab = subItem.NameArab,
                NameEng = subItem.NameEng,
                MainItemId = subItem.MainItemId,
                Description = subItem.Description,
                IsActive = subItem.IsActive,
                CreatedBy = "System",
                CreatedAt = DateTime.UtcNow
            };

            _context.Set<SubItem>().Add(item);
            _context.SaveChanges();
        }

        public void UpdateSubItem(int id, SubItemViewModel subItem)
        {
            var item = _context.Set<SubItem>()
                .FirstOrDefault(x => x.SubItemId == id && !x.IsDeleted);

            if (item != null)
            {
                item.NameArab = subItem.NameArab;
                item.NameEng = subItem.NameEng;
                item.MainItemId = subItem.MainItemId;
                item.Description = subItem.Description;
                item.IsActive = subItem.IsActive;
                item.ModifiedAt = DateTime.UtcNow;
                item.ModifiedBy = "System";

                _context.SaveChanges();
            }
        }

        public SubItemViewModel GetSubItemById(int id)
        {
            return GetSubItems()
                .FirstOrDefault(x => x.SubItemId == id);
        }

        public IList<SubItemViewModel> GetSubItemsByMainItem(int mainItemId)
        {
            return GetSubItems()
                .Where(x => x.MainItemId == mainItemId)
                .ToList();
        }

        public void DeleteSubItem(int id)
        {
            var item = _context.Set<SubItem>()
                .FirstOrDefault(x => x.SubItemId == id);

            if (item != null)
            {
                item.IsDeleted = true;
                item.ModifiedAt = DateTime.UtcNow;
                _context.SaveChanges();
            }
        }
    }
}
