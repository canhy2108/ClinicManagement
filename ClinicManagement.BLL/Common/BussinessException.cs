// ClinicManagement.Business/Common/BusinessException.cs
using System;
using System.Collections.Generic;

namespace ClinicManagement.Business.Common
{
    /// <summary>
    /// Exception dành riêng cho lỗi nghiệp vụ (Business Logic)
    /// Không dùng cho lỗi hệ thống (dùng Exception hoặc DbUpdateException)
    /// </summary>
    public class BusinessException : Exception
    {
        public List<string> Errors { get; } = new List<string>();
        public string ErrorCode { get; set; } = string.Empty; // Mã lỗi để frontend xử lý (ví dụ: STOCK_INSUFFICIENT)

        public BusinessException(string message, string errorCode = "") : base(message)
        {
            Errors.Add(message);
            ErrorCode = errorCode;
        }

        public BusinessException(List<string> errors, string errorCode = "") : base(string.Join("; ", errors))
        {
            Errors = errors;
            ErrorCode = errorCode;
        }

        public BusinessException(string message, Exception innerException) : base(message, innerException)
        {
            Errors.Add(message);
        }
    }

    // Các exception cụ thể thường gặp trong hệ thống phòng khám
    public class PatientAlreadyExaminedTodayException : BusinessException
    {
        public PatientAlreadyExaminedTodayException(int patientId, DateTime date)
            : base($"Bệnh nhân ID {patientId} đã được khám trong ngày {date:dd/MM/yyyy}.", "PATIENT_ALREADY_EXAMINED_TODAY")
        { }
    }

    public class InsufficientStockException : BusinessException
    {
        public InsufficientStockException(string medicineName, int available, int requested)
            : base($"Thuốc '{medicineName}' không đủ tồn kho. Chỉ còn {available}, cần {requested}.", "INSUFFICIENT_STOCK")
        { }
    }

    public class MedicineExpiredException : BusinessException
    {
        public MedicineExpiredException(string medicineName, DateTime expiryDate)
            : base($"Thuốc '{medicineName}' đã hết hạn sử dụng từ ngày {expiryDate:dd/MM/yyyy}.", "MEDICINE_EXPIRED")
        { }
    }

    public class DuplicatePatientException : BusinessException
    {
        public DuplicatePatientException(string fullName, DateTime dob)
            : base($"Bệnh nhân '{fullName}' sinh ngày {dob:dd/MM/yyyy} có thể đã tồn tại trong hệ thống.", "DUPLICATE_PATIENT")
        { }
    }

    public class UnauthorizedAccessException : BusinessException
    {
        public UnauthorizedAccessException(string permission)
            : base($"Bạn không có quyền thực hiện hành động này: {permission}.", "UNAUTHORIZED_ACCESS")
        { }
    }
}