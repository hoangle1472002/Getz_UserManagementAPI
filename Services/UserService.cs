using System.Security.Cryptography;
using System.Text;
using UserManagementAPI.DTOs;
using UserManagementAPI.Models;
using UserManagementAPI.Repositories;

namespace UserManagementAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly int MaxSize = 100;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<PaginatedResponseDto<UserResponseDto>> GetUsersAsync(string searchTerm, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Max(1, Math.Min(MaxSize, pageSize));

            var users = await _userRepository.SearchAsync(searchTerm, page, pageSize);
            var total = await _userRepository.GetTotalCountAsync(searchTerm);

            var userDtos = users.Select(MapToUserResponseDto).ToList();

            return new PaginatedResponseDto<UserResponseDto>
            {
                Items = userDtos,
                Page = page,
                PageSize = pageSize,
                Total = total
            };
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user != null ? MapToUserResponseDto(user) : null;
        }

        /// <summary>
        /// Creates a new user with password hashing and email uniqueness validation
        /// </summary>
        /// <param name="createUserDto">User creation data</param>
        /// <returns>Created user response</returns>
        public async Task<UserResponseDto> CreateUserAsync(CreateUserDto createUserDto)
        {
            if (await _userRepository.EmailExistsAsync(createUserDto.Email))
            {
                throw new InvalidOperationException("Email already exists");
            }

            var user = new User
            {
                Name = createUserDto.Name,
                Title = createUserDto.Title,
                Email = createUserDto.Email,
                PasswordHash = HashPassword(createUserDto.Password)
            };

            var createdUser = await _userRepository.CreateAsync(user);
            return MapToUserResponseDto(createdUser);
        }

        public async Task<UserResponseDto?> UpdateUserAsync(Guid id, UpdateUserDto updateUserDto)
        {
            var existingUser = await _userRepository.GetByIdAsync(id);
            if (existingUser == null)
            {
                return null;
            }

            if (await _userRepository.EmailExistsAsync(updateUserDto.Email, id))
            {
                throw new InvalidOperationException("Email already exists");
            }

            var updatedUser = new User
            {
                Id = existingUser.Id,
                Name = updateUserDto.Name,
                Title = updateUserDto.Title,
                Email = updateUserDto.Email,
                PasswordHash = existingUser.PasswordHash,
                IsDeleted = existingUser.IsDeleted,
                CreatedAt = existingUser.CreatedAt
            };

            var result = await _userRepository.UpdateAsync(updatedUser);
            return MapToUserResponseDto(result);
        }

        public async Task<bool> DeleteUserAsync(Guid id)
        {
            return await _userRepository.DeleteAsync(id);
        }

        public async Task<SignInResponseDto?> SignInAsync(SignInDto signInDto)
        {
            var user = await _userRepository.GetByEmailAsync(signInDto.Email);
            if (user == null)
            {
                return null;
            }

            if (!VerifyPassword(signInDto.Password, user.PasswordHash))
            {
                return null;
            }

            var token = GenerateFakeJwtToken(user);
            var userDto = MapToUserResponseDto(user);

            return new SignInResponseDto
            {
                Token = token,
                User = userDto
            };
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private static bool VerifyPassword(string password, string hash)
        {
            var passwordHash = HashPassword(password);
            return passwordHash == hash;
        }

        private static string GenerateFakeJwtToken(User user)
        {
            var payload = $"{user.Id}:{user.Email}:{DateTime.UtcNow:yyyyMMddHHmmss}";
            var encodedPayload = Convert.ToBase64String(Encoding.UTF8.GetBytes(payload));
            return $"fake.jwt.{encodedPayload}.signature";
        }

        private static UserResponseDto MapToUserResponseDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Title = user.Title,
                Email = user.Email,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }
    }
}
