using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Domin;
using Core.Services;
using Core.Services.OrderServices;
using Core.ViewModels;
using Core.ViewModels.StockInViewModels;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HubStoreV2.Controllers
{
    /// <summary>
    /// متحكم طلبات اذون الاستلام
    /// اذون الاستلام (StockInRequest / Goods Receipt Note - GRN) 
    /// هو مستند أساسي في نظام HubStore ERP يُستخدم لتسجيل واستلام البضائع من الموردين أو من مخازن أخرى
    /// </summary>
    public class StockInRequestController : Controller
    {
        private readonly IStockInHeaderService _stockInHeaderService;
        private readonly IStockInDetailService _stockInDetailService;
        private readonly ISupplierService _supplierService;
        private readonly IBranchService _branchService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StockInRequestController> _logger;

        public StockInRequestController(
            IStockInHeaderService stockInHeaderService,
            IStockInDetailService stockInDetailService,
            ISupplierService supplierService,
            IBranchService branchService,
            ApplicationDbContext context,
            ILogger<StockInRequestController> logger)
        {
            _stockInHeaderService = stockInHeaderService;
            _stockInDetailService = stockInDetailService;
            _supplierService = supplierService;
            _branchService = branchService;
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// عرض صفحة قائمة طلبات الاستلام
        /// </summary>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// قراءة البيانات لتريدجريد DevExtreme
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ReadDx(DataSourceLoadOptions loadOptions)
        {
            try
            {
                var userId = HttpContext.Session.GetString("UserId") ?? User.FindFirst("sub")?.Value;
                
                var data = _stockInHeaderService.GetStockIneHeaderInDetail()
                    .OrderByDescending(x => x.RequestId)
                    .Select(h => new StockInHeaderVm
                    {
                        RequestId = h.RequestId,
                        BaseId = h.BaseId,
                        ReceiptId = h.ReceiptId,
                        DocCode = h.DocCode,
                        SupplierId = h.SupplierId ?? 0,
                        SupplierName = h.SupplierName,
                        BranchId = h.BranchId,
                        BranchName = h.BranchName,
                        EntryDate = h.EntryDate,
                        DocDate = h.DocDate,
                        TotalValue = h.TotalValue,
                        TotalDiscount = h.TotalDiscount,
                        VatValue = h.VatValue,
                        NetValue = h.NetValue,
                        Status = h.Status,
                        StatusName = h.Status == 0 ? "مسودة" : h.Status == 1 ? "معتمد" : h.Status == 2 ? "قيد الاعتماد" : "مستلم",
                        Remarks = h.Notes
                    });

                var result = await DataSourceLoader.LoadAsync(data, loadOptions);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading Stock In requests");
                return Json(new { error = ex.Message });
            }
        }

        /// <summary>
        /// قراءة تفاصيل إذن استلام معين
        /// </summary>
        [HttpGet]
        public IActionResult ReadDetails(int stockInId)
        {
            try
            {
                var details = _stockInDetailService.GetDirectStockInRequestDetails(stockInId).ToList();
                return Json(details);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading details for Stock In: {StockInId}", stockInId);
                return Json(new { error = ex.Message });
            }
        }

        /// <summary>
        /// عرض صفحة إنشاء أو تعديل اذن استلام
        /// </summary>
        [HttpGet]
        public IActionResult Save(int RequestId = 0, int PoId = 0, bool IsPoOrder = false, bool IsTransferApprove = false)
        {
            try
            {
                var model = new StockInRequestVm
                {
                    RequestId = RequestId,
                    IsPoOrder = IsPoOrder,
                    IsTransferApprove = IsTransferApprove,
                    DirectSaveFlag = !IsPoOrder && !IsTransferApprove,
                    DocDate = DateTime.Now,
                    EntryDate = DateTime.Now,
                    TransactionTypeId = 1, // قيمة افتراضية
                    BranchId = 1 // قيمة افتراضية
                };

                // تحميل القوائم من قاعدة البيانات مباشرة
                model.TransactionTypeList = _context.TransactionTypes
                    .Where(x => x.IsActive) // فقط الأنواع النشطة
                    .ToList();

                // إذا لم توجد أنواع معاملات، أضف بيانات افتراضية
                if (!model.TransactionTypeList.Any())
                {
                    model.TransactionTypeList = new List<TransactionType>
                    {
                        new TransactionType { BaseId = 1, Name = "شراء", IsActive = true },
                        new TransactionType { BaseId = 2, Name = "تحويل", IsActive = true },
                        new TransactionType { BaseId = 3, Name = "استلام مباشر", IsActive = true }
                    };
                }

                model.BranchList = _context.Branches
                    .Where(x => x.IsActive) // فقط الفروع النشطة
                    .ToList();

                // إذا لم توجد فروع، أضف بيانات افتراضية
                if (!model.BranchList.Any())
                {
                    model.BranchList = new List<Branch>
                    {
                        new Branch { BranchId = 1, Name_Arab = "المخزن الرئيسي", IsActive = true }
                    };
                }

                model.BranchStockList = _context.BranchStocks.ToList();

                // إذا كان تعديل
                if (RequestId > 0)
                {
                    if (IsPoOrder)
                    {
                        model = _stockInHeaderService.GetRequestHeader(RequestId);
                        if (model != null)
                        {
                            model.StockInDetailsRequestDto = _stockInDetailService
                                .GetDirectStockInRequestDetails(RequestId)
                                .ToList();
                        }
                    }
                    else if (IsTransferApprove)
                    {
                        model = _stockInHeaderService.GetRequestHeader(RequestId);
                        if (model != null)
                        {
                            model.StockInDetailsRequestDto = _stockInDetailService
                                .GetDirectStockInRequestDetails(RequestId)
                                .ToList();
                        }
                    }
                    else
                    {
                        model = _stockInHeaderService.GetDirectRequestHeader(RequestId);
                        if (model != null)
                        {
                            model.StockInDetailsRequestDto = _stockInDetailService
                                .GetDirectStockInRequestDetails(RequestId)
                                .ToList();
                        }
                    }
                }

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Save page");
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// جلب تفاصيل طلب الشراء لتحميلها في إذن الاستلام
        /// </summary>
        [HttpGet]
        public IActionResult ReadPo(DataSourceLoadOptions loadOptions, int supplierId)
        {
            try
            {
                // Status = 1 -- الطلب مفتوح
                var data = _context.PurchaseOrderHeaders
                    .Where(x => x.SupplierId == supplierId && x.Status == PurchaseOrderStatus.Submitted)
                    .Select(x => new PurchaseOrderHeaderVm
                    {
                        PurchaseOrderId = x.PurchaseOrderId,
                        SupplierName = x.Supplier != null ? x.Supplier.Name : "",
                        BranchName = x.Branch != null ? x.Branch.Name_Arab : "",
                        TotalValue = x.NetTotal,
                        DocDate = x.DocDate
                    })
                    .ToList();

                var result = DataSourceLoader.Load(data, loadOptions);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading PO for supplier: {SupplierId}", supplierId);
                return Json(new { error = ex.Message });
            }
        }

        /// <summary>
        /// جلب تفاصيل العناصر من أمر الشراء
        /// </summary>
        [HttpGet]
        public IActionResult ReadPoDetail(DataSourceLoadOptions loadOptions, int purchaseOrderId, int RequestId = 0)
        {
            try
            {
                var userId = HttpContext.Session.GetString("UserId") ?? User.FindFirst("sub")?.Value;

                List<PoDetailForStockIn> data;
                if (RequestId == 0)
                {
                    // إنشاء جديد
                    data = _stockInDetailService.GetPoDetailForStockIns(purchaseOrderId, userId);
                }
                else
                {
                    // تعديل موجود
                    data = _stockInDetailService.GetPoDetailForEditStockIn(purchaseOrderId, RequestId, userId);
                }

                var result = DataSourceLoader.Load(data, loadOptions);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading PO details: {PurchaseOrderId}", purchaseOrderId);
                return Json(new { error = ex.Message });
            }
        }

        /// <summary>
        /// البحث عن المورد بالاسم
        /// </summary>
        [HttpGet]
        public JsonResult GetSupplierName(string term = "")
        {
            try
            {
                var supplierList = _context.Suppliers
                    .Where(x => x.Name.Contains(term))
                    .Select(x => new
                    {
                        value = x.Name,
                        label = x.Name,
                        SupplierName = x.Name,
                        SupplierId = x.SupplierId
                    })
                    .Take(20)
                    .ToList();

                return Json(supplierList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching suppliers");
                return Json(new List<object>());
            }
        }

        /// <summary>
        /// البحث عن معرف المورد
        /// </summary>
        [HttpGet]
        public JsonResult GetSupplierId(int supplierId)
        {
            try
            {
                var supplier = _context.Suppliers.FirstOrDefault(x => x.SupplierId == supplierId);
                return Json(new { SupplierId = supplier?.SupplierId, SupplierName = supplier?.Name });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting supplier id");
                return Json(new { error = ex.Message });
            }
        }

        /// <summary>
        /// حفظ اذن الاستلام (إضافة أو تعديل)
        /// </summary>
        [HttpPost]
        public IActionResult Save([FromBody] StockInRequestVm stockInVm)
        {
            if (stockInVm == null)
                return Json(new { success = false, message = "بيانات غير صالحة" });

            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    // التحقق من صحة البيانات
                    if (stockInVm.BranchId <= 0)
                        return Json(new { success = false, message = "برجاء اختيار المخزن" });

                    if (stockInVm.TransactionTypeId == 1 && stockInVm.SupplierId <= 0)
                        return Json(new { success = false, message = "برجاء اختيار المورد" });

                    if (stockInVm.StockInDetailsRequestVm == null || stockInVm.StockInDetailsRequestVm.Count == 0)
                        return Json(new { success = false, message = "برجاء إضافة تفاصيل الاستلام" });

                    // التحقق من الكميات
                    foreach (var item in stockInVm.StockInDetailsRequestVm)
                    {
                        if (item.QuantityReceived <= 0 && item.BonusReceived <= 0)
                            return Json(new { success = false, message = "برجاء مراجعة الكميات", maintain = true });
                    }

                    // إنشاء أو تحديث الرأس
                    StockInHeader header;
                    bool isUpdate = stockInVm.RequestId > 0;

                    if (isUpdate)
                    {
                        header = _stockInHeaderService.GetById(stockInVm.RequestId);
                        if (header == null)
                            return Json(new { success = false, message = "الطلب غير موجود" });
                    }
                    else
                    {
                        header = new StockInHeader();
                        header.CreatedBy = HttpContext.Session.GetString("UserName") ?? User.Identity?.Name ?? "System";
                        header.CreatedAt = DateTime.UtcNow;
                        header.DocCode = "SI-" + DateTime.Now.Ticks.ToString().Substring(10);
                    }

                    // تحديث البيانات
                    header.SupplierId = stockInVm.SupplierId;
                    header.BranchId = stockInVm.BranchId;
                    header.BranchStockId = stockInVm.BranchStockId;
                    header.DocDate = stockInVm.DocDate;
                    header.EntryDate = DateTime.Now;
                    header.PurchaseOrderId = stockInVm.TransactionTypeId == 1 ? stockInVm.PurchaseOrderId : null;
                    header.TransactionTypeId = stockInVm.TransactionTypeId;
                    header.TransferOrderId = stockInVm.TransactionTypeId == 6 ? stockInVm.TransferOrderId : null;
                    header.StockOutHeaderId = stockInVm.TransactionTypeId == 6 ? stockInVm.StockOutHeaderId : null;
                    header.TotalPrice = stockInVm.TotalPrice;
                    header.TotalDiscount = stockInVm.TotalDiscount;
                    header.TotalAddedDiscount = stockInVm.TotalAddedDiscount;
                    header.TotalValue = stockInVm.TotalValue;
                    header.VatValue = stockInVm.VatValue;
                    header.NetValue = stockInVm.NetValue;
                    header.Notes = stockInVm.Notes;
                    header.ActionType = isUpdate ? "U" : "I";
                    header.ActionDate = DateTime.UtcNow;
                    header.DirectSaveFlag = stockInVm.DirectSaveFlag;
                    header.IsPoOrder = stockInVm.IsPoOrder;
                    header.IsTransferApprove = stockInVm.IsTransferApprove;

                    if (isUpdate)
                    {
                        header.ModifiedBy = HttpContext.Session.GetString("UserName") ?? User.Identity?.Name ?? "System";
                        header.ModifiedAt = DateTime.UtcNow;
                        _stockInHeaderService.Update(header);

                        // حذف التفاصيل القديمة
                        var oldDetails = _stockInDetailService.GetByStockInId(header.StockInId).ToList();
                        foreach (var detail in oldDetails)
                        {
                            _stockInDetailService.Delete(detail);
                        }
                    }
                    else
                    {
                        _stockInHeaderService.Add(header);
                    }

                    // إضافة التفاصيل الجديدة
                    foreach (var dVm in stockInVm.StockInDetailsRequestVm)
                    {
                        var detail = new StockInDetail
                            {
                                StockInId = header.StockInId,
                                Serial = dVm.Serial,
                                ItemId = dVm.ItemId,
                                ItemPackageId = dVm.ItemPackageId,
                                QuantityReceived = dVm.QuantityReceived.HasValue ? (decimal)dVm.QuantityReceived.Value : 0M,
                                PurchaseOrderQuantity = (decimal)dVm.PurchaseOrderQuantity,
                                BonusReceived = dVm.BonusReceived.HasValue ? (decimal)dVm.BonusReceived.Value : 0M,
                                BatchNumber = dVm.BatchNumber,
                                ExpireDate = dVm.ExpireDate,
                                BonusExpireDate = dVm.BonusExpireDate,
                                BonusComment = dVm.BonusComment,
                                Price = dVm.Price,
                                ConsumerPrice = dVm.ConsumerPrice,
                                DiscountPercent = dVm.DiscountPercent,
                                DiscountValue = dVm.DiscountValue,
                                AddedDiscountPercent = dVm.AddedDiscountPercent,
                                AddedDiscountValue = dVm.AddedDiscountValue,
                                TotalValue = dVm.TotalValue,
                                VatValue = dVm.VatValue,
                                NetValue = dVm.NetValue,
                                TotalPrice = dVm.TotalPrice,
                                RemarksArab = dVm.RemarksArab,
                                Notes = dVm.Notes,
                                CreatedBy = HttpContext.Session.GetString("UserName") ?? User.Identity?.Name ?? "System",
                            CreatedAt = DateTime.UtcNow
                        };
                        _stockInDetailService.Add(detail);
                    }

                    transaction.Commit();
                    return Json(new { success = true, requestId = header.StockInId, message = "تم الحفظ بنجاح" });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError(ex, "Error saving Stock In Request");
                    return Json(new { success = false, message = "خطأ أثناء الحفظ: " + ex.Message });
                }
            }
        }

        /// <summary>
        /// حذف اذن استلام
        /// </summary>
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    // حذف التفاصيل أولاً
                    var details = _stockInDetailService.GetByStockInId(id).ToList();
                    foreach (var detail in details)
                    {
                        _stockInDetailService.Delete(detail);
                    }

                    // ثم حذف الرأس
                    var header = _stockInHeaderService.GetById(id);
                    if (header != null)
                    {
                        _stockInHeaderService.Delete(header);
                    }

                    transaction.Commit();
                    return Json(new { success = true, message = "تم الحذف بنجاح" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Stock In: {Id}", id);
                return Json(new { success = false, message = "فشل الحذف - قد تكون هناك بيانات متعلقة" });
            }
        }

        /// <summary>
        /// طباعة اذن الاستلام
        /// </summary>
        [HttpGet]
        public IActionResult Print(int id)
        {
            try
            {
                var header = _stockInHeaderService.GetRequestHeader(id);
                if (header == null)
                    return NotFound();

                header.StockInDetailsRequestDto = _stockInDetailService
                    .GetDirectStockInRequestDetails(id)
                    .ToList();

                return View(header);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error printing Stock In: {Id}", id);
                return BadRequest(ex.Message);
            }
        }
    }
}
