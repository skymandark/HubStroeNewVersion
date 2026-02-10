using System;
using System.Linq;
using System.Threading.Tasks;
using Core.Domin;
using Core.Services.OrderServices;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.ServicesImpelemention
{
    /// <summary>
    /// تطبيق خدمة إدارة إرجاع المخزون للمورد
    /// </summary>
    public class StockInReturnService : IStockInReturnService
    {
        private readonly ApplicationDbContext _context;

        public StockInReturnService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// إنشاء إيصال إرجاع
        /// </summary>
        public async Task<StockInReturnReceipt> CreateReceiptAsync(int stockInReturnHeaderId, string userId)
        {
            var returnHeader = await _context.StockInReturnHeaders
                .Include(r => r.StockInReturnDetails)
                .FirstOrDefaultAsync(r => r.StockInReturnHeaderId == stockInReturnHeaderId);

            if (returnHeader == null)
                throw new Exception("طلب الإرجاع غير موجود");

            if (returnHeader.Status != 2)
                throw new Exception("يجب اعتماد طلب الإرجاع أولاً");

            if (returnHeader.StockInReturnReceiptId.HasValue)
                throw new Exception("تم إنشاء إيصال لهذا الإرجاع مسبقاً");

            // إنشاء رقم إيصال جديد
            var lastReceipt = await _context.Set<StockInReturnReceipt>()
                .OrderByDescending(r => r.ReceiptNumber)
                .FirstOrDefaultAsync();
            
            var receiptNumber = (lastReceipt?.ReceiptNumber ?? 0) + 1;

            // إنشاء الإيصال
            var receipt = new StockInReturnReceipt
            {
                ReceiptNumber = receiptNumber,
                StockInReturnHeaderId = stockInReturnHeaderId,
                ReceiptDate = DateTime.Now,
                SupplierId = returnHeader.SupplierId,
                BranchId = returnHeader.BranchId,
                BranchStockId = returnHeader.BranchStockId,
                TotalValue = returnHeader.TotalValue,
                VatValue = returnHeader.VatValue,
                NetValue = returnHeader.NetValue,
                Notes = returnHeader.Notes,
                CreatedAt = DateTime.Now,
                CreatedBy = userId
            };

            _context.Set<StockInReturnReceipt>().Add(receipt);
            await _context.SaveChangesAsync();

            // تحديث رأس الإرجاع
            returnHeader.StockInReturnReceiptId = receipt.StockInReturnReceiptId;
            await _context.SaveChangesAsync();

            return receipt;
        }

        /// <summary>
        /// تحديث المخزون بعد الإرجاع
        /// </summary>
        public async Task<bool> UpdateInventoryAsync(int stockInReturnReceiptId, string userId)
        {
            var receipt = await _context.Set<StockInReturnReceipt>()
                .Include(r => r.StockInReturnHeader)
                .ThenInclude(h => h!.StockInReturnDetails)
                .FirstOrDefaultAsync(r => r.StockInReturnReceiptId == stockInReturnReceiptId);

            if (receipt == null)
                throw new Exception("الإيصال غير موجود");

            if (receipt.InventoryUpdated)
                throw new Exception("تم تحديث المخزون مسبقاً");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                foreach (var detail in receipt.StockInReturnHeader!.StockInReturnDetails)
                {
                    // تحديث InventoryLayer - إنشاء حركة سالبة للإرجاع
                    var inventoryLayer = new InventoryLayer
                    {
                        BranchId = receipt.BranchId,
                        ItemId = detail.ItemId,
                        ReceiptDate = receipt.ReceiptDate,
                        QuantityRemaining = -detail.ReturnQuantity, // كمية سالبة للإرجاع
                        UnitCost = detail.Price,
                        BatchNo = detail.BatchNumber ?? "",
                        ExpiryDate = detail.ExpireDate ?? DateTime.Now.AddYears(10),
                        SourceDocumentId = receipt.StockInReturnReceiptId,
                        SourceDocumentType = "StockInReturn",
                        IsDeleted = false
                    };

                    _context.InventoryLayers.Add(inventoryLayer);
                }

                // تحديث حالة الإيصال
                receipt.InventoryUpdated = true;
                receipt.InventoryUpdatedAt = DateTime.Now;

                // تحديث حالة رأس الإرجاع
                receipt.StockInReturnHeader!.IsClosed = true;
                receipt.StockInReturnHeader.ModifiedAt = DateTime.Now;
                receipt.StockInReturnHeader.ModifiedBy = userId;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// إنشاء قيد محاسبي للإرجاع
        /// </summary>
        public async Task<int> CreateJournalEntryAsync(int stockInReturnReceiptId, string userId)
        {
            var receipt = await _context.Set<StockInReturnReceipt>()
                .Include(r => r.StockInReturnHeader)
                .FirstOrDefaultAsync(r => r.StockInReturnReceiptId == stockInReturnReceiptId);

            if (receipt == null)
                throw new Exception("الإيصال غير موجود");

            if (receipt.JournalEntryCreated)
                throw new Exception("تم إنشاء القيد المحاسبي مسبقاً");

            // TODO: تطبيق إنشاء القيد المحاسبي
            // هنا يتم إنشاء القيد المحاسبي في جدول JournalEntries
            // القيد: من حـ/ المورد - إلى حـ/ المخزون

            var journalEntryId = 0; // رقم القيد المحاسبي

            receipt.JournalEntryCreated = true;
            receipt.JournalEntryId = journalEntryId;
            await _context.SaveChangesAsync();

            return journalEntryId;
        }

        /// <summary>
        /// إنشاء مطالبة للمورد
        /// </summary>
        public async Task<SupplierClaim> CreateSupplierClaimAsync(
            int stockInReturnHeaderId, 
            int claimType, 
            decimal claimAmount, 
            string claimReason, 
            string userId)
        {
            var returnHeader = await _context.StockInReturnHeaders
                .FirstOrDefaultAsync(r => r.StockInReturnHeaderId == stockInReturnHeaderId);

            if (returnHeader == null)
                throw new Exception("طلب الإرجاع غير موجود");

            if (!returnHeader.IsClosed)
                throw new Exception("يجب إغلاق طلب الإرجاع أولاً");

            // إنشاء رقم مطالبة جديد
            var lastClaim = await _context.Set<SupplierClaim>()
                .OrderByDescending(c => c.ClaimNumber)
                .FirstOrDefaultAsync();
            
            var claimNumber = (lastClaim?.ClaimNumber ?? 0) + 1;

            var claim = new SupplierClaim
            {
                ClaimNumber = claimNumber,
                StockInReturnHeaderId = stockInReturnHeaderId,
                SupplierId = returnHeader.SupplierId,
                ClaimDate = DateTime.Now,
                ClaimAmount = claimAmount,
                ClaimType = claimType,
                ClaimStatus = 0, // جديدة
                ClaimReason = claimReason,
                CreatedAt = DateTime.Now,
                CreatedBy = userId
            };

            _context.Set<SupplierClaim>().Add(claim);

            // تحديث حالة الإرجاع
            returnHeader.Claimed = true;
            returnHeader.ModifiedAt = DateTime.Now;
            returnHeader.ModifiedBy = userId;

            await _context.SaveChangesAsync();

            return claim;
        }

        /// <summary>
        /// تحديث حالة المطالبة
        /// </summary>
        public async Task<bool> UpdateClaimStatusAsync(
            int supplierClaimId, 
            int newStatus, 
            string response, 
            decimal? approvedAmount, 
            string userId)
        {
            var claim = await _context.Set<SupplierClaim>()
                .FirstOrDefaultAsync(c => c.SupplierClaimId == supplierClaimId);

            if (claim == null)
                throw new Exception("المطالبة غير موجودة");

            claim.ClaimStatus = newStatus;
            claim.SupplierResponse = response;
            claim.SupplierResponseDate = DateTime.Now;
            claim.ModifiedAt = DateTime.Now;
            claim.ModifiedBy = userId;

            if (newStatus == 2) // موافقة المورد
            {
                claim.ApprovedAmount = approvedAmount ?? claim.ClaimAmount;
                claim.ApprovedDate = DateTime.Now;
            }
            else if (newStatus == 4) // مكتملة
            {
                claim.CompletedDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// التحقق من إمكانية الإرجاع
        /// </summary>
        public async Task<(bool IsValid, string Message)> ValidateReturnAsync(int stockInReturnHeaderId)
        {
            var returnHeader = await _context.StockInReturnHeaders
                .Include(r => r.StockInReturnDetails)
                .FirstOrDefaultAsync(r => r.StockInReturnHeaderId == stockInReturnHeaderId);

            if (returnHeader == null)
                return (false, "طلب الإرجاع غير موجود");

            if (returnHeader.IsDeleted)
                return (false, "طلب الإرجاع محذوف");

            if (returnHeader.IsClosed)
                return (false, "طلب الإرجاع مغلق");

            if (!returnHeader.StockInReturnDetails.Any())
                return (false, "لا توجد أصناف للإرجاع");

            // التحقق من الكميات
            foreach (var detail in returnHeader.StockInReturnDetails)
            {
                if (detail.ReturnQuantity <= 0)
                    return (false, $"كمية الإرجاع للصنف {detail.ItemId} غير صحيحة");

                var availableQty = await GetAvailableReturnQuantityAsync(detail.StockInDetailId ?? 0);
                if (detail.ReturnQuantity > availableQty)
                    return (false, $"كمية الإرجاع للصنف {detail.ItemId} تتجاوز الكمية المتاحة");
            }

            return (true, "صالح للإرجاع");
        }

        /// <summary>
        /// حساب الكميات المتاحة للإرجاع
        /// </summary>
        public async Task<decimal> GetAvailableReturnQuantityAsync(int stockInDetailId)
        {
            var stockInDetail = await _context.StockInDetails
                .FirstOrDefaultAsync(d => d.StockInDetailId == stockInDetailId);

            if (stockInDetail == null)
                return 0;

            // حساب الكمية المرجعة مسبقاً
            var returnedQty = await _context.StockInReturnDetails
                .Where(d => d.StockInDetailId == stockInDetailId)
                .SumAsync(d => (decimal?)d.ReturnQuantity) ?? 0;

            return stockInDetail.QuantityReceived - returnedQty;
        }
    }
}
