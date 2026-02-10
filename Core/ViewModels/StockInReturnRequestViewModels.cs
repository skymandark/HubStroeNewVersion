using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Core.Domin;

namespace Core.ViewModels
{
    /// <summary>
    /// نموذج طلب إرجاع المخزون للمورد
    /// </summary>
    public class StockInReturnVm
    {
        // ========== حقول التعريف ==========
        /// <summary>
        /// معرف الطلب
        /// </summary>
        public int RequestId { get; set; }

        /// <summary>
        /// كود رأس الإرجاع
        /// </summary>
        public int StockInReturnHeaderId { get; set; }

        /// <summary>
        /// كود الإرجاع
        /// </summary>
        public int? BaseId { get; set; }

        // ========== معلومات المورد ==========
        /// <summary>
        /// كود المورد
        /// </summary>
        public int? SupplierId { get; set; }

        /// <summary>
        /// اسم المورد
        /// </summary>
        public string SupplierName { get; set; } = string.Empty;

        // ========== حقول التاريخ ==========
        /// <summary>
        /// تاريخ الإدخال
        /// </summary>
        public DateTime? EntryDate { get; set; }

        /// <summary>
        /// تاريخ المستند
        /// </summary>
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DocDate { get; set; } = DateTime.Now;

        // ========== معلومات الفرع ==========
        /// <summary>
        /// كود الفرع
        /// </summary>
        public int BranchId { get; set; }

        /// <summary>
        /// اسم الفرع
        /// </summary>
        public string BranchName { get; set; } = string.Empty;

        /// <summary>
        /// كود المخزن
        /// </summary>
        public int BranchStockId { get; set; }

        // ========== سبب الإرجاع ==========
        /// <summary>
        /// كود سبب الإرجاع
        /// </summary>
        public int ReturnReasonId { get; set; }

        /// <summary>
        /// سبب الإرجاع
        /// </summary>
        public ReturnReason? ReturnReason { get; set; }

        /// <summary>
        /// قائمة أسباب الإرجاع
        /// </summary>
        public List<ReturnReason> ReturnReasonsList { get; set; } = new List<ReturnReason>();

        /// <summary>
        /// اسم السبب
        /// </summary>
        public string ReasonName { get; set; } = string.Empty;

        // ========== حقول المرجع ==========
        /// <summary>
        /// المرجع
        /// </summary>
        public string Reference { get; set; } = string.Empty;

        // ========== الحقول المالية ==========
        /// <summary>
        /// إجمالي السعر
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// إجمالي الخصم
        /// </summary>
        public decimal TotalDiscount { get; set; }

        /// <summary>
        /// إجمالي الخصم الإضافي
        /// </summary>
        public decimal TotalAddedDiscount { get; set; }

        /// <summary>
        /// إجمالي القيمة
        /// </summary>
        public decimal TotalValue { get; set; }

        /// <summary>
        /// قيمة الضريبة
        /// </summary>
        public decimal VatValue { get; set; }

        /// <summary>
        /// صافي القيمة
        /// </summary>
        public decimal NetValue { get; set; }

        // ========== قائمة الفروع ==========
        /// <summary>
        /// قائمة الفروع
        /// </summary>
        public IEnumerable<Branch> BranchList { get; set; } = new List<Branch>();

        // ========== تفاصيل الإرجاع ==========
        /// <summary>
        /// قائمة تفاصيل الإرجاع
        /// </summary>
        public List<StockInReturnDetailsVm> StockInReturnList { get; set; } = new List<StockInReturnDetailsVm>();

        // ========== حالات خاصة ==========
        /// <summary>
        /// حالة التعتيم
        /// 0 = غير معتمَد
        /// 1 = معتمَد
        /// </summary>
        public int IsDimmed { get; set; }

        /// <summary>
        /// محذوف
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// مغلق/مكتمل
        /// </summary>
        public bool IsClosed { get; set; }

        /// <summary>
        /// تم المطالبة بالتعويض
        /// </summary>
        public bool Claimed { get; set; }

