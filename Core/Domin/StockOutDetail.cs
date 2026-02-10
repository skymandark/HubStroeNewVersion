using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    public class StockOutDetail
    {
        [Key]
        public int BaseId { get; set; }              // معرف السجل

        [Required]
        public int StockOutHeaderId { get; set; }    // معرف رأس الإذن

        public int Serial { get; set; }              // التسلسل

        // بيانات الصنف
        [Required]
        public int ItemId { get; set; }              // كود الصنف
        
        public int ItemPackageId { get; set; }       // وحدة الصنف

        // الكميات
        [Column(TypeName = "decimal(18,6)")]
        public decimal Quantity { get; set; }        // الكمية المنصرفة
        
        // Alias for backward compatibility
        [NotMapped]
        public decimal Qty
        {
            get => Quantity;
            set => Quantity = value;
        }
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal BonusQuantity { get; set; }   // كمية البونص (من أمر البيع)
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal PurchaseOrderQuantity { get; set; } // كمية أمر الشراء

        // التواريخ والأرقام
        public DateTime? ExpireDate { get; set; }    // تاريخ انتهاء الصلاحية
        public DateTime? BonusExpireDate { get; set; } // تاريخ انتهاء البونص
        
        [MaxLength(50)]
        public string BatchNumber { get; set; }      // رقم التشغيلة

        // الأسعار والحسابات
        [Column(TypeName = "decimal(18,6)")]
        public decimal Price { get; set; }           // سعر الوحدة
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal ConsumerPrice { get; set; }   // سعر المستهلك
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal DiscountValue { get; set; }   // قيمة الخصم
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal DiscountPercent { get; set; } // نسبة الخصم
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal AddedDiscountValue { get; set; } // قيمة الخصم الإضافي
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal AddedDiscountPercent { get; set; } // نسبة الخصم الإضافي
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal TotalValue { get; set; }      // القيمة الإجمالية
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal VatValue { get; set; }        // قيمة الضريبة
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal NetValue { get; set; }        // صافي القيمة

        // الملاحظات
        [MaxLength(500)]
        public string BonusComment { get; set; }     // ملاحظات البونص
        
        [MaxLength(1000)]
        public string RemarksArab { get; set; }      // ملاحظات عربية
        
        [MaxLength(1000)]
        public string Notes { get; set; }            // ملاحظات عامة

        // التتبع
        public int? DocHeaderId { get; set; }        // معرف المستند المرفق
        
        [MaxLength(50)]
        public string ActionType { get; set; }       // نوع الإجراء
        
        public DateTime? ActionDate { get; set; }    // تاريخ الإجراء
        
        [MaxLength(100)]
        public string UserDesc { get; set; }         // المستخدم
        
        public bool? Hide { get; set; }              // إخفاء

        // Audit fields
        [Required]
        [MaxLength(100)]
        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? ModifiedAt { get; set; }

        [MaxLength(100)]
        public string ModifiedBy { get; set; }

        public bool IsDeleted { get; set; } = false;

        [Timestamp]
        public byte[] RowVersion { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(StockOutHeaderId))]
        public virtual StockOutHeader StockOutHeader { get; set; }

        [ForeignKey(nameof(ItemId))]
        public virtual Item Item { get; set; }

        [ForeignKey(nameof(ItemPackageId))]
        public virtual ItemPackage ItemPackage { get; set; }
    }
}