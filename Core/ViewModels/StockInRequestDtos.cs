using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Core.ViewModels
{
    /// <summary>
    /// DTO لرأس اذون الاستلام مع التفاصيل
    /// </summary>
    public class StockInHeaderDto
    {
        public int RequestId { get; set; }
        public int BaseId { get; set; }
        public int ReceiptId { get; set; }
        public string DocCode { get; set; }

        // معرفات العلاقات
        public int? PurchaseOrderId { get; set; }
        public int? SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? BranchStockId { get; set; }
        public int? TransferOrderId { get; set; }
        public int? StockOutHeaderId { get; set; }

        // التواريخ
        public DateTime DocDate { get; set; }
        public DateTime EntryDate { get; set; }
        public int TransactionTypeId { get; set; }

        // القيم المالية
        public decimal TotalValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }

        // الملاحظات
        public string Notes { get; set; }

        // الحالة والعلامات
        public int Status { get; set; }
        public bool IsDeleted { get; set; }
        public bool InvoiceIssued { get; set; }

        // تدقيق
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public string ModifiedBy { get; set; }
    }

    /// <summary>
    /// DTO لتفاصيل اذون الاستلام
    /// </summary>
    public class StockInDetailsRequestDto
    {
        // التسلسل والتعريفات
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }

        // الكميات
        public int? QuantityReceived { get; set; }
        public int PurchaseOrderQuantity { get; set; }
        public int StockOutOrderQty { get; set; }
        public int? BonusQuantity { get; set; }
        public int? BonusReceived { get; set; }
        public int ReturnQuantity { get; set; }
        public int PreviousQuantity { get; set; }

        // تعليقات البونص
        public string BonusComment { get; set; }
        public DateTime? BonusExpireDate { get; set; }

        // الأسعار والخصومات
        public decimal Price { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }

        // توارخ الصلاحية والدفعات
        public DateTime? ExpireDate { get; set; }
        public int? PurchaseOrderId { get; set; }
        public string BatchNumber { get; set; }

        // الملاحظات
        public string RemarksArab { get; set; }
        public string Notes { get; set; }

        // معرفات العلاقات
        public int TransferOrderId { get; set; }
        public int StockOutHeaderId { get; set; }
        public int Quantity { get; set; }
    }

    /// <summary>
    /// DTO لتفاصيل نقل المخزون بين الفروع
    /// </summary>
    public class StockInTransferDetailsDto
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int TransferOrderId { get; set; }
        public int StockOutHeaderId { get; set; }
        public int Quantity { get; set; }
        public int InQuantity { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal CostPrice { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int? TransferReceiptId { get; set; }
        public int StockOutReceiptId { get; set; }
        public decimal TotalValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal NetValue { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
    }

    /// <summary>
    /// DTO لتفاصيل أمر الشراء للاستلام
    /// </summary>
    public class PoDetailForStockIn
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }
        public int OrderQuantity { get; set; }
        public int ReceivedQuantity { get; set; }
        public decimal Price { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
    }

    /// <summary>
    /// DTO لنتائج عرض اذونات الاستلام
    /// </summary>
    public class StockInResultVm
    {
        public int? BaseId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public bool IsPoOrder { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string ToBranchName { get; set; }
        public DateTime? EntryDate { get; set; }
        public DateTime DocDate { get; set; }
        public bool? IsDeleted { get; set; }
        public string Notes { get; set; }
        public string Reference { get; set; }
        public int RequestId { get; set; }
        public int RequestDefId { get; set; }
        public int Step { get; set; }
        public int Status { get; set; }
        public int LastStep { get; set; }
        public int LastStatus { get; set; }
        public string UserId { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? StockOutHeaderId { get; set; }
        public int TransferOrderId { get; set; }
        public string TransactionTypeName { get; set; }
        public int TransactionTypeId { get; set; }
        public int? TransferReceiptId { get; set; }
    }

    /// <summary>
    /// DTO لطلب إنشاء/تحديث اذن الاستلام
    /// </summary>
    public class CreateStockInRequestDto
    {
        [Required(ErrorMessage = "تاريخ المستند مطلوب")]
        public DateTime DocDate { get; set; }

        [Required(ErrorMessage = "نوع المعاملة مطلوب")]
        public int TransactionTypeId { get; set; }

        [Required(ErrorMessage = "المخزن مطلوب")]
        public int BranchId { get; set; }

        [Required(ErrorMessage = "فرع المخزون مطلوب")]
        public int BranchStockId { get; set; }

        public int? PurchaseOrderId { get; set; }
        public int? SupplierId { get; set; }
        public int? TransferOrderId { get; set; }
        public int? StockOutHeaderId { get; set; }

        [StringLength(1000)]
        public string Notes { get; set; }

        public List<StockInDetailLineDto> Details { get; set; }
    }

    /// <summary>
    /// DTO لتفاصيل سطر الاستلام
    /// </summary>
    public class StockInDetailLineDto
    {
        [Required]
        public int ItemId { get; set; }

        [Required]
        public int ItemPackageId { get; set; }

        public decimal? QuantityReceived { get; set; }
        public decimal? BonusReceived { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? BonusExpireDate { get; set; }
        public string BonusComment { get; set; }

        [Range(0, 100)]
        public decimal DiscountPercent { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal DiscountValue { get; set; } = 0;

        [Range(0, 100)]
        public decimal AddedDiscountPercent { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal AddedDiscountValue { get; set; } = 0;

        [StringLength(500)]
        public string Notes { get; set; }
    }

    /// <summary>
    /// DTO لاستجابة إنشاء اذن الاستلام
    /// </summary>
    public class CreateStockInResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int RequestId { get; set; }
        public int ReceiptId { get; set; }
        public string Reference { get; set; }
        public StockInHeaderDto Data { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
