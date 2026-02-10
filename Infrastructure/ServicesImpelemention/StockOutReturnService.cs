using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Domin;
using Core.Services.OrderServices;
using Core.ViewModels.StockOutReturnViewModels;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.ServicesImpelemention
{
    public class StockOutReturnService : IStockOutReturnService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StockOutReturnService> _logger;

        public StockOutReturnService(
            ApplicationDbContext context,
            ILogger<StockOutReturnService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> CreateStockOutReturnRequest(StockOutReturnVm dto, string user)
        {
            try
            {
                var header = new StockOutReturnHeader
                {
                    OrderId = dto.OrderId,
                    ClientId = dto.ClientId,
                    BranchId = dto.BranchId,
                    BranchStockId = dto.BranchStockId,
                    TransactionTypeId = dto.TransactionTypeId,
                    DocDate = dto.DocDate,
                    EntryDate = DateTime.Now,
                    Status = 0,
                    Notes = dto.Notes,
                    Remarks = dto.Remarks,
                    Reference = dto.Reference,
                    TotalValue = dto.TotalValue,
                    TotalDiscount = dto.TotalDiscount,
                    TotalAddedDiscount = dto.TotalAddedDiscount,
                    VatValue = dto.VatValue,
                    NetValue = dto.NetValue,
                    IsDeleted = false,
                    Claimed = dto.Claimed,
                    UserDesc = user,
                    ActionType = "Create",
                    ActionDate = DateTime.Now
                };

                _context.StockOutReturnHeaders.Add(header);
                await _context.SaveChangesAsync();

                if (dto.Details != null && dto.Details.Any())
                {
                    int serial = 1;
                    foreach (var detail in dto.Details)
                    {
                        var returnDetail = new StockOutReturnDetail
                        {
                            StockOutReturnHeaderId = header.BaseId,
                            Serial = serial++,
                            StockOutHeaderId = detail.StockOutHeaderId,
                            StockOutDetailId = detail.StockOutDetailId,
                            ItemId = detail.ItemId,
                            ItemPackageId = detail.ItemPackageId,
                            ReturnReasonId = detail.ReturnReasonId,
                            Quantity = detail.Quantity,
                            BonusQuantity = detail.BonusQuantity,
                            StockOutQuantity = detail.StockOutQuantity,
                            StockOutQuantityBonus = 0,
                            ExpireDate = detail.ExpireDate,
                            BatchNumber = detail.BatchNumber,
                            Price = detail.Price,
                            Value = detail.Value,
                            DiscountValue = detail.DiscountValue,
                            DiscountPercent = detail.DiscountPercent,
                            AddedDiscountValue = detail.AddedDiscountValue,
                            AddedDiscountPercent = detail.AddedDiscountPercent,
                            VatValue = detail.VatValue,
                            NetValue = detail.NetValue,
                            TotalPrice = detail.TotalPrice,
                            BonusComment = detail.BonusComment,
                            RemarksArab = detail.RemarksArab,
                            Notes = detail.Notes,
                            ActionType = "Create",
                            ActionDate = DateTime.Now,
                            UserDesc = user
                        };

                        _context.StockOutReturnDetails.Add(returnDetail);
                    }

                    await _context.SaveChangesAsync();
                }

                return header.BaseId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating stock out return request");
                throw;
            }
        }

        public async Task UpdateStockOutReturnRequest(StockOutReturnVm dto, string user)
        {
            try
            {
                var header = await _context.StockOutReturnHeaders
                    .Include(h => h.StockOutReturnDetails)
                    .FirstOrDefaultAsync(h => h.BaseId == dto.BaseId);

                if (header == null)
                    throw new Exception("Stock out return not found");

                header.OrderId = dto.OrderId;
                header.ClientId = dto.ClientId;
                header.BranchId = dto.BranchId;
                header.BranchStockId = dto.BranchStockId;
                header.TransactionTypeId = dto.TransactionTypeId;
                header.DocDate = dto.DocDate;
                header.Notes = dto.Notes;
                header.Remarks = dto.Remarks;
                header.Reference = dto.Reference;
                header.TotalValue = dto.TotalValue;
                header.TotalDiscount = dto.TotalDiscount;
                header.TotalAddedDiscount = dto.TotalAddedDiscount;
                header.VatValue = dto.VatValue;
                header.NetValue = dto.NetValue;
                header.ActionType = "Update";
                header.ActionDate = DateTime.Now;
                header.UserDesc = user;

                // Remove old details
                _context.StockOutReturnDetails.RemoveRange(header.StockOutReturnDetails);

                // Add new details
                if (dto.Details != null && dto.Details.Any())
                {
                    int serial = 1;
                    foreach (var detail in dto.Details)
                    {
                        var returnDetail = new StockOutReturnDetail
                        {
                            StockOutReturnHeaderId = header.BaseId,
                            Serial = serial++,
                            StockOutHeaderId = detail.StockOutHeaderId,
                            StockOutDetailId = detail.StockOutDetailId,
                            ItemId = detail.ItemId,
                            ItemPackageId = detail.ItemPackageId,
                            ReturnReasonId = detail.ReturnReasonId,
                            Quantity = detail.Quantity,
                            BonusQuantity = detail.BonusQuantity,
                            StockOutQuantity = detail.StockOutQuantity,
                            StockOutQuantityBonus = 0,
                            ExpireDate = detail.ExpireDate,
                            BatchNumber = detail.BatchNumber,
                            Price = detail.Price,
                            Value = detail.Value,
                            DiscountValue = detail.DiscountValue,
                            DiscountPercent = detail.DiscountPercent,
                            AddedDiscountValue = detail.AddedDiscountValue,
                            AddedDiscountPercent = detail.AddedDiscountPercent,
                            VatValue = detail.VatValue,
                            NetValue = detail.NetValue,
                            TotalPrice = detail.TotalPrice,
                            BonusComment = detail.BonusComment,
                            RemarksArab = detail.RemarksArab,
                            Notes = detail.Notes,
                            ActionType = "Update",
                            ActionDate = DateTime.Now,
                            UserDesc = user
                        };

                        _context.StockOutReturnDetails.Add(returnDetail);
                    }
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating stock out return request");
                throw;
            }
        }

        public async Task ApproveStockOutReturnRequest(int id, string user)
        {
            try
            {
                var header = await _context.StockOutReturnHeaders
                    .FirstOrDefaultAsync(h => h.BaseId == id);

                if (header == null)
                    throw new Exception("Stock out return not found");

                header.Status = 1; // Approved
                header.ActionType = "Approve";
                header.ActionDate = DateTime.Now;
                header.UserDesc = user;

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving stock out return request");
                throw;
            }
        }

        public async Task DeleteStockOutReturnRequest(int id)
        {
            try
            {
                var header = await _context.StockOutReturnHeaders
                    .Include(h => h.StockOutReturnDetails)
                    .FirstOrDefaultAsync(h => h.BaseId == id);

                if (header == null)
                    throw new Exception("Stock out return not found");

                _context.StockOutReturnDetails.RemoveRange(header.StockOutReturnDetails);
                _context.StockOutReturnHeaders.Remove(header);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting stock out return request");
                throw;
            }
        }

        public async Task<List<StockOutReturnIndexList>> GetStockOutReturns()
        {
            try
            {
                return await _context.StockOutReturnHeaders
                    .Include(h => h.Order)
                    .Include(h => h.Client)
                    .Include(h => h.Branch)
                    .Select(h => new StockOutReturnIndexList
                    {
                        BaseId = h.BaseId,
                        ReceiptId = h.ReceiptId,
                        OrderId = h.OrderId,
                        ClientId = h.ClientId ?? 0,
                        ClientName = h.Client != null ? h.Client.Name : "",
                        BranchName = h.Branch != null ? h.Branch.Name : "",
                        DocDate = h.DocDate,
                        Notes = h.Notes,
                        Remarks = h.Remarks,
                        TransactionTypeName = "Stock Out Return",
                        TransactionTypeId = h.TransactionTypeId,
                        RequestId = h.BaseId,
                        RequestDefId = 0,
                        Step = 0,
                        Status = h.Status,
                        UserId = h.UserDesc,
                        UserDesc = h.UserDesc,
                        Claimed = h.Claimed
                    })
                    .OrderByDescending(h => h.DocDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock out returns");
                throw;
            }
        }

        public async Task<StockOutReturnVm> GetStockOutReturnHeaderById(int id)
        {
            try
            {
                var header = await _context.StockOutReturnHeaders
                    .Include(h => h.Order)
                    .Include(h => h.Client)
                    .Include(h => h.Branch)
                    .Include(h => h.StockOutReturnDetails)
                        .ThenInclude(d => d.Item)
                    .Include(h => h.StockOutReturnDetails)
                        .ThenInclude(d => d.ItemPackage)
                    .FirstOrDefaultAsync(h => h.BaseId == id);

                if (header == null)
                    return null;

                return new StockOutReturnVm
                {
                    BaseId = header.BaseId,
                    ReceiptId = header.ReceiptId,
                    OrderId = header.OrderId,
                    ClientId = header.ClientId,
                    ClientName = header.Client?.Name,
                    BranchId = header.BranchId,
                    BranchName = header.Branch?.Name,
                    BranchStockId = header.BranchStockId,
                    TransactionTypeId = header.TransactionTypeId,
                    DocDate = header.DocDate,
                    Notes = header.Notes,
                    Remarks = header.Remarks,
                    Reference = header.Reference,
                    TotalValue = header.TotalValue,
                    TotalDiscount = header.TotalDiscount,
                    TotalAddedDiscount = header.TotalAddedDiscount,
                    VatValue = header.VatValue,
                    NetValue = header.NetValue,
                    Claimed = header.Claimed,
                    Details = header.StockOutReturnDetails.Select(d => new StockOutReturnDetailVm
                    {
                        BaseId = d.BaseId,
                        StockOutReturnHeaderId = d.StockOutReturnHeaderId,
                        Serial = d.Serial,
                        StockOutHeaderId = d.StockOutHeaderId,
                        StockOutDetailId = d.StockOutDetailId,
                        ItemId = d.ItemId,
                        ItemName = d.Item?.NameArab,
                        ItemPackageId = d.ItemPackageId,
                        PackageName = d.ItemPackage?.UnitName,
                        ReturnReasonId = d.ReturnReasonId,
                        Quantity = d.Quantity,
                        BonusQuantity = d.BonusQuantity,
                        StockOutQuantity = d.StockOutQuantity,
                        ExpireDate = d.ExpireDate,
                        BatchNumber = d.BatchNumber,
                        Price = d.Price,
                        Value = d.Value,
                        DiscountValue = d.DiscountValue,
                        DiscountPercent = d.DiscountPercent,
                        AddedDiscountValue = d.AddedDiscountValue,
                        AddedDiscountPercent = d.AddedDiscountPercent,
                        VatValue = d.VatValue,
                        NetValue = d.NetValue,
                        TotalPrice = d.TotalPrice,
                        BonusComment = d.BonusComment,
                        RemarksArab = d.RemarksArab,
                        Notes = d.Notes
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock out return by id");
                throw;
            }
        }

        public async Task<List<StockOutDetailDto>> GetSoDetailForReturn(int orderId, string userId)
        {
            try
            {
                return await _context.StockOutDetails
                    .Where(d => d.StockOutHeaderId == orderId)
                    .Include(d => d.Item)
                    .Include(d => d.ItemPackage)
                        .ThenInclude(ip => ip.Package)
                    .Select(d => new StockOutDetailDto
                    {
                        StockOutDetailId = d.BaseId,
                        StockOutHeaderId = d.StockOutHeaderId,
                        ItemId = d.ItemId,
                        ItemName = d.Item.NameArab,
                        StockOutQuantity = (int)d.Quantity,
                        ItemPackageId = d.ItemPackageId,
                        PackageName = d.ItemPackage != null ? d.ItemPackage.Package.NameArab : "",
                        Price = d.Price,
                        DiscountPercent = d.DiscountPercent,
                        DiscountValue = d.DiscountValue,
                        VatValue = d.VatValue,
                        NetValue = d.NetValue,
                        TotalValue = d.TotalValue,
                        BatchNumber = d.BatchNumber,
                        ExpireDate = d.ExpireDate
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock out details for return");
                throw;
            }
        }

        public async Task<List<StockOutDetailDto>> GetStockOutForNewStockOutReturn(int clientId, int sellOrderId)
        {
            try
            {
                return await _context.StockOutDetails
                    .Where(d => d.StockOutHeader.ClientId == clientId && d.StockOutHeaderId == sellOrderId)
                    .Include(d => d.Item)
                    .Include(d => d.ItemPackage)
                        .ThenInclude(ip => ip.Package)
                    .Select(d => new StockOutDetailDto
                    {
                        StockOutDetailId = d.BaseId,
                        StockOutHeaderId = d.StockOutHeaderId,
                        ItemId = d.ItemId,
                        ItemName = d.Item.NameArab,
                        StockOutQuantity = (int)d.Quantity,
                        ItemPackageId = d.ItemPackageId,
                        PackageName = d.ItemPackage != null ? d.ItemPackage.Package.NameArab : "",
                        Price = d.Price,
                        DiscountPercent = d.DiscountPercent,
                        DiscountValue = d.DiscountValue,
                        VatValue = d.VatValue,
                        NetValue = d.NetValue,
                        TotalValue = d.TotalValue,
                        BatchNumber = d.BatchNumber,
                        ExpireDate = d.ExpireDate
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock out for new return");
                throw;
            }
        }

        public async Task<List<StockOutReturnDetailVm>> GetStockOutReturnRequestDetails(int id)
        {
            try
            {
                return await _context.StockOutReturnDetails
                    .Where(d => d.StockOutReturnHeaderId == id)
                    .Include(d => d.Item)
                    .Include(d => d.ItemPackage)
                    .Select(d => new StockOutReturnDetailVm
                    {
                        BaseId = d.BaseId,
                        StockOutReturnHeaderId = d.StockOutReturnHeaderId,
                        Serial = d.Serial,
                        StockOutHeaderId = d.StockOutHeaderId,
                        StockOutDetailId = d.StockOutDetailId,
                        ItemId = d.ItemId,
                        ItemName = d.Item.NameArab,
                        ItemPackageId = d.ItemPackageId,
                        PackageName = d.ItemPackage != null ? d.ItemPackage.UnitName : "",
                        ReturnReasonId = d.ReturnReasonId,
                        Quantity = d.Quantity,
                        BonusQuantity = d.BonusQuantity,
                        StockOutQuantity = d.StockOutQuantity,
                        ExpireDate = d.ExpireDate,
                        BatchNumber = d.BatchNumber,
                        Price = d.Price,
                        Value = d.Value,
                        DiscountValue = d.DiscountValue,
                        DiscountPercent = d.DiscountPercent,
                        AddedDiscountValue = d.AddedDiscountValue,
                        AddedDiscountPercent = d.AddedDiscountPercent,
                        VatValue = d.VatValue,
                        NetValue = d.NetValue,
                        TotalPrice = d.TotalPrice,
                        BonusComment = d.BonusComment,
                        RemarksArab = d.RemarksArab,
                        Notes = d.Notes
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock out return details");
                throw;
            }
        }

        public async Task<int> GetAvailableQuantity(int itemId, int stockOutHeaderId)
        {
            try
            {
                var stockOutQuantity = await _context.StockOutDetails
                    .Where(d => d.ItemId == itemId && d.StockOutHeaderId == stockOutHeaderId)
                    .SumAsync(d => (int)d.Quantity);

                var returnedQuantity = await _context.StockOutReturnDetails
                    .Where(d => d.ItemId == itemId && d.StockOutHeaderId == stockOutHeaderId)
                    .SumAsync(d => d.Quantity ?? 0);

                return stockOutQuantity - returnedQuantity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating available quantity");
                throw;
            }
        }
    }
}
