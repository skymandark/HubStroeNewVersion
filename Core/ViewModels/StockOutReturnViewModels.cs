using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.ViewModels.StockOutReturnViewModels
{
    public class StockOutReturnVm
    {
        // بيانات الرأس
        public int BaseId { get; set; }
        public int RequestId { get => BaseId; set => BaseId = value; }
        public int StockOutReturnId { get => BaseId; set => BaseId = value; }
        public int ReceiptId { get; set; }
        public int? OrderId { get; set; }
        public int ReturnOrderId { get => OrderId ?? 0; set => OrderId = value; }
        public int? ClientId { get; set; }
        public string? ClientName { get; set; }
        public DateTime DocDate { get; set; }
        public string? Notes { get; set; }
        public string? Remarks { get; set; }
        public string? Reference { get; set; }
        public int TransactionTypeId { get; set; }
        
        // بيانات الفرع والمخزن
        public int BranchId { get; set; }
        public int? BranchStockId { get; set; }
        public string? BranchName { get; set; }
        
        // الحسابات المالية
        public decimal TotalValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        
        // العلامات
        public bool Claimed { get; set; }
        public bool? IsDeleted { get; set; }
        
        // القوائم
        public List<StockOutReturnDetailVm> StockOutReturnDetails { get; set; } = new();
        
        // Alias for backward compatibility
        [NotMapped]
        public List<StockOutReturnDetailVm> Details
        {
            get => StockOutReturnDetails;
            set => StockOutReturnDetails = value;
        }
        
        public IEnumerable<BranchDto>? BranchList { get; set; }
        public IEnumerable<BranchStockDto>? BranchStockList { get; set; }
        public IEnumerable<TransactionTypeDto>? TransactionTypeList { get; set; }
    }
    public class StockOutReturnRequestDto : StockOutReturnVm { }

    public class StockOutReturnDetailVm
    {
        // المعرفات
        public int BaseId { get; set; }
        public int StockOutReturnDetailId { get => BaseId; set => BaseId = value; }
        public int ReturnOrderDetailId { get => BaseId; set => BaseId = value; }
        public int StockOutReturnHeaderId { get; set; }
        public int Serial { get; set; }
        
        // العلاقات
        public int? StockOutHeaderId { get; set; }
        public int? StockOutDetailId { get; set; }
        public int StockOutReceiptId { get; set; }
        
        // بيانات الصنف
        public int ItemId { get; set; }
        public string? ItemName { get; set; }
        public string? ItemNameEng { get; set; }
        public int ItemPackageId { get; set; }
        public string? PackageName { get; set; }
        public int? ReturnReasonId { get; set; }
        
        // الكميات
        public int? Quantity { get; set; }           // الكمية المرتجعة
        public int? Qty { get => Quantity; set => Quantity = value; }
        public int? BonusQuantity { get; set; }     // البونص المرتجع
        public int StockOutQuantity { get; set; }   // الكمية الأصلية
        public int OrderQty { get => StockOutQuantity; set => StockOutQuantity = value; }
        public int StockOutQuantityBonus { get; set; } // البونص الأصلي
        public int PreviousQuantity { get; set; }   // المرتجع السابق
        public int PreviouslyExecutedQty { get => PreviousQuantity; set => PreviousQuantity = value; }
        public int PreviousQuantityBonus { get; set; } // البونص المرتجع سابقاً
        public int RemainingQty { get => StockOutQuantity - PreviousQuantity; }
        
        // التواريخ والأرقام
        public DateTime? ExpireDate { get; set; }  // تاريخ انتهاء الصلاحية
        public DateTime? ExpiryDate { get => ExpireDate; set => ExpireDate = value; }
        public string? BatchNumber { get; set; }     // رقم التشغيلة
        public string? BatchNo { get => BatchNumber; set => BatchNumber = value; }
        
        // الأسعار والحسابات
        public decimal Price { get; set; }          // سعر الوحدة
        public decimal Value { get; set; }          // القيمة
        public decimal TotalValue { get => Value; set => Value = value; }
        public decimal DiscountValue { get; set; }  // قيمة الخصم
        public decimal DiscountPercent { get; set; } // نسبة الخصم
        public decimal AddedDiscountValue { get; set; } // قيمة الخصم الإضافي
        public decimal AddedDiscountPercent { get; set; } // نسبة الخصم الإضافي
        public decimal VatValue { get; set; }      // قيمة الضريبة
        public decimal NetValue { get; set; }      // صافي القيمة
        public decimal TotalPrice { get; set; }    // السعر الإجمالي
        
        // الملاحظات
        public string? BonusComment { get; set; }
        public string? RemarksArab { get; set; }
        public string? Remarks { get => RemarksArab; set => RemarksArab = value; }
        public string? Notes { get; set; }
    }

    public class StockOutReturnIndexList
    {
        public int BaseId { get; set; }
        public int StockOutReturnId { get => BaseId; set => BaseId = value; }
        public int ReceiptId { get; set; }
        public int? OrderId { get; set; }
        public int ClientId { get; set; }
        public string? ClientName { get; set; }
        public string? BranchName { get; set; }
        public DateTime DocDate { get; set; }
        public string? Notes { get; set; }
        public string? Remarks { get; set; }
        public string? TransactionTypeName { get; set; }
        public int TransactionTypeId { get; set; }
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public string? UserId { get; set; }
        public string? UserDesc { get; set; }
        public bool Claimed { get; set; }
    }

    // Alias for backward compatibility
    public class StockOutReturnListDto : StockOutReturnIndexList { }

    public class ReturnOrderForStockOutDto
    {
        public int ReturnOrderId { get; set; }
        public int OrderId { get; set; }
        public string? DocCode { get; set; }
        public string? OrderNumber { get; set; }
        public DateTime? OrderDate { get; set; }
        public int ClientId { get; set; }
        public string? ClientName { get; set; }
        public string? SupplierName { get; set; }
        public int BranchId { get; set; }
        public string? BranchName { get; set; }
        public List<StockOutReturnDetailVm> Details { get; set; } = new();
    }

    public class StockOutDetailDto
    {
        // بيانات الصنف
        public int ItemId { get; set; }
        public int? StockOutDetailId { get; set; }
        public int? StockOutHeaderId { get; set; }
        public string? ItemName { get; set; }
        public string? ItemNameEng { get; set; }
        public int StockOutReturnHeaderId { get; set; }
        public int ItemPackageId { get; set; }
        public string? PackageName { get; set; }
        
        // الكميات
        public int StockOutQuantity { get; set; }
        public int PreviousQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public int PreviousQuantityBonus { get; set; }
        
        // التواريخ والأرقام
        public DateTime? ExpireDate { get; set; }
        public string? BatchNumber { get; set; }
        
        // الأسعار
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class BranchDto
    {
        public int BranchId { get; set; }
        public string? Name { get; set; }
    }

    public class BranchStockDto
    {
        public int BranchStockId { get; set; }
        public string? Name { get; set; }
    }

    public class TransactionTypeDto
    {
        public int TransactionTypeId { get; set; }
        public string? Name { get; set; }
    }
}