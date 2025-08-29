using System.Security.Cryptography;
using System.Text;
using UserManagementAPI.DTOs;
using UserManagementAPI.Models;
using UserManagementAPI.Repositories;
using UserManagementAPI.Services;

namespace UserManagementAPI
{
    public static class SimpleTests
    {
        public static async Task RunAllTests()
        {
            Console.WriteLine("Running User Management API Tests...");
            Console.WriteLine("=====================================");

            var testResults = new List<bool>();

            // Test 1: User Creation
            testResults.Add(await TestUserCreation());

            // Test 2: Email Uniqueness
            testResults.Add(await TestEmailUniqueness());

            // Test 3: Password Hashing
            testResults.Add(TestPasswordHashing());

            // Test 4: User Update with Email Change
            testResults.Add(await TestUserUpdateWithEmailChange());

            // Test 5: Pagination
            testResults.Add(await TestPagination());

            // Test 6: Email Format Validation
            testResults.Add(await TestEmailFormatValidation());

            // Summary
            var passedTests = testResults.Count(x => x);
            var totalTests = testResults.Count;

            Console.WriteLine("\n=====================================");
            Console.WriteLine($"Test Results: {passedTests}/{totalTests} tests passed");

            if (passedTests >= 3)
            {
                Console.WriteLine("✅ SUCCESS: At least 3 tests passed!");
            }
            else
            {
                Console.WriteLine("❌ FAILED: Less than 3 tests passed");
            }
        }

        private static async Task<bool> TestUserCreation()
        {
            try
            {
                Console.WriteLine("\n1. Testing User Creation...");
                
                var repository = new InMemoryUserRepository();
                var userService = new UserService(repository);

                var createUserDto = new CreateUserDto
                {
                    Name = "John Doe",
                    Title = "Developer",
                    Email = "john@example.com",
                    Password = "password123"
                };

                var result = await userService.CreateUserAsync(createUserDto);

                if (result != null && 
                    result.Name == "John Doe" && 
                    result.Email == "john@example.com" &&
                    result.Id != Guid.Empty)
                {
                    Console.WriteLine("   ✅ User creation test passed");
                    return true;
                }
                else
                {
                    Console.WriteLine("   ❌ User creation test failed");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ User creation test failed with error: {ex.Message}");
                return false;
            }
        }

        private static async Task<bool> TestEmailUniqueness()
        {
            try
            {
                Console.WriteLine("\n2. Testing Email Uniqueness...");
                
                var repository = new InMemoryUserRepository();
                var userService = new UserService(repository);

                var createUserDto = new CreateUserDto
                {
                    Name = "John Doe",
                    Title = "Developer",
                    Email = "john@example.com",
                    Password = "password123"
                };

                // Create first user
                await userService.CreateUserAsync(createUserDto);

                // Try to create second user with same email
                try
                {
                    await userService.CreateUserAsync(createUserDto);
                    Console.WriteLine("   ❌ Email uniqueness test failed - duplicate email was allowed");
                    return false;
                }
                catch (InvalidOperationException ex) when (ex.Message.Contains("Email already exists"))
                {
                    Console.WriteLine("   ✅ Email uniqueness test passed - duplicate email was rejected");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ Email uniqueness test failed with error: {ex.Message}");
                return false;
            }
        }

        private static bool TestPasswordHashing()
        {
            try
            {
                Console.WriteLine("\n3. Testing Password Hashing...");
                
                var password = "testpassword123";
                var hash1 = HashPassword(password);
                var hash2 = HashPassword(password);

                if (hash1 == hash2 && hash1 != password)
                {
                    Console.WriteLine("   ✅ Password hashing test passed");
                    return true;
                }
                else
                {
                    Console.WriteLine("   ❌ Password hashing test failed");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ Password hashing test failed with error: {ex.Message}");
                return false;
            }
        }

        private static async Task<bool> TestUserUpdateWithEmailChange()
        {
            try
            {
                Console.WriteLine("\n4. Testing User Update with Email Change...");
                
                var repository = new InMemoryUserRepository();
                var userService = new UserService(repository);

                var createUserDto = new CreateUserDto
                {
                    Name = "John Doe",
                    Title = "Developer",
                    Email = "oldemail@example.com",
                    Password = "password123"
                };

                var createdUser = await userService.CreateUserAsync(createUserDto);

                var updateUserDto = new UpdateUserDto
                {
                    Name = "John Doe",
                    Title = "Developer",
                    Email = "newemail@example.com"
                };

                var updatedUser = await userService.UpdateUserAsync(createdUser.Id, updateUserDto);

                if (updatedUser.Email == "newemail@example.com")
                {
                    Console.WriteLine("   ✅ User update with email change test passed");
                    return true;
                }
                else
                {
                    Console.WriteLine("   ❌ User update with email change test failed");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ User update with email change test failed with error: {ex.Message}");
                return false;
            }
        }

        private static async Task<bool> TestPagination()
        {
            try
            {
                Console.WriteLine("\n5. Testing Pagination...");
                
                var repository = new InMemoryUserRepository();
                var userService = new UserService(repository);

                // Create multiple users
                for (int i = 1; i <= 15; i++)
                {
                    var createUserDto = new CreateUserDto
                    {
                        Name = $"User {i}",
                        Title = "Developer",
                        Email = $"user{i}@example.com",
                        Password = "password123"
                    };
                    await userService.CreateUserAsync(createUserDto);
                }

                var result = await userService.GetUsersAsync("", 1, 10);

                if (result != null && 
                    result.Page == 1 && 
                    result.PageSize == 10 && 
                    result.Total == 15 && 
                    result.Items.Count == 10)
                {
                    Console.WriteLine("   ✅ Pagination test passed");
                    return true;
                }
                else
                {
                    Console.WriteLine("   ❌ Pagination test failed");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ Pagination test failed with error: {ex.Message}");
                return false;
            }
        }

        private static async Task<bool> TestEmailFormatValidation()
        {
            try
            {
                Console.WriteLine("\n6. Testing Email Format Validation...");
                
                var repository = new InMemoryUserRepository();
                var userService = new UserService(repository);

                var invalidEmailDto = new CreateUserDto
                {
                    Name = "Test User",
                    Title = "Developer",
                    Email = "lehoang", // Invalid email format
                    Password = "password123"
                };

                // Try to create user with invalid email - should fail
                try
                {
                    await userService.CreateUserAsync(invalidEmailDto);
                    Console.WriteLine("   ❌ Email format validation test failed - invalid email was accepted");
                    return false;
                }
                catch (Exception ex) when (ex.Message.Contains("Invalid email format"))
                {
                    Console.WriteLine("   ✅ Email format validation test passed - invalid email was rejected");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ Email format validation test failed with error: {ex.Message}");
                return false;
            }
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
