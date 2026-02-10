using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Core.Domin;
using Core.ViewModels;
using Core.Services.OrderServices;
using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HubStoreV2.Controllers
{
    public class DirectInvoicesAndStockInsController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<DirectInvoicesAndStockInsController> _logger;
        private readonly IDirectTempDataService _tempDataService;
        private readonly IWebHostEnvironment _environment;

        // Transaction Type ID
        private const int TransactionType_DirectPO_StockIn_Invoice = 13;
        private const int RequestDefId_Direct = 13;
        private const string EntityType_DirectInvoice = "DirectInvoice";

        public DirectInvoicesAndStockInsController(
            ApplicationDbContext context,
            UserManager<AppUser> userManager,
            ILogger<DirectInvoicesAndStockInsController> logger,
            IDirectTempDataService tempDataService,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
            _tempDataService = tempDataService;
            _environment = environment;
        }

        // GET: DirectInvoicesAndStockIns/Index
        public async Task<IActionResult> Index()
        {
            try
            {
                var requests = await GetDirectRequestsInternal();
                return View(requests);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading direct invoices and stock ins");
                TempData["Error"] = "حدث خطأ في تحميل البيانات";
                return View(new List<DirectInvoicesAndStockInVm>());
            }
        }

        // GET: DirectInvoicesAndStockIns/ReadDx
        [HttpGet]
        public async Task<IActionResult> ReadDx()
        {
            try
            {
                var requests = await GetDirectRequestsInternal();
                return Json(requests);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading direct requests");
                return Json(new { error = ex.Message });
            }
        }

        // GET: DirectInvoicesAndStockIns/Save
        [HttpGet]
        public async Task<IActionResult> Save(int id = 0, int fromTemp = 0, int doDelete = 0)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var userId = user?.Id ?? "system";

                var model = new DirectInvoicesAndStockInVm
                {
                    RequestId = id,
                    PurchaseOrderHeaderRequest = new PurchaseOrderHeaderRequestReault
                    {
                        DocDate = DateTime.Today,
                        DeliveryDate = DateTime.Today.AddDays(7)
                    },
                    PurchaseOrderDetailRequests = new List<PurchaseOrderDetailRequestReault>(),
                    StockInRequestVm = new StockInRequestVm
                    {
                        DocDate = DateTime.Today,
                        EntryDate = DateTime.Now
                    },
                    StockInDetailsRequestVm = new List<StockInDetailsRequestVm>(),
                    InvoiceVm = new InvoiceVm
                    {
                        InvoiceDate = DateTime.Today
                    },
                    PoInvoices = new List<SupplierInvoiceDetailDto>()
                };

                // Load from temp if requested
                if (fromTemp == 1)
                {
                    var tempData = await LoadTempData(userId);
                    if (tempData != null && tempData.Any())
                    {
                        model.PurchaseOrderDetailRequests = tempData.Select(t => new PurchaseOrderDetailRequestReault
                        {
                            ItemId = t.ItemId,
                            ItemName = t.ItemName,
                            UnitId = t.PackageId,
                            UnitName = t.PackageName,
                            OrderedQuantity = t.Quantity,
                            Price = t.Price,
                            Discount = t.MainDiscountValue ?? 0,
                            NetValue = t.NetValue ?? 0
                        }).ToList();
                    }
                }

                // Load existing request
                if (id > 0)
                {
                    var existing = await LoadExistingRequest(id);
                    if (existing != null)
                    {
                        model = existing;
                    }
                }

                // Load dropdown data
                await LoadFormData(model);

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading save form");
                TempData["Error"] = "حدث خطأ في تحميل النموذج";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: DirectInvoicesAndStockIns/Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(DirectInvoicesAndStockInVm model)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var userId = user?.Id ?? "system";
                var userName = user?.UserName ?? "System";

                // Check if already approved
                if (model.RequestId > 0)
                {
                    var existingStatus = await CheckRequestStatus(model.RequestId);
                    if (existingStatus == "FinalApproval")
                    {
                        return Json(new { success = false, message = "تم الموافقة من قبل علي هذا الطلب" });
                    }
                }

                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        // 1. Create Purchase Order
                        var poHeader = new DirectPurchaseOrderHeader
                        {
                            DocCode = GeneratePOCode(),
                            DocDate = model.PurchaseOrderHeaderRequest.DocDate,
                            SupplierId = model.PurchaseOrderHeaderRequest.SupplierId,
                            BranchId = model.PurchaseOrderHeaderRequest.BranchId,
                            DeliveryDate = model.PurchaseOrderHeaderRequest.DeliveryDate,
                            PaymentTerms = model.PurchaseOrderHeaderRequest.PaymentTerms,
                            TotalBeforeDiscount = model.PurchaseOrderHeaderRequest.TotalBeforeDiscount,
                            DiscountValue = model.PurchaseOrderHeaderRequest.DiscountValue,
                            VatValue = model.PurchaseOrderHeaderRequest.VatValue,
                            NetTotal = model.PurchaseOrderHeaderRequest.NetTotal,
                            Notes = model.PurchaseOrderHeaderRequest.Notes,
                            Status = 1, // Approved
                            CreatedBy = userName,
                            CreatedDate = DateTime.Now
                        };

                        _context.DirectPurchaseOrderHeaders.Add(poHeader);
                        await _context.SaveChangesAsync();

                        // 2. Create PO Details
                        foreach (var detail in model.PurchaseOrderDetailRequests)
                        {
                            var poDetail = new DirectPurchaseOrderDetail
                            {
                                DirectPurchaseOrderId = poHeader.DirectPurchaseOrderId,
                                ItemId = detail.ItemId,
                                UnitId = detail.UnitId,
                                OrderedQuantity = detail.OrderedQuantity,
                                Price = detail.Price,
                                Discount = detail.Discount,
                                Vat = detail.Vat,
                                NetValue = detail.NetValue,
                                CreatedBy = userName,
                                CreatedDate = DateTime.Now
                            };

                            _context.DirectPurchaseOrderDetails.Add(poDetail);
                        }

                        await _context.SaveChangesAsync();

                        // 3. Create StockIn
                        var stockInHeader = new StockInHeader
                        {
                            DocCode = GenerateStockInCode(),
                            DocDate = model.StockInRequestVm.DocDate,
                            EntryDate = DateTime.Now,
                            BranchId = model.StockInRequestVm.BranchId,
                            SupplierId = model.StockInRequestVm.SupplierId,
                            TransactionTypeId = TransactionType_DirectPO_StockIn_Invoice,
                            Status = 3, // Received
                            TotalPrice = model.StockInRequestVm.TotalPrice,
                            TotalDiscount = model.StockInRequestVm.TotalDiscount,
                            TotalAddedDiscount = model.StockInRequestVm.TotalAddedDiscount,
                            TotalValue = model.StockInRequestVm.TotalValue,
                            VatValue = model.StockInRequestVm.VatValue,
                            NetValue = model.StockInRequestVm.NetValue,
                            Notes = model.StockInRequestVm.Notes,
                            CreatedBy = userName,
                            CreatedAt = DateTime.Now
                        };

                        _context.StockInHeaders.Add(stockInHeader);
                        await _context.SaveChangesAsync();

                        // 4. Create StockIn Details
                        int serial = 1;
                        foreach (var detail in model.StockInDetailsRequestVm)
                        {
                            var stockInDetail = new StockInDetail
                            {
                                StockInId = stockInHeader.StockInId,
                                Serial = serial++,
                                ItemId = detail.ItemId,
                                ItemPackageId = detail.ItemPackageId,
                                QuantityReceived = detail.QuantityReceived ?? 0,
                                BonusReceived = detail.BonusReceived ?? 0,
                                Price = detail.Price,
                                ConsumerPrice = detail.ConsumerPrice,
                                DiscountPercent = detail.DiscountPercent,
                                DiscountValue = detail.DiscountValue,
                                AddedDiscountPercent = detail.AddedDiscountPercent,
                                AddedDiscountValue = detail.AddedDiscountValue,
                                TotalValue = detail.TotalValue,
                                VatValue = detail.VatValue,
                                NetValue = detail.NetValue,
                                TotalPrice = detail.TotalPrice,
                                BatchNumber = detail.BatchNumber,
                                ExpireDate = detail.ExpireDate,
                                CreatedBy = userName,
                                CreatedAt = DateTime.Now
                            };

                            _context.StockInDetails.Add(stockInDetail);
                        }

                        await _context.SaveChangesAsync();

                        // 5. Create Supplier Invoice
                        var invoice = new SupplierInvoiceHeader
                        {
                            InvoiceNo = model.InvoiceVm.InvoiceNo,
                            InvoiceDate = model.InvoiceVm.InvoiceDate,
                            SupplierId = model.InvoiceVm.SupplierId,
                            TotalAmount = model.InvoiceVm.TotalAmount,
                            DiscountAmount = model.InvoiceVm.DiscountAmount,
                            VatAmount = model.InvoiceVm.VatAmount,
                            NetAmount = model.InvoiceVm.NetAmount,
                            Notes = model.InvoiceVm.Notes,
                            CreatedBy = userName,
                            CreatedDate = DateTime.Now
                        };

                        _context.SupplierInvoiceHeaders.Add(invoice);
                        await _context.SaveChangesAsync();

                        // 6. Create Invoice Details
                        foreach (var detail in model.PoInvoices)
                        {
                            var invoiceDetail = new SupplierInvoiceDetail
                            {
                                InvoiceId = invoice.InvoiceId,
                                ItemId = detail.ItemId,
                                Quantity = detail.Quantity,
                                Price = detail.Price,
                                TotalValue = detail.TotalValue,
                                DiscountValue = detail.DiscountValue,
                                VatAmount = detail.VatValue,
                                CreatedBy = userName,
                                CreatedDate = DateTime.Now
                            };

                            _context.SupplierInvoiceDetails.Add(invoiceDetail);
                        }

                        await _context.SaveChangesAsync();

                        // Clear temp data
                        await ClearTempDataInternal(userId);

                        // Log audit trail
                        await LogAuditTrail(
                            actionType: model.RequestId > 0 ? "UPDATE" : "CREATE",
                            documentId: poHeader.DirectPurchaseOrderId,
                            userId: userId,
                            notes: $"Direct Invoice and StockIn - PO: {poHeader.DocCode}, StockIn: {stockInHeader.DocCode}, Invoice: {invoice.InvoiceNo}"
                        );

                        await transaction.CommitAsync();

                        return Json(new
                        {
                            success = true,
                            message = "تم الحفظ بنجاح",
                            purchaseOrderId = poHeader.DirectPurchaseOrderId,
                            stockInId = stockInHeader.StockInId,
                            invoiceId = invoice.InvoiceId
                        });
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        _logger.LogError(ex, "Error saving direct invoice and stock in");
                        return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in save method");
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }

        // POST: DirectInvoicesAndStockIns/SendTemp
        [HttpPost]
        public async Task<IActionResult> SendTemp([FromBody] DirectTempDataVm data)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var userId = user?.Id ?? "system";
                var userName = user?.UserName ?? "System";

                var tempOrder = await _tempDataService.SaveTempData(data, userId, userName);

                // Log audit trail
                await LogAuditTrail(
                    actionType: "SAVE_TEMP",
                    documentId: data.TempOrder,
                    userId: userId,
                    notes: $"Saved temp data for item: {data.ItemName}"
                );

                return Json(new { success = true, message = "تم الحفظ المؤقت بنجاح", tempOrder });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving temp data");
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }

        // POST: DirectInvoicesAndStockIns/RemoveTemp
        [HttpPost]
        public async Task<IActionResult> RemoveTemp(int tempOrder)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var userId = user?.Id ?? "system";

                var result = await _tempDataService.DeleteTempData(tempOrder, userId);

                if (result)
                {
                    return Json(new { success = true, message = "تم الحذف بنجاح" });
                }

                return Json(new { success = false, message = "لم يتم العثور على البيانات" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing temp data");
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }

        // POST: DirectInvoicesAndStockIns/ClearTempData
        [HttpPost]
        public async Task<IActionResult> ClearTempData()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var userId = user?.Id ?? "system";

                var count = await _tempDataService.GetTempDataCount(userId);
                await _tempDataService.ClearTempData(userId);

                // Log audit trail
                await LogAuditTrail(
                    actionType: "CLEAR_TEMP",
                    documentId: 0,
                    userId: userId,
                    notes: $"Cleared {count} temp data records"
                );

                return Json(new { success = true, message = "تم مسح البيانات المؤقتة بنجاح" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing temp data");
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }

        // GET: DirectInvoicesAndStockIns/CheckIfTempExist
        [HttpGet]
        public async Task<IActionResult> CheckIfTempExist()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var userId = user?.Id ?? "system";

                var exists = await _tempDataService.CheckTempDataExists(userId);
                var count = await _tempDataService.GetTempDataCount(userId);

                return Json(new { exists, count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking temp data");
                return Json(new { exists = false, count = 0 });
            }
        }

        // GET: DirectInvoicesAndStockIns/ReadFilterDx
        [HttpGet]
        public async Task<IActionResult> ReadFilterDx(int supplierId, DateTime? docDate)
        {
            try
            {
                var items = await _context.Items
                    .Where(i => !i.IsDeleted)
                    .Select(i => new DirectPoItemsVm
                    {
                        ItemId = i.ItemId,
                        ItemName = i.NameArab,
                        SupplierId = supplierId,
                        CustomerPrice = 0,
                        IsBatched = false, // Set default or get from item properties
                        IsExpired = false, // Set default or get from item properties
                        NoVAT = i.NoVat
                    })
                    .ToListAsync();

                return Json(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading filtered items");
                return Json(new { error = ex.Message });
            }
        }

        // GET: DirectInvoicesAndStockIns/GetSupplierName
        [HttpGet]
        public async Task<IActionResult> GetSupplierName(string term = "")
        {
            try
            {
                var suppliers = await _context.Suppliers
                    .Where(s => (string.IsNullOrEmpty(term) || s.Name.Contains(term)) && s.IsActive)
                    .Select(s => new
                    {
                        supplierId = s.SupplierId,
                        label = s.Name,
                        value = s.Name,
                        name = s.Name,
                        code = s.Code
                    })
                    .Take(50)
                    .ToListAsync();

                return Json(suppliers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting supplier names");
                return Json(new { error = ex.Message });
            }
        }

        // GET: DirectInvoicesAndStockIns/GetSupplierId
        [HttpGet]
        public async Task<IActionResult> GetSupplierId(int id)
        {
            try
            {
                var supplier = await _context.Suppliers
                    .Where(s => s.SupplierId == id)
                    .Select(s => new
                    {
                        SupplierId = s.SupplierId,
                        SupplierName = s.Name,
                        Code = s.Code,
                        ContactInfo = s.ContactInfo
                    })
                    .FirstOrDefaultAsync();

                return Json(supplier);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        // GET: DirectInvoicesAndStockIns/GetSupplierTarget
        [HttpGet]
        public async Task<IActionResult> GetSupplierTarget(int supplierId)
        {
            try
            {
                // Get supplier target and current purchases
                var supplier = await _context.Suppliers.FindAsync(supplierId);
                if (supplier == null)
                {
                    return Json(new { target = 0, purchases = 0, remaining = 0 });
                }

                // Calculate current year purchases
                var currentYear = DateTime.Now.Year;
                var purchases = await _context.DirectPurchaseOrderHeaders
                    .Where(p => p.SupplierId == supplierId && p.DocDate.Year == currentYear)
                    .SumAsync(p => p.NetTotal);

                var target = 0m; // You can add a Target field to Supplier entity
                var remaining = target - purchases;

                return Json(new { target, purchases, remaining });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting supplier target");
                return Json(new { target = 0, purchases = 0, remaining = 0 });
            }
        }

        // POST: DirectInvoicesAndStockIns/UploadPhotos
        [HttpPost]
        public async Task<IActionResult> UploadPhotos(IFormFileCollection files, int docHeaderId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var userName = user?.UserName ?? "System";

                if (files == null || files.Count == 0)
                {
                    return Json(new { success = false, message = "لم يتم اختيار ملفات" });
                }

                var uploadedFiles = new List<object>();
                var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "invoices");

                // Ensure directory exists
                if (!Directory.Exists(uploadsPath))
                    Directory.CreateDirectory(uploadsPath);

                foreach (var file in files)
                {
                    if (file.Length > 0)
                    {
                        // Validate file type
                        var extension = Path.GetExtension(file.FileName).ToLower();
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                        
                        if (!allowedExtensions.Contains(extension))
                        {
                            continue;
                        }

                        // Generate unique filename
                        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
                        var filePath = Path.Combine(uploadsPath, uniqueFileName);

                        // Save file
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        // Save to database
                        var attachment = new Attachment
                        {
                            FileName = file.FileName,
                            FilePath = Path.Combine("uploads", "invoices", uniqueFileName),
                            ContentType = file.ContentType,
                            FileSize = file.Length,
                            EntityType = EntityType_DirectInvoice,
                            EntityId = docHeaderId,
                            UploadedBy = userName,
                            UploadedDate = DateTime.Now,
                            Description = "فاتورة مورد"
                        };

                        _context.Attachments.Add(attachment);
                        await _context.SaveChangesAsync();

                        uploadedFiles.Add(new
                        {
                            attachmentId = attachment.Id,
                            fileName = file.FileName,
                            fileUrl = $"/uploads/invoices/{uniqueFileName}"
                        });
                    }
                }

                return Json(new { success = true, message = "تم رفع الملفات بنجاح", files = uploadedFiles });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading photos");
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }

        // GET: DirectInvoicesAndStockIns/GetPhotos
        [HttpGet]
        public async Task<IActionResult> GetPhotos(int docHeaderId)
        {
            try
            {
                var photos = await _context.Attachments
                    .Where(a => a.EntityType == EntityType_DirectInvoice && a.EntityId == docHeaderId)
                    .Select(a => new
                    {
                        attachmentId = a.Id,
                        fileName = a.FileName,
                        fileUrl = "/" + a.FilePath.Replace("\\", "/"),
                        uploadedDate = a.UploadedDate,
                        uploadedBy = a.UploadedBy
                    })
                    .ToListAsync();

                return Json(photos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting photos");
                return Json(new { error = ex.Message });
            }
        }

        // POST: DirectInvoicesAndStockIns/DeletePhoto
        [HttpPost]
        public async Task<IActionResult> DeletePhoto(int attachmentId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var userId = user?.Id ?? "system";

                var attachment = await _context.Attachments.FindAsync(attachmentId);
                if (attachment == null)
                {
                    return Json(new { success = false, message = "الملف غير موجود" });
                }

                var fileName = attachment.FileName;

                // Delete physical file
                var fullPath = Path.Combine(_environment.WebRootPath, attachment.FilePath);
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }

                // Delete from database
                _context.Attachments.Remove(attachment);
                await _context.SaveChangesAsync();

                // Log audit trail
                await LogAuditTrail(
                    actionType: "DELETE_PHOTO",
                    documentId: attachment.EntityId,
                    userId: userId,
                    notes: $"Deleted photo: {fileName}"
                );

                return Json(new { success = true, message = "تم حذف الملف بنجاح" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting photo");
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }

        // GET: DirectInvoicesAndStockIns/DownloadFile
        [HttpGet]
        public async Task<IActionResult> DownloadFile(int attachmentId)
        {
            try
            {
                var attachment = await _context.Attachments.FindAsync(attachmentId);
                if (attachment == null)
                {
                    return NotFound();
                }

                var fullPath = Path.Combine(_environment.WebRootPath, attachment.FilePath);
                if (!System.IO.File.Exists(fullPath))
                {
                    return NotFound();
                }

                var memory = new MemoryStream();
                using (var stream = new FileStream(fullPath, FileMode.Open))
                {
                    await stream.CopyToAsync(memory);
                }
                memory.Position = 0;

                return File(memory, attachment.ContentType, attachment.FileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading file");
                return NotFound();
            }
        }

        // GET: DirectInvoicesAndStockIns/GetDocHeaderId
        [HttpGet]
        public async Task<IActionResult> GetDocHeaderId(int requestId)
        {
            try
            {
                // Return the request ID as doc header ID
                // You can modify this logic based on your requirements
                return Json(new { docHeaderId = requestId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting doc header id");
                return Json(new { docHeaderId = 0 });
            }
        }

        // GET: DirectInvoicesAndStockIns/FillnewPo
        [HttpGet]
        public async Task<IActionResult> FillnewPo(int supplierId)
        {
            try
            {
                // Get supplier info
                var supplier = await _context.Suppliers.FindAsync(supplierId);
                if (supplier == null)
                {
                    return Json(new { success = false, message = "المورد غير موجود" });
                }

                // Get supplier items with prices
                var items = await _context.Items
                    .Where(i => !i.IsDeleted)
                    .Select(i => new DirectPoItemsVm
                    {
                        ItemId = i.ItemId,
                        ItemName = i.NameArab,
                        SupplierId = supplierId,
                        SupplierName = supplier.Name,
                        CustomerPrice = 0,
                        IsBatched = false,
                        IsExpired = false,
                        NoVAT = i.NoVat
                    })
                    .ToListAsync();

                return Json(new { success = true, items });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error filling new PO");
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }

        // GET: DirectInvoicesAndStockIns/GetBranches
        [HttpGet]
        public async Task<IActionResult> GetBranches()
        {
            try
            {
                var branches = await _context.Branches
                    .Where(b => b.IsActive)
                    .Select(b => new
                    {
                        branchId = b.BranchId,
                        name_Arab = b.Name_Arab,
                        name = b.Name
                    })
                    .ToListAsync();

                return Json(branches);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting branches");
                return Json(new { error = ex.Message });
            }
        }

        #region Helper Methods

        private async Task<List<DirectInvoicesAndStockInVm>> GetDirectRequestsInternal()
        {
            return await _context.DirectPurchaseOrderHeaders
                .Include(p => p.Supplier)
                .Include(p => p.Branch)
                .Select(p => new DirectInvoicesAndStockInVm
                {
                    RequestId = p.DirectPurchaseOrderId,
                    Status = p.Status,
                    StatusName = p.Status == 2 ? "معتمد" : p.Status == 3 ? "مرفوض" : p.Status == 1 ? "قيد المراجعة" : "مسودة",
                    PurchaseOrderHeaderRequest = new PurchaseOrderHeaderRequestReault
                    {
                        PurchaseOrderId = p.DirectPurchaseOrderId,
                        PurchaseOrderCode = p.DocCode,
                        DocDate = p.DocDate,
                        SupplierId = p.SupplierId,
                        SupplierName = p.Supplier.Name,
                        BranchId = p.BranchId,
                        BranchName = p.Branch.Name_Arab,
                        NetTotal = p.NetTotal
                    }
                })
                .OrderByDescending(p => p.PurchaseOrderHeaderRequest.DocDate)
                .ToListAsync();
        }

        private async Task<DirectInvoicesAndStockInVm> LoadExistingRequest(int id)
        {
            var poHeader = await _context.DirectPurchaseOrderHeaders
                .Include(p => p.Supplier)
                .Include(p => p.Branch)
                .Include(p => p.DirectPurchaseOrderDetails)
                .ThenInclude(d => d.Item)
                .FirstOrDefaultAsync(p => p.DirectPurchaseOrderId == id);

            if (poHeader == null) return null;

            return new DirectInvoicesAndStockInVm
            {
                RequestId = id,
                PurchaseOrderHeaderRequest = new PurchaseOrderHeaderRequestReault
                {
                    PurchaseOrderId = poHeader.DirectPurchaseOrderId,
                    PurchaseOrderCode = poHeader.DocCode,
                    DocDate = poHeader.DocDate,
                    SupplierId = poHeader.SupplierId,
                    SupplierName = poHeader.Supplier.Name,
                    BranchId = poHeader.BranchId,
                    BranchName = poHeader.Branch.Name_Arab,
                    DeliveryDate = poHeader.DeliveryDate,
                    PaymentTerms = poHeader.PaymentTerms,
                    TotalBeforeDiscount = poHeader.TotalBeforeDiscount,
                    DiscountValue = poHeader.DiscountValue,
                    VatValue = poHeader.VatValue,
                    NetTotal = poHeader.NetTotal,
                    Notes = poHeader.Notes
                },
                PurchaseOrderDetailRequests = poHeader.DirectPurchaseOrderDetails.Select(d => new PurchaseOrderDetailRequestReault
                {
                    PurchaseOrderDetailId = d.DirectPurchaseOrderDetailId,
                    ItemId = d.ItemId,
                    ItemName = d.Item.NameArab,
                    UnitId = d.UnitId,
                    OrderedQuantity = d.OrderedQuantity,
                    Price = d.Price,
                    Discount = d.Discount,
                    Vat = d.Vat,
                    NetValue = d.NetValue
                }).ToList()
            };
        }

        private async Task<List<DirectTempDataVm>> LoadTempData(string userId)
        {
            var tempData = await _tempDataService.GetTempData(userId);
            return tempData.Select(t => new DirectTempDataVm
            {
                Serial = t.Serial,
                ItemId = t.ItemId,
                ItemName = t.ItemName,
                Quantity = t.Quantity,
                PackageId = t.PackageId,
                PackageName = t.PackageName,
                Price = t.Price,
                TotalValue = t.TotalValue,
                TotalPrice = t.TotalPrice,
                MainDiscountPercent = t.MainDiscountPercent,
                MainDiscountValue = t.MainDiscountValue,
                AddedDiscountPercent = t.AddedDiscountPercent,
                AddedDiscountValue = t.AddedDiscountValue,
                BonusQuantity = t.BonusQuantity,
                InQuantity = t.InQuantity,
                InQuantityBonus = t.InQuantityBonus,
                VatValue = t.VatValue,
                NetValue = t.NetValue,
                ValueAfterTaxes = t.ValueAfterTaxes,
                ValueAfterDeduction = t.ValueAfterDeduction,
                ExpireDate = t.ExpireDate,
                BatchNumber = t.BatchNumber,
                RemarksArab = t.RemarksArab,
                RemarksEng = t.RemarksEng,
                Notes = t.Notes,
                TempOrder = t.TempOrder
            }).ToList();
        }

        private async Task ClearTempDataInternal(string userId)
        {
            await _tempDataService.ClearTempData(userId);
        }

        private async Task<string> CheckRequestStatus(int requestId)
        {
            try
            {
                var poHeader = await _context.DirectPurchaseOrderHeaders
                    .Where(p => p.DirectPurchaseOrderId == requestId)
                    .Select(p => p.Status)
                    .FirstOrDefaultAsync();

                // Status mapping:
                // 0 = Draft
                // 1 = Under Review
                // 2 = Final Approval
                // 3 = Rejected

                return poHeader switch
                {
                    2 => "FinalApproval",
                    3 => "Rejected",
                    1 => "UnderReview",
                    _ => "Draft"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking request status");
                return "Draft";
            }
        }

        private async Task LoadFormData(DirectInvoicesAndStockInVm model)
        {
            // Load suppliers, branches, items, etc.
            // This will be populated in the view
        }

        private string GeneratePOCode()
        {
            var date = DateTime.Now.ToString("yyyyMMdd");
            var count = _context.DirectPurchaseOrderHeaders.Count(p => p.CreatedDate.Date == DateTime.Today) + 1;
            return $"DPO-{date}-{count:D4}";
        }

        private string GenerateStockInCode()
        {
            var date = DateTime.Now.ToString("yyyyMMdd");
            var count = _context.StockInHeaders.Count(s => s.CreatedAt.Date == DateTime.Today) + 1;
            return $"DSI-{date}-{count:D4}";
        }

        private async Task LogAuditTrail(string actionType, int documentId, string userId, string oldValues = null, string newValues = null, string notes = null)
        {
            try
            {
                var auditLog = new AuditTrail
                {
                    UserId = userId,
                    ActionType = actionType,
                    DocumentTypeId = RequestDefId_Direct,
                    DocumentId = documentId,
                    ActionDate = DateTime.Now,
                    OldValues = oldValues,
                    NewValues = newValues,
                    Notes = notes,
                    ClientIp = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    ClientDevice = HttpContext.Request.Headers["User-Agent"].ToString()
                };

                _context.AuditTrails.Add(auditLog);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging audit trail");
            }
        }

        #endregion
    }
}
