using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Domin;
using Core.ViewModels;
using Core.ViewModels.ItemViewModels;
using Core.ViewModels.ValidationViewModels;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Core.Services.ItemServices
{
    public class ItemService : IItemService
    {
        private readonly ApplicationDbContext _context;

        public ItemService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Creates a new item
        /// </summary>
        public async Task<ItemViewModel> CreateItemAsync(CreateItemViewModel itemDto)
        {
            try
            {
                // Validate required foreign keys
                if (!itemDto.BuyMainPackageId.HasValue || itemDto.BuyMainPackageId.Value <= 0)
                {
                    throw new InvalidOperationException("يجب اختيار وحدة الشراء (BuyMainPackageId is required).");
                }

                if (!itemDto.BranchId.HasValue || itemDto.BranchId.Value <= 0)
                {
                    throw new InvalidOperationException("يجب اختيار الفرع (BranchId is required).");
                }

                if (!itemDto.SectionId.HasValue || itemDto.SectionId.Value <= 0)
                {
                    throw new InvalidOperationException("يجب اختيار القسم (SectionId is required).");
                }

                if (!itemDto.MainItemId.HasValue || itemDto.MainItemId.Value <= 0)
                {
                    throw new InvalidOperationException("يجب اختيار القسم الرئيسي (MainItemId is required).");
                }

                if (!itemDto.SubItemId.HasValue || itemDto.SubItemId.Value <= 0)
                {
                    throw new InvalidOperationException("يجب اختيار القسم الفرعي (SubItemId is required).");
                }

                var packageExists = await _context.Packages
                    .AnyAsync(p => p.PackageId == itemDto.BuyMainPackageId && !p.IsDeleted);
                
                if (!packageExists)
                    throw new InvalidOperationException($"وحدة الشراء المختارة غير موجودة (Package with ID '{itemDto.BuyMainPackageId}' does not exist).");

                // Validate Branch exists
                var branchExists = await _context.Branches
                    .AnyAsync(b => b.BranchId == itemDto.BranchId);
                
                if (!branchExists)
                    throw new InvalidOperationException($"الفرع المختار غير موجود (Branch with ID '{itemDto.BranchId}' does not exist).");

                // Validate Section exists
                var sectionExists = await _context.Sections
                    .AnyAsync(s => s.SectionId == itemDto.SectionId && !s.IsDeleted);
                
                if (!sectionExists)
                    throw new InvalidOperationException($"القسم المختار غير موجود (Section with ID '{itemDto.SectionId}' does not exist).");

                // Validate MainItem exists
                var mainItemExists = await _context.MainItems
                    .AnyAsync(m => m.MainItemId == itemDto.MainItemId && !m.IsDeleted);
                
                if (!mainItemExists)
                    throw new InvalidOperationException($"القسم الرئيسي المختار غير موجود (MainItem with ID '{itemDto.MainItemId}' does not exist).");

                // Validate SubItem exists
                var subItemExists = await _context.SubItems
                    .AnyAsync(s => s.SubItemId == itemDto.SubItemId && !s.IsDeleted);
                
                if (!subItemExists)
                    throw new InvalidOperationException($"القسم الفرعي المختار غير موجود (SubItem with ID '{itemDto.SubItemId}' does not exist).");

                // Validate Brand if provided
                if (itemDto.BrandId.HasValue && itemDto.BrandId.Value > 0)
                {
                    var brandExists = await _context.Brands
                        .AnyAsync(b => b.BrandId == itemDto.BrandId && !b.IsDeleted);
                    
                    if (!brandExists)
                        throw new InvalidOperationException($"Brand with ID '{itemDto.BrandId}' does not exist.");
                }

                // Validate ItemType if provided
                if (itemDto.ItemTypeId.HasValue && itemDto.ItemTypeId.Value > 0)
                {
                    var itemTypeExists = await _context.ItemTypes
                        .AnyAsync(t => t.ItemTypeId == itemDto.ItemTypeId && !t.IsDeleted);
                    
                    if (!itemTypeExists)
                        throw new InvalidOperationException($"ItemType with ID '{itemDto.ItemTypeId}' does not exist.");
                }

                // Validate ItemCode uniqueness
                if (!string.IsNullOrEmpty(itemDto.ItemCode))
                {
                    var existingItem = await _context.Items
                        .Where(i => i.ItemCode == itemDto.ItemCode && !i.IsDeleted)
                        .FirstOrDefaultAsync();

                    if (existingItem != null)
                        throw new InvalidOperationException($"Item code '{itemDto.ItemCode}' already exists.");
                }

                // Validate InternalBarcode uniqueness
                if (!string.IsNullOrEmpty(itemDto.InternalBarcode))
                {
                    var existingBarcode = await _context.Items
                        .Where(i => i.InternalBarcode == itemDto.InternalBarcode && !i.IsDeleted)
                        .FirstOrDefaultAsync();

                    if (existingBarcode != null)
                        throw new InvalidOperationException($"Internal barcode '{itemDto.InternalBarcode}' already exists.");
                }

                // Validate ParentItemId if provided
                if (itemDto.ParentItemId.HasValue)
                {
                    var parentItem = await _context.Items
                        .Where(i => i.ItemId == itemDto.ParentItemId && !i.IsDeleted)
                        .FirstOrDefaultAsync();

                    if (parentItem == null)
                        throw new InvalidOperationException($"Parent item with ID '{itemDto.ParentItemId}' does not exist.");

                    if (!parentItem.IsParent)
                        throw new InvalidOperationException("Parent item must have IsParent set to true.");
                }

                var item = new Item
                {
                    ItemCode = itemDto.ItemCode,
                    ItemName = itemDto.NameArab,
                    NameArab = itemDto.NameArab,
                    NameEng = itemDto.NameEng,
                    Description = itemDto.Description ?? string.Empty,
                    BranchId = itemDto.BranchId.Value,
                    SectionId = itemDto.SectionId.Value,
                    MainItemId = itemDto.MainItemId.Value,
                    SubItemId = itemDto.SubItemId.Value,
                    BrandId = itemDto.BrandId,
                    ItemTypeId = itemDto.ItemTypeId,
                    ItemCategoryId = null,
                    ParentItemId = itemDto.ParentItemId,
                    SellMainPackageId = itemDto.BuyMainPackageId.Value,
                    BuyMainPackageId = itemDto.BuyMainPackageId.Value,
                    PackageCount = itemDto.PackageCount,
                    BuySubPackageCount = itemDto.BuySubPackageCount,
                    SellSubPackageCount = null,
                    BuySubPackageId = null,
                    SellSubPackageId = null,
                    MainUnitCode = itemDto.MainUnitCode ?? string.Empty,
                    BaseUnitCode = itemDto.BaseUnitCode ?? string.Empty,
                    ExternalBarcode = itemDto.ExternalBarcode ?? string.Empty,
                    InternalBarcode = itemDto.InternalBarcode ?? string.Empty,
                    Notes = itemDto.Notes ?? string.Empty,
                    Caution = itemDto.Caution ?? string.Empty,
                    // Financial Accounts - Set default empty strings
                    StockAccount = string.Empty,
                    TradeAccount = string.Empty,
                    VatAccount = string.Empty,
                    // System fields
                    CreatedBy = itemDto.CreatedBy ?? "System",
                    CreatedAt = DateTime.UtcNow,
                    ModifiedBy = string.Empty,
                    IsActive = true,
                    IsDeleted = false
                };

                _context.Items.Add(item);
                await _context.SaveChangesAsync();

                return MapToViewModel(item);
            }
            catch (DbUpdateException dbEx)
            {
                // Log the detailed database error
                var innerMessage = dbEx.InnerException?.Message ?? dbEx.Message;
                throw new ApplicationException($"Database error creating item: {innerMessage}", dbEx);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error creating item: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Updates an existing item
        /// </summary>
        public async Task<ItemViewModel> UpdateItemAsync(int itemId, UpdateItemViewModel itemDto)
        {
            try
            {
                var item = await _context.Items
                    .Where(i => i.ItemId == itemId && !i.IsDeleted)
                    .FirstOrDefaultAsync();

                if (item == null)
                    throw new InvalidOperationException($"Item with ID '{itemId}' not found.");

                // Check if new InternalBarcode is unique (if changed)
                if (itemDto.InternalBarcode != item.InternalBarcode)
                {
                    var existingBarcode = await _context.Items
                        .Where(i => i.InternalBarcode == itemDto.InternalBarcode && i.ItemId != itemId && !i.IsDeleted)
                        .FirstOrDefaultAsync();

                    if (existingBarcode != null)
                        throw new InvalidOperationException($"Internal barcode '{itemDto.InternalBarcode}' already exists.");
                }

                item.NameArab = itemDto.NameArab ?? item.NameArab;
                item.NameEng = itemDto.NameEng ?? item.NameEng;
                item.ItemName = itemDto.NameArab ?? item.ItemName;
                item.SectionId = itemDto.SectionId;
                item.MainItemId = itemDto.MainItemId;
                item.SubItemId = itemDto.SubItemId;
                item.BrandId = itemDto.BrandId ?? item.BrandId;
                item.ItemTypeId = itemDto.ItemTypeId ?? item.ItemTypeId;
                item.BuyMainPackageId = itemDto.BuyMainPackageId;
                item.PackageCount = itemDto.PackageCount;
                item.BuySubPackageCount = itemDto.BuySubPackageCount ?? item.BuySubPackageCount;
                item.MainUnitCode = itemDto.MainUnitCode ?? item.MainUnitCode;
                item.BaseUnitCode = itemDto.BaseUnitCode ?? item.BaseUnitCode;
                item.ExternalBarcode = itemDto.ExternalBarcode ?? item.ExternalBarcode;
                item.InternalBarcode = itemDto.InternalBarcode ?? item.InternalBarcode;
                item.IsActive = itemDto.IsActive;
                item.Notes = itemDto.Notes ?? item.Notes;
                item.Caution = itemDto.Caution ?? item.Caution;
                item.ModifiedBy = itemDto.ModifiedBy ?? string.Empty;
                item.ModifiedAt = DateTime.UtcNow;

                _context.Items.Update(item);
                await _context.SaveChangesAsync();

                return MapToViewModel(item);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error updating item: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Gets an item by ID
        /// </summary>
        public async Task<ItemViewModel> GetItemAsync(int itemId)
        {
            try
            {
                var item = await _context.Items
                    .Where(i => i.ItemId == itemId && !i.IsDeleted)
                    .Include(i => i.ItemUnits)
                    .FirstOrDefaultAsync();

                if (item == null)
                    throw new InvalidOperationException($"Item with ID '{itemId}' not found.");

                return MapToViewModel(item);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error retrieving item: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Gets paginated list of items with filters
        /// </summary>
        public async Task<PaginatedResult<ItemViewModel>> GetItemsAsync(ItemFilterViewModel filters, PaginationViewModel pagination, int? defaultBranchId = null)
        {
            try
            {
                var query = _context.Items
                    .Where(i => !i.IsDeleted)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(filters.ItemCode))
                    query = query.Where(i => i.ItemCode.Contains(filters.ItemCode));

                if (!string.IsNullOrEmpty(filters.ItemName))
                    query = query.Where(i => i.ItemName.Contains(filters.ItemName));

                if (filters.IsActive.HasValue)
                    query = query.Where(i => i.IsActive == filters.IsActive.Value);

                if (filters.IsParent.HasValue)
                    query = query.Where(i => i.IsParent == filters.IsParent.Value);

                if (!string.IsNullOrEmpty(filters.Barcode))
                    query = query.Where(i => i.InternalBarcode.Contains(filters.Barcode) || i.ExternalBarcode.Contains(filters.Barcode));

                // Apply branch filter - use explicit filter if provided, otherwise use default branch
                if (filters.BranchId.HasValue && filters.BranchId.Value > 0)
                    query = query.Where(i => i.BranchId == filters.BranchId.Value);
                else if (defaultBranchId.HasValue && defaultBranchId.Value > 0)
                    query = query.Where(i => i.BranchId == defaultBranchId.Value);

                var totalCount = await query.CountAsync();

                var items = await query
                    .OrderByDescending(i => i.CreatedAt)
                    .Skip((pagination.Page - 1) * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .AsSplitQuery()
                    .Include(i => i.Branch)
                    .Include(i => i.Section)
                    .Include(i => i.MainItem)
                    .Include(i => i.SubItem)
                    .Include(i => i.Brand)
                    .Include(i => i.ItemType)
                    .Include(i => i.BuyMainPackage)
                    .Include(i => i.ItemUnits)
                    .ToListAsync();

                return new PaginatedResult<ItemViewModel>
                {
                    Items = items.Select(MapToViewModel).ToList(),
                    TotalCount = totalCount,
                    Page = pagination.Page,
                    PageSize = pagination.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error retrieving items: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Soft deletes an item
        /// </summary>
        public async Task<bool> DeleteItemAsync(int itemId)
        {
            try
            {
                var item = await _context.Items
                    .Where(i => i.ItemId == itemId && !i.IsDeleted)
                    .FirstOrDefaultAsync();

                if (item == null)
                    throw new InvalidOperationException($"Item with ID '{itemId}' not found.");

                // Check if item has child items
                var hasChildItems = await _context.Items
                    .Where(i => i.ParentItemId == itemId && !i.IsDeleted)
                    .AnyAsync();

                if (hasChildItems)
                    throw new InvalidOperationException("Cannot delete item that has child items.");

                // Check if item has active movement lines or order lines
                var hasMovementLines = await _context.MovementLines
                    .Where(ml => ml.ItemId == itemId)
                    .AnyAsync();

                var hasOrderLines = await _context.OrderLines
                    .Where(ol => ol.ItemId == itemId)
                    .AnyAsync();

                if (hasMovementLines || hasOrderLines)
                    throw new InvalidOperationException("Cannot delete item that has associated movements or orders.");

                item.IsDeleted = true;
                item.ModifiedAt = DateTime.UtcNow;

                _context.Items.Update(item);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error deleting item: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Gets item by barcode (internal or external)
        /// </summary>
        public async Task<ItemViewModel> GetItemByBarcodeAsync(string barcode, bool isInternal)
        {
            try
            {
                if (string.IsNullOrEmpty(barcode))
                    throw new ArgumentException("Barcode cannot be empty.", nameof(barcode));

                Item item;

                if (isInternal)
                {
                    item = await _context.Items
                        .Where(i => i.InternalBarcode == barcode && !i.IsDeleted && i.IsActive)
                        .Include(i => i.ItemUnits)
                        .Include(i => i.Section)
                        .Include(i => i.MainItem)
                        .Include(i => i.SubItem)
                        .Include(i => i.Brand)
                        .Include(i => i.ItemType)
                        .Include(i => i.BuyMainPackage)
                        .FirstOrDefaultAsync();
                }
                else
                {
                    item = await _context.Items
                        .Where(i => i.ExternalBarcode == barcode && !i.IsDeleted && i.IsActive)
                        .Include(i => i.ItemUnits)
                        .Include(i => i.Section)
                        .Include(i => i.MainItem)
                        .Include(i => i.SubItem)
                        .Include(i => i.Brand)
                        .Include(i => i.ItemType)
                        .Include(i => i.BuyMainPackage)
                        .FirstOrDefaultAsync();
                }

                if (item == null)
                    throw new InvalidOperationException($"Item with {(isInternal ? "internal" : "external")} barcode '{barcode}' not found.");

                return MapToViewModel(item);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error retrieving item by barcode: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Gets item hierarchy (tree structure)
        /// </summary>
        public async Task<ItemHierarchyViewModel> GetItemHierarchyAsync()
        {
            try
            {
                var items = await _context.Items
                    .Where(i => !i.IsDeleted && i.IsActive)
                    .ToListAsync();

                // Build root nodes (items without parent or with non-existent parent)
                var rootItems = items
                    .Where(i => !i.ParentItemId.HasValue || !items.Any(p => p.ItemId == i.ParentItemId))
                    .ToList();

                // Create a root node to hold all root items
                var rootHierarchy = new ItemHierarchyViewModel
                {
                    ItemId = 0,
                    ItemCode = "ROOT",
                    ItemName = "Item Hierarchy",
                    ChildItems = rootItems
                        .Select(i => BuildHierarchy(i, items))
                        .ToList()
                };

                return rootHierarchy;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error retrieving item hierarchy: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Validates if an item can be used in movements
        /// </summary>
        public async Task<ValidationResult> ValidateItemForMovementAsync(int itemId)
        {
            var result = new ValidationResult { IsValid = true };

            try
            {
                var item = await _context.Items
                    .Where(i => i.ItemId == itemId && !i.IsDeleted)
                    .Include(i => i.ItemUnits)
                    .FirstOrDefaultAsync();

                if (item == null)
                {
                    result.IsValid = false;
                    result.Errors.Add($"Item with ID '{itemId}' not found.");
                    return result;
                }

                if (!item.IsActive)
                {
                    result.IsValid = false;
                    result.Errors.Add("Item is not active.");
                }

                if (!item.ItemUnits.Any())
                {
                    result.IsValid = false;
                    result.Errors.Add("Item must have at least one unit defined.");
                }

                if (string.IsNullOrEmpty(item.BaseUnitCode))
                {
                    result.IsValid = false;
                    result.Errors.Add("Item must have a base unit code defined.");
                }

                result.Data = new Dictionary<string, object>
                {
                    ["ItemId"] = item.ItemId,
                    ["ItemCode"] = item.ItemCode,
                    ["ItemName"] = item.ItemName
                };

                return result;
            }
            catch (Exception ex)
            {
                result.IsValid = false;
                result.Errors.Add($"Error validating item: {ex.Message}");
                return result;
            }
        }

        // Helper Methods
        private ItemViewModel MapToViewModel(Item item)
        {
            return new ItemViewModel
            {
                ItemId = item.ItemId,
                ItemCode = item.ItemCode,
                ItemName = item.ItemName,
                NameArab = item.NameArab,
                NameEng = item.NameEng,
                BranchId = item.BranchId,
                BranchName = item.Branch?.Name_Arab ?? $"Branch {item.BranchId}",
                SectionId = item.SectionId,
                SectionName = item.Section?.NameArab ?? $"Section {item.SectionId}",
                MainItemId = item.MainItemId,
                MainItemName = item.MainItem?.NameArab ?? $"MainItem {item.MainItemId}",
                SubItemId = item.SubItemId,
                SubItemName = item.SubItem?.NameArab ?? $"SubItem {item.SubItemId}",
                BrandId = item.BrandId,
                BrandName = item.Brand?.NameArab,
                ItemTypeId = item.ItemTypeId,
                ItemTypeName = item.ItemType?.NameArab,
                BuyMainPackageId = item.BuyMainPackageId,
                BuyMainPackageName = item.BuyMainPackage?.NameArab ?? $"Package {item.BuyMainPackageId}",
                PackageCount = item.PackageCount,
                BuySubPackageCount = item.BuySubPackageCount,
                ParentItemId = item.ParentItemId,
                IsParent = item.IsParent,
                MainUnitCode = item.MainUnitCode,
                BaseUnitCode = item.BaseUnitCode,
                ExternalBarcode = item.ExternalBarcode,
                InternalBarcode = item.InternalBarcode,
                IsActive = item.IsActive,
                Notes = item.Notes,
                Caution = item.Caution,
                CreatedAt = item.CreatedAt
            };
        }

        private ItemHierarchyViewModel BuildHierarchy(Item item, List<Item> allItems)
        {
            var childItems = allItems
                .Where(i => i.ParentItemId == item.ItemId && !i.IsDeleted && i.IsActive)
                .Select(i => BuildHierarchy(i, allItems))
                .ToList();

            return new ItemHierarchyViewModel
            {
                ItemId = item.ItemId,
                ItemCode = item.ItemCode,
                ItemName = item.ItemName,
                ChildItems = childItems
            };
        }

        public async Task<ItemViewModel> GetItemById(int itemId)
        {
            var item = await _context.Items
                .Where(i => i.ItemId == itemId && !i.IsDeleted)
                .FirstOrDefaultAsync();

            if (item == null)
                throw new InvalidOperationException($"Item with ID {itemId} not found.");

            return MapToViewModel(item);
        }

        public async Task<List<ItemViewModel>> SearchItemsByName(string term)
        {
            var items = await _context.Items
                .Where(i => !i.IsDeleted && i.IsActive &&
                       (i.ItemName.Contains(term) || i.ItemCode.Contains(term)))
                .Take(20) // Limit results for performance
                .ToListAsync();

            return items.Select(MapToViewModel).ToList();
        }

        public async Task<List<ItemViewModel>> SearchItemsByCode(string term)
        {
            var items = await _context.Items
                .Where(i => !i.IsDeleted && i.IsActive &&
                       (i.ItemCode.Contains(term) || i.ItemName.Contains(term)))
                .Take(20) // Limit results for performance
                .ToListAsync();

            return items.Select(MapToViewModel).ToList();
        }

        /// <summary>
        /// Get all items with details
        /// </summary>
        public IQueryable<ItemVm> GetAllItems()
        {
            return _context.Items
                .Where(x => !x.IsDeleted)
                .Select(x => new ItemVm
                {
                    ItemId = x.ItemId,
                    NameArab = x.NameArab,
                    NameEng = x.NameEng,
                    SectionId = x.SectionId,
                    MainItemId = x.MainItemId,
                    SubItemId = x.SubItemId,
                    VendorId = x.VendorId,
                    MedicineFormId = x.MedicineFormId,
                    ScientificGroupId = x.ScientificGroupId,
                    HowToUseId = x.HowToUseId,
                    ImportTypeId = x.ImportTypeId,
                    TotalCost = x.ItemCosts.OrderByDescending(c => c.EffectiveDate)
                        .Select(c => c.TotalCost).FirstOrDefault(),
                    CustomerPrice = x.ItemCurrentBalances
                        .Select(b => b.CurrentPrice).FirstOrDefault(),
                    BasicPrice = x.ItemCurrentBalances
                        .Select(b => b.CurrentPrice).FirstOrDefault(),
                    CostWithoutVat = x.ItemCosts.OrderByDescending(c => c.EffectiveDate)
                        .Select(c => c.CostWithoutVat).FirstOrDefault(),
                    SellMainPackageId = x.SellMainPackageId,
                    SellSubPackageId = x.SellSubPackageId,
                    SellSubPackageCount = x.SellSubPackageCount,
                    BuyMainPackageId = x.BuyMainPackageId,
                    BuySubPackageId = x.BuySubPackageId,
                    BuySubPackageCount = x.BuySubPackageCount,
                    PackageCount = x.PackageCount
                });
        }

        /// <summary>
        /// Get basic item information
        /// </summary>
        public IQueryable<ItemVm> GetItemsBasics()
        {
            return _context.Items
                .Where(x => !x.IsDeleted && x.IsActive)
                .Select(x => new ItemVm
                {
                    ItemId = x.ItemId,
                    NameArab = x.NameArab,
                    NameEng = x.NameEng,
                    SectionId = x.SectionId,
                    MainItemId = x.MainItemId,
                    SubItemId = x.SubItemId,
                    BuyMainPackageId = x.BuyMainPackageId,
                    PackageCount = x.PackageCount
                });
        }

        /// <summary>
        /// Get items for index/dashboard
        /// </summary>
        public List<ItemVm> GetItemsForIndex()
        {
            return _context.Items
                .Where(x => !x.IsDeleted)
                .Take(100)
                .Select(x => new ItemVm
                {
                    ItemId = x.ItemId,
                    NameArab = x.NameArab,
                    NameEng = x.NameEng,
                    SectionId = x.SectionId,
                    MainItemId = x.MainItemId,
                    SubItemId = x.SubItemId,
                    BuyMainPackageId = x.BuyMainPackageId,
                    PackageCount = x.PackageCount
                })
                .ToList();
        }

        /// <summary>
        /// Add new item
        /// </summary>
        public SuccessMessageDto AddNewItem(ItemVm itemVm, string userName, string ipAddress)
        {
            try
            {
                var item = new Item
                {
                    NameArab = itemVm.NameArab,
                    NameEng = itemVm.NameEng,
                    SectionId = itemVm.SectionId,
                    MainItemId = itemVm.MainItemId,
                    SubItemId = itemVm.SubItemId,
                    VendorId = itemVm.VendorId,
                    MedicineFormId = itemVm.MedicineFormId,
                    ScientificGroupId = itemVm.ScientificGroupId,
                    HowToUseId = itemVm.HowToUseId,
                    ImportTypeId = itemVm.ImportTypeId,
                    SellMainPackageId = itemVm.SellMainPackageId,
                    SellSubPackageId = itemVm.SellSubPackageId ?? 0,
                    SellSubPackageCount = itemVm.SellSubPackageCount,
                    BuyMainPackageId = itemVm.BuyMainPackageId,
                    BuySubPackageId = itemVm.BuySubPackageId ?? 0,
                    BuySubPackageCount = itemVm.BuySubPackageCount,
                    PackageCount = itemVm.PackageCount ?? 1,
                    CreatedBy = userName,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsDeleted = false,
                    ItemCode = $"ITM-{DateTime.UtcNow.Ticks}",
                    InternalBarcode = $"{DateTime.UtcNow.Ticks}"
                };

                _context.Items.Add(item);
                _context.SaveChanges();

                return new SuccessMessageDto { Success = true, Message = "Item added successfully" };
            }
            catch (Exception ex)
            {
                return new SuccessMessageDto { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        /// <summary>
        /// Get items for purchase order generation
        /// </summary>
        public IQueryable<ItemPoVm> GetItemForPurchaseOrder()
        {
            return _context.Items
                .Where(x => !x.IsDeleted && x.IsActive)
                .Select(x => new ItemPoVm
                {
                    ItemId = x.ItemId,
                    ItemName = x.NameArab,
                    Price = x.ItemCurrentBalances
                        .Select(b => b.CurrentPrice ?? 0).FirstOrDefault(),
                    MeasurementUnitId = x.BuyMainPackageId,
                    MinimumOrderQuantity = x.PackageCount ?? 1
                });
        }

        /// <summary>
        /// Get alternative items based on ingredients and form
        /// </summary>
        public IQueryable<AlternativeSheetDto> GetAlternativesForItem(int activeIngredientId, int itemId, int medicineFormId)
        {
            var query = _context.Items
                .Where(x => !x.IsDeleted && x.IsActive);

            if (activeIngredientId > 0)
            {
                query = query.Where(x => x.ItemActiveIngreeds
                    .Any(a => a.ItemActiveIngredId == activeIngredientId));
            }

            if (medicineFormId > 0)
            {
                query = query.Where(x => x.MedicineFormId == medicineFormId);
            }

            return query.Select(x => new AlternativeSheetDto
            {
                ItemId = x.ItemId,
                ItemName = x.NameArab,
                ActiveIngredientId = activeIngredientId,
                MedicineFormId = medicineFormId,
                Price = x.ItemCurrentBalances
                    .Select(b => b.CurrentPrice ?? 0).FirstOrDefault(),
                Stock = x.ItemCurrentBalances
                    .Select(b => b.CurrentQuantity).FirstOrDefault()
            });
        }

        /// <summary>
        /// Update items from purchase order
        /// </summary>
        public void UpdateItemsFromPurchaseOrder(object purchaseOrder, string userName, string userId, string ipAddress)
        {
            // Placeholder implementation - actual logic depends on purchase order structure
            try
            {
                // This would need to be implemented based on specific requirements
                _ = purchaseOrder; // Suppress unused parameter warning
                _ = userName;
                _ = userId;
                _ = ipAddress;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error updating items from purchase order: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Update item deficiency status
        /// </summary>
        public void UpdateIsDeficient(List<object> details)
        {
            try
            {
                // Placeholder implementation - actual logic depends on deficiency definition
                _ = details;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error updating item deficiency status: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get items updated since specific date
        /// </summary>
        public List<UpdateItemDto> GetUpdatedItem(DateTime lastUpdateDate)
        {
            return _context.Items
                .Where(x => !x.IsDeleted && x.ModifiedAt.HasValue && x.ModifiedAt.Value >= lastUpdateDate)
                .Select(x => new UpdateItemDto
                {
                    ItemId = x.ItemId,
                    LastUpdateDate = x.ModifiedAt.Value,
                    NameArab = x.NameArab,
                    NameEng = x.NameEng,
                    Price = x.ItemCurrentBalances
                        .Select(b => b.CurrentPrice).FirstOrDefault(),
                    Cost = x.ItemCosts.OrderByDescending(c => c.EffectiveDate)
                        .Select(c => c.TotalCost).FirstOrDefault()
                })
                .ToList();
        }

        /// <summary>
        /// Update item price
        /// </summary>
        public bool UpdatePrice(int itemId, decimal newPrice)
        {
            try
            {
                var item = _context.Items.FirstOrDefault(x => x.ItemId == itemId && !x.IsDeleted);
                if (item == null) return false;

                // Update or create item current balance
                var balance = _context.ItemCurrentBalances
                    .FirstOrDefault(b => b.ItemId == itemId);

                if (balance != null)
                {
                    balance.CurrentPrice = newPrice;
                    balance.ModifiedAt = DateTime.UtcNow;
                }
                else
                {
                    _context.ItemCurrentBalances.Add(new ItemCurrentBalance
                    {
                        ItemId = itemId,
                        CurrentPrice = newPrice,
                        CurrentQuantity = 0,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Check item availability in stock
        /// </summary>
        public bool IsItemAvailable(int itemId, int branchId)
        {
            try
            {
                var balance = _context.ItemCurrentBalances
                    .FirstOrDefault(b => b.ItemId == itemId && b.BranchId == branchId);

                return balance != null && balance.CurrentQuantity > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Get item details with relationships
        /// </summary>
        public ItemDetailsDto GetItemDetails(int itemId)
        {
            var item = _context.Items
                .Where(x => x.ItemId == itemId && !x.IsDeleted)
                .Include(x => x.ItemFlags)
                .Include(x => x.ItemActiveIngreeds)
                .Include(x => x.ItemCurrentBalances)
                .FirstOrDefault();

            if (item == null) return null;

            return new ItemDetailsDto
            {
                ItemId = item.ItemId,
                NameArab = item.NameArab,
                NameEng = item.NameEng,
                InternalBarcode = item.InternalBarcode,
                ExternalBarcode = item.ExternalBarcode,
                CurrentPrice = item.ItemCurrentBalances
                    .Select(b => b.CurrentPrice).FirstOrDefault(),
                CurrentCost = item.ItemCosts.OrderByDescending(c => c.EffectiveDate)
                    .Select(c => c.TotalCost).FirstOrDefault(),
                CurrentStock = item.ItemCurrentBalances
                    .Select(b => b.CurrentQuantity).FirstOrDefault(),
                Transactions = new List<ItemTransactionVM>(),
                Flags = item.ItemFlags.Select(f => new ItemFlagViewModel
                {
                    ItemFlagId = f.ItemFlagId,
                    ItemId = f.ItemId,
                    FlagId = f.FlagId,
                    CreatedAt = f.CreatedAt
                }).ToList(),
                ActiveIngredients = item.ItemActiveIngreeds.Select(a => new ItemActiveIngredientViewModel
                {
                    ItemActiveIngredId = a.ItemActiveIngredId,
                    ItemId = a.ItemId,
                    IngredientNameArab = a.IngredientNameArab,
                    Concentration = a.Concentration
                }).ToList()
            };
        }
    }
}
