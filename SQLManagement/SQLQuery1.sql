USE ClinicManagementDb;
GO

UPDATE Users 
SET PasswordHash = 'AQAAAAIAAYagAAAAEOZ2e6tL1wE3jK7pR9vM4qX8hN5uY2bF0cD7gL6kP3mQ1rT8sV9wX0aB2cD4eF6gH8iJ=='  -- Hash của Admin@2026
WHERE Username = 'admin';

SELECT 
    UserId,
    Username,
    PasswordHash,
    FullName,
    Email,
    RoleId,
    IsActive,
    CreatedAt
FROM Users;
GO

USE ClinicManagementDb;
GO

SELECT UserId, Username, PasswordHash, IsActive
FROM Users
WHERE Username = 'admin';

SELECT u.Username, u.RoleId, r.RoleName 
FROM Users u
LEFT JOIN Roles r ON u.RoleId = r.RoleId
WHERE u.Username = 'admin';