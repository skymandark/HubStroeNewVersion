using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Domin;

namespace Core.ViewModels
{
    /// <summary>
    /// ViewModel الرئيسي للاستلام المباشر - يجمع أمر الشراء والاستلام والفاتورة
    /// </summary>
    public class DirectInvoicesAndStockInVm
    {
        // معرف الطلب
        public int RequestId { get; set; }

        // الحالة والخطوة
        public int Status { get; set; } = 0; // Draft
        public int Step { get; set; } = 0; // Draft
        public string StatusName { get; set; }

        // بيانات أمر الشراء
        public PurchaseOrderHeaderRequestReault PurchaseOrderHeaderRequest { get; set; }
        public List<PurchaseOrderDetailRequestReault> PurchaseOrderDetailRequests { get; set; }

        // بيانات الاستلام
        public StockInRequestVm StockInRequestVm { get; set; }
        public List<StockInDetailsRequestVm> StockInDetailsRequestVm { get; set; }

        // بيانات الفاتورة
        public InvoiceVm InvoiceVm { get; set; }
        public List<SupplierInvoiceDetailDto> PoInvoices { get; set; }
    }

    /// <summary>
    /// بيانات رأس أمر الشراء
    /// </summary>
    public class PurchaseOrderHeaderRequestReault
    {
        public int PurchaseOrderId { get; set; }
        public string PurchaseOrderCode { get; set; }
        public DateTime DocDate { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string PaymentTerms { get; set; }
        public decimal TotalBeforeDiscount { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetTotal { get; set; }
        public string Notes { get; set; }
    }

    /// <summary>
    /// بيانات تفاصيل أمر الشراء
    /// </summary>
    public class PurchaseOrderDetailRequestReault
    {
        public int PurchaseOrderDetailId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal OrderedQuantity { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public decimal Vat { get; set; }
        public decimal NetValue { get; set; }
    }

    /// <summary>
    /// بيانات الفاتورة
    /// </summary>
    public class InvoiceVm
    {
        public int InvoiceId { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal VatAmount { get; set; }
        public decimal NetAmount { get; set; }
        public string Notes { get; set; }
        public int? DocHeaderId { get; set; }
    }

    /// <summary>
    /// تفاصيل فاتورة المورد
    /// </summary>
    public class SupplierInvoiceDetailDto
    {
        public int InvoiceDetailId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalValue { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
    }

    /// <summary>
    /// بيانات الأصناف المؤقتة
    /// </summary>
    public class DirectTempDataVm
    {
        public int? Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }

        // الكميات
        public decimal Quantity { get; set; }
        public int PackageId { get; set; }
        public string PackageName { get; set; }

        // الأسعار
        public decimal Price { get; set; }
        public decimal TotalValue { get; set; }
        public decimal TotalPrice { get; set; }

        // الخصومات
        public decimal? MainDiscountPercent { get; set; }
        public decimal? MainDiscountValue { get; set; }
        public decimal? AddedDiscountPercent { get; set; }
        public decimal? AddedDiscountValue { get; set; }

        // البونص
        public int? BonusQuantity { get; set; }
        public int? InQuantity { get; set; }
        public int? InQuantityBonus { get; set; }

        // الحسابات
        public decimal? VatValue { get; set; }
        public decimal? NetValue { get; set; }
        public decimal ValueAfterTaxes { get; set; }
        public decimal ValueAfterDeduction { get; set; }

        // التواريخ والأرقام
        public DateTime? ExpireDate { get; set; }
        public string BatchNumber { get; set; }

        // الملاحظات
        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public string Notes { get; set; }

        // التتبع
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }

        // مؤقت
        public int TempOrder { get; set; }
        public bool IsUpdate { get; set; }
    }

    /// <summary>
    /// بيانات الأصناف للعرض
    /// </summary>
    public class DirectPoItemsVm
    {
        [Display(Name = "كود الصنف")]
        public int ItemId { get; set; }

        [Display(Name = "اسم الصنف")]
        public string ItemName { get; set; }

        [Display(Name = "كود المورد")]
        public int SupplierId { get; set; }

        [Display(Name = "اسم المورد")]
        public string SupplierName { get; set; }

        // التصنيفات
        [Display(Name = "المادة الفعالة")]
        public string ActiveIngredientName { get; set; }

        [Display(Name = "القسم الرئيسى")]
        public string SectionName { get; set; }

        [Display(Name = "القسم الفرعى")]
        public string MainItemName { get; set; }

        [Display(Name = "مجموعة الصنف")]
        public string SubItemName { get; set; }

        [Display(Name = "المُصَنّع")]
        public string VendorName { get; set; }

        [Display(Name = "الشكل")]
        public string MedicineFormName { get; set; }

        // وحدات القياس
        [Display(Name = "وحده بيع")]
        public string SellMainPackageName { get; set; }

        [Display(Name = "محتوي وحده البيع")]
        public string SellSubPackageName { get; set; }

        public int BuyMainPackageId { get; set; }
        public decimal CustomerPrice { get; set; }
        public decimal EditedTotalPrice { get; set; }
        public string BuyMainPackageName { get; set; }
        public string BuySubPackageName { get; set; }
        public decimal? UnitPrice { get; set; }
        public string BuyTradeTypeName { get; set; }
        public string SellTradeTypeName { get; set; }
        public string ScientificGroupName { get; set; }
        public string Notes { get; set; }

        // خصائص خاصة
        public bool IsBatched { get; set; }
        public bool IsExpired { get; set; }

        // الكميات والأسعار
        public decimal Quantity { get; set; }
        public decimal? AddedDiscount { get; set; }
        public decimal? AddedDiscountValue { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? MainDiscount { get; set; }
        public decimal? MainDiscountValue { get; set; }
        public decimal? ItemValue { get; set; }
        public int? BonusQuantity { get; set; }
        public int? MinQuantity { get; set; }
        public bool? NoVAT { get; set; }
        public int? QuotaQuantity { get; set; }
        public bool IsPromoted { get; set; }

        // عروض خاصة
        [Display(Name = "تاريخ بداية العرض")]
        public DateTime? OfferStartDate { get; set; }

        [Display(Name = "تاريخ نهاية العرض")]
        public DateTime? OfferEndDate { get; set; }

        [Display(Name = "العرض ينتهى")]
        public DateTime? OfferEndedDate { get; set; }

        [Display(Name = "تاريخ الانتهاء")]
        public DateTime? ExpireDate { get; set; }

        public string BatchNumber { get; set; }
    }

    /// <summary>
    /// نتيجة عملية الحفظ
    /// </summary>
    public class DirectInvoicesSaveResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? StockInId { get; set; }
        public int? InvoiceId { get; set; }
        public int? RequestId { get; set; }
    }
}
