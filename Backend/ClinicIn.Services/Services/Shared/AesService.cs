using System.Security.Cryptography;
using System.Text;

namespace ClinicIn.Services.Services.Shared;

// Same format as ERPIN: hex of the IV followed by the cipher text.
// The key is in the code, so this hides a value from a casual reader of the
// settings file, not from someone who has the application.
public static class AesService
{
    public const string ConnectionKey = "2573f7f8-e9bc-4f9d-a8b1-c823794f97ad";

    private const int IvSize = 16;

    public static string Encrypt(string plainText, string keyString)
    {
        using var aes = Aes.Create();
        aes.Key = DeriveKey(keyString);

        var cipher = aes.EncryptCbc(Encoding.UTF8.GetBytes(plainText), aes.IV);
        return Convert.ToHexString([.. aes.IV, .. cipher]);
    }

    public static string Decrypt(string cipherText, string keyString)
    {
        var combined = Convert.FromHexString(cipherText);

        using var aes = Aes.Create();
        aes.Key = DeriveKey(keyString);

        return Encoding.UTF8.GetString(aes.DecryptCbc(combined.AsSpan(IvSize), combined.AsSpan(0, IvSize)));
    }

    private static byte[] DeriveKey(string secret) => SHA256.HashData(Encoding.UTF8.GetBytes(secret));
}
