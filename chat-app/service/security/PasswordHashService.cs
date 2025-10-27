using System.Security.Cryptography;

namespace chat_app_c.service.security;

public sealed class PasswordHashService : IPasswordHashService
{

    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100_000;
    private readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA1;

// Method that generates a hash value for a password with a salt value to avoid clashing passwords between users
    public string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        // stands for 'password based key derivation function'
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

        return $"{Convert.ToHexString(hash)}-{Convert.ToHexString(salt)}";
    }

// A method to compare an inputted password with the hash by generating a hash using the same algorithm and salt as above
    public bool VerifyPassword(string password, string passwordHash)
    {
        string[] parts = passwordHash.Split("-");
        byte[] hash = Convert.FromHexString(parts[0]);
        byte[] salt = Convert.FromHexString(parts[1]);

        byte[] inputHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

        // return hash.SequenceEqual(inputHash);
        return CryptographicOperations.FixedTimeEquals(hash, inputHash);
    }
}