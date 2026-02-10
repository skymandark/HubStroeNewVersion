using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    public class DirectPurchaseOrderHeader
    {
        [Key]
        public int DirectPurchaseOrderId { get; set; }

        [Required]
        [StringLength(50)]
        public string DocCode { get; set; }

        [Required]
        public DateTime DocDate { get; set; }

        [Required]
        public DateTime EntryDate { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; }

        public int? InvoiceId { get; set; }

        [Required]
        public int StatusId { get; set; }

        [Required]
        public int BranchId { get; set; }

        [ForeignKey("BranchId")]
        public Branch Branch { get; set; }

        // إضافة حقل المخزن
        public int? BranchStockId { get; set; }

        public int? ShipmentTypeId { get; set; }

        [ForeignKey("ShipmentTypeId")]
        public ShipmentType ShipmentType { get; set; }

        public DateTime? DeliveryDate { get; set; }

        [Required]
        public bool CreditPayment { get; set; }

        public int? PaymentPeriodDays { get; set; }

        public DateTime? DueDate { get; set; }

        public int? CustomerId { get; set; }

        [StringLength(500)]
        public string Reference { get; set; }

        [StringLength(1000)]
        public string Notes { get; set; }

        // إضافة ملاحظات عربي وإنجليزي
        [StringLength(1000)]
        public string RemarksArab { get; set; }

        [StringLength(1000)]
        public string RemarksEng { get; set; }

        // إضافة مندوب المورد
        [StringLength(200)]
        public string SupplierDelegate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDiscount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAddedDiscount { get; set; }

        // إضافة نسبة الضريبة
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal VatPercent { get; set; } = 15;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal VatValue { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }

        // إضافة حقول الحالة
        public bool Closed { get; set; } = false;

        public bool Hide { get; set; } = false;

        [Required]
        [StringLength(100)]
        public string CreatedBy { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        // Alias for backward compatibility
        [NotMapped]
        public DateTime CreatedDate
        {
            get => CreatedAt;
            set => CreatedAt = value;
        }

        [StringLength(100)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        // Additional properties for compatibility
        [NotMapped]
        public string PaymentTerms { get; set; }

        [NotMapped]
        public decimal TotalBeforeDiscount
        {
            get => TotalPrice;
            set => TotalPrice = value;
        }

        [NotMapped]
        public decimal TotalValue
        {
            get => TotalPrice;
            set => TotalPrice = value;
        }

        [NotMapped]
        public decimal DiscountValue
        {
            get => TotalDiscount;
            set => TotalDiscount = value;
        }

        [NotMapped]
        public decimal NetTotal
        {
            get => NetValue;
            set => NetValue = value;
        }

        [NotMapped]
        public decimal NetAfterTax
        {
            get => NetValue;
            set => NetValue = value;
        }

        [NotMapped]
        public int Status
        {
            get => StatusId;
            set => StatusId = value;
        }

        [NotMapped]
        public int RequestId
        {
            get => DirectPurchaseOrderId;
            set => DirectPurchaseOrderId = value;
        }

        [NotMapped]
        public string SupplierName => Supplier?.Name;

        [NotMapped]
        public string BranchName => Branch?.Name_Arab;

        [NotMapped]
        public string ShipmentTypeName => ShipmentType?.Name;

        // Navigation
        public ICollection<DirectPurchaseOrderDetail> DirectPurchaseOrderDetails { get; set; } = new List<DirectPurchaseOrderDetail>();
    }
}