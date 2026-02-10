using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    public class StockInHeader
    {
        [Key]
        public int StockInId { get; set; }

        // ========== IDENTIFICATION FIELDS ==========
        [Required]
        [MaxLength(50)]
        public string DocCode { get; set; }

        [NotMapped]
        public int ReceiptId
        {
            get => StockInId;
            set { }
        }

        [NotMapped]
        public int RequestId
        {
            get => StockInId;
            set { }
        }

        public int? ReceiptTypeId { get; set; }

        public int? PurchaseOrderReceiptId { get; set; }

        // ========== DATE FIELDS ==========
        [Required]
        public DateTime DocDate { get; set; }

        public DateTime EntryDate { get; set; } = DateTime.UtcNow;

        // ========== BRANCH & LOCATION ==========
        [Required]
        public int BranchId { get; set; }

        public int? ToBranchId { get; set; }

        public int? FromBranchId { get; set; }

        public int? BranchStockId { get; set; }

        // ========== SUPPLIER INFORMATION ==========
        public int? SupplierId { get; set; }

        [MaxLength(50)]
        public string InvoiceNo { get; set; }

        // ========== ORDER REFERENCES ==========
        public int? PurchaseOrderId { get; set; }

        public int? TransferOrderId { get; set; }

        public int? ReturnOrderId { get; set; }

        public int? StockOutHeaderId { get; set; }

        // ========== TRANSACTION TYPE & SHIPMENT ==========
        public int? TransactionTypeId { get; set; } = 1;

        public int? ShipmentTypeId { get; set; }

        // ========== STATUS ==========
        public int Status { get; set; } // 0 Draft, 1 Approved, 2 PendingApproval, 3 Received, 4 Rejected

        // ========== FINANCIAL FIELDS ==========
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAddedDiscount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetValue { get; set; }

        // ========== NOTES & REMARKS ==========
        [MaxLength(1000)]
        public string Notes { get; set; }

        [MaxLength(1000)]
        public string Remarks { get; set; }

        // ========== STATUS FLAGS ==========
        public bool IsDeleted { get; set; } = false;

        public bool InvoiceIssued { get; set; } = false;

        public bool DirectSaveFlag { get; set; } = false;

        public bool Hide { get; set; } = false;

        public bool IsPoOrder { get; set; } = false;

        public bool IsTransferApprove { get; set; } = false;

        // ========== AUDIT FIELDS ==========
        [Required]
        [MaxLength(100)]
        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Alias for backward compatibility
        [NotMapped]
        public DateTime CreatedDate
        {
            get => CreatedAt;
            set => CreatedAt = value;
        }

        public DateTime? ModifiedAt { get; set; }

        [MaxLength(100)]
        public string ModifiedBy { get; set; }

        [MaxLength(100)]
        public string ApprovedBy { get; set; }

        public DateTime? ApprovedDate { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; }

        // ========== LEGACY AUDIT FIELDS (for compatibility with documentation) ==========
        [MaxLength(50)]
        public string ActionType { get; set; }

        public DateTime? ActionDate { get; set; }

        [MaxLength(100)]
        public string UserDesc { get; set; }

        public int JournalIdOut { get; set; }

        // ========== NAVIGATION PROPERTIES ==========
        [ForeignKey(nameof(BranchId))]
        public virtual Branch Branch { get; set; }

        [ForeignKey(nameof(ToBranchId))]
        public virtual Branch ToBranch { get; set; }

        [ForeignKey(nameof(FromBranchId))]
        public virtual Branch FromBranch { get; set; }

        [ForeignKey(nameof(SupplierId))]
        public virtual Supplier Supplier { get; set; }

        [ForeignKey(nameof(PurchaseOrderId))]
        public virtual PurchaseOrderHeader PurchaseOrderHeader { get; set; }

        [ForeignKey(nameof(TransferOrderId))]
        public virtual TransferOrderHeader TransferOrderHeader { get; set; }

        [ForeignKey(nameof(ReturnOrderId))]
        public virtual ReturnOrderHeader ReturnOrderHeader { get; set; }

        [ForeignKey(nameof(ShipmentTypeId))]
        public virtual ShipmentType ShipmentType { get; set; }

        public virtual ICollection<StockInDetail> StockInDetails { get; set; }
        public virtual ICollection<ApprovalHistory> ApprovalHistories { get; set; }
    }
}