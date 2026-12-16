using System.Security.Cryptography;
using System.Text;

namespace Calculator;

// Was deliberately insecure; now fixed to clear SonarQube's security findings.
public static class Insecure
{
    // Fix for S2068: the secret comes from the environment, not from source code.
    public static bool CheckPassword(string input)
    {
        var expected = Environment.GetEnvironmentVariable("APP_PASSWORD");
        if (string.IsNullOrEmpty(expected))
        {
            return false;
        }

        // Constant-time comparison, so timing doesn't leak how much of the input matched.
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(input),
            Encoding.UTF8.GetBytes(expected));
    }

    // Fix for S4790: SHA-256 instead of MD5.
    public static byte[] Hash(byte[] data) => SHA256.HashData(data);

    // Fix for S2245: cryptographically secure random number generator.
    public static int Token() => RandomNumberGenerator.GetInt32(int.MaxValue);
}
