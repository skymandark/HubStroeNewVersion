using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    public class StockOutReview
    {
        [Key]
        public int BaseId { get; set; }

        [Required]
        public int StockOutHeaderId { get; set; }    // معرف رأس الإذن

        public int Serial { get; set; }              // التسلسل

        [Required]
        public int ItemId { get; set; }              // كود الصنف

        [Column(TypeName = "decimal(18,6)")]
        public decimal Quantity { get; set; }        // الكمية

        [Column(TypeName = "decimal(18,6)")]
        public decimal TotalPrice { get; set; }      // السعر الإجمالي

        // Audit fields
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

        // Navigation Properties
        [ForeignKey(nameof(StockOutHeaderId))]
        public virtual StockOutHeader StockOutHeader { get; set; }

        [ForeignKey(nameof(ItemId))]
        public virtual Item Item { get; set; }
    }
}