using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    /// <summary>
    /// إيصال إرجاع المخزون للمورد
    /// </summary>
    public class StockInReturnReceipt
    {
        /// <summary>
        /// المعرف الأساسي
        /// </summary>
        [Key]
        public int StockInReturnReceiptId { get; set; }

        /// <summary>
        /// رقم الإيصال
        /// </summary>
        public int ReceiptNumber { get; set; }

        /// <summary>
        /// كود رأس الإرجاع
        /// </summary>
        public int StockInReturnHeaderId { get; set; }

        /// <summary>
        /// تاريخ الإيصال
        /// </summary>
        public DateTime ReceiptDate { get; set; } = DateTime.Now;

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
        /// ملاحظات
        /// </summary>
        [MaxLength(1000)]
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// تم تحديث المخزون
        /// </summary>
        public bool InventoryUpdated { get; set; } = false;

        /// <summary>
        /// تاريخ تحديث المخزون
        /// </summary>
        public DateTime? InventoryUpdatedAt { get; set; }

        /// <summary>
        /// تم إنشاء القيد المحاسبي
        /// </summary>
        public bool JournalEntryCreated { get; set; } = false;

        /// <summary>
        /// رقم القيد المحاسبي
        /// </summary>
        public int? JournalEntryId { get; set; }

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

        [ForeignKey("SupplierId")]
        public virtual Supplier? Supplier { get; set; }

        [ForeignKey("BranchId")]
        public virtual Branch? Branch { get; set; }
    }
}
