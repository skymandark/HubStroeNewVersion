using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Domin;
using Core.Services;
using Core.Services.OrderServices;
using Core.ViewModels.StockOutReturnViewModels;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HubStoreV2.Controllers
{
    //[Authorize]
    public class StockOutReturnController : Controller
    {
        private readonly IStockOutReturnService _stockOutReturnService;
        private readonly IBranchService _branchService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<StockOutReturnController> _logger;

        public StockOutReturnController(
            IStockOutReturnService stockOutReturnService,
            IBranchService branchService,
            ApplicationDbContext context,
            UserManager<AppUser> userManager,
            ILogger<StockOutReturnController> logger)
        {
            _stockOutReturnService = stockOutReturnService;
            _branchService = branchService;
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ReadDx()
        {
            var data = await _stockOutReturnService.GetStockOutReturns();
            return Json(new { data });
        }

        [HttpGet]
        public async Task<IActionResult> Save(int? id)
        {
            var vm = new StockOutReturnVm();
            if (id.HasValue)
            {
                vm = await _stockOutReturnService.GetStockOutReturnHeaderById(id.Value);
                if (vm == null) return NotFound();
            }
            else
            {
                vm.DocDate = DateTime.Today;
            }

            var branches = await _branchService.GetAllBranches();
            vm.BranchList = branches.Select(b => new BranchDto { BranchId = b.BranchId, Name = b.Name }).ToList();
            
            vm.TransactionTypeList = new List<TransactionTypeDto>
            {
                new TransactionTypeDto { TransactionTypeId = 5, Name = "مرتجع صرف" },
                new TransactionTypeDto { TransactionTypeId = 6, Name = "أمر بيع" }
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] StockOutReturnVm vm)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var userName = user?.UserName ?? "System";

                if (vm.RequestId == 0)
                {
                    var id = await _stockOutReturnService.CreateStockOutReturnRequest(vm, userName);
                    return Json(new { success = true, message = "تم إنشاء طلب المرتجع بنجاح", id });
                }
                else
                {
                    await _stockOutReturnService.UpdateStockOutReturnRequest(vm, userName);
                    return Json(new { success = true, message = "تم تحديث طلب المرتجع بنجاح" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving StockOutReturn");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetClientName(string term)
        {
            try
            {
                var clients = await _context.Suppliers
                    .Where(c => c.Name.Contains(term))
                    .Take(10)
                    .Select(c => new { id = c.SupplierId, name = c.Name })
                    .ToListAsync();

                return Json(clients);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting client names for term: {Term}", term);
                return Json(new List<object>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> ReadCo(int clientId, int branchId)
        {
            try
            {
                var orders = await _context.Orders
                    .Where(o => (clientId == 0 || o.SupplierId == clientId) && 
                               (branchId == 0 || o.BranchFromId == branchId || o.BranchToId == branchId) &&
                               o.OrderTypeId == 1) // Sales orders
                    .Select(o => new 
                    {
                        orderId = o.OrderId,
                        orderCode = o.OrderCode,
                        orderDate = o.RequestedDate,
                        clientName = o.Supplier.Name,
                        totalValue = o.TotalValueCost
                    })
                    .ToListAsync();

                return Json(new { data = orders });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orders for client: {ClientId}, branch: {BranchId}", clientId, branchId);
                return Json(new { data = new List<object>() });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ReadSoDetail(int orderId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var details = await _stockOutReturnService.GetSoDetailForReturn(orderId, user?.Id ?? "");
                
                var result = details.Select(d => new
                {
                    itemId = d.ItemId,
                    itemName = d.ItemName,
                    itemNameEng = d.ItemNameEng,
                    itemPackageId = d.ItemPackageId,
                    packageName = d.PackageName,
                    stockOutQuantity = d.StockOutQuantity,
                    previousQuantity = d.PreviousQuantity,
                    availableQuantity = d.AvailableQuantity,
                    price = d.Price,
                    discountPercent = d.DiscountPercent,
                    discountValue = d.DiscountValue,
                    addedDiscountPercent = d.AddedDiscountPercent,
                    addedDiscountValue = d.AddedDiscountValue,
                    totalValue = d.TotalValue,
                    vatValue = d.VatValue,
                    netValue = d.NetValue,
                    totalPrice = d.TotalPrice,
                    expireDate = d.ExpireDate,
                    batchNumber = d.BatchNumber
                }).ToList();

                return Json(new { data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting SO details for order: {OrderId}", orderId);
                return Json(new { data = new List<object>() });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteStockOutReturnRequest(int id)
        {
            try
            {
                await _stockOutReturnService.DeleteStockOutReturnRequest(id);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ApproveStockOutReturnRequest(int id)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var userName = user?.UserName ?? "System";
                await _stockOutReturnService.ApproveStockOutReturnRequest(id, userName);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSoDetailForReturn(int orderId)
        {
            var user = await _userManager.GetUserAsync(User);
            var details = await _stockOutReturnService.GetSoDetailForReturn(orderId, user?.Id ?? "");
            return Json(new { data = details });
        }

        [HttpGet]
        public async Task<IActionResult> GetStockOutForNewStockOutReturn(int clientId, int sellOrderId)
        {
            var details = await _stockOutReturnService.GetStockOutForNewStockOutReturn(clientId, sellOrderId);
            return Json(new { data = details });
        }

        [HttpGet]
        public async Task<IActionResult> GetStockOutReturnRequestDetails(int id)
        {
            var details = await _stockOutReturnService.GetStockOutReturnRequestDetails(id);
            return Json(new { data = details });
        }

        [HttpGet]
        public async Task<IActionResult> GetStockOutReturnHeaderById(int id)
        {
            var header = await _stockOutReturnService.GetStockOutReturnHeaderById(id);
            return Json(new { data = header });
        }
    }
}