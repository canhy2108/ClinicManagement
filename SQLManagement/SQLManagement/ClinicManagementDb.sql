-- =============================================
-- TẠO DATABASE MỚI (nếu chưa có)
-- =============================================
IF DB_ID('ClinicManagementDb') IS NULL
BEGIN
    CREATE DATABASE ClinicManagementDb;
    PRINT 'Database ClinicManagementDb được tạo thành công!';
END
ELSE
BEGIN
    PRINT 'Database ClinicManagementDb đã tồn tại, sẽ sử dụng database này.';
END
GO

USE ClinicManagementDb;
GO

-- =============================================
-- XÓA CÁC BẢNG CŨ NẾU CÓ (để reset sạch sẽ khi cần)
-- =============================================
IF OBJECT_ID('MedicineTransactions', 'U') IS NOT NULL DROP TABLE MedicineTransactions;
IF OBJECT_ID('Prescriptions', 'U') IS NOT NULL DROP TABLE Prescriptions;
IF OBJECT_ID('Examinations', 'U') IS NOT NULL DROP TABLE Examinations;
IF OBJECT_ID('Medicines', 'U') IS NOT NULL DROP TABLE Medicines;
IF OBJECT_ID('Patients', 'U') IS NOT NULL DROP TABLE Patients;
IF OBJECT_ID('Doctors', 'U') IS NOT NULL DROP TABLE Doctors;
IF OBJECT_ID('AuditLogs', 'U') IS NOT NULL DROP TABLE AuditLogs;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
IF OBJECT_ID('Roles', 'U') IS NOT NULL DROP TABLE Roles;
GO

-- =============================================
-- TẠO CÁC BẢNG
-- =============================================
CREATE TABLE Roles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL,
    Description NVARCHAR(200),
    CanManagePatients BIT DEFAULT 0,
    CanManageDoctors BIT DEFAULT 0,
    CanCreateExamination BIT DEFAULT 0,
    CanManageMedicine BIT DEFAULT 0,
    CanViewReports BIT DEFAULT 0
);
GO

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100),
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    RoleId INT NOT NULL,
    Address NVARCHAR(200),
    Gender NVARCHAR(10),
    DateOfBirth DATE,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);
GO

CREATE TABLE Doctors (
    DoctorId INT IDENTITY(1,1) PRIMARY KEY,
    DoctorCode NVARCHAR(20) NOT NULL UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    Specialty NVARCHAR(100) NOT NULL,
    Degree NVARCHAR(100),                    -- Thêm
    YearsOfExperience INT DEFAULT 0,         -- Thêm
    LicenseNumber NVARCHAR(50),              -- Thêm
    Qualification NVARCHAR(500),             -- Thêm
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Address NVARCHAR(200),
    Gender NVARCHAR(10),
    DateOfBirth DATE,
    Notes NVARCHAR(500),
    CreatedBy NVARCHAR(50),
    CreatedAt DATETIME DEFAULT GETDATE(),    -- Thêm
    UpdatedBy NVARCHAR(50),
    UpdatedAt DATETIME,                      -- Thêm
    IsActive BIT DEFAULT 1,                  -- Thêm
    UserAccountUserId INT NULL,              -- Thêm (FK liên kết với Users)
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME,
    DeletedBy NVARCHAR(50),
    FOREIGN KEY (UserAccountUserId) REFERENCES Users(UserId)
);
GO

CREATE TABLE Patients (
    PatientId INT IDENTITY(1,1) PRIMARY KEY,
    PatientCode NVARCHAR(20) NOT NULL UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Gender NVARCHAR(10) NOT NULL,
    Phone NVARCHAR(20),
    Address NVARCHAR(200),
    Email NVARCHAR(100),
    BloodType NVARCHAR(10),
    AllergyInfo NVARCHAR(500),
    MedicalHistory NVARCHAR(1000),
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME,
    IsActive BIT DEFAULT 1
);
GO

CREATE TABLE Medicines (
    MedicineId INT IDENTITY(1,1) PRIMARY KEY,
    MedicineCode NVARCHAR(20) NOT NULL UNIQUE,
    Name NVARCHAR(200) NOT NULL,
    ActiveIngredient NVARCHAR(200),
    Manufacturer NVARCHAR(200),
    Unit NVARCHAR(50),
    PurchasePrice DECIMAL(18,2) DEFAULT 0,
    SellingPrice DECIMAL(18,2) DEFAULT 0,
    CurrentStock INT DEFAULT 0,
    MinimumStock INT DEFAULT 50,
    ExpiryDate DATE,
    Category NVARCHAR(100),
    Country NVARCHAR(100),
    Description NVARCHAR(1000),
    IsActive BIT DEFAULT 1
);
GO

