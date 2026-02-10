using System;
using System.ComponentModel.DataAnnotations;

namespace Core.Domin
{
    /// <summary>
    /// سبب الإرجاع
    /// </summary>
    public class ReturnReason
    {
        /// <summary>
        /// المعرف الأساسي
        /// </summary>
        [Key]
        public int ReturnReasonId { get; set; }

        /// <summary>
        /// كود السبب
        /// </summary>
        public int BaseId { get; set; }

        /// <summary>
        /// اسم السبب بالعربية
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string NameArab { get; set; } = string.Empty;

        /// <summary>
        /// اسم السبب بالإنجليزية
        /// </summary>
        [MaxLength(200)]
        public string NameEng { get; set; } = string.Empty;

        /// <summary>
        /// الوصف
        /// </summary>
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// نشط
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// تاريخ الإنشاء
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// المستخدم المنشئ
        /// </summary>
        [MaxLength(100)]
        public string CreatedBy { get; set; } = string.Empty;

        /// <summary>
        /// تاريخ التعديل
        /// </summary>
        public DateTime? ModifiedAt { get; set; }

        /// <summary>
        /// المستخدم المعدل
        /// </summary>
        [MaxLength(100)]
        public string ModifiedBy { get; set; } = string.Empty;
    }
}
