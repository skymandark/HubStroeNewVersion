namespace Core.ViewModels
{
    /// <summary>
    /// حالات طلب الاستلام المباشر
    /// </summary>
    public enum DirectInvoiceStatus
    {
        /// <summary>
        /// مسودة - Draft
        /// </summary>
        Draft = 0,

        /// <summary>
        /// قيد المراجعة - Under Review
        /// </summary>
        UnderReview = 1,

        /// <summary>
        /// تمت الموافقة النهائية - Final Approval
        /// </summary>
        FinalApproval = 2,

        /// <summary>
        /// مرفوض - Rejected
        /// </summary>
        Rejected = 3
    }

    /// <summary>
    /// خطوات طلب الاستلام المباشر
    /// </summary>
    public enum DirectInvoiceStep
    {
        /// <summary>
        /// الخطوة 0 - مسودة
        /// </summary>
        Draft = 0,

        /// <summary>
        /// الخطوة 1 - قيد المراجعة
        /// </summary>
        Review = 1,

        /// <summary>
        /// الخطوة 2 - موافقة نهائية
        /// </summary>
        FinalApproval = 2
    }

    /// <summary>
    /// أنواع الإجراءات في Audit Log
    /// </summary>
    public static class DirectInvoiceActionTypes
    {
        public const string Create = "CREATE";
        public const string Update = "UPDATE";
        public const string Delete = "DELETE";
        public const string Approve = "APPROVE";
        public const string Reject = "REJECT";
        public const string UploadPhoto = "UPLOAD_PHOTO";
        public const string DeletePhoto = "DELETE_PHOTO";
        public const string SaveTemp = "SAVE_TEMP";
        public const string ClearTemp = "CLEAR_TEMP";
    }
}