CREATE TABLE Examinations (
    ExaminationId INT IDENTITY(1,1) PRIMARY KEY,
    ExaminationCode NVARCHAR(20) NOT NULL UNIQUE,
    PatientId INT NOT NULL,
    DoctorId INT NOT NULL,
    ExaminationDate DATETIME DEFAULT GETDATE(),
    Symptoms NVARCHAR(1000),
    Diagnosis NVARCHAR(1000),
    Notes NVARCHAR(1000),
    ExaminationFee DECIMAL(18,2) DEFAULT 0,
    Rating DECIMAL(5,1),
    ExaminationTime TIME,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME,
    CreatedByUserId INT,
    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId),
    FOREIGN KEY (DoctorId) REFERENCES Doctors(DoctorId),
    FOREIGN KEY (CreatedByUserId) REFERENCES Users(UserId)
);
GO

CREATE TABLE Prescriptions (
    PrescriptionId INT IDENTITY(1,1) PRIMARY KEY,
    ExaminationId INT NOT NULL,
    MedicineId INT NOT NULL,
    Quantity INT NOT NULL,
    Dosage NVARCHAR(200) NOT NULL,
    UsageInstructions NVARCHAR(500),
    UnitPrice DECIMAL(18,2) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ExaminationId) REFERENCES Examinations(ExaminationId) ON DELETE CASCADE,
    FOREIGN KEY (MedicineId) REFERENCES Medicines(MedicineId)
);
GO

CREATE TABLE MedicineTransactions (
    TransactionId INT IDENTITY(1,1) PRIMARY KEY,
    MedicineId INT NOT NULL,
    TransactionDate DATETIME DEFAULT GETDATE(),
    TransactionType NVARCHAR(20) NOT NULL, -- Import, Export, Adjustment
    Quantity INT NOT NULL,
    Reason NVARCHAR(500),
    RelatedExaminationId INT,
    PerformedByUserId INT,
    FOREIGN KEY (MedicineId) REFERENCES Medicines(MedicineId),
    FOREIGN KEY (RelatedExaminationId) REFERENCES Examinations(ExaminationId),
    FOREIGN KEY (PerformedByUserId) REFERENCES Users(UserId)
);
GO

CREATE TABLE AuditLogs (
    LogId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Action NVARCHAR(100) NOT NULL,
    EntityName NVARCHAR(50) NOT NULL,
    EntityId INT,
    Description NVARCHAR(500),
    Timestamp DATETIME DEFAULT GETDATE(),
    IpAddress NVARCHAR(45),
    UserAgent NVARCHAR(500),
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
);
GO

-- =============================================
-- CẬP NHẬT Description cho Roles (để tránh lỗi JSON deserialize trước đó)
-- =============================================
UPDATE Roles SET Description = '[]' WHERE Description IS NULL OR Description NOT LIKE '[%';
GO

-- =============================================
-- CHÈN DỮ LIỆU MẪU ĐẦY ĐỦ
-- =============================================

-- 1. Roles
INSERT INTO Roles (RoleName, Description, CanManagePatients, CanManageDoctors, CanCreateExamination, CanManageMedicine, CanViewReports)
VALUES
('Admin', 'Quản trị viên hệ thống', 1, 1, 1, 1, 1),
('Doctor', 'Bác sĩ khám bệnh', 0, 0, 1, 0, 1),
('Receptionist', 'Lễ tân', 1, 0, 1, 1, 0);
GO

-- 2. Users (Password hash giả lập - dùng BCrypt thực tế khi chạy app)
INSERT INTO Users (Username, Password, FullName, Email, Phone, RoleId, Gender, DateOfBirth, IsActive)
VALUES
('admin', 'Admin123!', 'Quản Trị Viên', 'admin@clinic.com', '0901234567', 1, 'Nam', '1990-01-01', 1),
('bslan', 'Doctor123!', 'BS. Nguyễn Văn Lan', 'bslan@clinic.com', '0912345678', 2, 'Nam', '1985-05-15', 1),
('letan', 'Letan123!', 'Lễ Tân Minh Anh', 'letan@clinic.com', '0923456789', 3, 'Nữ', '1995-10-20', 1);
GO

