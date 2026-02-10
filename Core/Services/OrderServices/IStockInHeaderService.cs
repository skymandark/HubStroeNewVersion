using System;
using System.Linq;
using Core.Domin;
using Core.ViewModels;
using Core.ViewModels.StockInViewModels;

namespace Core.Services.OrderServices
{
    public interface IStockInHeaderService
    {
        /// <summary>
        /// استرجاع جميع رؤوس اذون الاستلام
        /// </summary>
        IQueryable<StockInHeader> GetAll();
        
        /// <summary>
        /// استرجاع رأس اذن الاستلام بواسطة الكود
        /// </summary>
        StockInHeader GetById(int id);
        
        /// <summary>
        /// استرجاع بيانات اذون الاستلام بالكامل مع التفاصيل
        /// </summary>
        IQueryable<StockInHeaderDto> GetStockIneHeaderInDetail();
        
        /// <summary>
        /// استرجاع رأس اذن الاستلام بواسطة كود الطلب مع التحويل إلى ViewModel
        /// </summary>
        StockInRequestVm GetRequestHeader(int id);
        
        /// <summary>
        /// استرجاع رأس اذن الاستلام المباشر
        /// </summary>
        StockInRequestVm GetDirectRequestHeader(int id);
        
        /// <summary>
        /// استرجاع رؤوس الاستلام المباشر للمستخدم
        /// </summary>
        IQueryable<StockInHeaderVm> GetDirectStockInHeader(string userId);
        
        /// <summary>
        /// إضافة رأس اذن استلام جديد
        /// </summary>
        void Add(StockInHeader header);
        
        /// <summary>
        /// تحديث رأس اذن الاستلام
        /// </summary>
        void Update(StockInHeader header);
        
        /// <summary>
        /// حذف رأس اذن الاستلام
        /// </summary>
        void Delete(StockInHeader header);
        
        /// <summary>
        /// حفظ التغييرات في قاعدة البيانات
        /// </summary>
        void SaveChanges();
    }
}
