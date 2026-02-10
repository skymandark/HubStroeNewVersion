using System;
using System.Linq;
using Core.Domin;
using Core.Services.OrderServices;
using Core.ViewModels;
using Core.ViewModels.StockInViewModels;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.ServicesImpelemention
{
    public class StockInHeaderService : IStockInHeaderService
    {
        private readonly ApplicationDbContext _context;

        public StockInHeaderService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// استرجاع جميع رؤوس اذون الاستلام
        /// </summary>
        public IQueryable<StockInHeader> GetAll()
        {
            return _context.StockInHeaders
                .Include(h => h.Supplier)
                .Include(h => h.Branch)
                .Include(h => h.StockInDetails)
                .AsNoTracking();
        }

        /// <summary>
        /// استرجاع رأس اذن الاستلام بواسطة الكود
        /// </summary>
        public StockInHeader GetById(int id)
        {
            return _context.StockInHeaders
                .Include(h => h.Supplier)
                .Include(h => h.Branch)
                .Include(h => h.StockInDetails)
                .ThenInclude(d => d.Item)
                .FirstOrDefault(h => h.StockInId == id);
        }

        /// <summary>
        /// استرجاع بيانات اذون الاستلام بالكامل مع التفاصيل
        /// </summary>
        public IQueryable<StockInHeaderDto> GetStockIneHeaderInDetail()
        {
            return _context.StockInHeaders
                .Include(h => h.Supplier)
                .Include(h => h.Branch)
                .Include(h => h.StockInDetails)
                .Select(h => new StockInHeaderDto
                {
                    RequestId = h.StockInId,
                    BaseId = h.StockInId,
                    ReceiptId = h.StockInId,
                    DocCode = h.DocCode,
                    PurchaseOrderId = h.PurchaseOrderId,
                    SupplierId = h.SupplierId ?? 0,
                    SupplierName = h.Supplier != null ? h.Supplier.Name : "",
                    BranchId = h.BranchId,
                    BranchName = h.Branch != null ? h.Branch.Name_Arab : "",
                    BranchStockId = h.BranchStockId ?? 0,
                    EntryDate = h.EntryDate,
                    DocDate = h.DocDate,
                    TransactionTypeId = h.TransactionTypeId ?? 0,
                    TotalValue = h.TotalValue,
                    TotalDiscount = h.TotalDiscount,
                    TotalAddedDiscount = h.TotalAddedDiscount,
                    VatValue = h.VatValue,
                    NetValue = h.NetValue,
                    TotalPrice = h.TotalPrice,
                    Notes = h.Notes,
                    Status = h.Status,
                    IsDeleted = h.IsDeleted,
                    InvoiceIssued = h.InvoiceIssued,
                    CreatedAt = h.CreatedAt,
                    CreatedBy = h.CreatedBy,
                    ModifiedAt = h.ModifiedAt,
                    ModifiedBy = h.ModifiedBy
                })
                .AsNoTracking();
        }

        /// <summary>
        /// استرجاع رأس اذن الاستلام بواسطة كود الطلب مع التحويل إلى ViewModel
        /// </summary>
        public StockInRequestVm GetRequestHeader(int id)
        {
            var header = GetById(id);
            if (header == null) return null;

            return new StockInRequestVm
            {
                RequestId = header.StockInId,
                BaseId = header.StockInId,
                ReceiptId = header.StockInId,
                PurchaseOrderId = header.PurchaseOrderId,
                SupplierId = header.SupplierId,
                SupplierName = header.Supplier?.Name,
                BranchId = header.BranchId,
                BranchName = header.Branch?.Name_Arab,
                BranchStockId = header.BranchStockId,
                DocDate = header.DocDate,
                EntryDate = header.EntryDate,
                TransactionTypeId = header.TransactionTypeId ?? 1,
                Notes = header.Notes,
                TotalValue = header.TotalValue,
                TotalDiscount = header.TotalDiscount,
                TotalAddedDiscount = header.TotalAddedDiscount,
                VatValue = header.VatValue,
                NetValue = header.NetValue,
                TotalPrice = header.TotalPrice,
                TransferOrderId = header.TransferOrderId,
                StockOutHeaderId = header.StockOutHeaderId,
                IsDeleted = header.IsDeleted,
                InvoiceIssued = header.InvoiceIssued,
                DirectSaveFlag = header.DirectSaveFlag,
                IsPoOrder = header.IsPoOrder,
                IsTransferApprove = header.IsTransferApprove,
                ActionType = header.ActionType,
                ActionDate = header.ActionDate ?? DateTime.UtcNow,
                UserDesc = header.UserDesc
            };
        }

        /// <summary>
        /// استرجاع رأس اذن الاستلام المباشر
        /// </summary>
        public StockInRequestVm GetDirectRequestHeader(int id)
        {
            return GetRequestHeader(id);
        }

        /// <summary>
        /// استرجاع رؤوس الاستلام المباشر للمستخدم
        /// </summary>
        public IQueryable<StockInHeaderVm> GetDirectStockInHeader(string userId)
        {
            return _context.StockInHeaders
                .Where(h => h.DirectSaveFlag && h.CreatedBy == userId)
                .Include(h => h.Supplier)
                .Include(h => h.Branch)
                .Select(h => new StockInHeaderVm
                {
                    RequestId = h.StockInId,
                    BaseId = h.StockInId,
                    ReceiptId = h.StockInId,
                    DocCode = h.DocCode,
                    SupplierId = h.SupplierId ?? 0,
                    SupplierName = h.Supplier != null ? h.Supplier.Name : "",
                    BranchId = h.BranchId,
                    BranchName = h.Branch != null ? h.Branch.Name_Arab : "",
                    EntryDate = h.EntryDate,
                    DocDate = h.DocDate,
                    TotalValue = h.TotalValue,
                    TotalDiscount = h.TotalDiscount,
                    VatValue = h.VatValue,
                    NetValue = h.NetValue,
                    TotalPrice = h.TotalPrice,
                    Remarks = h.Notes,
                    Status = h.Status,
                    StatusName = h.Status == 0 ? "مسودة" : h.Status == 1 ? "معتمد" : h.Status == 2 ? "قيد الاعتماد" : "مستلم"
                })
                .AsNoTracking();
        }

        /// <summary>
        /// إضافة رأس اذن استلام جديد
        /// </summary>
        public void Add(StockInHeader header)
        {
            header.CreatedAt = DateTime.UtcNow;
            _context.StockInHeaders.Add(header);
            _context.SaveChanges();
        }

        /// <summary>
        /// تحديث رأس اذن الاستلام
        /// </summary>
        public void Update(StockInHeader header)
        {
            header.ModifiedAt = DateTime.UtcNow;
            _context.Entry(header).State = EntityState.Modified;
            _context.SaveChanges();
        }

        /// <summary>
        /// حذف رأس اذن الاستلام
        /// </summary>
        public void Delete(StockInHeader header)
        {
            _context.StockInHeaders.Remove(header);
            _context.SaveChanges();
        }

        /// <summary>
        /// حفظ التغييرات
        /// </summary>
        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
