using System;
using System.Collections.Generic;
using System.Linq;
using Core.Domin;
using Core.Services.ItemServices;
using Core.ViewModels.ItemViewModels;
using Infrastructure.Data;

namespace Infrastructure.ServicesImpelemention
{
    public class MainItemService : IMainItemService
    {
        private readonly ApplicationDbContext _context;

        public MainItemService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<MainItemViewModel> GetMainItems()
        {
            return _context.Set<MainItem>()
                .Where(x => !x.IsDeleted)
                .Select(x => new MainItemViewModel
                {
                    MainItemId = x.MainItemId,
                    NameArab = x.NameArab,
                    NameEng = x.NameEng,
                    SectionId = x.SectionId,
                    SectionName = x.Section.NameArab,
                    Description = x.Description,
                    IsActive = x.IsActive,
                    CreatedAt = x.CreatedAt
                });
        }

        public void AddNewMainItem(MainItemViewModel mainItem)
        {
            var item = new MainItem
            {
                NameArab = mainItem.NameArab,
                NameEng = mainItem.NameEng,
                SectionId = mainItem.SectionId,
                Description = mainItem.Description,
                IsActive = mainItem.IsActive,
                CreatedBy = "System",
                CreatedAt = DateTime.UtcNow
            };

            _context.Set<MainItem>().Add(item);
            _context.SaveChanges();
        }

        public void UpdateMainItem(int id, MainItemViewModel mainItem)
        {
            var item = _context.Set<MainItem>()
                .FirstOrDefault(x => x.MainItemId == id && !x.IsDeleted);

            if (item != null)
            {
                item.NameArab = mainItem.NameArab;
                item.NameEng = mainItem.NameEng;
                item.SectionId = mainItem.SectionId;
                item.Description = mainItem.Description;
                item.IsActive = mainItem.IsActive;
                item.ModifiedAt = DateTime.UtcNow;
                item.ModifiedBy = "System";

                _context.SaveChanges();
            }
        }

        public MainItemViewModel GetMainItemById(int id)
        {
            return GetMainItems()
                .FirstOrDefault(x => x.MainItemId == id);
        }

        public IList<MainItemViewModel> GetMainItemsBySection(int sectionId)
        {
            return GetMainItems()
                .Where(x => x.SectionId == sectionId)
                .ToList();
        }

        public void DeleteMainItem(int id)
        {
            var item = _context.Set<MainItem>()
                .FirstOrDefault(x => x.MainItemId == id);

            if (item != null)
            {
                item.IsDeleted = true;
                item.ModifiedAt = DateTime.UtcNow;
                _context.SaveChanges();
            }
        }
    }
}
