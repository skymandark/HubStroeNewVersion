using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    public class SupplierInvoiceDetail
    {
        [Key]
        public int SupplierInvoiceDetailId { get; set; }

        [Required]
        public int SupplierInvoiceId { get; set; }

        [Required]
        public int ItemId { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; }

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

        // Aliases for backward compatibility
        [NotMapped]
        public int InvoiceId
        {
            get => SupplierInvoiceId;
            set => SupplierInvoiceId = value;
        }

        [NotMapped]
        public decimal Price
        {
            get => UnitPrice;
            set => UnitPrice = value;
        }

        [NotMapped]
        public decimal DiscountValue { get; set; }

        [NotMapped]
        public decimal NetValue
        {
            get => TotalValue + VatAmount;
            set { }
        }

        [ForeignKey(nameof(SupplierInvoiceId))]
        public virtual SupplierInvoiceHeader SupplierInvoiceHeader { get; set; }

        [ForeignKey(nameof(ItemId))]
        public virtual Item Item { get; set; }
    }
}