        /// <summary>
        /// كود أمر الشراء المرتبط
        /// </summary>
        public int? PurchaseOrderHeaderId { get; set; }

        /// <summary>
        /// رقم أمر الشراء
        /// </summary>
        public string PurchaseOrderNumber { get; set; } = string.Empty;

        /// <summary>
        /// الحالة
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// اسم الحالة
        /// </summary>
        public string StatusName { get; set; } = string.Empty;
    }

    /// <summary>
    /// تفاصيل الأصناف المراد إرجاعها
    /// </summary>
    public class StockInReturnDetailsVm
    {
        /// <summary>
        /// المسلسل
        /// </summary>
        public int Serial { get; set; }

        /// <summary>
        /// كود الصنف
        /// </summary>
        public int ItemId { get; set; }

        /// <summary>
        /// اسم الصنف
        /// </summary>
        public string ItemName { get; set; } = string.Empty;

        /// <summary>
        /// كود البند
        /// </summary>
        public int ItemPackageId { get; set; }

        /// <summary>
        /// اسم البند
        /// </summary>
        public string PackageName { get; set; } = string.Empty;

        /// <summary>
        /// الكمية المستلمة
        /// </summary>
        public decimal? QuantityReceived { get; set; }

        /// <summary>
        /// الكمية المراد إرجاعها
        /// </summary>
        public decimal? ReturnQuantity { get; set; }

        /// <summary>
        /// كمية البونص المرجعة
        /// </summary>
        public decimal? BonusQuantity { get; set; }

        /// <summary>
        /// السعر
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// سعر المستهلك
        /// </summary>
        public decimal ConsumerPrice { get; set; }

        /// <summary>
        /// إجمالي القيمة
        /// </summary>
        public decimal TotalValue { get; set; }

        /// <summary>
        /// قيمة الخصم
        /// </summary>
        public decimal DiscountValue { get; set; }

        /// <summary>
        /// نسبة الخصم
        /// </summary>
        public decimal DiscountPercent { get; set; }

        /// <summary>
        /// قيمة الخصم الإضافي
        /// </summary>
        public decimal AddedDiscountValue { get; set; }

        /// <summary>
        /// نسبة الخصم الإضافي
        /// </summary>
        public decimal AddedDiscountPercent { get; set; }

        /// <summary>
        /// قيمة الضريبة
        /// </summary>
        public decimal VatValue { get; set; }

        /// <summary>
        /// صافي القيمة
        /// </summary>
        public decimal NetValue { get; set; }

        /// <summary>
        /// إجمالي السعر
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// تاريخ الانتهاء
        /// </summary>
        public DateTime? ExpireDate { get; set; }

        /// <summary>
        /// رقم التشغيلة
        /// </summary>
        public string BatchNumber { get; set; } = string.Empty;

        /// <summary>
        /// كود تفصيل الاستلام الأصلي
        /// </summary>
        public int? StockInDetailId { get; set; }

        /// <summary>
        /// كود رأس الاستلام الأصلي
        /// </summary>
        public int? StockInHeaderId { get; set; }

        /// <summary>
        /// معفى من الضريبة
        /// </summary>
        public bool NoVAT { get; set; }
    }

    /// <summary>
    /// نموذج أمر الشراء للاختيار
    /// </summary>
    public class PurchaseOrderForReturnVm
    {
        public int PurchaseOrderHeaderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public decimal TotalValue { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// نموذج الأصناف المستلمة للإرجاع
    /// </summary>
    public class ReceivedItemForReturnVm
    {
        public int StockInDetailId { get; set; }
        public int StockInHeaderId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int ItemPackageId { get; set; }
        public string PackageName { get; set; } = string.Empty;
        public decimal QuantityReceived { get; set; }
        public decimal QuantityReturned { get; set; }
        public decimal AvailableQuantity { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal AddedDiscountPercent { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public bool NoVAT { get; set; }
    }
}
