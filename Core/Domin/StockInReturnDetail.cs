using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    /// <summary>
    /// تفاصيل إرجاع المخزون للمورد
    /// </summary>
    public class StockInReturnDetail
    {
        /// <summary>
        /// المعرف الأساسي
        /// </summary>
        [Key]
        public int StockInReturnDetailId { get; set; }

        /// <summary>
        /// كود رأس الإرجاع
        /// </summary>
        public int StockInReturnHeaderId { get; set; }

        /// <summary>
        /// المسلسل
        /// </summary>
        public int Serial { get; set; }

        /// <summary>
        /// كود الصنف
        /// </summary>
        public int ItemId { get; set; }

        /// <summary>
        /// كود البند
        /// </summary>
        public int ItemPackageId { get; set; }

        /// <summary>
        /// الكمية المستلمة الأصلية
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal QuantityReceived { get; set; }

        /// <summary>
        /// الكمية المراد إرجاعها
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal ReturnQuantity { get; set; }

        /// <summary>
        /// السعر
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        /// <summary>
        /// إجمالي القيمة
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }

        /// <summary>
        /// نسبة الخصم
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountPercent { get; set; }

        /// <summary>
        /// قيمة الخصم
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }

        /// <summary>
        /// نسبة الخصم الإضافي
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal AddedDiscountPercent { get; set; }

        /// <summary>
        /// قيمة الخصم الإضافي
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal AddedDiscountValue { get; set; }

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
        /// إجمالي السعر
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// تاريخ الانتهاء
        /// </summary>
        public DateTime? ExpireDate { get; set; }

        /// <summary>
        /// تاريخ انتهاء صلاحية البونص
        /// </summary>
        public DateTime? BonusExpireDate { get; set; }

        /// <summary>
        /// رقم التشغيلة
        /// </summary>
        [MaxLength(100)]
        public string BatchNumber { get; set; } = string.Empty;

        /// <summary>
        /// كود تفصيل الاستلام الأصلي
        /// </summary>
        public int? StockInDetailId { get; set; }

        /// <summary>
        /// كود رأس الاستلام الأصلي
        /// </summary>
        public int? StockInHeaderId { get; set; }

        /// <summary>
        /// معفى من الضريبة
        /// </summary>
        public bool NoVAT { get; set; }

        /// <summary>
        /// كمية البونص المرجعة
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal BonusQuantity { get; set; } = 0;

        /// <summary>
        /// كمية البونص المستلمة
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal StockInQuantityBonus { get; set; } = 0;

        /// <summary>
        /// الكمية السابقة المرجعة
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal PreviousQuantity { get; set; } = 0;

        /// <summary>
        /// كمية البونص السابقة المرجعة
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal PreviousQuantityBonus { get; set; } = 0;

        /// <summary>
        /// سعر المستهلك
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal ConsumerPrice { get; set; } = 0;

        /// <summary>
        /// اسم البند
        /// </summary>
        [MaxLength(200)]
        public string PackageName { get; set; } = string.Empty;

        /// <summary>
        /// كود إيصال الإرجاع
        /// </summary>
        public int? StockInReturnReceiptId { get; set; }

        /// <summary>
        /// كود إيصال أمر الشراء
        /// </summary>
        public int? PoReceiptId { get; set; }

        /// <summary>
        /// كود إيصال الاستلام
        /// </summary>
        public int? ReceiptId { get; set; }

        /// <summary>
        /// اسم الصنف بالإنجليزية
        /// </summary>
        [MaxLength(200)]
        public string ItemNameEng { get; set; } = string.Empty;

        /// <summary>
        /// ملاحظات بالعربي
        /// </summary>
        [MaxLength(500)]
        public string RemarksArab { get; set; } = string.Empty;

        /// <summary>
        /// ملاحظات
        /// </summary>
        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// تاريخ الإنشاء
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// المستخدم المنشئ
        /// </summary>
        [MaxLength(100)]
        public string CreatedBy { get; set; } = string.Empty;

        // Navigation Properties
        [ForeignKey("StockInReturnHeaderId")]
        public virtual StockInReturnHeader? StockInReturnHeader { get; set; }

        [ForeignKey("ItemId")]
        public virtual Item? Item { get; set; }

        [ForeignKey("StockInDetailId")]
        public virtual StockInDetail? StockInDetail { get; set; }
    }
}
