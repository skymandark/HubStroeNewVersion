using System;
using System.Collections.Generic;
using System.Linq;
using Core.Domin;
using Core.ViewModels;

namespace Core.Services.OrderServices
{
    public interface IStockInDetailService
    {
        /// <summary>
        /// استرجاع جميع تفاصيل اذون الاستلام
        /// </summary>
        IQueryable<StockInDetail> GetAll();
        
        /// <summary>
        /// استرجاع تفاصيل اذن استلام معين
        /// </summary>
        IQueryable<StockInDetail> GetByStockInId(int stockInId);
        
        /// <summary>
        /// استرجاع تفاصيل اذن الاستلام بالكامل مع البيانات المرتبطة
        /// </summary>
        IQueryable<StockInDetailsRequestDto> GetStockInRequestDetails(int id);
        
        /// <summary>
        /// استرجاع تفاصيل اذن الاستلام المباشر
        /// </summary>
        IQueryable<StockInDetailsRequestDto> GetDirectStockInRequestDetails(int requestId);
        
        /// <summary>
        /// استرجاع تفاصيل اذن الاستلام للتعديل
        /// </summary>
        IQueryable<DirectTempDataVm> GetStockInDetailForEdit(int stockInId, string userId);
        
        /// <summary>
        /// الحصول على تفاصيل أمر الشراء لإنشاء اذن استلام
        /// </summary>
        List<PoDetailForStockIn> GetPoDetailForStockIns(int purchaseOrderId, string UserId);
        
        /// <summary>
        /// الحصول على تفاصيل أمر الشراء للتعديل
        /// </summary>
        List<PoDetailForStockIn> GetPoDetailForEditStockIn(int purchaseOrderId, int requestId, string userId);
        
        /// <summary>
        /// التحقق من اكتمال استلام أمر الشراء
        /// </summary>
        bool IsPoReceivedCompleted(int purchaseOrderId);
        
        /// <summary>
        /// التحقق من اكتمال استلام تفاصيل معينة
        /// </summary>
        bool IsStockInReceivedCompleted(int? purchaseOrderId, List<StockInDetailsRequestVm> modelList, string UserId);
        
        /// <summary>
        /// إضافة تفاصيل اذن استلام جديد
        /// </summary>
        void Add(StockInDetail detail);
        
        /// <summary>
        /// التحديث
        /// </summary>
        void Update(StockInDetail detail);
        
        /// <summary>
        /// حذف تفاصيل اذن استلام
        /// </summary>
        void Delete(StockInDetail detail);
    }
}
