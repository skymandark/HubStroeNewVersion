using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    /// <summary>
    /// جدول البيانات المؤقتة للاستلام المباشر
    /// </summary>
    public class DirectTempData
    {
        [Key]
        public int TempDataId { get; set; }

        [Required]
        [MaxLength(100)]
        public string UserId { get; set; }

        [Required]
        public int TransactionTypeId { get; set; } = 13; // DirectPO_StockIn_Invoice

        public int? Serial { get; set; }

        [Required]
        public int ItemId { get; set; }

        [MaxLength(500)]
        public string ItemName { get; set; }

        // الكميات
        [Column(TypeName = "decimal(18,2)")]
        public decimal Quantity { get; set; }

        public int PackageId { get; set; }

        [MaxLength(200)]
        public string PackageName { get; set; }

        // الأسعار
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        // الخصومات
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MainDiscountPercent { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? MainDiscountValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? AddedDiscountPercent { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? AddedDiscountValue { get; set; }

        // البونص
        public int? BonusQuantity { get; set; }
        public int? InQuantity { get; set; }
        public int? InQuantityBonus { get; set; }

        // الحسابات
        [Column(TypeName = "decimal(18,2)")]
        public decimal? VatValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? NetValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ValueAfterTaxes { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ValueAfterDeduction { get; set; }

        // التواريخ والأرقام
        public DateTime? ExpireDate { get; set; }

        [MaxLength(100)]
        public string BatchNumber { get; set; }

        // الملاحظات
        [MaxLength(1000)]
        public string RemarksArab { get; set; }

        [MaxLength(1000)]
        public string RemarksEng { get; set; }

        [MaxLength(1000)]
        public string Notes { get; set; }

        // التتبع
        public int? DocHeaderId { get; set; }

        [MaxLength(50)]
        public string ActionType { get; set; }

        public DateTime? ActionDate { get; set; }

        [MaxLength(200)]
        public string UserDesc { get; set; }

        public bool? Hide { get; set; }

        // مؤقت
        public int TempOrder { get; set; }

        public bool IsUpdate { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(100)]
        public string CreatedBy { get; set; }

        // Navigation
        [ForeignKey(nameof(ItemId))]
        public virtual Item Item { get; set; }
    }
}
