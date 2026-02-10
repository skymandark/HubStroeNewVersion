using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    /// <summary>
    /// Item Active Ingredient - manages active ingredient information for medicinal items
    /// </summary>
    public class ItemActiveIngred
    {
        [Key]
        public int ItemActiveIngredId { get; set; }

        [Required]
        public int ItemId { get; set; }

        [Required]
        [MaxLength(200)]
        public string IngredientNameArab { get; set; }

        [Required]
        [MaxLength(200)]
        public string IngredientNameEng { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal? Concentration { get; set; }

        [MaxLength(50)]
        public string ConcentrationUnit { get; set; } // e.g., "mg", "g", "%"

        [MaxLength(50)]
        public string ConcentrationFormat { get; set; } // e.g., "mg/ml", "mg/tablet"

        public int? DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        [MaxLength(500)]
        public string Description { get; set; }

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
