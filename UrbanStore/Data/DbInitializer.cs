using UrbanStore.Data.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;

namespace UrbanStore.Data
{
    public static class DbInitializer
    {
        public static void Initialize(UrbanStoreDbContext context)
        {
            Console.WriteLine("[DB-INIT] 🚀 Initializing Database Seeding...");
            context.Database.EnsureCreated();

            // 1. Ensure Admin
            var admin = context.Users.SingleOrDefault(u => u.Email == "admin@ecom.com");
            if (admin == null)
            {
                var newAdmin = new UserEntity
                {
                    FullName = "Admin User",
                    Email = "admin@ecom.com",
                    Role = "Admin",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                newAdmin.PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
                context.Users.Add(newAdmin);
            }

            // 2. Ensure Normal User
            var user = context.Users.SingleOrDefault(u => u.Email == "user@ecom.com");
            
            if (user == null)
            {
                var newUser = new UserEntity
                {
                    FullName = "Normal User",
                    Email = "user@ecom.com",
                    Role = "User",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                newUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword("user123");
                context.Users.Add(newUser);
            }
            else
            {
                // Ensure password is set to 'user123' with valid BCrypt hash
                bool needsUpdate = false;
                try 
                {
                    if (!BCrypt.Net.BCrypt.Verify("user123", user.PasswordHash))
                        needsUpdate = true;
                }
                catch 
                {
                    needsUpdate = true; // Invalid hash format
                }

                if (needsUpdate)
                {
                     Console.WriteLine($"[DB-INIT] ⚠️ Updating password for {user.Email}");
                     user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("user123");
                }
            }
            
            // Ensure Admin password is also valid
            if (admin != null)
            {
                 bool needsUpdate = false;
                try 
                {
                    if (!BCrypt.Net.BCrypt.Verify("admin123", admin.PasswordHash))
                        needsUpdate = true;
                }
                catch 
                {
                    needsUpdate = true;
                }

                if (needsUpdate)
                {
                     Console.WriteLine($"[DB-INIT] ⚠️ Updating password for {admin.Email}");
                     admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
                }
            }

            context.SaveChanges();
        }
    }
}
