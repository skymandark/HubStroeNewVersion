using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Domin;

namespace Core.ViewModels
{
    /// <summary>
    /// Main ViewModel for StockInRequest
    /// </summary>
    public class StockInRequestVm
    {
        // ========== IDENTIFICATION FIELDS ==========
        public int BaseId { get; set; }
        
        [NotMapped]
        public int ReceiptId
        {
            get => BaseId;
            set { }
        }
        
        [NotMapped]
        public int RequestId { get; set; }
        
        public int? PurchaseOrderId { get; set; }
        public int? TransferOrderId { get; set; }
        public int? StockOutHeaderId { get; set; }
        public int DocHeaderId { get; set; } = 0;
        
        [Display(Name = "كود المستند")]
        [StringLength(50, ErrorMessage = "لا يمكن أن يتعدي كود المستند 50 حرف")]
        public string DocCode { get; set; }
        
        // ========== DOCUMENT INFORMATION ==========
        [Display(Name = "تاريخ المستند")]
        [Required(ErrorMessage = "تاريخ المستند مطلوب")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        
        [Display(Name = "تاريخ الادخال")]
        [DataType(DataType.DateTime)]
        public DateTime? EntryDate { get; set; }
        
        [Display(Name = "ملاحظات")]
        [StringLength(500, ErrorMessage = "لا يمكن أن تتعدي 500 حرف")]
        public string Notes { get; set; }
        
        // ========== SUPPLIER INFORMATION ==========
        [Display(Name = "كود المورد")]
        [Required(ErrorMessage = "كود المورد مطلوب")]
        public int? SupplierId { get; set; }
        
        [Display(Name = "اسم المورد")]
        [Required(ErrorMessage = "اسم المورد مطلوب")]
        [StringLength(200, ErrorMessage = "لا يمكن أن يتعدي اسم المورد 200 حرف")]
        public string SupplierName { get; set; }
        
        public Supplier Supplier { get; set; }
        
        // ========== BRANCH & LOCATION ==========
        [Display(Name = "المخزن")]
        [Required(ErrorMessage = "المخزن مطلوب")]
        public int BranchId { get; set; }
        
        [Display(Name = "اسم المخزن")]
        [Required(ErrorMessage = "اسم المخزن مطلوب")]
        [StringLength(200, ErrorMessage = "لا يمكن أن يتعدي اسم المخزن 200 حرف")]
        public string BranchName { get; set; }
        
        public int? BranchStockId { get; set; }
        public int? ToBranchId { get; set; }
        public string ToBranchName { get; set; }
        public int? FromBranchId { get; set; }
        public string FromBranchName { get; set; }
        public IEnumerable<Branch> BranchList { get; set; }
        public IEnumerable<Branch> ToBranchList { get; set; }
        public IEnumerable<BranchStock> BranchStockList { get; set; }
        
        // ========== TRANSACTION TYPE & ORDER TYPE ==========
        [Display(Name = "نوع المعاملة")]
        [Required(ErrorMessage = "نوع المعاملة مطلوب")]
        public int TransactionTypeId { get; set; }
        
        [Display(Name = "اسم نوع المعاملة")]
        [StringLength(100, ErrorMessage = "لا يمكن أن يتعدي اسم نوع المعاملة 100 حرف")]
        public string TransactionTypeName { get; set; }
        
        public List<TransactionType> TransactionTypeList { get; set; }
        
        [Display(Name = "من أمر")]
        [Required(ErrorMessage = "نوع الأمر مطلوب")]
        [StringLength(50, ErrorMessage = "لا يمكن أن يتعدي نوع الأمر 50 حرف")]
        public string OrderType { get; set; } // "شراء" or "تحويل"
        
        public int? ShipmentTypeId { get; set; }
        public string ShipmentTypeName { get; set; }
        public List<ShipmentType> ShipmentTypeList { get; set; }
        
        // ========== PURCHASE ORDER FIELDS ==========
        [Display(Name = "أوامر الشراء")]
        public List<PurchaseOrderHeaderVm> PurchaseOrdersList { get; set; }
        
        [Display(Name = "تفاصيل أمر الشراء")]
        public List<PurchaseOrderDetailVm> PurchaseOrderDetails { get; set; }
        
        [Display(Name = "أذون الاستلام")]
        public List<StockInReceiptDetailVm> StockInReceipts { get; set; }
        
        // ========== FINANCIAL FIELDS ==========
        public decimal TotalPrice { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        
        // ========== STATUS & FLAGS ==========
        public int Status { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? InvoiceIssued { get; set; }
        public bool DirectSaveFlag { get; set; }
        public bool IsPoOrder { get; set; }
        public bool IsTransferApprove { get; set; }
        public bool Hide { get; set; }
        
        // ========== AUDIT & STATUS FIELDS ==========
        [StringLength(250, ErrorMessage = "لا يمكن أن تتعدي 250 حرف")]
        public string Remarks { get; set; }
        
        public int IdToCheck { get; set; }
        public string ActionType { get; set; }
        public DateTime ActionDate { get; set; }
        public string UserDesc { get; set; }
        
        // ========== NESTED OBJECTS ==========
        public StockInHeaderRequestVm StockInHeaderRequestVm { get; set; }
        public List<StockInDetailsRequestVm> StockInDetailsRequestVm { get; set; }
        public List<StockInDetailsRequestDto> StockInDetailsRequestDto { get; set; }
        public List<PoDetailIStockIn> PoStockIn { get; set; }
        public List<StockInTransferDetails> TransferOrderDetails { get; set; }
        public int AppSettingValue { get; set; }
    }

    /// <summary>
    /// Header Data Model for database storage
    /// </summary>
    public class StockInHeaderRequestVm
    {
        public int? PurchaseOrderId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? BranchStockId { get; set; }
        public string BranchStockName { get; set; }

        public DateTime EntryDate { get; set; }
        
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; }
        public DateTime ActionDate { get; set; }

        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalAddedDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalPrice { get; set; }

        public bool? IsDeleted { get; set; }
        public bool? Hide { get; set; }
        public bool? InvoiceIssued { get; set; }

        public string Notes { get; set; }
        public int DocHeaderId { get; set; }
        public string ActionType { get; set; }
        public string UserDesc { get; set; }
        public int RequestId { get; set; }
        public int TransactionTypeId { get; set; }
        public int? TransferOrderId { get; set; }
        public int? StockOutHeaderId { get; set; }
        
        // Legacy/Additional for compatibility if needed
        public bool DirectSaveFlag { get; set; }
        public bool IsPoOrder { get; set; }
        public bool IsTransferApprove { get; set; }
        public int JournalIdOut { get; set; }
        public int? FromBranchId { get; set; }
    }

    /// <summary>
    /// Item Details ViewModel
    /// </summary>
    public class StockInDetailsRequestVm
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }

