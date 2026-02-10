using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    /// <summary>
    /// رأس إرجاع المخزون للمورد
    /// </summary>
    public class StockInReturnHeader
    {
        /// <summary>
        /// المعرف الأساسي
        /// </summary>
        [Key]
        public int StockInReturnHeaderId { get; set; }

        /// <summary>
        /// كود الإرجاع
        /// </summary>
        public int? BaseId { get; set; }

        /// <summary>
        /// كود المورد
        /// </summary>
        public int SupplierId { get; set; }

        /// <summary>
        /// كود الفرع
        /// </summary>
        public int BranchId { get; set; }

        /// <summary>
        /// كود المخزن
        /// </summary>
        public int BranchStockId { get; set; }

        /// <summary>
        /// تاريخ المستند
        /// </summary>
        public DateTime DocDate { get; set; }

        /// <summary>
        /// تاريخ الإدخال
        /// </summary>
        public DateTime EntryDate { get; set; } = DateTime.Now;

        /// <summary>
        /// كود سبب الإرجاع
        /// </summary>
        public int ReturnReasonId { get; set; }

        /// <summary>
        /// المرجع
        /// </summary>
        [MaxLength(200)]
        public string Reference { get; set; } = string.Empty;

        /// <summary>
        /// كود أمر الشراء المرتبط
        /// </summary>
        public int? PurchaseOrderHeaderId { get; set; }

        /// <summary>
        /// إجمالي السعر
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// إجمالي الخصم
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDiscount { get; set; }

        /// <summary>
        /// إجمالي الخصم الإضافي
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAddedDiscount { get; set; }

        /// <summary>
        /// إجمالي القيمة
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }

        /// <summary>
        /// قيمة الضريبة
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal VatValue { get; set; }

        /// <summary>
        /// صافي القيمة
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }

        /// <summary>
        /// الحالة
        /// 0 = مسودة
        /// 1 = قيد المراجعة
        /// 2 = تمت الموافقة
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// ملاحظات
        /// </summary>
        [MaxLength(1000)]
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// محذوف
        /// </summary>
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// مغلق/مكتمل
        /// </summary>
        public bool IsClosed { get; set; } = false;

        /// <summary>
        /// تم المطالبة بالتعويض
        /// </summary>
        public bool Claimed { get; set; } = false;

        /// <summary>
        /// كود إيصال الإرجاع
        /// </summary>
        public int? StockInReturnReceiptId { get; set; }

        /// <summary>
        /// نسبة الضريبة
        /// </summary>
        [Column(TypeName = "decimal(5,2)")]
        public decimal VatPercent { get; set; } = 15;

        /// <summary>
        /// ملاحظات إضافية
        /// </summary>
        [MaxLength(1000)]
        public string Remarks { get; set; } = string.Empty;

        /// <summary>
        /// تاريخ الإنشاء
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// المستخدم المنشئ
        /// </summary>
        [MaxLength(100)]
        public string CreatedBy { get; set; } = string.Empty;

        /// <summary>
        /// تاريخ التعديل
        /// </summary>
        public DateTime? ModifiedAt { get; set; }

        /// <summary>
        /// المستخدم المعدل
        /// </summary>
        [MaxLength(100)]
        public string ModifiedBy { get; set; } = string.Empty;

        // Navigation Properties
        [ForeignKey("SupplierId")]
        public virtual Supplier? Supplier { get; set; }

        [ForeignKey("BranchId")]
        public virtual Branch? Branch { get; set; }

        [ForeignKey("ReturnReasonId")]
        public virtual ReturnReason? ReturnReason { get; set; }

        [ForeignKey("PurchaseOrderHeaderId")]
        public virtual PurchaseOrderHeader? PurchaseOrderHeader { get; set; }

        [ForeignKey("StockInReturnReceiptId")]
        public virtual StockInReturnReceipt? StockInReturnReceipt { get; set; }

        public virtual ICollection<StockInReturnDetail> StockInReturnDetails { get; set; } = new List<StockInReturnDetail>();
        
        public virtual ICollection<SupplierClaim> SupplierClaims { get; set; } = new List<SupplierClaim>();
    }
}
