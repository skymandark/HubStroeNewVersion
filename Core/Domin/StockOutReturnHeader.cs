using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    public enum ReceiptTypeStockOut
    {
        DirectReturnStockOut,
        ReturnIssue
    }

    public class StockOutReturnHeader
    {
        // المعرفات الأساسية
        [Key]
        public int BaseId { get; set; }              // معرف السجل
        public int ReceiptId { get; set; }           // رقم الإيصال
        public int ReceiptTypeId { get; set; }       // نوع الإيصال
        
        // العلاقات
        public int? OrderId { get; set; }           // أمر البيع المرتبط
        public int? ClientId { get; set; }           // العميل
        public int BranchId { get; set; }             // الفرع/المخزن
        public int? BranchStockId { get; set; }       // المخزن الفرعي
        
        // البيانات الأساسية
        public int TransactionTypeId { get; set; }   // نوع المعاملة
        public DateTime DocDate { get; set; }        // تاريخ المستند
        public DateTime? EntryDate { get; set; }     // تاريخ الإدخال
        public int Status { get; set; } = 0;         // 0 Draft, 1 Approved, 2 Executed
        public string? Notes { get; set; }            // ملاحظات
        public string? Remarks { get; set; }          // ملاحظات إضافية
        public string? Reference { get; set; }        // المرجع

        // البيانات المالية
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }      // القيمة الإجمالية
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDiscount { get; set; }    // إجمالي الخصم
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAddedDiscount { get; set; } // إجمالي الخصم الإضافي
        [Column(TypeName = "decimal(18,2)")]
        public decimal VatValue { get; set; }        // قيمة الضريبة
        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }         // صافي القيمة
        
        // العلامات
        public bool? IsDeleted { get; set; }        // علامة الحذف
        public bool Claimed { get; set; }           // هل تم المطالبة
        
        // التتبع
        public string? ActionType { get; set; }       // نوع الإجراء
        public DateTime? ActionDate { get; set; }    // تاريخ الإجراء
        public string? UserDesc { get; set; }         // المستخدم
        public bool? Hide { get; set; }             // إخفاء

        // Navigation Properties
        [ForeignKey(nameof(BranchId))]
        public virtual Branch? Branch { get; set; }
        
        [ForeignKey(nameof(BranchStockId))]
        public virtual BranchStock? BranchStock { get; set; }

        [ForeignKey(nameof(ClientId))]
        public virtual Supplier? Client { get; set; }

        [ForeignKey(nameof(OrderId))]
        public virtual Order? Order { get; set; }

        public virtual ICollection<StockOutReturnDetail> StockOutReturnDetails { get; set; } = new List<StockOutReturnDetail>();
    }
}