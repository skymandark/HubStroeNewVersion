using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    /// <summary>
    /// Item Flag Values - values assigned to item flags
    /// </summary>
    public class ItemFlagValue
    {
        [Key]
        public int ItemFlagValueId { get; set; }

        [Required]
        public int ItemId { get; set; }

        [Required]
        public int ItemFlagDetailId { get; set; }

        [MaxLength(500)]
        public string Value { get; set; }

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

        [ForeignKey(nameof(ItemFlagDetailId))]
        public virtual ItemFlagDetail ItemFlagDetail { get; set; }
    }
}
