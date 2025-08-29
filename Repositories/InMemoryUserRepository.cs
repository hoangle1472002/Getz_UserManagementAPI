using System.Collections.Concurrent;
using UserManagementAPI.Models;

namespace UserManagementAPI.Repositories
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly ConcurrentDictionary<Guid, User> _users = new();
        private readonly ConcurrentDictionary<string, Guid> _emailIndex = new();

        public Task<IEnumerable<User>> GetAllAsync()
        {
            var users = _users.Values.Where(u => !u.IsDeleted).ToList();
            return Task.FromResult<IEnumerable<User>>(users);
        }

        public Task<User?> GetByIdAsync(Guid id)
        {
            _users.TryGetValue(id, out var user);
            return Task.FromResult(user?.IsDeleted == false ? user : null);
        }

        public Task<User?> GetByEmailAsync(string email)
        {
            if (_emailIndex.TryGetValue(email.ToLowerInvariant(), out var userId))
            {
                _users.TryGetValue(userId, out var user);
                return Task.FromResult(user?.IsDeleted == false ? user : null);
            }
            return Task.FromResult<User?>(null);
        }

        public Task<IEnumerable<User>> SearchAsync(string searchTerm, int page, int pageSize)
        {
            var searchLower = searchTerm?.ToLowerInvariant() ?? string.Empty;
            var filteredUsers = _users.Values
                .Where(u => !u.IsDeleted && 
                           (string.IsNullOrEmpty(searchLower) || 
                            u.Name.ToLowerInvariant().Contains(searchLower) || 
                            u.Email.ToLowerInvariant().Contains(searchLower)))
                .OrderBy(u => u.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult<IEnumerable<User>>(filteredUsers);
        }

        public Task<int> GetTotalCountAsync(string searchTerm)
        {
            var searchLower = searchTerm?.ToLowerInvariant() ?? string.Empty;
            var count = _users.Values
                .Count(u => !u.IsDeleted && 
                           (string.IsNullOrEmpty(searchLower) || 
                            u.Name.ToLowerInvariant().Contains(searchLower) || 
                            u.Email.ToLowerInvariant().Contains(searchLower)));

            return Task.FromResult(count);
        }

        public Task<User> CreateAsync(User user)
        {
            user.Id = Guid.NewGuid();
            user.CreatedAt = DateTime.UtcNow;
            user.IsDeleted = false;

            _users.TryAdd(user.Id, user);
            _emailIndex.TryAdd(user.Email.ToLowerInvariant(), user.Id);

            return Task.FromResult(user);
        }

        public Task<User> UpdateAsync(User user)
        {
            if (_users.TryGetValue(user.Id, out var existingUser))
            {
                var oldEmail = existingUser.Email.ToLowerInvariant();
                var newEmail = user.Email.ToLowerInvariant();
                
                if (oldEmail != newEmail)
                {
                    _emailIndex.TryRemove(oldEmail, out _);
                    _emailIndex[newEmail] = user.Id;
                }

                user.UpdatedAt = DateTime.UtcNow;
                user.CreatedAt = existingUser.CreatedAt;
                user.PasswordHash = existingUser.PasswordHash;
                user.IsDeleted = existingUser.IsDeleted;

                _users.TryUpdate(user.Id, user, existingUser);
            }

            return Task.FromResult(user);
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            if (_users.TryGetValue(id, out var user))
            {
                user.IsDeleted = true;
                user.UpdatedAt = DateTime.UtcNow;
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<bool> EmailExistsAsync(string email, Guid? excludeId = null)
        {
            var emailLower = email.ToLowerInvariant();
            
            if (_emailIndex.TryGetValue(emailLower, out var userId))
            {
                if (excludeId.HasValue && userId == excludeId.Value)
                {
                    return Task.FromResult(false);
                }

                if (_users.TryGetValue(userId, out var user) && !user.IsDeleted)
                {
                    return Task.FromResult(true);
                }
                
                _emailIndex.TryRemove(emailLower, out _);
            }
            
            return Task.FromResult(false);
        }
    }
}
