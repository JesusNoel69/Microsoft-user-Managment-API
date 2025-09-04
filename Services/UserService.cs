using System.Collections.Concurrent;
using UserManagementAPI.Models;
using System.Threading;

namespace UserManagementAPI.Services
{
    public class UserService : IUserService
    {
        private readonly ConcurrentDictionary<int, User> _store = new();
        private int _lastId = 0;

        public UserService()
        {
            // seed
            CreateAsync(new CreateUserDto { Name = "Alice", Email = "alice@example.com", Position = "Engineer" }).Wait();
            CreateAsync(new CreateUserDto { Name = "Bob", Email = "bob@example.com", Position = "HR" }).Wait();
        }

        private int GetNextId() => Interlocked.Increment(ref _lastId);

        public Task<(List<User> Users, int TotalCount)> GetPagedAsync(int page, int pageSize)
        {
            // defensive args
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var all = _store.Values.OrderBy(u => u.Id).ToList();
            var total = all.Count;
            var paged = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return Task.FromResult((paged, total));
        }

        public Task<User?> GetByIdAsync(int id)
        {
            _store.TryGetValue(id, out var user);
            return Task.FromResult(user);
        }

        public Task<User?> GetByEmailAsync(string email)
        {
            var normalized = email?.Trim().ToLowerInvariant();
            var user = _store.Values.FirstOrDefault(u => u.Email?.ToLowerInvariant() == normalized);
            return Task.FromResult(user);
        }

        public Task<User> CreateAsync(CreateUserDto dto)
        {
            // Should be validated by controller; here ensure uniqueness
            var normalized = dto.Email.Trim().ToLowerInvariant();
            if (_store.Values.Any(u => u.Email?.ToLowerInvariant() == normalized))
            {
                throw new InvalidOperationException("Email already in use");
            }

            var user = new User
            {
                Id = GetNextId(),
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim(),
                Position = dto.Position?.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _store.TryAdd(user.Id, user);
            return Task.FromResult(user);
        }

        public Task<User?> UpdateAsync(int id, UpdateUserDto dto)
        {
            if (!_store.TryGetValue(id, out var existing)) return Task.FromResult<User?>(null);

            // If email changed, ensure uniqueness (excluding current user)
            var newEmailNormalized = dto.Email.Trim().ToLowerInvariant();
            if (_store.Values.Any(u => u.Id != id && u.Email?.ToLowerInvariant() == newEmailNormalized))
            {
                throw new InvalidOperationException("Email already in use by another user");
            }

            var updated = new User
            {
                Id = existing.Id,
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim(),
                Position = dto.Position?.Trim(),
                CreatedAt = existing.CreatedAt
            };

            _store[id] = updated;
            return Task.FromResult<User?>(updated);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return Task.FromResult(_store.TryRemove(id, out _));
        }
    }
}
