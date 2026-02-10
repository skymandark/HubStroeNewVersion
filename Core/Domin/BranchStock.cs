using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domin
{
    public class BranchStock
    {
        [Key]
        public int BranchStockId { get; set; }

        [Required]
        public int BranchId { get; set; }

        [ForeignKey("BranchId")]
        public Branch Branch { get; set; }

        [Required]
        [MaxLength(100)]
        public string StockName { get; set; }

        [MaxLength(50)]
        public string StockCode { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        public bool IsDefault { get; set; } = false;

        [Required]
        [MaxLength(100)]
        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }
    }
}
