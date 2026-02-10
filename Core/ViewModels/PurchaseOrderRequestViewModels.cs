using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Core.Domin;

namespace Core.ViewModels
{
    // ViewModel الرئيسي
    public class PurchaseOrderRequestVM
    {
        public int RequestId { get; set; }
        
        // بيانات رأس أمر الشراء
        public PurchaseOrderHeaderRequest PurchaseOrderHeaderRequest { get; set; }
        
        // تفاصيل الأصناف
        public List<PurchaseOrderDetailRequest> PurchaseOrderDetailRequests { get; set; }
        
        // قوائم الاختيار
        public IEnumerable<Branch> BranchList { get; set; }
        public IEnumerable<ShipmentType> ShipmentTypeList { get; set; }
        
        // Temp Data
        public int TempOrder { get; set; }
        public int WithoutCommits { get; set; }
    }

    // رأس أمر الشراء
    public class PurchaseOrderHeaderRequest
    {
        [Display(Name = "كود المرجعى")]
        public int BaseId { get; set; }

        [Display(Name = "تاريخ المستند")]
        [DataType(DataType.Date)]
        public DateTime DocDate { get; set; }

        [Display(Name = "تاريخ الادخال")]
        public DateTime EntryDate { get; set; }

        [Display(Name = "المورد")]
        public int SupplierId { get; set; }
        
        public string SupplierName { get; set; }

        [Display(Name = "الفرع")]
        public int BranchId { get; set; }

        [Display(Name = "المخزن")]
        public int? BranchStockId { get; set; }

        [Display(Name = "طريقة الشحن")]
        public int? ShipmentTypeId { get; set; }

        [Display(Name = "تاريخ التسليم")]
        [DataType(DataType.Date)]
        public DateTime? DeliveryDate { get; set; }

        [Display(Name = "الدفع الآجل")]
        public bool CreditPayment { get; set; }

        [Display(Name = "نسبة الضريبة")]
        public decimal VatPercent { get; set; }

        [Display(Name = "تاريخ الاستحقاق")]
        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        [Display(Name = "فترة السداد")]
        public int? PaymentPeriodDays { get; set; }

        [Display(Name = "المرجع")]
        public string Reference { get; set; }

        [Display(Name = "ملاحظات")]
        public string RemarksArab { get; set; }
        
        public string RemarksEng { get; set; }

        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }

        // الحسابات المالية
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }

        // التتبع
        public int? DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
        public bool? Closed { get; set; }
        public int? StatusId { get; set; }
        public int? InvoiceId { get; set; }
        public int? CustomerId { get; set; }
    }

    // تفاصيل الأصناف
    public class PurchaseOrderDetailRequest
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }

        // الكميات
        public decimal Quantity { get; set; }
        public decimal BonusQuantity { get; set; }
        public decimal InQuantity { get; set; }
        public decimal InQuantityBonus { get; set; }

        // الأسعار
        public decimal Price { get; set; }
        public decimal TotalValue { get; set; }

        // الخصومات
        public decimal MainDiscountPercent { get; set; }
        public decimal MainDiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }

        // الحسابات
        public decimal ValueAfterDeduction { get; set; }
        public decimal ValueAfterTaxes { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }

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
        public int TempOrder { get; set; }
    }

    // نتيجة الحفظ
    public class PurchaseOrderRequestResultVM
    {
        public int RequestId { get; set; }
        public PurchaseOrderHeaderRequestResult PurchaseOrderHeaderRequest { get; set; }
        public List<PurchaseOrderDetailRequestResult> PurchaseOrderDetailRequests { get; set; }
    }

    public class PurchaseOrderHeaderRequestResult : PurchaseOrderHeaderRequest
    {
        public int? BranchClassificationId { get; set; }
        public string ReceiptId { get; set; }
        public int? RequestId { get; set; }
        public string RequestDefName { get; set; }
        public int? RequestDefId { get; set; }
        public int? Step { get; set; }
        public int? Status { get; set; }
        public string StepName { get; set; }
        public string StatusName { get; set; }
    }

    public class PurchaseOrderDetailRequestResult : PurchaseOrderDetailRequest
    {
    }

    // Temp Data Models
    public class TempDataRequest
    {
        public string Header { get; set; }
        public string Detail { get; set; }
        public int TempOrder { get; set; }
        public bool IsUpdate { get; set; }
    }
}
