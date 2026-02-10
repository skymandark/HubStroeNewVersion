using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Domin;
using Core.Services.OrderServices;
using Core.ViewModels;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.ServicesImpelemention
{
    public class DirectTempDataService : IDirectTempDataService
    {
        private readonly ApplicationDbContext _context;
        private const int TransactionType_DirectPO_StockIn_Invoice = 13;

        public DirectTempDataService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveTempData(DirectTempDataVm data, string userId, string userName)
        {
            try
            {
                // Check if update
                if (data.IsUpdate && data.TempOrder > 0)
                {
                    var existing = await _context.DirectTempDatas
                        .FirstOrDefaultAsync(t => t.UserId == userId && t.TempOrder == data.TempOrder);

                    if (existing != null)
                    {
                        // Update existing
                        existing.ItemId = data.ItemId;
                        existing.ItemName = data.ItemName;
                        existing.Quantity = data.Quantity;
                        existing.PackageId = data.PackageId;
                        existing.PackageName = data.PackageName;
                        existing.Price = data.Price;
                        existing.TotalValue = data.TotalValue;
                        existing.TotalPrice = data.TotalPrice;
                        existing.MainDiscountPercent = data.MainDiscountPercent;
                        existing.MainDiscountValue = data.MainDiscountValue;
                        existing.AddedDiscountPercent = data.AddedDiscountPercent;
                        existing.AddedDiscountValue = data.AddedDiscountValue;
                        existing.BonusQuantity = data.BonusQuantity;
                        existing.InQuantity = data.InQuantity;
                        existing.InQuantityBonus = data.InQuantityBonus;
                        existing.VatValue = data.VatValue;
                        existing.NetValue = data.NetValue;
                        existing.ValueAfterTaxes = data.ValueAfterTaxes;
                        existing.ValueAfterDeduction = data.ValueAfterDeduction;
                        existing.ExpireDate = data.ExpireDate;
                        existing.BatchNumber = data.BatchNumber;
                        existing.RemarksArab = data.RemarksArab;
                        existing.RemarksEng = data.RemarksEng;
                        existing.Notes = data.Notes;

                        await _context.SaveChangesAsync();
                        return existing.TempOrder;
                    }
                }

                // Get next temp order
                var maxTempOrder = await _context.DirectTempDatas
                    .Where(t => t.UserId == userId)
                    .MaxAsync(t => (int?)t.TempOrder) ?? 0;

                var tempData = new DirectTempData
                {
                    UserId = userId,
                    TransactionTypeId = TransactionType_DirectPO_StockIn_Invoice,
                    Serial = data.Serial,
                    ItemId = data.ItemId,
                    ItemName = data.ItemName,
                    Quantity = data.Quantity,
                    PackageId = data.PackageId,
                    PackageName = data.PackageName,
                    Price = data.Price,
                    TotalValue = data.TotalValue,
                    TotalPrice = data.TotalPrice,
                    MainDiscountPercent = data.MainDiscountPercent,
                    MainDiscountValue = data.MainDiscountValue,
                    AddedDiscountPercent = data.AddedDiscountPercent,
                    AddedDiscountValue = data.AddedDiscountValue,
                    BonusQuantity = data.BonusQuantity,
                    InQuantity = data.InQuantity,
                    InQuantityBonus = data.InQuantityBonus,
                    VatValue = data.VatValue,
                    NetValue = data.NetValue,
                    ValueAfterTaxes = data.ValueAfterTaxes,
                    ValueAfterDeduction = data.ValueAfterDeduction,
                    ExpireDate = data.ExpireDate,
                    BatchNumber = data.BatchNumber,
                    RemarksArab = data.RemarksArab,
                    RemarksEng = data.RemarksEng,
                    Notes = data.Notes,
                    DocHeaderId = data.DocHeaderId,
                    ActionType = data.ActionType,
                    ActionDate = data.ActionDate,
                    UserDesc = data.UserDesc,
                    Hide = data.Hide,
                    TempOrder = maxTempOrder + 1,
                    IsUpdate = false,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userName
                };

                _context.DirectTempDatas.Add(tempData);
                await _context.SaveChangesAsync();

                return tempData.TempOrder;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving temp data: {ex.Message}", ex);
            }
        }

        public async Task<List<DirectTempData>> GetTempData(string userId)
        {
            return await _context.DirectTempDatas
                .Where(t => t.UserId == userId && t.TransactionTypeId == TransactionType_DirectPO_StockIn_Invoice)
                .Include(t => t.Item)
                .OrderBy(t => t.TempOrder)
                .ToListAsync();
        }

        public async Task<bool> DeleteTempData(int tempOrder, string userId)
        {
            try
            {
                var tempData = await _context.DirectTempDatas
                    .FirstOrDefaultAsync(t => t.UserId == userId && t.TempOrder == tempOrder);

                if (tempData != null)
                {
                    _context.DirectTempDatas.Remove(tempData);
                    await _context.SaveChangesAsync();
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting temp data: {ex.Message}", ex);
            }
        }

        public async Task<bool> ClearTempData(string userId)
        {
            try
            {
                var tempDatas = await _context.DirectTempDatas
                    .Where(t => t.UserId == userId && t.TransactionTypeId == TransactionType_DirectPO_StockIn_Invoice)
                    .ToListAsync();

                if (tempDatas.Any())
                {
                    _context.DirectTempDatas.RemoveRange(tempDatas);
                    await _context.SaveChangesAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error clearing temp data: {ex.Message}", ex);
            }
        }

        public async Task<bool> CheckTempDataExists(string userId)
        {
            return await _context.DirectTempDatas
                .AnyAsync(t => t.UserId == userId && t.TransactionTypeId == TransactionType_DirectPO_StockIn_Invoice);
        }

        public async Task<int> GetTempDataCount(string userId)
        {
            return await _context.DirectTempDatas
                .CountAsync(t => t.UserId == userId && t.TransactionTypeId == TransactionType_DirectPO_StockIn_Invoice);
        }
    }
}
