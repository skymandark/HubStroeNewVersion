using System;
using System.Collections.Generic;

namespace Core.ViewModels.StockInViewModels
{
    public class StockInRequestDto
    {
        public int StockInId { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; } = DateTime.UtcNow;
        public int BranchId { get; set; }
        public int? SupplierId { get; set; }
        public string InvoiceNo { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? TransferOrderId { get; set; }
        public int? ReturnOrderId { get; set; }
        public int TransactionTypeId { get; set; } = 1;
        public int Status { get; set; } // 0 Draft, 1 Approved, 2 PendingApproval, 3 Received, 4 Rejected
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public string Remarks { get; set; }
        public string Notes { get; set; }
        public List<StockInDetailDto> StockInDetails { get; set; }

        // Lookups
        public List<SupplierDto> Suppliers { get; set; } = new();
        public List<BranchDto> Branches { get; set; } = new();
        public List<ItemDto> Items { get; set; } = new();
        public List<PackageDto> Packages { get; set; } = new();
        
        // Additional Fields
        public int? ReceiptTypeId { get; set; }
        public string PurchaseEmployee { get; set; }
    }

    public class StockInDetailDto
    {
        public int StockInDetailId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int? PackageId { get; set; }
        public string PackageName { get; set; }
        
        // Quantity Fields
        public decimal Qty { get; set; }
        public decimal BonusQuantity { get; set; }
        public decimal BonusReceived { get; set; }
        
        // Quality Control Fields
        public decimal RejectedQuantity { get; set; }
        public string RejectComment { get; set; }
        public decimal BadQuantity { get; set; }
        public string BadComment { get; set; }
        public decimal ReturnQuantity { get; set; }
        public decimal PreviousQuantity { get; set; }
        public decimal InQuantity { get; set; }
        public decimal InQuantityReceived { get; set; }
        
        // Purchase Order Fields
        public decimal PurchaseOrderQuantity { get; set; }
        
        // Pricing Fields
        public decimal Price { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal VatRate { get; set; }
        public decimal VatAmount { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalValue { get; set; }
        public decimal TotalQty { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalDiscountPercent { get; set; }
        public decimal TotalAddedDiscountPercent { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal MainDiscountValue { get; set; }
        public decimal AddedDiscountValue { get; set; }
        
        // Batch & Expiry
        public string BatchNo { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? BonusExpireDate { get; set; }
        
        // Remarks
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public string BonusComment { get; set; }
        
        // References
        public int? PurchaseOrderDetailId { get; set; }
        public int? TransferOrderDetailId { get; set; }
        public int Serial { get; set; }
        public int? IdToCheck { get; set; }
        
        // Stock Info
        public decimal AvailableStock { get; set; }
    }

    public class StockInListDto
    {
        public int StockInId { get; set; }
        public string DocCode { get; set; }
        public string PurchaseOrderCode { get; set; }
        public string SupplierName { get; set; }
        public string BranchName { get; set; }
        public DateTime DocDate { get; set; }
        public string InvoiceNo { get; set; }
        public decimal TotalValue { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
        
        // Details
        public List<StockInDetailDto> StockInDetails { get; set; }
        
        // Summary Statistics
        public int ItemCount { get; set; }
        public int ItemsReceivedCount { get; set; }
        public int BonusReceivedCount { get; set; }
        public string PurchaseEmployee { get; set; }
        public List<string> Photos { get; set; }
        
        // Financial Summary
        public decimal MainDiscountValue { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal TotalQty { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
    }

    public class SupplierDto
    {
        public int SupplierId { get; set; }
        public string Name { get; set; }
    }

    public class BranchDto
    {
        public int BranchId { get; set; }
        public string Name { get; set; }
    }

    public class ItemDto
    {
        public int ItemId { get; set; }
        public string Name { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
    }

    public class PackageDto
    {
        public int PackageId { get; set; }
        public string Name { get; set; }
    }

    public class StockInHeaderVm
    {
        // === معرفات الطلب ===
        public int RequestId { get; set; }
        public int BaseId { get; set; }
        public int ReceiptId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public string DocCode { get; set; }

        // === معلومات المورد ===
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }

        // === معلومات الفرع ===
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? BranchStockId { get; set; }

        // === التواريخ ===
        public DateTime EntryDate { get; set; }
        public DateTime DocDate { get; set; }

        // === القيم المالية ===
        public decimal TotalValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }

        // === معلومات إضافية ===
        public string Remarks { get; set; }
        public int Status { get; set; }
        public int? StatusId { get; set; }
        public string StatusName { get; set; }
    }
}