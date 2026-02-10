using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Domin;
using Core.Services.OrderServices;
using Core.Services;
using Core.ViewModels.PurchaseOrderViewModels;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Core.Services.SettingServices;
using Microsoft.Extensions.Logging;

namespace HubStoreV2.Controllers
{
    public class PurchaseOrderController : BaseController
    {
        private readonly IPurchaseOrderService _purchaseOrderService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<PurchaseOrderController> _logger;
        private readonly ISettingService _settingService;

        public PurchaseOrderController(
            IPurchaseOrderService purchaseOrderService,
            ApplicationDbContext context,
            UserManager<AppUser> userManager,
            ILogger<PurchaseOrderController> logger,
            ISettingService settingService)
        {
            _purchaseOrderService = purchaseOrderService;
            _context = context;
            _userManager = userManager;
            _logger = logger;
            _settingService = settingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var orders = await _purchaseOrderService.GetPurchaseOrders();
                return View(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading purchase orders");
                return View(new List<PurchaseOrderListDto>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var dto = new PurchaseOrderRequestDto
            {
                DocDate = DateTime.Today,
                EntryDate = DateTime.Now,
                PurchaseOrderDetails = new List<PurchaseOrderDetailDto>()
            };
            await LoadFormData(dto);
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseOrderRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await LoadFormData(dto);
                    return View(dto);
                }

                var result = await _purchaseOrderService.CreatePurchaseOrder(dto);
                if (result > 0)
                {
                    TempData["Success"] = "تم إنشاء طلب الشراء بنجاح";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "فشل في إنشاء طلب الشراء");
                await LoadFormData(dto);
                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating purchase order");
                var errorMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += " | Inner: " + ex.InnerException.Message;
                }
                ModelState.AddModelError("", "حدث خطأ: " + errorMessage);
                await LoadFormData(dto);
                return View(dto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var order = await _purchaseOrderService.GetPurchaseOrder(id);
                if (order == null) return NotFound();

                await LoadFormData(order);
                return View("Create", order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading edit form");
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(PurchaseOrderRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await LoadFormData(dto);
                    return View("Create", dto);
                }

                await _purchaseOrderService.UpdatePurchaseOrder(dto);
                TempData["Success"] = "تم تحديث طلب الشراء بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating purchase order");
                ModelState.AddModelError("", "حدث خطأ: " + ex.Message);
                await LoadFormData(dto);
                return View("Create", dto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var order = await _purchaseOrderService.GetPurchaseOrder(id);
                if (order == null) return NotFound();

                // Populate names for viewing if missing in DTO
                var supplier = await _context.Suppliers.FindAsync(order.SupplierId);
                var branch = await _context.Branches.FindAsync(order.BranchId);
                order.SupplierName = supplier?.Name;
                order.BranchName = branch?.Name;

                foreach (var detail in order.PurchaseOrderDetails)
                {
                    var item = await _context.Items.FindAsync(detail.ItemId);
                    detail.ItemName = item?.NameArab;
                }

                return View(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading details");
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitForApproval(int id)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                await _purchaseOrderService.SubmitForApproval(id, user?.UserName ?? "System");
                TempData["Success"] = "تم إرسال الطلب للموافقة";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting for approval");
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                await _purchaseOrderService.ApprovePurchaseOrder(id, user?.UserName ?? "System");
                TempData["Success"] = "تم اعتماد طلب الشراء بنجاح";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving purchase order");
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string reason)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                await _purchaseOrderService.RejectPurchaseOrder(id, user?.UserName ?? "System", reason);
                TempData["Success"] = "تم رفض طلب الشراء";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting purchase order");
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        private async Task LoadFormData(PurchaseOrderRequestDto dto)
        {
            dto.Suppliers = await _context.Suppliers
                .Where(s => s.IsActive)
                .Select(s => new SupplierDto { SupplierId = s.SupplierId, Name = s.Name, Code = s.Code })
                .ToListAsync();

            dto.Branches = await _context.Branches
                .Where(b => b.IsActive)
                .Select(b => new BranchDto { BranchId = b.BranchId, Name = b.Name, Code = b.Code })
                .ToListAsync();

            dto.Items = await _context.Items
                .Where(i => !i.IsDeleted)
                .Select(i => new ItemDto { ItemId = i.ItemId, Name = i.ItemName, NameArab = i.NameArab, Code = i.ItemCode })
                .ToListAsync();

            dto.ItemPackages = await _context.ItemUnits
                .Select(u => new ItemUnitDto { ItemUnitId = u.ItemUnitId, Name = u.UnitName, Code = u.UnitCode })
                .ToListAsync();
                
            // Approval system options
            dto.ApprovalSystemOptions = new List<ApprovalSystemOptionDto>
            {
                new ApprovalSystemOptionDto { StatusId = 1, Name = "اعتماد مباشر", Description = "يتم الاعتماد فور الحفظ" },
                new ApprovalSystemOptionDto { StatusId = 2, Name = "اعتماد يدوي", Description = "يتطلب موافقة المدير" }
            };
        }
    }
}
