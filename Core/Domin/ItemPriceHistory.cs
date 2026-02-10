using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    /// <summary>
    /// Item Price History - tracks historical price changes for items
    /// </summary>
    public class ItemPriceHistory
    {
        [Key]
        public int ItemPriceHistoryId { get; set; }

        [Required]
        public int ItemId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OldPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Required]
        public decimal NewPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OldCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? NewCost { get; set; }

        [Required]
        [MaxLength(50)]
        public string PriceType { get; set; } // e.g., "CustomerPrice", "BasicPrice", "UnitPrice"

        public DateTime EffectiveDate { get; set; }

        [MaxLength(500)]
        public string Reason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(100)]
        public string CreatedBy { get; set; }

        [MaxLength(100)]
        public string IpAddress { get; set; }

        public bool IsDeleted { get; set; } = false;

        [Timestamp]
        public byte[] RowVersion { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(ItemId))]
        public virtual Item Item { get; set; }
    }
}
