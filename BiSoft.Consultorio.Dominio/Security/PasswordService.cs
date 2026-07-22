using Microsoft.AspNetCore.Identity;

namespace BiSoft.Consultorio.Dominio.Security
{
    public class PasswordService
    {
        private readonly PasswordHasher<object> _hasher;
        public PasswordService()
        {
            _hasher = new PasswordHasher<object>();
        }
        public string Hash(string password)
        {
            return _hasher.HashPassword(null, password);
        }
        public bool Verify(string password, string hash)
        {
            var result = _hasher.VerifyHashedPassword(
                null,
                hash,
                password);
            return result == PasswordVerificationResult.Success;
        }
    }
}
