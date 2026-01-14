// ClinicManagement.Business/Common/Result.cs
using System.Collections.Generic;

namespace ClinicManagement.Business.Common
{
    /// <summary>
    /// Kết quả trả về chung cho tất cả các service
    /// Giúp frontend xử lý nhất quán: success/fail + message + data + errors
    /// </summary>
    public class Result
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = "Thành công";
        public List<string> Errors { get; set; } = new List<string>();
        public string ErrorCode { get; set; } = string.Empty; // Để frontend hiển thị thông báo phù hợp

        // Factory methods
        public static Result Success(string message = "Thành công")
            => new Result { IsSuccess = true, Message = message };

        public static Result Fail(string message, string errorCode = "")
            => new Result { IsSuccess = false, Message = message, ErrorCode = errorCode, Errors = new List<string> { message } };

        public static Result Fail(List<string> errors, string errorCode = "")
            => new Result { IsSuccess = false, Message = "Có lỗi xảy ra", Errors = errors, ErrorCode = errorCode };

        public static Result Fail(BusinessException ex)
            => new Result { IsSuccess = false, Message = ex.Message, Errors = ex.Errors, ErrorCode = ex.ErrorCode };
    }

    public class Result<T> : Result
    {
        public T? Data { get; set; }

        // Factory methods cho có data
        public static Result<T> Success(T data, string message = "Thành công")
            => new Result<T> { IsSuccess = true, Message = message, Data = data };

        public new static Result<T> Fail(string message, string errorCode = "")
            => new Result<T> { IsSuccess = false, Message = message, ErrorCode = errorCode, Errors = new List<string> { message } };

        public new static Result<T> Fail(List<string> errors, string errorCode = "")
            => new Result<T> { IsSuccess = false, Message = "Có lỗi xảy ra", Errors = errors, ErrorCode = errorCode };

        public new static Result<T> Fail(BusinessException ex)
            => new Result<T> { IsSuccess = false, Message = ex.Message, Errors = ex.Errors, ErrorCode = ex.ErrorCode };
    }

    // Phiên bản phân trang
    public class PagedResult<T>
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public string? ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
        public T? Data { get; set; }
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;

        // Phương thức Success
        public static PagedResult<T> Success(T data, int totalCount, int pageIndex, int pageSize, string message = "")
        {
            return new PagedResult<T>
            {
                IsSuccess = true,
                Data = data,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize,
                Message = message
            };
        }

        // Phương thức Fail
        public static PagedResult<T> Fail(string errorMessage, string errorCode = "ERROR")
        {
            return new PagedResult<T>
            {
                IsSuccess = false,
                ErrorMessage = errorMessage,
                ErrorCode = errorCode,
                Data = default,
                TotalCount = 0,
                PageIndex = 1,
                PageSize = 10,
                Message = errorMessage
            };
        }
    }
}