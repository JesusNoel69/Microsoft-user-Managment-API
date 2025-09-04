using System.Collections.Concurrent;

namespace UserManagementAPI.Services
{

    public class TokenValidator : ITokenValidator
    {
        private readonly ConcurrentDictionary<string, bool> _validTokens = new();

        public TokenValidator()
        {
            _validTokens.TryAdd("secrettoken-123", true);
            _validTokens.TryAdd("another-valid-token", true);
        }

        public bool Validate(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return false;
            return _validTokens.ContainsKey(token);
        }

        public void AddToken(string token) => _validTokens.TryAdd(token, true);
    }
}
