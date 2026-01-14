using System;
using Microsoft.AspNetCore.Identity;  // Đã có rồi, nhưng giữ lại

class Program
{
    static void Main()
    {
        var hasher = new PasswordHasher<IdentityUser>();
        var hashed = hasher.HashPassword(new IdentityUser(), "Admin@2026");  // Mật khẩu bạn muốn
        Console.WriteLine("Hash mật khẩu:");
        Console.WriteLine(hashed);
        Console.ReadLine();
    }
}