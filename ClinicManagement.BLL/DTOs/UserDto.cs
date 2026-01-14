using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using ClinicManagement.Entities;

namespace ClinicManagement.Business.DTOs
{
    public class UserCreateDto
    {
        [Required] public string Username { get; set; } = string.Empty;
        [Required] public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        [Required] public int RoleId { get; set; }
        public string Address { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
    }

    public class UserUpdateDto : UserCreateDto
    {
        public int UserId { get; set; }
    }

    public class UserListDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }

    public class UserDetailDto : UserUpdateDto
    {
        public string RoleName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLogin { get; set; }
        public int AuditLogCount { get; set; }
        public bool IsActive { get; set; }
    }

    // Extension methods
    public static class UserDtoExtensions
    {
        public static User ToEntity(this UserCreateDto dto)
        {
            return new User
            {
                Username = dto.Username,
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                RoleId = dto.RoleId,
                Address = dto.Address,
                DateOfBirth = (DateTime)dto.DateOfBirth,
                Gender = dto.Gender
            };
        }

        public static User ToEntity(this UserUpdateDto dto)
        {
            return new User
            {
                UserId = dto.UserId,
                Username = dto.Username,
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                RoleId = dto.RoleId,
                Address = dto.Address,
                DateOfBirth = (DateTime)dto.DateOfBirth,
                Gender = dto.Gender
            };
        }

        public static UserListDto ToUserListDto(this User user)
        {
            return new UserListDto
            {
                UserId = user.UserId,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                RoleName = user.Role?.RoleName ?? string.Empty,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive
            };
        }

        public static UserDetailDto ToUserDetailDto(this User user)
        {
            return new UserDetailDto
            {
                UserId = user.UserId,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Phone = user.Phone ?? string.Empty,
                RoleId = user.RoleId,
                RoleName = user.Role?.RoleName ?? string.Empty,
                Address = user.Address ?? string.Empty,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender ?? string.Empty,
                CreatedAt = user.CreatedAt,
                LastLogin = user.AuditLogs?.OrderByDescending(l => l.Timestamp)
                    .FirstOrDefault(l => l.Action == "LOGIN")?.Timestamp,
                AuditLogCount = user.AuditLogs?.Count ?? 0,
                IsActive = user.IsActive
            };
        }

        public static List<UserListDto> ToUserListDtos(this IEnumerable<User> users)
        {
            return users.Select(u => u.ToUserListDto()).ToList();
        }
    }
}