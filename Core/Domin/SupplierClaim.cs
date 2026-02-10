using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    /// <summary>
    /// مطالبات الموردين
    /// </summary>
    public class SupplierClaim
    {
        /// <summary>
        /// المعرف الأساسي
        /// </summary>
        [Key]
        public int SupplierClaimId { get; set; }

        /// <summary>
        /// رقم المطالبة
        /// </summary>
        public int ClaimNumber { get; set; }

        /// <summary>
        /// كود رأس الإرجاع
        /// </summary>
        public int StockInReturnHeaderId { get; set; }

        /// <summary>
        /// كود المورد
        /// </summary>
        public int SupplierId { get; set; }

        /// <summary>
        /// تاريخ المطالبة
        /// </summary>
        public DateTime ClaimDate { get; set; } = DateTime.Now;

        /// <summary>
        /// قيمة المطالبة
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal ClaimAmount { get; set; }

        /// <summary>
        /// نوع المطالبة
        /// 1 = استرجاع مالي
        /// 2 = استبدال بضاعة
        /// 3 = خصم على فواتير قادمة
        /// </summary>
        public int ClaimType { get; set; }

        /// <summary>
        /// حالة المطالبة
        /// 0 = جديدة
        /// 1 = قيد المراجعة
        /// 2 = موافقة المورد
        /// 3 = مرفوضة
        /// 4 = مكتملة
        /// </summary>
        public int ClaimStatus { get; set; }

        /// <summary>
        /// سبب المطالبة
        /// </summary>
        [MaxLength(500)]
        public string ClaimReason { get; set; } = string.Empty;

        /// <summary>
        /// رد المورد
        /// </summary>
        [MaxLength(1000)]
        public string SupplierResponse { get; set; } = string.Empty;

        /// <summary>
        /// تاريخ رد المورد
        /// </summary>
        public DateTime? SupplierResponseDate { get; set; }

        /// <summary>
        /// القيمة المعتمدة
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ApprovedAmount { get; set; }

        /// <summary>
        /// تاريخ الاعتماد
        /// </summary>
        public DateTime? ApprovedDate { get; set; }

        /// <summary>
        /// تاريخ الإكمال
        /// </summary>
        public DateTime? CompletedDate { get; set; }

        /// <summary>
        /// ملاحظات
        /// </summary>
        [MaxLength(1000)]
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
        [ForeignKey("StockInReturnHeaderId")]
        public virtual StockInReturnHeader? StockInReturnHeader { get; set; }

        [ForeignKey("SupplierId")]
        public virtual Supplier? Supplier { get; set; }
    }
}
