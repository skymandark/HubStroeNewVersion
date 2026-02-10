using Core.Domin;
using Core.Services.ItemServices;
using Core.ViewModels;
using Core.ViewModels.ItemViewModels;
using Core.ViewModels.ValidationViewModels;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace HubStoreV2.Controllers
{
    public class ItemController : Controller
    {
        private readonly IItemService _itemService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<ItemController> _logger;

        public ItemController(
            IItemService itemService,
            ApplicationDbContext context,
            UserManager<AppUser> userManager,
            ILogger<ItemController> logger)
        {
            _itemService = itemService;
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index(int? branchId = null)
        {
            try
            {
                _logger.LogInformation("Loading items index page. BranchId: {BranchId}", branchId);

                // Load branches for the dropdown
                var branches = await _context.Branches
                    .Where(b => b.IsActive)
                    .Select(b => new { b.BranchId, NameArab = b.Name_Arab })
                    .ToListAsync();

                _logger.LogInformation("Found {Count} branches", branches.Count);

                ViewBag.Branches = branches;
                ViewBag.SelectedBranchId = branchId;

                // For the elegant grid, we'll fetch a reasonable amount or implement pagination in the grid
                var filters = new ItemFilterViewModel { BranchId = branchId };
                var result = await _itemService.GetItemsAsync(filters, new PaginationViewModel { Page = 1, PageSize = 1000 });
                
                _logger.LogInformation("Found {Count} items out of {Total} total", result.Items.Count, result.TotalCount);
                
                if (result.Items.Count == 0)
                {
                    _logger.LogWarning("No items found. Checking database directly...");
                    var directCount = await _context.Items.Where(i => !i.IsDeleted).CountAsync();
                    _logger.LogWarning("Direct database query shows {Count} items", directCount);
                }

                return View(result.Items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading items. Message: {Message}, InnerException: {InnerException}", 
                    ex.Message, ex.InnerException?.Message);
                TempData["Error"] = "حدث خطأ أثناء تحميل الأصناف: " + ex.Message;
                return View(new System.Collections.Generic.List<ItemViewModel>());
            }
        }

        public async Task<IActionResult> Create()
        {
            await LoadLookups();
            return View(new CreateItemViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateItemViewModel dto)
        {
            try
            {
                // Log received data
                _logger.LogInformation("Received Item Data - ItemCode: {ItemCode}, BuyMainPackageId: {BuyMainPackageId}, BranchId: {BranchId}", 
                    dto?.ItemCode, dto?.BuyMainPackageId, dto?.BranchId);
                
                // Set CreatedBy before validation
                var user = await _userManager.GetUserAsync(User);
                dto.CreatedBy = user?.UserName ?? "System";
                
                _logger.LogInformation("Attempting to create item with code: {ItemCode}", dto?.ItemCode);
                
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("ModelState is invalid. Errors: {Errors}", 
                        string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                    await LoadLookups();
                    return View(dto);
                }
                
                await _itemService.CreateItemAsync(dto);
                
                _logger.LogInformation("Item created successfully with code: {ItemCode}", dto.ItemCode);
                TempData["Success"] = "تم إضافة الصنف بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error creating item: {Message}", ex.Message);
                ModelState.AddModelError("", ex.Message);
                await LoadLookups();
                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating item with code: {ItemCode}. Inner Exception: {InnerException}", 
                    dto?.ItemCode, 
                    ex.InnerException?.Message);
                
                var message = ex.InnerException?.InnerException?.Message 
                    ?? ex.InnerException?.Message 
                    ?? ex.Message;
                
                ModelState.AddModelError("", "حدث خطأ أثناء حفظ البيانات: " + message);
                await LoadLookups();
                return View(dto);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var item = await _itemService.GetItemAsync(id);
                if (item == null) return NotFound();

                var updateDto = new UpdateItemViewModel
                {
                    NameArab = item.NameArab,
                    NameEng = item.NameEng,
                    SectionId = item.SectionId,
                    MainItemId = item.MainItemId,
                    SubItemId = item.SubItemId,
                    BrandId = item.BrandId,
                    ItemTypeId = item.ItemTypeId,
                    BuyMainPackageId = item.BuyMainPackageId,
                    PackageCount = item.PackageCount,
                    BuySubPackageCount = item.BuySubPackageCount,
                    MainUnitCode = item.MainUnitCode,
                    BaseUnitCode = item.BaseUnitCode,
                    ExternalBarcode = item.ExternalBarcode,
                    InternalBarcode = item.InternalBarcode,
                    IsActive = item.IsActive,
                    Notes = item.Notes,
                    Caution = item.Caution
                };
                ViewBag.ItemId = id;
                ViewBag.ItemCode = item.ItemCode;
                await LoadLookups();
                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading item for edit");
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateItemViewModel dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ItemId = id;
                await LoadLookups();
                return View(dto);
            }

            try
            {
                var user = await _userManager.GetUserAsync(User);
                dto.ModifiedBy = user?.UserName ?? "System";
                await _itemService.UpdateItemAsync(id, dto);
                TempData["Success"] = "تم تحديث بيانات الصنف بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating item");
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                ModelState.AddModelError("", "حدث خطأ أثناء التحديث: " + message);
                ViewBag.ItemId = id;
                await LoadLookups();
                return View(dto);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetItemBalance(int itemId, int branchId)
        {
            try
            {
                var itemData = await _context.Items
                    .Where(i => i.ItemId == itemId)
                    .Select(i => new { 
                        i.BasicPrice, 
                        i.Cost,
                        DefaultUnitId = _context.ItemUnits
                            .Where(u => u.ItemId == itemId)
                            .OrderByDescending(u => u.IsDefaultForDisplay)
                            .Select(u => (int?)u.ItemUnitId)
                            .FirstOrDefault()
                    })
                    .FirstOrDefaultAsync();

                var balanceInfo = await _context.ItemCurrentBalances
                    .Where(b => b.ItemId == itemId && b.BranchId == branchId && !b.IsDeleted)
                    .Select(b => new { b.CurrentQuantity, b.CurrentPrice })
                    .FirstOrDefaultAsync();

                return Json(new { 
                    balance = balanceInfo?.CurrentQuantity ?? 0, 
                    price = balanceInfo?.CurrentPrice ?? itemData?.BasicPrice ?? itemData?.Cost ?? 0,
                    packageId = itemData?.DefaultUnitId ?? 0
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching item balance/price for itemId: {ItemId}, branchId: {BranchId}", itemId, branchId);
                return Json(new { balance = 0, price = 0, packageId = 0 });
            }
        }

        private async Task LoadLookups()
        {
            ViewBag.Branches = await _context.Branches.Where(b => b.IsActive).Select(b => new { b.BranchId, b.Name_Arab }).ToListAsync();
            ViewBag.Sections = await _context.Sections.Where(s => !s.IsDeleted && s.IsActive).Select(s => new { s.SectionId, s.NameArab }).ToListAsync();
            ViewBag.MainItems = await _context.MainItems.Where(s => !s.IsDeleted && s.IsActive).Select(s => new { s.MainItemId, s.SectionId, s.NameArab }).ToListAsync();
            ViewBag.SubItems = await _context.SubItems.Where(s => !s.IsDeleted && s.IsActive).Select(s => new { s.SubItemId, s.MainItemId, s.NameArab }).ToListAsync();
            ViewBag.Brands = await _context.Brands.Where(s => !s.IsDeleted && s.IsActive).Select(s => new { s.BrandId, s.NameArab }).ToListAsync();
            ViewBag.ItemTypes = await _context.ItemTypes.Where(s => !s.IsDeleted && s.IsActive).Select(s => new { s.ItemTypeId, s.NameArab }).ToListAsync();
            ViewBag.Packages = await _context.Packages.Where(s => !s.IsDeleted && s.IsActive).Select(s => new { s.PackageId, s.NameArab }).ToListAsync();
            ViewBag.Vendors = await _context.Vendors.Where(s => !s.IsDeleted && s.IsActive).Select(s => new { s.VendorId, s.NameArab }).ToListAsync();
            ViewBag.MedicineForms = await _context.MedicineForms.Where(s => !s.IsDeleted && s.IsActive).Select(s => new { s.MedicineFormId, s.NameArab }).ToListAsync();
            ViewBag.ScientificGroups = await _context.ScientificGroups.Where(s => !s.IsDeleted && s.IsActive).Select(s => new { s.ScientificGroupId, s.NameArab }).ToListAsync();
            ViewBag.HowToUses = await _context.HowToUses.Where(s => !s.IsDeleted && s.IsActive).Select(s => new { s.HowToUseId, DescriptionArab = s.DescriptionArab }).ToListAsync();
            ViewBag.ImportTypes = await _context.ImportTypes.Where(s => !s.IsDeleted && s.IsActive).Select(s => new { s.ImportTypeId, s.NameArab }).ToListAsync();
            ViewBag.TradeTypes = await _context.TradeTypes.Where(s => !s.IsDeleted && s.IsActive).Select(s => new { s.TradeTypeId, s.NameArab }).ToListAsync();
            ViewBag.Items = await _context.Items.Where(s => !s.IsDeleted).Select(s => new { s.ItemId, s.NameArab }).ToListAsync();
        }

        public async Task<IActionResult> GetItems()
        {
            var item = await _context.Items.ToListAsync();
            return Json(item);
        }
    }
}
