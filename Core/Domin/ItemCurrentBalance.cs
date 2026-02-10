using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    /// <summary>
    /// Item Current Balance - tracks current stock balance for items
    /// </summary>
    public class ItemCurrentBalance
    {
        [Key]
        public int ItemCurrentBalanceId { get; set; }

        [Required]
        public int ItemId { get; set; }

        [Required]
        public int BranchId { get; set; }

        public int? WarehouseId { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal CurrentQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CurrentCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CurrentPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalValue { get; set; }

        public DateTime? LastMovementDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(100)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        [MaxLength(100)]
        public string ModifiedBy { get; set; }

        public bool IsDeleted { get; set; } = false;

        [Timestamp]
        public byte[] RowVersion { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(ItemId))]
        public virtual Item Item { get; set; }

        [ForeignKey(nameof(BranchId))]
        public virtual Branch Branch { get; set; }
    }
}
