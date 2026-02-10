using Core.Domin;
using Core.ViewModels;
using Core.Services.OrderServices;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HubStoreV2.Controllers
{
    public class StockInReturnRequestController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StockInReturnRequestController> _logger;
        private readonly IStockInReturnService _stockInReturnService;

        public StockInReturnRequestController(
            ApplicationDbContext context,
            ILogger<StockInReturnRequestController> logger,
            IStockInReturnService stockInReturnService)
        {
            _context = context;
            _logger = logger;
            _stockInReturnService = stockInReturnService;
        }

        // GET: StockInReturnRequest/Index
        public IActionResult Index()
        {
            return View();
        }

        // GET: StockInReturnRequest/ReadDx
        [HttpGet]
        public async Task<IActionResult> ReadDx(DataSourceLoadOptions loadOptions)
        {
            try
            {
                var returns = _context.StockInReturnHeaders
                    .Where(r => !r.IsDeleted) // استبعاد الطلبات المحذوفة
                    .Include(r => r.Supplier)
                    .Include(r => r.Branch)
                    .Include(r => r.ReturnReason)
                    .Select(r => new
                    {
                        r.StockInReturnHeaderId,
                        r.BaseId,
                        r.DocDate,
                        r.EntryDate,
                        SupplierName = r.Supplier != null ? r.Supplier.Name : "",
                        BranchName = r.Branch != null ? r.Branch.Name_Arab : "",
                        ReasonName = r.ReturnReason != null ? r.ReturnReason.NameArab : "",
                        r.TotalValue,
                        r.NetValue,
                        r.Status,
                        StatusName = r.Status == 0 ? "مسودة" : r.Status == 1 ? "قيد المراجعة" : "تمت الموافقة",
                        r.Reference,
                        r.CreatedBy,
                        r.CreatedAt,
                        r.IsClosed,
                        r.Claimed
                    });

                var result = await DataSourceLoader.LoadAsync(returns, loadOptions);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading stock in returns");
                return Json(new { error = ex.Message });
            }
        }

        // GET: StockInReturnRequest/Save
        [HttpGet]
        public async Task<IActionResult> Save(int id = 0, int isDimmed = 0)
        {
            try
            {
                var model = new StockInReturnVm
                {
                    DocDate = DateTime.Now,
                    EntryDate = DateTime.Now,
                    IsDimmed = isDimmed,
                    StockInReturnList = new List<StockInReturnDetailsVm>()
                };

                // Load branches
                model.BranchList = await _context.Branches
                    .Where(b => b.IsActive)
                    .ToListAsync();

                // Load return reasons
                model.ReturnReasonsList = await _context.ReturnReasons
                    .Where(r => r.IsActive)
                    .ToListAsync();

                // If no return reasons exist, create default ones
                if (!model.ReturnReasonsList.Any())
                {
                    model.ReturnReasonsList = new List<ReturnReason>();
                }

                if (id > 0)
                {
                    // Load existing return
                    var returnHeader = await _context.StockInReturnHeaders
                        .Include(r => r.Supplier)
                        .Include(r => r.Branch)
                        .Include(r => r.ReturnReason)
                        .FirstOrDefaultAsync(r => r.StockInReturnHeaderId == id);

                    if (returnHeader != null)
                    {
                        model.StockInReturnHeaderId = returnHeader.StockInReturnHeaderId;
                        model.BaseId = returnHeader.BaseId;
                        model.SupplierId = returnHeader.SupplierId;
                        model.SupplierName = returnHeader.Supplier?.Name ?? "";
                        model.BranchId = returnHeader.BranchId;
                        model.BranchStockId = returnHeader.BranchStockId;
                        model.DocDate = returnHeader.DocDate;
                        model.EntryDate = returnHeader.EntryDate;
                        model.ReturnReasonId = returnHeader.ReturnReasonId;
                        model.Reference = returnHeader.Reference;
                        model.PurchaseOrderHeaderId = returnHeader.PurchaseOrderHeaderId;
                        model.TotalPrice = returnHeader.TotalPrice;
                        model.TotalDiscount = returnHeader.TotalDiscount;
                        model.TotalAddedDiscount = returnHeader.TotalAddedDiscount;
                        model.TotalValue = returnHeader.TotalValue;
                        model.VatValue = returnHeader.VatValue;
                        model.NetValue = returnHeader.NetValue;
                        model.Status = returnHeader.Status;
                        model.StatusName = returnHeader.Status == 0 ? "مسودة" : 
                                          returnHeader.Status == 1 ? "قيد المراجعة" : "تمت الموافقة";
                        model.IsDeleted = returnHeader.IsDeleted;
                        model.IsClosed = returnHeader.IsClosed;
                        model.Claimed = returnHeader.Claimed;

                        // Load details
                        var details = await _context.StockInReturnDetails
                            .Include(d => d.Item)
                            .Where(d => d.StockInReturnHeaderId == id)
                            .ToListAsync();

                        model.StockInReturnList = details.Select(d => new StockInReturnDetailsVm
                        {
                            Serial = d.Serial,
                            ItemId = d.ItemId,
                            ItemName = d.Item?.NameArab ?? "",
                            ItemPackageId = d.ItemPackageId,
                            QuantityReceived = d.QuantityReceived,
                            ReturnQuantity = d.ReturnQuantity,
                            Price = d.Price,
                            TotalValue = d.TotalValue,
                            DiscountPercent = d.DiscountPercent,
                            DiscountValue = d.DiscountValue,
                            AddedDiscountPercent = d.AddedDiscountPercent,
                            AddedDiscountValue = d.AddedDiscountValue,
                            VatValue = d.VatValue,
                            NetValue = d.NetValue,
                            TotalPrice = d.TotalPrice,
                            ExpireDate = d.ExpireDate,
                            BatchNumber = d.BatchNumber,
                            StockInDetailId = d.StockInDetailId,
                            StockInHeaderId = d.StockInHeaderId,
                            NoVAT = d.NoVAT
                        }).ToList();
                    }
                }

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading save form");
                var errorModel = new HubStoreV2.Models.ErrorViewModel
                {
                    RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
                };
                return View("Error", errorModel);
            }
        }

        // POST: StockInReturnRequest/Save
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] StockInReturnVm model)
        {
            try
            {
                // Validation
                if (model.SupplierId == null || model.SupplierId == 0)
                {
                    return Json(new { success = false, message = "يجب اختيار المورد" });
                }

                if (model.ReturnReasonId == 0)
                {
                    return Json(new { success = false, message = "يجب اختيار سبب الإرجاع" });
                }

                if (model.StockInReturnList == null || !model.StockInReturnList.Any())
                {
                    return Json(new { success = false, message = "يجب إضافة أصناف للإرجاع" });
                }

                // Validate quantities
                foreach (var detail in model.StockInReturnList)
                {
                    if (detail.ReturnQuantity > detail.QuantityReceived)
                    {
                        return Json(new { 
                            success = false, 
                            message = $"كمية الإرجاع للصنف {detail.ItemName} تتجاوز الكمية المستلمة" 
                        });
                    }
                }

                using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    StockInReturnHeader header;

                    if (model.StockInReturnHeaderId > 0)
                    {
                        // Update existing
                        header = await _context.StockInReturnHeaders
                            .FirstOrDefaultAsync(r => r.StockInReturnHeaderId == model.StockInReturnHeaderId);

                        if (header == null)
                        {
                            return Json(new { success = false, message = "الطلب غير موجود" });
                        }

                        // Remove old details
                        var oldDetails = _context.StockInReturnDetails
                            .Where(d => d.StockInReturnHeaderId == model.StockInReturnHeaderId);
                        _context.StockInReturnDetails.RemoveRange(oldDetails);
                    }
                    else
                    {
                        // Create new
                        header = new StockInReturnHeader();
                        header.CreatedAt = DateTime.Now;
                        header.CreatedBy = User.Identity?.Name ?? "System";
                        _context.StockInReturnHeaders.Add(header);
                    }

                    // Update header
                    header.SupplierId = model.SupplierId.Value;
                    header.BranchId = model.BranchId;
                    header.BranchStockId = model.BranchStockId;
                    header.DocDate = model.DocDate;
                    header.EntryDate = DateTime.Now;
                    header.ReturnReasonId = model.ReturnReasonId;
                    header.Reference = model.Reference ?? "";
                    header.PurchaseOrderHeaderId = model.PurchaseOrderHeaderId;
                    header.TotalPrice = model.TotalPrice;
                    header.TotalDiscount = model.TotalDiscount;
                    header.TotalAddedDiscount = model.TotalAddedDiscount;
                    header.TotalValue = model.TotalValue;
                    header.VatValue = model.VatValue;
                    header.NetValue = model.NetValue;
                    header.Status = model.Status;
                    header.ModifiedAt = DateTime.Now;
                    header.ModifiedBy = User.Identity?.Name ?? "System";

                    await _context.SaveChangesAsync();

                    // Add details
                    int serial = 1;
                    foreach (var detailVm in model.StockInReturnList)
                    {
                        var detail = new StockInReturnDetail
                        {
                            StockInReturnHeaderId = header.StockInReturnHeaderId,
                            Serial = serial++,
                            ItemId = detailVm.ItemId,
                            ItemPackageId = detailVm.ItemPackageId,
                            QuantityReceived = detailVm.QuantityReceived ?? 0,
                            ReturnQuantity = detailVm.ReturnQuantity ?? 0,
                            BonusQuantity = detailVm.BonusQuantity ?? 0,
                            Price = detailVm.Price,
                            ConsumerPrice = detailVm.ConsumerPrice,
                            PackageName = detailVm.PackageName,
                            TotalValue = detailVm.TotalValue,
                            DiscountPercent = detailVm.DiscountPercent,
                            DiscountValue = detailVm.DiscountValue,
                            AddedDiscountPercent = detailVm.AddedDiscountPercent,
                            AddedDiscountValue = detailVm.AddedDiscountValue,
                            VatValue = detailVm.VatValue,
                            NetValue = detailVm.NetValue,
                            TotalPrice = detailVm.TotalPrice,
                            ExpireDate = detailVm.ExpireDate,
                            BatchNumber = detailVm.BatchNumber ?? "",
                            StockInDetailId = detailVm.StockInDetailId,
                            StockInHeaderId = detailVm.StockInHeaderId,
                            NoVAT = detailVm.NoVAT,
                            CreatedAt = DateTime.Now,
                            CreatedBy = User.Identity?.Name ?? "System"
                        };

                        _context.StockInReturnDetails.Add(detail);
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return Json(new { 
                        success = true, 
                        message = "تم حفظ طلب الإرجاع بنجاح",
                        id = header.StockInReturnHeaderId
                    });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Error saving stock in return");
                    return Json(new { success = false, message = "حدث خطأ أثناء الحفظ: " + ex.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Save method");
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }

        // GET: StockInReturnRequest/ReadPo
        [HttpGet]
        public async Task<IActionResult> ReadPo(int supplierId)
        {
            try
            {
                var purchaseOrders = await _context.PurchaseOrderHeaders
                    .Where(po => po.SupplierId == supplierId) // Remove status check for now
                    .Select(po => new
                    {
                        PurchaseOrderHeaderId = po.PurchaseOrderId,
                        OrderNumber = po.PurchaseOrderCode,
                        po.DocDate,
                        po.SupplierId,
                        SupplierName = po.Supplier != null ? po.Supplier.Name : "",
                        TotalValue = po.NetTotal,
                        Status = "معتمد"
                    })
                    .ToListAsync();

                return Json(purchaseOrders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading purchase orders");
                return Json(new { error = ex.Message });
            }
        }

        // GET: StockInReturnRequest/ReadSoDetail
        [HttpGet]
        public async Task<IActionResult> ReadSoDetail(int purchaseOrderHeaderId)
        {
            try
            {
                // Get received items from StockIn related to this PO
                var receivedItems = await _context.StockInDetails
                    .Include(d => d.StockInHeader)
                    .Include(d => d.Item)
                    .Where(d => d.StockInHeader != null && 
                               d.StockInHeader.PurchaseOrderId == purchaseOrderHeaderId)
                    .Select(d => new
                    {
                        d.StockInDetailId,
                        StockInHeaderId = d.StockInId,
                        d.ItemId,
                        ItemName = d.Item != null ? d.Item.NameArab : "",
                        d.ItemPackageId,
                        PackageName = "", // TODO: Get from ItemPackage if needed
                        QuantityReceived = d.QuantityReceived,
                        // Calculate already returned quantity
                        QuantityReturned = _context.StockInReturnDetails
                            .Where(r => r.StockInDetailId == d.StockInDetailId)
                            .Sum(r => (decimal?)r.ReturnQuantity) ?? 0,
                        d.Price,
                        d.DiscountPercent,
                        d.AddedDiscountPercent,
                        d.ExpireDate,
                        d.BatchNumber,
                        ConsumerPrice = d.ConsumerPrice,
                        NoVAT = false // TODO: Get from Item
                    })
                    .ToListAsync();

                // Calculate available quantity
                var result = receivedItems.Select(item => new
                {
                    item.StockInDetailId,
                    item.StockInHeaderId,
                    item.ItemId,
                    item.ItemName,
                    item.ItemPackageId,
                    item.PackageName,
                    item.QuantityReceived,
                    item.QuantityReturned,
                    AvailableQuantity = item.QuantityReceived - item.QuantityReturned,
                    item.Price,
                    item.DiscountPercent,
                    item.AddedDiscountPercent,
                    item.ExpireDate,
                    item.BatchNumber,
                    item.ConsumerPrice,
                    item.NoVAT
                }).Where(item => item.AvailableQuantity > 0) // Only items with available quantity
                .ToList();

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading received items");
                return Json(new { error = ex.Message });
            }
        }

        // GET: StockInReturnRequest/GetStockInReturnDetails
        [HttpGet]
        public async Task<IActionResult> GetStockInReturnDetails(int id)
        {
            try
            {
                var details = await _context.StockInReturnDetails
                    .Include(d => d.Item)
                    .Where(d => d.StockInReturnHeaderId == id)
                    .Select(d => new
                    {
                        d.Serial,
                        d.ItemId,
                        ItemName = d.Item != null ? d.Item.NameArab : "",
                        d.ItemPackageId,
                        d.PackageName,
                        d.QuantityReceived,
                        d.ReturnQuantity,
                        d.BonusQuantity,
                        d.Price,
                        d.ConsumerPrice,
                        d.TotalValue,
                        d.DiscountPercent,
                        d.DiscountValue,
                        d.AddedDiscountPercent,
                        d.AddedDiscountValue,
                        d.VatValue,
                        d.NetValue,
                        d.TotalPrice,
                        d.ExpireDate,
                        d.BatchNumber,
                        d.StockInDetailId,
                        d.StockInHeaderId,
                        d.NoVAT
                    })
                    .ToListAsync();

                return Json(details);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading return details");
                return Json(new { error = ex.Message });
            }
        }

        // GET: StockInReturnRequest/GetSupplierName
        [HttpGet]
        public async Task<IActionResult> GetSupplierName(string term)
        {
            try
            {
                var suppliers = await _context.Suppliers
                    .Where(s => s.Name.Contains(term) && s.IsActive)
                    .Select(s => new
                    {
                        id = s.SupplierId,
                        text = s.Name
                    })
                    .Take(10)
                    .ToListAsync();

                return Json(suppliers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching suppliers");
                return Json(new { error = ex.Message });
            }
        }

        // GET: StockInReturnRequest/GetSupplierId
        [HttpGet]
        public async Task<IActionResult> GetSupplierId(int id)
        {
            try
            {
                var supplier = await _context.Suppliers
                    .Where(s => s.SupplierId == id)
                    .Select(s => new
                    {
                        id = s.SupplierId,
                        text = s.Name
                    })
                    .FirstOrDefaultAsync();

                return Json(supplier);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting supplier");
                return Json(new { error = ex.Message });
            }
        }

        // POST: StockInReturnRequest/Approve
        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var returnHeader = await _context.StockInReturnHeaders
                    .FirstOrDefaultAsync(r => r.StockInReturnHeaderId == id);

                if (returnHeader == null)
                {
                    return Json(new { success = false, message = "الطلب غير موجود" });
                }

                returnHeader.Status = 2; // تمت الموافقة
                returnHeader.ModifiedAt = DateTime.Now;
                returnHeader.ModifiedBy = User.Identity?.Name ?? "System";

                await _context.SaveChangesAsync();

                return Json(new { 
                    success = true, 
                    message = "تمت الموافقة على طلب الإرجاع بنجاح" 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving return request");
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }

        // POST: StockInReturnRequest/Complete
        [HttpPost]
        public async Task<IActionResult> Complete(int id)
        {
            try
            {
                var returnHeader = await _context.StockInReturnHeaders
                    .Include(r => r.StockInReturnDetails)
                    .FirstOrDefaultAsync(r => r.StockInReturnHeaderId == id);

                if (returnHeader == null)
                {
                    return Json(new { success = false, message = "الطلب غير موجود" });
                }

                if (returnHeader.IsClosed)
                {
                    return Json(new { success = false, message = "الطلب مغلق مسبقاً" });
                }

                // التحقق من صحة الإرجاع
                var validation = await _stockInReturnService.ValidateReturnAsync(id);
                if (!validation.IsValid)
                {
                    return Json(new { success = false, message = validation.Message });
                }

                using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    // 1. إنشاء إيصال الإرجاع
                    var receipt = await _stockInReturnService.CreateReceiptAsync(id, User.Identity?.Name ?? "System");

                    // 2. تحديث المخزون
                    await _stockInReturnService.UpdateInventoryAsync(receipt.StockInReturnReceiptId, User.Identity?.Name ?? "System");

                    // 3. إنشاء القيد المحاسبي
                    await _stockInReturnService.CreateJournalEntryAsync(receipt.StockInReturnReceiptId, User.Identity?.Name ?? "System");

                    await transaction.CommitAsync();

                    return Json(new { 
                        success = true, 
                        message = "تم استكمال الإرجاع وتحديث المخزون بنجاح",
                        receiptId = receipt.StockInReturnReceiptId
                    });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Error completing return request");
                    return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Complete method");
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }

        // POST: StockInReturnRequest/Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var returnHeader = await _context.StockInReturnHeaders
                    .Include(r => r.StockInReturnDetails)
                    .FirstOrDefaultAsync(r => r.StockInReturnHeaderId == id);

                if (returnHeader == null)
                {
                    return Json(new { success = false, message = "الطلب غير موجود" });
                }

                // منع حذف الطلبات المعتمدة أو المكتملة
                if (returnHeader.Status == 2 || returnHeader.IsClosed)
                {
                    return Json(new { 
                        success = false, 
                        message = "لا يمكن حذف طلب معتمد أو مكتمل" 
                    });
                }

                returnHeader.IsDeleted = true;
                returnHeader.ModifiedAt = DateTime.Now;
                returnHeader.ModifiedBy = User.Identity?.Name ?? "System";

                await _context.SaveChangesAsync();

                return Json(new { 
                    success = true, 
                    message = "تم حذف طلب الإرجاع بنجاح" 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting return request");
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }

        // POST: StockInReturnRequest/Claim
        [HttpPost]
        public async Task<IActionResult> Claim(int id, int claimType = 1, string claimReason = "")
        {
            try
            {
                var returnHeader = await _context.StockInReturnHeaders
                    .FirstOrDefaultAsync(r => r.StockInReturnHeaderId == id);

                if (returnHeader == null)
                {
                    return Json(new { success = false, message = "الطلب غير موجود" });
                }

                if (!returnHeader.IsClosed)
                {
                    return Json(new { success = false, message = "يجب إغلاق الطلب أولاً" });
                }

                if (returnHeader.Claimed)
                {
                    return Json(new { success = false, message = "تم تسجيل مطالبة مسبقاً" });
                }

                // إنشاء المطالبة
                var claim = await _stockInReturnService.CreateSupplierClaimAsync(
                    id,
                    claimType,
                    returnHeader.NetValue,
                    claimReason,
                    User.Identity?.Name ?? "System"
                );

                return Json(new { 
                    success = true, 
                    message = "تم تسجيل المطالبة بالتعويض بنجاح",
                    claimId = claim.SupplierClaimId,
                    claimNumber = claim.ClaimNumber
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error claiming return request");
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }
    }
}
