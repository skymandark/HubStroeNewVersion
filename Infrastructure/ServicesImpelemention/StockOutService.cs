using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Domin;
using Core.Services.OrderServices;
using Core.ViewModels.StockOutRequestViewModels;
using Core.ViewModels.CommonViewModels;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.ServicesImpelemention
{
    public class StockOutService : IStockOutService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StockOutService> _logger;

        public StockOutService(ApplicationDbContext context, ILogger<StockOutService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<SuccessMessageDto> CreateStockOutRequest(StockOutHeaderVm model, string userId)
        {
            try
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                // Validate request
                var validation = await ValidateStockOutRequest(model);
                if (!validation.Success)
                    return validation;

                // Calculate totals
                CalculateStockOutTotals(model);

                // Generate receipt ID
                var receiptId = await GenerateReceiptId();

                // Create header
                var header = new StockOutHeader
                {
                    ReceiptId = receiptId,
                    ReceiptTypeId = 1, // Default receipt type
                    SellOrderId = model.SellOrderId,
                    ClientId = model.ClientId,
                    BranchId = model.BranchId,
                    BranchStockId = model.BranchStockId,
                    TransferOrderId = model.TransferOrderId,
                    ToBranchId = model.ToBranchId,
                    TotalValue = model.TotalValue,
                    TotalDiscount = model.TotalDiscount,
                    TotalAddedDiscount = model.TotalAddedDiscount,
                    VatValue = model.VatValue,
                    NetValue = model.NetValue,
                    DocDate = model.DocDate,
                    EntryDate = DateTime.UtcNow,
                    Notes = model.Notes,
                    Remarks = model.Remarks,
                    TransactionTypeId = 4, // StockOut
                    ActionType = "CREATE",
                    ActionDate = DateTime.UtcNow,
                    UserDesc = userId,
                    CreatedBy = userId,
                    CreatedDate = DateTime.UtcNow
                };

                _context.StockOutHeaders.Add(header);
                await _context.SaveChangesAsync();

                // Create details
                int serial = 1;
                foreach (var detail in model.StockOutDetails)
                {
                    var stockOutDetail = new StockOutDetail
                    {
                        StockOutHeaderId = header.BaseId,
                        Serial = serial++,
                        ItemId = detail.ItemId,
                        ItemPackageId = detail.ItemPackageId,
                        Quantity = detail.Quantity,
                        BonusQuantity = detail.BonusQuantity,
                        Price = detail.Price,
                        ConsumerPrice = detail.ConsumerPrice,
                        DiscountValue = detail.DiscountValue,
                        DiscountPercent = detail.DiscountPercent,
                        AddedDiscountValue = detail.AddedDiscountValue,
                        AddedDiscountPercent = detail.AddedDiscountPercent,
                        TotalValue = detail.TotalValue,
                        VatValue = detail.VatValue,
                        NetValue = detail.NetValue,
                        ExpireDate = detail.ExpireDate,
                        BonusExpireDate = detail.BonusExpireDate,
                        BatchNumber = detail.BatchNumber,
                        BonusComment = detail.BonusComment,
                        Notes = detail.Notes,
                        ActionType = "CREATE",
                        ActionDate = DateTime.UtcNow,
                        UserDesc = userId,
                        CreatedBy = userId,
                        CreatedDate = DateTime.UtcNow
                    };

                    _context.StockOutDetails.Add(stockOutDetail);

                    // Update inventory balance
                    await UpdateItemBalanceOnStockOut(detail.ItemId, model.BranchId, detail.Quantity + detail.BonusQuantity, userId);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new SuccessMessageDto
                {
                    Success = true,
                    Message = "تم إنشاء إذن الصرف بنجاح",
                    Id = header.BaseId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating stock out request");
                return new SuccessMessageDto
                {
                    Success = false,
                    Message = "حدث خطأ أثناء إنشاء إذن الصرف: " + ex.Message
                };
            }
        }

        public async Task<SuccessMessageDto> UpdateStockOutRequest(StockOutHeaderVm model, string userId)
        {
            try
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                var header = await _context.StockOutHeaders
                    .Include(h => h.StockOutDetails)
                    .FirstOrDefaultAsync(h => h.BaseId == model.BaseId);

                if (header == null)
                    return new SuccessMessageDto { Success = false, Message = "إذن الصرف غير موجود" };

                // Revert previous inventory changes
                foreach (var detail in header.StockOutDetails)
                {
                    await RevertItemBalanceOnCancel(detail.ItemId, header.BranchId, detail.Quantity + detail.BonusQuantity, userId);
                }

                // Update header
                header.SellOrderId = model.SellOrderId;
                header.ClientId = model.ClientId;
                header.BranchId = model.BranchId;
                header.BranchStockId = model.BranchStockId;
                header.TransferOrderId = model.TransferOrderId;
                header.ToBranchId = model.ToBranchId;
                header.DocDate = model.DocDate;
                header.Notes = model.Notes;
                header.Remarks = model.Remarks;
                header.ModifiedAt = DateTime.UtcNow;
                header.ModifiedBy = userId;
                header.ActionType = "UPDATE";
                header.ActionDate = DateTime.UtcNow;
                header.UserDesc = userId;

                // Remove old details
                _context.StockOutDetails.RemoveRange(header.StockOutDetails);

                // Calculate new totals
                CalculateStockOutTotals(model);
                header.TotalValue = model.TotalValue;
                header.TotalDiscount = model.TotalDiscount;
                header.TotalAddedDiscount = model.TotalAddedDiscount;
                header.VatValue = model.VatValue;
                header.NetValue = model.NetValue;

                // Add new details
                int serial = 1;
                foreach (var detail in model.StockOutDetails)
                {
                    var stockOutDetail = new StockOutDetail
                    {
                        StockOutHeaderId = header.BaseId,
                        Serial = serial++,
                        ItemId = detail.ItemId,
                        ItemPackageId = detail.ItemPackageId,
                        Quantity = detail.Quantity,
                        BonusQuantity = detail.BonusQuantity,
                        Price = detail.Price,
                        ConsumerPrice = detail.ConsumerPrice,
                        DiscountValue = detail.DiscountValue,
                        DiscountPercent = detail.DiscountPercent,
                        AddedDiscountValue = detail.AddedDiscountValue,
                        AddedDiscountPercent = detail.AddedDiscountPercent,
                        TotalValue = detail.TotalValue,
                        VatValue = detail.VatValue,
                        NetValue = detail.NetValue,
                        ExpireDate = detail.ExpireDate,
                        BonusExpireDate = detail.BonusExpireDate,
                        BatchNumber = detail.BatchNumber,
                        BonusComment = detail.BonusComment,
                        Notes = detail.Notes,
                        ActionType = "UPDATE",
                        ActionDate = DateTime.UtcNow,
                        UserDesc = userId,
                        CreatedBy = userId,
                        CreatedDate = DateTime.UtcNow
                    };

                    _context.StockOutDetails.Add(stockOutDetail);

                    // Update inventory balance with new quantities
                    await UpdateItemBalanceOnStockOut(detail.ItemId, model.BranchId, detail.Quantity + detail.BonusQuantity, userId);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new SuccessMessageDto
                {
                    Success = true,
                    Message = "تم تحديث إذن الصرف بنجاح"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating stock out request");
                return new SuccessMessageDto
                {
                    Success = false,
                    Message = "حدث خطأ أثناء تحديث إذن الصرف: " + ex.Message
                };
            }
        }

        public async Task<SuccessMessageDto> DeleteStockOutRequest(int stockOutHeaderId, string userId)
        {
            try
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                var header = await _context.StockOutHeaders
                    .Include(h => h.StockOutDetails)
                    .FirstOrDefaultAsync(h => h.BaseId == stockOutHeaderId);

                if (header == null)
                    return new SuccessMessageDto { Success = false, Message = "إذن الصرف غير موجود" };

                // Check if linked to invoice
                if (header.InvoiceIssued)
                    return new SuccessMessageDto { Success = false, Message = "لا يمكن حذف إذن الصرف المرتبط بفاتورة" };

                // Revert inventory changes
                foreach (var detail in header.StockOutDetails)
                {
                    await RevertItemBalanceOnCancel(detail.ItemId, header.BranchId, detail.Quantity + detail.BonusQuantity, userId);
                }

                // Soft delete
                header.IsDeleted = true;
                header.ModifiedAt = DateTime.UtcNow;
                header.ModifiedBy = userId;
                header.ActionType = "DELETE";
                header.ActionDate = DateTime.UtcNow;
                header.UserDesc = userId;

                foreach (var detail in header.StockOutDetails)
                {
                    detail.IsDeleted = true;
                    detail.ModifiedAt = DateTime.UtcNow;
                    detail.ModifiedBy = userId;
                    detail.ActionType = "DELETE";
                    detail.ActionDate = DateTime.UtcNow;
                    detail.UserDesc = userId;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new SuccessMessageDto
                {
                    Success = true,
                    Message = "تم حذف إذن الصرف بنجاح"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting stock out request");
                return new SuccessMessageDto
                {
                    Success = false,
                    Message = "حدث خطأ أثناء حذف إذن الصرف: " + ex.Message
                };
            }
        }

        public async Task<SuccessMessageDto> ApproveStockOutRequest(int stockOutHeaderId, string userId)
        {
            try
            {
                var header = await _context.StockOutHeaders
                    .FirstOrDefaultAsync(h => h.BaseId == stockOutHeaderId);

                if (header == null)
                    return new SuccessMessageDto { Success = false, Message = "إذن الصرف غير موجود" };

                header.ApprovedBy = userId;
                header.ApprovedDate = DateTime.UtcNow;
                header.ActionType = "APPROVE";
                header.ActionDate = DateTime.UtcNow;
                header.UserDesc = userId;

                await _context.SaveChangesAsync();

                return new SuccessMessageDto
                {
                    Success = true,
                    Message = "تم اعتماد إذن الصرف بنجاح"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving stock out request");
                return new SuccessMessageDto
                {
                    Success = false,
                    Message = "حدث خطأ أثناء اعتماد إذن الصرف: " + ex.Message
                };
            }
        }

        public async Task<SuccessMessageDto> CancelStockOut(int stockOutHeaderId, string userId)
        {
            try
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                var header = await _context.StockOutHeaders
                    .Include(h => h.StockOutDetails)
                    .FirstOrDefaultAsync(h => h.BaseId == stockOutHeaderId);

                if (header == null)
                    return new SuccessMessageDto { Success = false, Message = "إذن الصرف غير موجود" };

                // Check if can be cancelled
                if (header.InvoiceIssued)
                    return new SuccessMessageDto { Success = false, Message = "لا يمكن إلغاء إذن الصرف المرتبط بفاتورة" };

                // Revert inventory changes
                foreach (var detail in header.StockOutDetails)
                {
                    await RevertItemBalanceOnCancel(detail.ItemId, header.BranchId, detail.Quantity + detail.BonusQuantity, userId);
                }

                header.ActionType = "CANCEL";
                header.ActionDate = DateTime.UtcNow;
                header.UserDesc = userId;
                header.ModifiedAt = DateTime.UtcNow;
                header.ModifiedBy = userId;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new SuccessMessageDto
                {
                    Success = true,
                    Message = "تم إلغاء إذن الصرف بنجاح"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling stock out");
                return new SuccessMessageDto
                {
                    Success = false,
                    Message = "حدث خطأ أثناء إلغاء إذن الصرف: " + ex.Message
                };
            }
        }

        // Financial Calculations
        public decimal CalculateTotalValue(decimal quantity, decimal price)
        {
            return quantity * price;
        }

        public decimal CalculateDiscountValue(decimal totalValue, decimal discountPercent)
        {
            return totalValue * (discountPercent / 100);
        }

        public decimal CalculateVatValue(decimal valueAfterDiscount, decimal vatPercent, bool isVatExempt = false)
        {
            if (isVatExempt) return 0;
            return valueAfterDiscount * (vatPercent / 100);
        }

        public decimal CalculateNetValue(decimal valueAfterDiscount, decimal vatValue)
        {
            return valueAfterDiscount + vatValue;
        }

        public void CalculateStockOutTotals(StockOutHeaderVm model)
        {
            decimal totalValue = 0;
            decimal totalDiscount = 0;
            decimal totalAddedDiscount = 0;
            decimal totalVat = 0;

            foreach (var detail in model.StockOutDetails)
            {
                // Calculate line totals
                detail.TotalValue = CalculateTotalValue(detail.Quantity, detail.Price);
                detail.DiscountValue = CalculateDiscountValue(detail.TotalValue, detail.DiscountPercent);
                
                var valueAfterDiscount = detail.TotalValue - detail.DiscountValue;
                detail.AddedDiscountValue = CalculateDiscountValue(valueAfterDiscount, detail.AddedDiscountPercent);
                
                var valueAfterDeduction = valueAfterDiscount - detail.AddedDiscountValue;
                detail.VatValue = CalculateVatValue(valueAfterDeduction, 15); // Assuming 15% VAT
                detail.NetValue = CalculateNetValue(valueAfterDeduction, detail.VatValue);

                // Sum totals
                totalValue += detail.TotalValue;
                totalDiscount += detail.DiscountValue;
                totalAddedDiscount += detail.AddedDiscountValue;
                totalVat += detail.VatValue;
            }

            model.TotalValue = totalValue;
            model.TotalDiscount = totalDiscount;
            model.TotalAddedDiscount = totalAddedDiscount;
            model.VatValue = totalVat;
            model.NetValue = totalValue - totalDiscount - totalAddedDiscount + totalVat;
        }

        // Additional methods will be implemented in the next part...
        
        public async Task<List<StockOutRequestListDto>> GetStockOutList()
        {
            // Implementation will be added
            return new List<StockOutRequestListDto>();
        }

        public async Task<StockOutHeaderVm> GetStockOutRequestDetails(int id)
        {
            // Implementation will be added
            return new StockOutHeaderVm();
        }

        public async Task<List<CoDetailIStockOut>> GetCoDetailForStockOut(int sellOrderId, string userId, int branchId)
        {
            // Implementation will be added
            return new List<CoDetailIStockOut>();
        }

        public async Task<List<StockOutHeaderVm>> GetSellOrdersForStockOut(int clientId)
        {
            // Implementation will be added
            return new List<StockOutHeaderVm>();
        }

        public async Task<List<StockOutDetailVm>> GetSellOrderDetails(int sellOrderId)
        {
            // Implementation will be added
            return new List<StockOutDetailVm>();
        }

        public async Task<List<StockOutDetailVm>> GetTransferOrderDetails(int transferOrderId)
        {
            // Implementation will be added
            return new List<StockOutDetailVm>();
        }

        public async Task<decimal> GetItemBalance(int itemId, int branchId)
        {
            // Implementation will be added
            return 0;
        }

        public async Task<bool> CheckAvailableBalance(int itemId, int branchId, decimal requestedQuantity)
        {
            var balance = await GetItemBalance(itemId, branchId);
            return balance >= requestedQuantity;
        }

        public async Task<SuccessMessageDto> ValidateStockOutRequest(StockOutHeaderVm model)
        {
            // Basic validation
            if (model.StockOutDetails == null || !model.StockOutDetails.Any())
                return new SuccessMessageDto { Success = false, Message = "يجب إضافة صنف واحد على الأقل" };

            // Check inventory balance for each item
            foreach (var detail in model.StockOutDetails)
            {
                var hasBalance = await CheckAvailableBalance(detail.ItemId, model.BranchId, detail.Quantity + detail.BonusQuantity);
                if (!hasBalance)
                {
                    var item = await _context.Items.FindAsync(detail.ItemId);
                    return new SuccessMessageDto 
                    { 
                        Success = false, 
                        Message = $"الرصيد غير كافي للصنف: {item?.NameArab}" 
                    };
                }
            }

            return new SuccessMessageDto { Success = true };
        }

        public async Task<SuccessMessageDto> UpdateReviewId(List<StockOutCompare> stockOutReviews, string userId)
        {
            // Implementation will be added
            return new SuccessMessageDto { Success = true };
        }

        public async Task<List<StockOutCompare>> GetStockOutComparison(int stockOutHeaderId)
        {
            // Implementation will be added
            return new List<StockOutCompare>();
        }

        public async Task<SuccessMessageDto> UpdateItemBalanceOnStockOut(int itemId, int branchId, decimal quantity, string userId)
        {
            // Implementation will be added - this should update ItemCurrentBalance
            return new SuccessMessageDto { Success = true };
        }

        public async Task<SuccessMessageDto> RevertItemBalanceOnCancel(int itemId, int branchId, decimal quantity, string userId)
        {
            // Implementation will be added - this should revert ItemCurrentBalance
            return new SuccessMessageDto { Success = true };
        }

        public async Task<SuccessMessageDto> CreateInvoiceFromStockOut(int stockOutHeaderId, string userId)
        {
            // Implementation will be added
            return new SuccessMessageDto { Success = true };
        }

        public async Task<bool> IsStockOutLinkedToInvoice(int stockOutHeaderId)
        {
            var header = await _context.StockOutHeaders.FindAsync(stockOutHeaderId);
            return header?.InvoiceIssued ?? false;
        }

        private async Task<int> GenerateReceiptId()
        {
            var lastReceipt = await _context.StockOutHeaders
                .OrderByDescending(h => h.ReceiptId)
                .FirstOrDefaultAsync();

            return (lastReceipt?.ReceiptId ?? 0) + 1;
        }
    }
}