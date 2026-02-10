using System;
using System.Collections.Generic;

namespace Core.ViewModels.StockOutRequestViewModels
{
    // Main ViewModels matching the specification
    public class StockOutHeaderVm
    {
        // بيانات الرأس
        public int BaseId { get; set; }
        public int ReceiptId { get; set; }
        public int? SellOrderId { get; set; }
        public int? ClientId { get; set; }
        public string ClientName { get; set; }
        public DateTime DocDate { get; set; }
        public string Notes { get; set; }
        public string Remarks { get; set; }

        // بيانات الفرع والمخزن
        public int BranchId { get; set; }
        public int BranchStockId { get; set; }
        public string BranchName { get; set; }

        // بيانات التحويل
        public int? TransferOrderId { get; set; }
        public int ToBranchId { get; set; }
        public int? ToBranchStockId { get; set; }

        // الحسابات المالية
        public decimal TotalValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }

        // القوائم
        public List<StockOutDetailVm> StockOutDetails { get; set; } = new();
        public List<CoDetailIStockOut> CoDetailIStockOuts { get; set; } = new();
        public IEnumerable<BranchDto> BranchList { get; set; } = new List<BranchDto>();
        public IEnumerable<BranchStockDto> BranchStockList { get; set; } = new List<BranchStockDto>();

        // العلامات
        public bool IsTransferOrder { get; set; }
        public bool InvoiceIssued { get; set; }
    }

    public class StockOutDetailVm
    {
        public int BaseId { get; set; }
        public int StockOutHeaderId { get; set; }
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }
        public decimal Quantity { get; set; }
        public decimal BonusQuantity { get; set; }
        public decimal Price { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? BonusExpireDate { get; set; }
        public string BatchNumber { get; set; }
        public string BonusComment { get; set; }
        public string Notes { get; set; }
    }

    public class CoDetailIStockOut
    {
        // المعرفات
        public int ReceiptId { get; set; }
        public int SellOrderId { get; set; }
        public int ItemId { get; set; }
        public int StockOutHeaderId { get; set; }
        public int Serial { get; set; }
        public int ItemPackageId { get; set; }

        // بيانات الصنف
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public string PackageName { get; set; }

        // الكميات
        public decimal? SellOrderQuantity { get; set; }
        public decimal Quantity { get; set; }
        public decimal PreviousQuantity { get; set; }
        public decimal ReturnQuantity { get; set; }
        public decimal TotalQuantities { get; set; }

        // البونص
        public decimal BonusQuantity { get; set; }
        public decimal StockOutBonusQuantity { get; set; }
        public decimal PrevBonusQuantity { get; set; }
        public string BonusComment { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? BonusExpireDate { get; set; }

        // الأسعار
        public decimal? Price { get; set; }
        public decimal ConsumerPrice { get; set; }

        // الخصومات
        public decimal? MainDiscountPercent { get; set; }
        public decimal? MainDiscountValue { get; set; }
        public decimal? AddedDiscountPercent { get; set; }
        public decimal? AddedDiscountValue { get; set; }

        // الحسابات
        public decimal TotalValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? NetValue { get; set; }

        // معلومات إضافية
        public string BatchNumber { get; set; }
        public bool NoVat { get; set; }
        public bool IsExpired { get; set; }
        public bool IsBatched { get; set; }
    }

    public class StockOutListIndex
    {
        public int BaseId { get; set; }
        public int ReceiptId { get; set; }
        public int? SellOrderId { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string BranchName { get; set; }
        public DateTime DocDate { get; set; }
        public string Notes { get; set; }
        public string TransactionTypeName { get; set; }
        public int TransactionTypeId { get; set; }
        public int? TransferOrderId { get; set; }
        public int? ToBranchId { get; set; }
        public string ToBranchName { get; set; }
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public string UserId { get; set; }
        public string UserDesc { get; set; }
    }

    public class StockOutCompare
    {
        public int StockOutHeaderId { get; set; }  // معرف رأس الإذن
        public int Serial { get; set; }            // التسلسل
        public int ItemId { get; set; }            // كود الصنف
        public decimal Quantity { get; set; }      // الكمية
        public decimal TotalPrice { get; set; }    // السعر الإجمالي
    }

    // Legacy DTOs for compatibility
    public class StockOutRequestDto
    {
        public int RequestId { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; } = DateTime.UtcNow;
        public int BranchId { get; set; }
        public int BranchStockId { get; set; }
        public int? ClientId { get; set; }
        public string ClientName { get; set; }
        public int TransactionTypeId { get; set; }
        public int? SellOrderId { get; set; }
        public int? TransferOrderId { get; set; }
        public int? ToBranch { get; set; }
        public string Notes { get; set; }
        public decimal TotalValue { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public List<StockOutDetailRequestDto> StockOutDetailRequests { get; set; }

        public List<BranchDto> Branches { get; set; } = new();
        public List<ItemDto> Items { get; set; } = new();
    }

    public class StockOutDetailRequestDto
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public decimal Quantity { get; set; }
        public decimal BonusQuantity { get; set; }
        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }
        public decimal ConsumerPrice { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int? PackageId { get; set; }
        public decimal TotalValue { get; set; }
        public decimal MainDiscountPercent { get; set; }
        public decimal MainDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
    }

    public class StockOutRequestListDto
    {
        public int RequestId { get; set; }
        public string DocCode { get; set; }
        public DateTime DocDate { get; set; }
        public string BranchName { get; set; }
        public string ClientName { get; set; }
        public string TransactionType { get; set; }
        public decimal TotalValue { get; set; }
        public string Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    // Helper DTOs
    public class BranchDto
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; }
    }

    public class BranchStockDto
    {
        public int BranchStockId { get; set; }
        public string BranchStockName { get; set; }
        public int BranchId { get; set; }
    }

    public class ItemDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
    }

    public class StockOutVm
    {
        public int RequestId { get; set; }
        public int SoId { get; set; }
        public bool IsSellOrder { get; set; }
        public bool IsTransferApprove { get; set; }
        
        public DateTime DocDate { get; set; } = DateTime.Today;
        public int BranchId { get; set; }
        public int? ClientId { get; set; }
        public string ClientName { get; set; }
        public int TransactionTypeId { get; set; }
        public int? ToBranchId { get; set; }
        public string Notes { get; set; }
        
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        
        public List<StockOutDetailRequestDto> StockOutDetailRequests { get; set; } = new();
        public List<BranchDto> Branches { get; set; } = new();
        public List<ItemDto> Items { get; set; } = new();
    }
}