using System;

namespace Core.ViewModels.CommonViewModels
{
    public class SuccessMessageDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int? Id { get; set; }
        public object Data { get; set; }
    }

    public class ErrorMessageDto
    {
        public bool Success { get; set; } = false;
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public object Details { get; set; }
    }

    public class PaginationDto
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalRecords { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalRecords / PageSize);
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
    }

    public class SelectListItemDto
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public bool Selected { get; set; }
    }

    public class LookupDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameEng { get; set; }
        public bool IsActive { get; set; }
    }
}