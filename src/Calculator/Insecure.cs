using System.Security.Cryptography;

namespace Calculator;

// Deliberately insecure code to see SonarQube's security findings. Do not merge.
public static class Insecure
{
    // Security Hotspot: hardcoded credential
    private const string Password = "admin123";

    public static bool CheckPassword(string input) => input == Password;

    // Security Hotspot: weak hashing algorithm
    public static byte[] Hash(byte[] data) => MD5.HashData(data);

    // Security Hotspot: insecure random generator for security use
    public static int Token() => new Random().Next();
}
