using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Domin;
using Core.Services.OrderServices;
using Core.ViewModels.StockOutRequestViewModels;
using Core.ViewModels.CommonViewModels;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HubStoreV2.Controllers
{
    //[Authorize]
    public class StockOutRequestController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<StockOutRequestController> _logger;
        private readonly IStockOutService _stockOutService;

        public StockOutRequestController(
            ApplicationDbContext context,
            UserManager<AppUser> userManager,
            ILogger<StockOutRequestController> logger,
            IStockOutService stockOutService)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
            _stockOutService = stockOutService;
        }

        #region Main Actions

        /// <summary>
        /// عرض قائمة إذون الصرف
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var stockOutList = await _stockOutService.GetStockOutList();
                return View(stockOutList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading stock out index");
                return View("Error");
            }
        }

        /// <summary>
        /// عرض نموذج الحفظ
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Save(int id = 0)
        {
            try
            {
                StockOutHeaderVm model;

                if (id > 0)
                {
                    // تحرير إذن صرف موجود
                    model = await _stockOutService.GetStockOutRequestDetails(id);
                    if (model == null)
                    {
                        TempData["ErrorMessage"] = "إذن الصرف غير موجود";
                        return RedirectToAction("Index");
                    }
                }
                else
                {
                    // إنشاء إذن صرف جديد
                    model = new StockOutHeaderVm
                    {
                        DocDate = DateTime.Today,
                        StockOutDetails = new List<StockOutDetailVm>()
                    };
                }

                // تحميل القوائم المساعدة
                await LoadLookupData(model);

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading save form");
                TempData["ErrorMessage"] = "حدث خطأ أثناء تحميل النموذج";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// حفظ إذن الصرف
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(StockOutHeaderVm model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await LoadLookupData(model);
                    return View(model);
                }

                var userId = _userManager.GetUserId(User) ?? string.Empty;
                SuccessMessageDto result;

                if (model.BaseId > 0)
                {
                    result = await _stockOutService.UpdateStockOutRequest(model, userId);
                }
                else
                {
                    result = await _stockOutService.CreateStockOutRequest(model, userId);
                }

                if (result.Success)
                {
                    TempData["SuccessMessage"] = result.Message;
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", result.Message);
                    await LoadLookupData(model);
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving stock out request");
                ModelState.AddModelError("", "حدث خطأ أثناء حفظ إذن الصرف");
                await LoadLookupData(model);
                return View(model);
            }
        }

        #endregion

        #region CRUD Operations

        /// <summary>
        /// إنشاء طلب صرف جديد
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateStockOutRequest([FromBody] StockOutHeaderVm model)
        {
            try
            {
                var userId = _userManager.GetUserId(User) ?? string.Empty;
                var result = await _stockOutService.CreateStockOutRequest(model, userId);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating stock out request");
                return Json(new SuccessMessageDto { Success = false, Message = "حدث خطأ أثناء إنشاء إذن الصرف" });
            }
        }

        /// <summary>
        /// تحديث طلب الصرف
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> UpdateStockOutRequest([FromBody] StockOutHeaderVm model)
        {
            try
            {
                var userId = _userManager.GetUserId(User) ?? string.Empty;
                var result = await _stockOutService.UpdateStockOutRequest(model, userId);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating stock out request");
                return Json(new SuccessMessageDto { Success = false, Message = "حدث خطأ أثناء تحديث إذن الصرف" });
            }
        }

        /// <summary>
        /// حذف طلب الصرف
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> DeleteStockOutRequest(int id)
        {
            try
            {
                var userId = _userManager.GetUserId(User) ?? string.Empty;
                var result = await _stockOutService.DeleteStockOutRequest(id, userId);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting stock out request");
                return Json(new SuccessMessageDto { Success = false, Message = "حدث خطأ أثناء حذف إذن الصرف" });
            }
        }

        /// <summary>
        /// اعتماد طلب الصرف
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ApproveStockOutRequest(int id)
        {
            try
            {
                var userId = _userManager.GetUserId(User) ?? string.Empty;
                var result = await _stockOutService.ApproveStockOutRequest(id, userId);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving stock out request");
                return Json(new SuccessMessageDto { Success = false, Message = "حدث خطأ أثناء اعتماد إذن الصرف" });
            }
        }

        /// <summary>
        /// إلغاء إذن الصرف
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CancelStockOut(int stockOutHeaderId, string userId)
        {
            try
            {
                var currentUserId = _userManager.GetUserId(User) ?? string.Empty;
                var result = await _stockOutService.CancelStockOut(stockOutHeaderId, currentUserId);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling stock out");
                return Json(new SuccessMessageDto { Success = false, Message = "حدث خطأ أثناء إلغاء إذن الصرف" });
            }
        }

        #endregion

        #region Data Retrieval

        /// <summary>
        /// جلب تفاصيل أمر البيع
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetSellOrderDetails(int sellOrderId)
        {
            try
            {
                var details = await _stockOutService.GetSellOrderDetails(sellOrderId);
                return Json(details);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sell order details");
                return Json(new { error = "حدث خطأ أثناء جلب تفاصيل أمر البيع" });
            }
        }

        /// <summary>
        /// جلب تفاصيل أمر التحويل
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetTransferOrderDetails(int transferId)
        {
            try
            {
                var details = await _stockOutService.GetTransferOrderDetails(transferId);
                return Json(details);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting transfer order details");
                return Json(new { error = "حدث خطأ أثناء جلب تفاصيل أمر التحويل" });
            }
        }

        /// <summary>
        /// جلب أوامر البيع المتاحة للصرف
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetSellOrdersForStockOut(int clientId)
        {
            try
            {
                var sellOrders = await _stockOutService.GetSellOrdersForStockOut(clientId);
                return Json(sellOrders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sell orders for stock out");
                return Json(new { error = "حدث خطأ أثناء جلب أوامر البيع" });
            }
        }

        /// <summary>
        /// جلب تفاصيل للصرف
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetCoDetailForStockOut(int sellOrderId, string userId, int branchId)
        {
            try
            {
                var currentUserId = _userManager.GetUserId(User);
                var details = await _stockOutService.GetCoDetailForStockOut(sellOrderId, currentUserId, branchId);
                return Json(details);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting co detail for stock out");
                return Json(new { error = "حدث خطأ أثناء جلب التفاصيل" });
            }
        }

        /// <summary>
        /// جلب تفاصيل إذن الصرف
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetStockOutRequestDetails(int id)
        {
            try
            {
                var details = await _stockOutService.GetStockOutRequestDetails(id);
                return Json(details);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock out request details");
                return Json(new { error = "حدث خطأ أثناء جلب تفاصيل إذن الصرف" });
            }
        }

        /// <summary>
        /// جلب رصيد الصنف
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetItemBalance(int itemId, int branchId)
        {
            try
            {
                var balance = await _stockOutService.GetItemBalance(itemId, branchId);
                return Json(new { balance = balance });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting item balance");
                return Json(new { balance = 0, error = "حدث خطأ أثناء جلب رصيد الصنف" });
            }
        }

        #endregion

        #region Review and Comparison

        /// <summary>
        /// تحديث مراجعة المقارنة
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> UpdateReviewId([FromBody] List<StockOutCompare> stockOutReviews)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var result = await _stockOutService.UpdateReviewId(stockOutReviews, userId);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating review");
                return Json(new SuccessMessageDto { Success = false, Message = "حدث خطأ أثناء تحديث المراجعة" });
            }
        }

        /// <summary>
        /// جلب مقارنة إذن الصرف
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetStockOutComparison(int stockOutHeaderId)
        {
            try
            {
                var comparison = await _stockOutService.GetStockOutComparison(stockOutHeaderId);
                return Json(comparison);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock out comparison");
                return Json(new { error = "حدث خطأ أثناء جلب المقارنة" });
            }
        }

        #endregion

        #region AJAX Helpers

        /// <summary>
        /// قراءة البيانات للشبكة
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ReadDx()
        {
            try
            {
                var stockOutList = await _stockOutService.GetStockOutList();
                return Json(stockOutList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading stock out data");
                return Json(new { error = "حدث خطأ أثناء جلب البيانات" });
            }
        }

        /// <summary>
        /// جلب أسماء العملاء
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetClientName(string term)
        {
            try
            {
                var clients = await _context.Suppliers
                    .Where(s => s.Name.Contains(term) && s.IsActive)
                    .Select(s => new { id = s.SupplierId, text = s.Name })
                    .Take(10)
                    .ToListAsync();
                return Json(clients);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting client names");
                return Json(new List<object>());
            }
        }

        /// <summary>
        /// جلب الفروع المتاحة للتحويل
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetToBranches(int branchId)
        {
            try
            {
                var branches = await _context.Branches
                    .Where(b => b.BranchId != branchId && b.IsActive)
                    .Select(b => new { id = b.BranchId, text = b.Name })
                    .ToListAsync();
                return Json(branches);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting to branches");
                return Json(new List<object>());
            }
        }

        /// <summary>
        /// جلب رصيد الصنف للفهرس
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetItemOpenBalanceIndex(int itemId, int branchId)
        {
            try
            {
                var balance = await _stockOutService.GetItemBalance(itemId, branchId);
                var hasBalance = await _stockOutService.CheckAvailableBalance(itemId, branchId, 1);
                
                return Json(new 
                { 
                    balance = balance,
                    hasBalance = hasBalance,
                    itemId = itemId,
                    branchId = branchId
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting item balance index");
                return Json(new { balance = 0, hasBalance = false });
            }
        }

        /// <summary>
        /// قراءة تفاصيل أمر البيع
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ReadCoDetail(int sellOrderId)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var userBranch = await GetUserBranchId();
                
                var details = await _stockOutService.GetCoDetailForStockOut(sellOrderId, userId, userBranch);
                return Json(details);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading co detail");
                return Json(new List<object>());
            }
        }

        /// <summary>
        /// قراءة جميع أوامر البيع المتاحة
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ReadAllSellOrders()
        {
            try
            {
                var sellOrders = await _context.Orders
                    .Where(o => o.OrderTypeId == 1 && o.Status == "Approved" && !o.IsDeleted)
                    .Select(o => new
                    {
                        orderId = o.OrderId,
                        orderCode = o.OrderCode,
                        supplierName = o.Supplier.Name,
                        requestedDate = o.CreatedAt,
                        totalQuantityBase = o.OrderLines.Sum(l => l.QtyOrdered),
                        totalValue = o.OrderLines.Sum(l => l.QtyOrdered * l.UnitPrice)
                    })
                    .ToListAsync();

                return Json(sellOrders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading sell orders");
                return Json(new List<object>());
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// تحميل البيانات المساعدة
        /// </summary>
        private async Task LoadLookupData(StockOutHeaderVm model)
        {
            // تحميل الفروع
            model.BranchList = await _context.Branches
                .Where(b => b.IsActive)
                .Select(b => new BranchDto
                {
                    BranchId = b.BranchId,
                    BranchName = b.Name
                })
                .ToListAsync();

            // تحميل المخازن الفرعية
            model.BranchStockList = await _context.BranchStocks
                .Where(bs => bs.IsActive)
                .Select(bs => new BranchStockDto
                {
                    BranchStockId = bs.BranchStockId,
                    BranchStockName = bs.StockName,
                    BranchId = bs.BranchId
                })
                .ToListAsync();
        }

        /// <summary>
        /// جلب معرف فرع المستخدم
        /// </summary>
        private async Task<int> GetUserBranchId()
        {
            var selectedBranchId = GetSelectedBranchId();
            if (selectedBranchId.HasValue)
            {
                return selectedBranchId.Value;
            }
            return 1; // Default branch
        }

        /// <summary>
        /// التحقق من صلاحيات المستخدم
        /// </summary>
        private async Task<bool> CanUserAccessStockOut(int stockOutHeaderId)
        {
            var userId = _userManager.GetUserId(User);
            var userBranchId = await GetUserBranchId();
            
            var stockOut = await _context.StockOutHeaders
                .Where(h => h.BaseId == stockOutHeaderId)
                .FirstOrDefaultAsync();

            return stockOut?.BranchId == userBranchId || User.IsInRole("Admin");
        }

        #endregion
    }
}