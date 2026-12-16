using System.Security.Cryptography;

namespace Calculator;

public static class BadSecurity
{
    // S5547: DES is a weak, broken cipher
    public static SymmetricAlgorithm CreateCipher() => DES.Create();

    // S4830: accepts ANY SSL certificate, which allows man-in-the-middle attacks
    public static HttpClient CreateClient()
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (_, _, _, _) => true
        };
        return new HttpClient(handler);
    }
}