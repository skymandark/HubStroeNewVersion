using System;
using System.Collections.Generic;
using System.Linq;
using Core.Domin;
using Core.Services.ItemServices;
using Core.ViewModels.ItemViewModels;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.ServicesImpelemention
{
    public class ItemCurrentBalanceService : IItemCurrentBalanceService
    {
        private readonly ApplicationDbContext _context;

        public ItemCurrentBalanceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<ItemCurrentBalanceViewModel> GetItemCurrentBalancesForStockReport()
        {
            return _context.Set<ItemCurrentBalance>()
                .Where(x => !x.IsDeleted)
                .Select(x => new ItemCurrentBalanceViewModel
                {
                    ItemCurrentBalanceId = x.ItemCurrentBalanceId,
                    ItemId = x.ItemId,
                    ItemName = x.Item.NameEng,
                    BranchId = x.BranchId,
                    BranchName = x.Branch.Name,
                    CurrentQuantity = x.CurrentQuantity,
                    CurrentCost = x.CurrentCost,
                    CurrentPrice = x.CurrentPrice,
                    TotalValue = x.TotalValue,
                    LastMovementDate = x.LastMovementDate
                });
        }

        public IQueryable<ItemCurrentBalanceViewModel> GetItemOpenBalanceForStockOut()
        {
            return GetItemCurrentBalancesForStockReport().Where(x => x.CurrentQuantity > 0);
        }

        public void UpdateItemBalance(int itemId, int branchId, decimal quantity, decimal cost, decimal price)
        {
            var balance = _context.Set<ItemCurrentBalance>()
                .FirstOrDefault(x => x.ItemId == itemId && x.BranchId == branchId && !x.IsDeleted);

            if (balance == null)
            {
                balance = new ItemCurrentBalance
                {
                    ItemId = itemId,
                    BranchId = branchId,
                    CurrentQuantity = quantity,
                    CurrentCost = cost,
                    CurrentPrice = price,
                    CreatedBy = "System",
                    CreatedAt = DateTime.UtcNow
                };
                _context.Set<ItemCurrentBalance>().Add(balance);
            }
            else
            {
                balance.CurrentQuantity = quantity;
                balance.CurrentCost = cost;
                balance.CurrentPrice = price;
                balance.ModifiedAt = DateTime.UtcNow;
                balance.LastMovementDate = DateTime.UtcNow;
            }

            _context.SaveChanges();
        }

        public void UpdatePricesInCurrentBalance(int itemId, decimal newPrice, decimal newCost)
        {
            var balances = _context.Set<ItemCurrentBalance>()
                .Where(x => x.ItemId == itemId && !x.IsDeleted)
                .ToList();

            foreach (var balance in balances)
            {
                balance.CurrentPrice = newPrice;
                balance.CurrentCost = newCost;
                balance.ModifiedAt = DateTime.UtcNow;
            }

            _context.SaveChanges();
        }

        public ItemCurrentBalanceViewModel GetBalanceForItem(int itemId, int branchId)
        {
            return GetItemCurrentBalancesForStockReport()
                .FirstOrDefault(x => x.ItemId == itemId && x.BranchId == branchId);
        }

        public void DeductFromBalance(int itemId, int branchId, decimal quantity)
        {
            var balance = _context.Set<ItemCurrentBalance>()
                .FirstOrDefault(x => x.ItemId == itemId && x.BranchId == branchId && !x.IsDeleted);

            if (balance != null)
            {
                balance.CurrentQuantity -= quantity;
                balance.LastMovementDate = DateTime.UtcNow;
                balance.ModifiedAt = DateTime.UtcNow;
                _context.SaveChanges();
            }
        }

        public void TransferItemBalance(int itemId, int fromBranchId, int toBranchId, decimal quantity)
        {
            DeductFromBalance(itemId, fromBranchId, quantity);

            var toBalance = _context.Set<ItemCurrentBalance>()
                .FirstOrDefault(x => x.ItemId == itemId && x.BranchId == toBranchId && !x.IsDeleted);

            if (toBalance != null)
            {
                toBalance.CurrentQuantity += quantity;
                toBalance.LastMovementDate = DateTime.UtcNow;
            }

            _context.SaveChanges();
        }
    }
}