        public int? QuantityReceived { get; set; }
        public int PurchaseOrderQuantity { get; set; }
        public int? BonusQuantity { get; set; }
        public int? BonusReceived { get; set; }

        public string BatchNumber { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? BonusExpireDate { get; set; }
        public string BonusComment { get; set; }

        public decimal Price { get; set; }
        public decimal ConsumerPrice { get; set; }

        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public decimal AddedDiscountValue { get; set; }

        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalPrice { get; set; }

        public string RemarksArab { get; set; }
        public string RemarksEng { get; set; }
        public string Notes { get; set; }

        public int? DocHeaderId { get; set; }
        public int StockInId { get; set; }
        public string ActionType { get; set; }
        public DateTime? ActionDate { get; set; }
        public string UserDesc { get; set; }
        public bool? Hide { get; set; }
    }



    /// <summary>
    /// Transfer Order Details for transfer-based stock in
    /// </summary>
    public class StockInTransferDetails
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
    /// Purchase Order Header for Stock In Selection
    /// </summary>
    public class PurchaseOrderHeaderVm
    {
        [Display(Name = "كود أمر الشراء")]
        public int PurchaseOrderId { get; set; }
        
        [Display(Name = "المورد")]
        public string SupplierName { get; set; }
        
        [Display(Name = "المخزن")]
        public string BranchName { get; set; }
        
        [Display(Name = "القيمة")]
        public decimal TotalValue { get; set; }
        
        [Display(Name = "تاريخ المستند")]
        [DataType(DataType.Date)]
        public DateTime DocDate { get; set; }
        
        [Display(Name = "تاريخ التوصيل")]
        [DataType(DataType.Date)]
        public DateTime? DeliveryDate { get; set; }
        
        public int SupplierId { get; set; }
        public int BranchId { get; set; }
    }

    /// <summary>
    /// Purchase Order Detail for Stock In
    /// </summary>
    public class PurchaseOrderDetailVm
    {
        [Display(Name = "سريال")]
        public int Serial { get; set; }
        
