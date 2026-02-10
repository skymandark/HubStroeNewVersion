using System;
using System.Collections.Generic;
using System.Linq;
using Core.Domin;
using Core.Services.OrderServices;
using Core.ViewModels;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.ServicesImpelemention
{
    public class StockInDetailService : IStockInDetailService
    {
        private readonly ApplicationDbContext _context;

        public StockInDetailService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// استرجاع جميع تفاصيل اذون الاستلام
        /// </summary>
        public IQueryable<StockInDetail> GetAll()
        {
            return _context.StockInDetails
                .Include(d => d.Item)
                .Include(d => d.StockInHeader)
                .AsNoTracking();
        }

        /// <summary>
        /// استرجاع تفاصيل اذن استلام معين
        /// </summary>
        public IQueryable<StockInDetail> GetByStockInId(int stockInId)
        {
            return _context.StockInDetails
                .Where(d => d.StockInId == stockInId)
                .Include(d => d.Item)
                .AsNoTracking();
        }

        /// <summary>
        /// استرجاع تفاصيل اذن الاستلام بالكامل
        /// </summary>
        public IQueryable<StockInDetailsRequestDto> GetStockInRequestDetails(int id)
        {
            return _context.StockInDetails
                .Where(d => d.StockInId == id)
                .Include(d => d.Item)
                .Select(d => new StockInDetailsRequestDto
                {
                    Serial = d.Serial,
                    ItemId = d.ItemId,
                    ItemName = d.Item != null ? d.Item.NameArab : "",
                    ItemNameEng = d.Item != null ? d.Item.NameEng : "",
                    ItemPackageId = d.ItemPackageId ?? 0,
                    PackageName = _context.ItemPackages
                        .Where(ip => ip.ItemPackageId == d.ItemPackageId)
                        .Select(ip => ip.Package != null ? ip.Package.NameArab : "")
                        .FirstOrDefault() ?? "",
                    QuantityReceived = (int?)d.QuantityReceived,
                    PurchaseOrderQuantity = (int)d.PurchaseOrderQuantity,
                    BonusQuantity = (int?)d.BonusReceived,
                    BonusReceived = (int?)d.BonusReceived,
                    BonusComment = d.BonusComment,
                    BonusExpireDate = d.BonusExpireDate,
                    Price = d.Price,
                    ConsumerPrice = d.ConsumerPrice,
                    DiscountPercent = d.DiscountPercent,
                    DiscountValue = d.DiscountValue,
                    AddedDiscountPercent = d.AddedDiscountPercent,
                    AddedDiscountValue = d.AddedDiscountValue,
                    TotalValue = d.TotalValue,
                    VatValue = d.VatValue,
                    NetValue = d.NetValue,
                    TotalPrice = d.TotalPrice,
                    ExpireDate = d.ExpireDate,
                    BatchNumber = d.BatchNumber,
                    Notes = d.Notes,
                    RemarksArab = d.RemarksArab
                })
                .AsNoTracking();
        }

        /// <summary>
        /// استرجاع تفاصيل اذن الاستلام المباشر
        /// </summary>
        public IQueryable<StockInDetailsRequestDto> GetDirectStockInRequestDetails(int requestId)
        {
            return _context.StockInDetails
                .Where(d => d.StockInId == requestId)
                .Include(d => d.Item)
                .Select(d => new StockInDetailsRequestDto
                {
                    Serial = d.Serial,
                    ItemId = d.ItemId,
                    ItemName = d.Item != null ? d.Item.NameArab : "",
                    ItemNameEng = d.Item != null ? d.Item.NameEng : "",
                    ItemPackageId = d.ItemPackageId ?? 0,
                    PackageName = _context.ItemPackages
                        .Where(ip => ip.ItemPackageId == d.ItemPackageId)
                        .Select(ip => ip.Package != null ? ip.Package.NameArab : "")
                        .FirstOrDefault() ?? "",
                    QuantityReceived = (int?)d.QuantityReceived,
                    PurchaseOrderQuantity = (int)d.PurchaseOrderQuantity,
                    BonusQuantity = (int?)d.BonusReceived,
                    BonusReceived = (int?)d.BonusReceived,
                    BonusComment = d.BonusComment,
                    BonusExpireDate = d.BonusExpireDate,
                    Price = d.Price,
                    ConsumerPrice = d.ConsumerPrice,
                    DiscountPercent = d.DiscountPercent,
                    DiscountValue = d.DiscountValue,
                    AddedDiscountPercent = d.AddedDiscountPercent,
                    AddedDiscountValue = d.AddedDiscountValue,
                    TotalValue = d.TotalValue,
                    VatValue = d.VatValue,
                    NetValue = d.NetValue,
                    TotalPrice = d.TotalPrice,
                    ExpireDate = d.ExpireDate,
                    BatchNumber = d.BatchNumber,
                    Notes = d.Notes,
                    RemarksArab = d.RemarksArab
                })
                .AsNoTracking();
        }

        /// <summary>
        /// استرجاع تفاصيل اذن الاستلام للتعديل
        /// </summary>
        public IQueryable<DirectTempDataVm> GetStockInDetailForEdit(int stockInId, string userId)
        {
            return _context.DirectTempDatas
                .Where(t => t.DocHeaderId == stockInId && t.UserId == userId)
                .Select(t => new DirectTempDataVm
                {
                    ItemId = t.ItemId,
                    ItemName = t.ItemName,
                    PackageId = t.PackageId,
                    PackageName = t.PackageName,
                    Quantity = t.Quantity,
                    BonusQuantity = t.BonusQuantity ?? 0,
                    BatchNumber = t.BatchNumber,
                    ExpireDate = t.ExpireDate,
                    Price = t.Price,
                    MainDiscountPercent = t.MainDiscountPercent ?? 0,
                    MainDiscountValue = t.MainDiscountValue ?? 0,
                    AddedDiscountPercent = t.AddedDiscountPercent ?? 0,
                    AddedDiscountValue = t.AddedDiscountValue ?? 0,
                    TotalValue = t.TotalValue,
                    VatValue = t.VatValue ?? 0,
                    NetValue = t.NetValue ?? 0,
                    TotalPrice = t.TotalPrice,
                    TempOrder = t.TempOrder
                })
                .AsNoTracking();
        }

        /// <summary>
        /// الحصول على تفاصيل أمر الشراء لإنشاء اذن استلام
        /// </summary>
        public List<PoDetailForStockIn> GetPoDetailForStockIns(int purchaseOrderId, string UserId)
        {
            return _context.PurchaseOrderDetails
                .Where(p => p.PurchaseOrderId == purchaseOrderId)
                .Include(p => p.Item)
                .Include(p => p.Unit)
                .Select(p => new PoDetailForStockIn
                {
                    Serial = 0,
                    ItemId = p.ItemId,
                    ItemName = p.Item != null ? p.Item.NameArab : "",
                    ItemPackageId = p.UnitId,
                    PackageName = p.Unit != null ? p.Unit.UnitName : "",
                    OrderQuantity = (int)p.OrderedQuantity,
                    ReceivedQuantity = 0,
                    Price = p.Price,
                    ConsumerPrice = 0,
                    DiscountPercent = 0,
                    DiscountValue = p.Discount
                })
                .ToList();
        }

        /// <summary>
        /// الحصول على تفاصيل أمر الشراء للتعديل
        /// </summary>
        public List<PoDetailForStockIn> GetPoDetailForEditStockIn(int purchaseOrderId, int requestId, string userId)
        {
            var existingDetails = _context.StockInDetails
                .Where(d => d.StockInId == requestId)
                .ToList();

            return _context.PurchaseOrderDetails
                .Where(p => p.PurchaseOrderId == purchaseOrderId)
                .Include(p => p.Item)
                .Include(p => p.Unit)
                .Select(p => new PoDetailForStockIn
                {
                    Serial = 0,
                    ItemId = p.ItemId,
                    ItemName = p.Item != null ? p.Item.NameArab : "",
                    ItemPackageId = p.UnitId,
                    PackageName = p.Unit != null ? p.Unit.UnitName : "",
                    OrderQuantity = (int)p.OrderedQuantity,
                    ReceivedQuantity = existingDetails
                        .Where(d => d.ItemId == p.ItemId)
                        .Sum(d => (int)d.QuantityReceived),
                    Price = p.Price,
                    ConsumerPrice = 0,
                    DiscountPercent = 0,
                    DiscountValue = p.Discount
                })
                .ToList();
        }

        /// <summary>
        /// التحقق من اكتمال استلام أمر الشراء
        /// </summary>
        public bool IsPoReceivedCompleted(int purchaseOrderId)
        {
            var poDetails = _context.PurchaseOrderDetails
                .Where(p => p.PurchaseOrderId == purchaseOrderId)
                .ToList();

            foreach (var detail in poDetails)
            {
                var receivedQty = _context.StockInDetails
                    .Where(d => d.PurchaseOrderDetailId == detail.PurchaseOrderDetailId)
                    .Sum(d => d.QuantityReceived);

                if (receivedQty < detail.OrderedQuantity)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// التحقق من اكتمال استلام تفاصيل معينة
        /// </summary>
        public bool IsStockInReceivedCompleted(int? purchaseOrderId, List<StockInDetailsRequestVm> modelList, string UserId)
        {
            if (!purchaseOrderId.HasValue) return true;

            var poDetails = _context.PurchaseOrderDetails
                .Where(p => p.PurchaseOrderId == purchaseOrderId.Value)
                .ToList();

            foreach (var poDetail in poDetails)
            {
                var receivedQty = modelList
                    .Where(m => m.ItemId == poDetail.ItemId)
                    .Sum(m => m.QuantityReceived.GetValueOrDefault());

                if (receivedQty > poDetail.OrderedQuantity)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// إضافة تفاصيل اذن استلام جديد
        /// </summary>
        public void Add(StockInDetail detail)
        {
            detail.CreatedAt = DateTime.UtcNow;
            _context.StockInDetails.Add(detail);
            _context.SaveChanges();
        }

        /// <summary>
        /// تحديث تفاصيل اذن الاستلام
        /// </summary>
        public void Update(StockInDetail detail)
        {
            detail.ModifiedAt = DateTime.UtcNow;
            _context.Entry(detail).State = EntityState.Modified;
            _context.SaveChanges();
        }

        /// <summary>
        /// حذف تفاصيل اذن استلام
        /// </summary>
        public void Delete(StockInDetail detail)
        {
            _context.StockInDetails.Remove(detail);
            _context.SaveChanges();
        }
    }
}