-- 3. Doctors (bổ sung đầy đủ cột mới)
INSERT INTO Doctors (
    DoctorCode, FullName, Specialty, Degree, YearsOfExperience, LicenseNumber, Qualification,
    Phone, Email, Address, Gender, DateOfBirth, CreatedBy, CreatedAt, UpdatedBy, UpdatedAt, IsActive, UserAccountUserId
)
VALUES
('BS00001', 'BS. Nguyễn Văn Lan', 'Nội tổng quát', 'Thạc sĩ Y khoa', 15, 'CHN123456', 'Chuyên khoa Nội - Tim mạch',
 '0912345678', 'bslan@clinic.com', '123 Đường Láng, Hà Nội', 'Nam', '1985-05-15', 'admin', GETDATE(), NULL, NULL, 1, 2),  -- Liên kết với UserId=2

('BS00002', 'BS. Trần Thị Hùng', 'Nhi khoa', 'Bác sĩ CKI', 10, 'CHN789012', 'Chuyên khoa Nhi - Tiêm chủng',
 '0934567890', 'bshung@clinic.com', '456 Lê Lợi, TP.HCM', 'Nữ', '1980-03-10', 'admin', GETDATE(), NULL, NULL, 1, NULL),

('BS00003', 'BS. Lê Văn Minh', 'Tim mạch', 'Tiến sĩ Tim mạch', 20, 'CHN345678', 'Chuyên khoa Tim mạch can thiệp',
 '0945678901', 'bsminh@clinic.com', '789 Trần Phú, Đà Nẵng', 'Nam', '1978-08-08', 'admin', GETDATE(), NULL, NULL, 1, NULL);
GO

-- 4. Patients (giữ nguyên 5 mẫu)
INSERT INTO Patients (PatientCode, FullName, DateOfBirth, Gender, Phone, Address, Email, BloodType, AllergyInfo, MedicalHistory)
VALUES
('BN00001', 'Nguyen Van An', '1990-06-20', 'Nam', '0901112223', '123 Đường Láng, Hà Nội', 'an.nguyen@gmail.com', 'O+', 'Dị ứng penicillin', 'Tăng huyết áp nhẹ'),
('BN00002', 'Tran Thi Binh', '1985-12-05', 'Nữ', '0912223334', '456 Lê Lợi, TP.HCM', 'binh.tran@gmail.com', 'A+', 'khong', 'Tiểu đường type 2'),
('BN00003', 'Le Van Cuong', '2000-03-15', 'Nam', '0923334445', '789 Trần Phú, Đà Nẵng', 'cuong.le@gmail.com', 'B+', 'Dị ứng hải sản', 'khong'),
('BN00004', 'Pham Thi Dung', '1998-09-10', 'Nữ', '0934445556', '321 Nguyễn Trãi, Hà Nội', 'dung.pham@gmail.com', 'AB+', 'khong', 'Thiếu máu'),
('BN00005', 'Hoang Van Em', '1975-01-01', 'Nam', '0945556667', '654 Hai Bà Trưng, Hà Nội', 'em.hoang@gmail.com', 'O-', 'khong', 'Viêm gan B');
GO

-- 5. Medicines (giữ nguyên)
INSERT INTO Medicines (MedicineCode, Name, ActiveIngredient, Manufacturer, Unit, SellingPrice, CurrentStock, MinimumStock, Category, IsActive)
VALUES
('TH00001', 'Paracetamol 500mg', 'Paracetamol', 'DHG Pharma', 'Viên', 500, 1000, 100, 'Giảm đau hạ sốt', 1),
('TH00002', 'Amoxicillin 500mg', 'Amoxicillin', 'Mekophar', 'Viên', 2000, 500, 50, 'Kháng sinh', 1),
('TH00003', 'Vitamin C 500mg', 'Acid Ascorbic', 'OPC', 'Viên', 1000, 2000, 200, 'Vitamin', 1),
('TH00004', 'Panadol Extra', 'Paracetamol + Caffeine', 'GSK', 'Viên', 3000, 800, 100, 'Giảm đau', 1),
('TH00005', 'Berberin', 'Berberin', 'Traphaco', 'Viên', 800, 1500, 100, 'Tiêu hóa', 1);
GO

PRINT 'Hoàn tất! Database ClinicManagementDb đã được tạo và có dữ liệu mẫu đầy đủ.';
PRINT 'Đăng nhập thử:';
PRINT ' - Username: admin / Password: Admin123!';
PRINT ' - Username: bslan / Password: Doctor123!';
GO