        [Display(Name = "كود الصنف")]
        [Required(ErrorMessage = "كود الصنف مطلوب")]
        public int ItemId { get; set; }
        
        [Display(Name = "اسم الصنف")]
        [Required(ErrorMessage = "اسم الصنف مطلوب")]
        [StringLength(200, ErrorMessage = "لا يمكن أن يتعدي اسم الصنف 200 حرف")]
        public string ItemName { get; set; }
        
        [Display(Name = "الكمية المطلوبة")]
        [Required(ErrorMessage = "الكمية المطلوبة مطلوبة")]
        [Range(1, int.MaxValue, ErrorMessage = "يجب أن تكون الكمية المطلوبة أكبر من صفر")]
        public int PurchaseOrderQuantity { get; set; }
        
        [Display(Name = "الوحدة")]
        [Required(ErrorMessage = "الوحدة مطلوبة")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي الوحدة 50 حرف")]
        public string PackageName { get; set; }
        
        [Display(Name = "السعر")]
        [Required(ErrorMessage = "السعر مطلوب")]
        [Range(0.01, double.MaxValue, ErrorMessage = "يجب أن يكون السعر أكبر من صفر")]
        public decimal Price { get; set; }
        
        [Display(Name = "الكمية المستلمة")]
        [Range(0, int.MaxValue, ErrorMessage = "يجب أن تكون الكمية المستلمة موجبة")]
        public int? QuantityReceived { get; set; }
        
        [Display(Name = "البونص")]
        [Range(0, int.MaxValue, ErrorMessage = "يجب أن يكون البونص موجباً")]
        public int? BonusQuantity { get; set; }
        
        [Display(Name = "حالة الاستلام")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي حالة الاستلام 50 حرف")]
        public string ReceiptStatus { get; set; } // "مستلم", "ناقص", "مرتجع"
        
        public int ItemPackageId { get; set; }
        public decimal ConsumerPrice { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal TotalValue { get; set; }
        public decimal VatValue { get; set; }
        public decimal NetValue { get; set; }
    }

    /// <summary>
    /// Stock In Receipt Detail for final receipt
    /// </summary>
    public class StockInReceiptDetailVm
    {
        [Display(Name = "سريال")]
        public int Serial { get; set; }
        
        [Display(Name = "كود الصنف")]
        [Required(ErrorMessage = "كود الصنف مطلوب")]
        public int ItemId { get; set; }
        
        [Display(Name = "اسم الصنف")]
        [Required(ErrorMessage = "اسم الصنف مطلوب")]
        [StringLength(200, ErrorMessage = "لا يمكن أن يتعدي اسم الصنف 200 حرف")]
        public string ItemName { get; set; }
        
        [Display(Name = "الكمية المستلمة")]
        [Required(ErrorMessage = "الكمية المستلمة مطلوبة")]
        [Range(1, int.MaxValue, ErrorMessage = "يجب أن تكون الكمية المستلمة أكبر من صفر")]
        public int QuantityReceived { get; set; }
        
        [Display(Name = "الوحدة")]
        [Required(ErrorMessage = "الوحدة مطلوبة")]
        [StringLength(50, ErrorMessage = "لا يمكن أن تتعدي الوحدة 50 حرف")]
        public string PackageName { get; set; }
        
        [Display(Name = "رقم الباتش")]
        [StringLength(100, ErrorMessage = "لا يمكن أن يتعدي رقم الباتش 100 حرف")]
        public string BatchNumber { get; set; }
        
        [Display(Name = "تاريخ الصلاحية")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ExpireDate { get; set; }
        
        [Display(Name = "ملاحظات")]
        [StringLength(500, ErrorMessage = "لا يمكن أن تتعدي الملاحظات 500 حرف")]
        public string Notes { get; set; }
        
        public int ItemPackageId { get; set; }
        public decimal Price { get; set; }
        public decimal TotalValue { get; set; }
    }



    /// <summary>
    /// Purchase Order Detail for Stock In
    /// </summary>
    public class PoDetailIStockIn
    {
        public int Serial { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameEng { get; set; }
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; }
        public int PurchaseOrderQuantity { get; set; }
        public int? QuantityReceived { get; set; }
        public int? BonusQuantity { get; set; }
        public int? BonusReceived { get; set; }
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
        public DateTime? ExpireDate { get; set; }
        public string BatchNumber { get; set; }
        public int PreviousQuantity { get; set; }
        public int RemainingQuantity { get; set; }
    }
}
