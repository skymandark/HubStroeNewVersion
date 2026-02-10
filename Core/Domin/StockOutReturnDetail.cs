using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    public class StockOutReturnDetail
    {
        // المعرفات
        [Key]
        public int BaseId { get; set; }             // معرف السجل
        public int StockOutReturnHeaderId { get; set; } // معرف رأس المرتجع
        public int Serial { get; set; }              // التسلسل
        
        // العلاقات
        public int? StockOutHeaderId { get; set; } // إذن الصرف الأصلي
        public int? StockOutDetailId { get; set; }  // تفاصيل إذن الصرف
        
        // بيانات الصنف
        public int ItemId { get; set; }             // كود الصنف
        public int ItemPackageId { get; set; }      // وحدة الصنف
        public int? ReturnReasonId { get; set; }    // سبب المرتجع
        
        // الكميات
        public int? Quantity { get; set; }           // الكمية المرتجعة
        
        // Alias for backward compatibility
        [NotMapped]
        public int? Qty
        {
            get => Quantity;
            set => Quantity = value;
        }

        public int? BonusQuantity { get; set; }     // كمية البونص المرتجعة
        public int StockOutQuantity { get; set; }   // الكمية الأصلية المخططة
        public int StockOutQuantityBonus { get; set; } // البونص الأصلي
        
        // التواريخ والأرقام
        public DateTime? ExpireDate { get; set; }  // تاريخ انتهاء الصلاحية
        public string? BatchNumber { get; set; }     // رقم التشغيلة
        
        // الأسعار والحسابات
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }          // سعر الوحدة
        [Column(TypeName = "decimal(18,2)")]
        public decimal Value { get; set; }          // القيمة الإجمالية
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }   // قيمة الخصم
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountPercent { get; set; } // نسبة الخصم
        [Column(TypeName = "decimal(18,2)")]
        public decimal AddedDiscountValue { get; set; } // قيمة الخصم الإضافي
        [Column(TypeName = "decimal(18,2)")]
        public decimal AddedDiscountPercent { get; set; } // نسبة الخصم الإضافي
        [Column(TypeName = "decimal(18,2)")]
        public decimal VatValue { get; set; }      // قيمة الضريبة
        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }       // صافي القيمة
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }    // السعر الإجمالي
        
        // الملاحظات
        public string? BonusComment { get; set; }    // ملاحظات البونص
        public string? RemarksArab { get; set; }     // ملاحظات عربية
        public string? Notes { get; set; }            // ملاحظات عامة
        
        // التتبع
        public int? DocHeaderId { get; set; }      // معرف المستند المرفق
        public string? ActionType { get; set; }      // نوع الإجراء
        public DateTime? ActionDate { get; set; }  // تاريخ الإجراء
        public string? UserDesc { get; set; }        // المستخدم
        public bool? Hide { get; set; }            // إخفاء

        // Navigation Properties
        [ForeignKey(nameof(StockOutReturnHeaderId))]
        public virtual StockOutReturnHeader? StockOutReturnHeader { get; set; }

        [ForeignKey(nameof(ItemId))]
        public virtual Item? Item { get; set; }

        [ForeignKey(nameof(ItemPackageId))]
        public virtual ItemUnit? ItemPackage { get; set; }
    }
}