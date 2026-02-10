using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    /// <summary>
    /// Item Cost - manages cost information for items
    /// </summary>
    public class ItemCost
    {
        [Key]
        public int ItemCostId { get; set; }

        [Required]
        public int ItemId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DirectCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? IndirectCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CostWithoutVat { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? StandardCost { get; set; }

        [Required]
        [MaxLength(50)]
        public string CostingMethod { get; set; } // e.g., "FIFO", "LIFO", "WeightedAverage"

        public DateTime EffectiveDate { get; set; }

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
    }
}
