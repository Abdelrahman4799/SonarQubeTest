using System.Security.Cryptography;

namespace Calculator;

public static class BadSecurity
{
    // Fix for S5547: AES instead of the broken DES cipher.
    public static SymmetricAlgorithm CreateCipher() => Aes.Create();

    // Fix for S4830: default certificate validation, so invalid or fake certificates are rejected.
    public static HttpClient CreateClient() => new();
}
