using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    public class StockOutHeader
    {
        [Key]
        public int BaseId { get; set; }              // معرف السجل

        public int ReceiptId { get; set; }           // رقم الإيصال
        public int ReceiptTypeId { get; set; }       // نوع الإيصال

        // العلاقات
        public int? SellOrderId { get; set; }        // أمر البيع المرتبط
        
        // Alias for backward compatibility
        [NotMapped]
        public int? OrderId
        {
            get => SellOrderId;
            set => SellOrderId = value;
        }
        
        public int? ClientId { get; set; }           // العميل
        public int BranchId { get; set; }            // الفرع/المخزن
        public int? BranchStockId { get; set; }      // المخزن الفرعي

        // التحويل بين الفروع
        public int? TransferOrderId { get; set; }    // أمر التحويل المرتبط
        public int? ToBranchId { get; set; }         // الفرع المستلم

        // البيانات المالية
        [Column(TypeName = "decimal(18,6)")]
        public decimal TotalValue { get; set; }      // القيمة الإجمالية
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal TotalDiscount { get; set; }   // إجمالي الخصم
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal TotalAddedDiscount { get; set; } // إجمالي الخصم الإضافي
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal VatValue { get; set; }        // قيمة الضريبة
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal NetValue { get; set; }        // صافي القيمة

        // البيانات الأساسية
        public DateTime DocDate { get; set; }        // تاريخ المستند
        public DateTime? EntryDate { get; set; }     // تاريخ الإدخال
        
        public int Status { get; set; } = 0;         // 0 Draft, 1 Approved, 2 Executed
        
        [MaxLength(1000)]
        public string Notes { get; set; }            // ملاحظات
        
        [MaxLength(1000)]
        public string Remarks { get; set; }          // ملاحظات إضافية
        
        public bool? IsDeleted { get; set; }         // علامة الحذف
        public bool InvoiceIssued { get; set; }      // هل تم إصدار الفاتورة

        // التتبع
        public int TransactionTypeId { get; set; } = 4;   // نوع المعاملة (4 = StockOut)
        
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

        public string ApprovedBy { get; set; }

        public DateTime? ApprovedDate { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(BranchId))]
        public virtual Branch Branch { get; set; }

        [ForeignKey(nameof(BranchStockId))]
        public virtual BranchStock BranchStock { get; set; }

        [ForeignKey(nameof(ClientId))]
        public virtual Supplier Client { get; set; }

        [ForeignKey(nameof(SellOrderId))]
        public virtual Order SellOrder { get; set; }

        [ForeignKey(nameof(TransferOrderId))]
        public virtual TransferOrderHeader TransferOrder { get; set; }

        [ForeignKey(nameof(ToBranchId))]
        public virtual Branch ToBranch { get; set; }

        public virtual ICollection<StockOutDetail> StockOutDetails { get; set; }
        public virtual ICollection<ApprovalHistory> ApprovalHistories { get; set; }
    }
}