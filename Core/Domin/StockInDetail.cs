using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    public class StockInDetail
    {
        [Key]
        public int StockInDetailId { get; set; }

        // ========== IDENTIFICATION ==========
        [Required]
        public int StockInId { get; set; }

        [Required]
        public int Serial { get; set; }

        [Required]
        public int ItemId { get; set; }

        public int? ItemPackageId { get; set; }

        // ========== QUANTITY FIELDS ==========
        [Column(TypeName = "decimal(18,2)")]
        public decimal QuantityReceived { get; set; }

        // Alias for backward compatibility
        [NotMapped]
        public decimal Qty
        {
            get => QuantityReceived;
            set => QuantityReceived = value;
        }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BonusReceived { get; set; }

        // Alias for backward compatibility
        [NotMapped]
        public decimal BonusQuantity
        {
            get => BonusReceived;
            set => BonusReceived = value;
        }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchaseOrderQuantity { get; set; }

        // ========== QUALITY CONTROL FIELDS ==========
        [Column(TypeName = "decimal(18,2)")]
        public decimal RejectedQuantity { get; set; }

        [MaxLength(500)]
        public string RejectComment { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BadQuantity { get; set; }

        [MaxLength(500)]
        public string BadComment { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ReturnQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PreviousQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal InQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal InQuantityReceived { get; set; }

        // ========== BONUS FIELDS ==========
        [MaxLength(500)]
        public string BonusComment { get; set; }

        public DateTime? BonusExpireDate { get; set; }

        // ========== PRICING FIELDS ==========
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatRate { get; set; } = 15m;

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ConsumerPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountPercent { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }

        // Alias for backward compatibility
        [NotMapped]
        public decimal Discount
        {
            get => DiscountValue;
            set => DiscountValue = value;
        }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AddedDiscountPercent { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AddedDiscountValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        // ========== BATCH & EXPIRY ==========
        [MaxLength(50)]
        public string BatchNumber { get; set; }

        // Alias for backward compatibility
        [NotMapped]
        public string BatchNo
        {
            get => BatchNumber;
            set => BatchNumber = value;
        }

        public DateTime? ExpireDate { get; set; }

        // Alias for backward compatibility
        [NotMapped]
        public DateTime? ExpiryDate
        {
            get => ExpireDate;
            set => ExpireDate = value;
        }

        // ========== NOTES & REMARKS ==========
        [MaxLength(500)]
        public string RemarksArab { get; set; }

        [MaxLength(500)]
        public string RemarksEng { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; }

        // ========== REFERENCES ==========
        public int? PurchaseOrderDetailId { get; set; }

        public int? TransferOrderDetailId { get; set; }

        // ========== AUDIT FIELDS ==========
        [Required]
        [MaxLength(100)]
        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ModifiedAt { get; set; }

        [MaxLength(100)]
        public string ModifiedBy { get; set; }

        public bool IsDeleted { get; set; } = false;

        [Timestamp]
        public byte[] RowVersion { get; set; }

        // ========== LEGACY AUDIT FIELDS (for compatibility with documentation) ==========
        [MaxLength(50)]
        public string ActionType { get; set; }

        public DateTime? ActionDate { get; set; }

        [MaxLength(100)]
        public string UserDesc { get; set; }

        public bool Hide { get; set; } = false;

        public int? DocHeaderId { get; set; }

        // ========== NAVIGATION PROPERTIES ==========
        [ForeignKey(nameof(StockInId))]
        public virtual StockInHeader StockInHeader { get; set; }

        [ForeignKey(nameof(ItemId))]
        public virtual Item Item { get; set; }

        [ForeignKey(nameof(PurchaseOrderDetailId))]
        public virtual PurchaseOrderDetail PurchaseOrderDetail { get; set; }

        [ForeignKey(nameof(TransferOrderDetailId))]
        public virtual TransferOrderDetail TransferOrderDetail { get; set; }
    }
}