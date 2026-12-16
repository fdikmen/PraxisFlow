using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using PraxisFlow.Application;

namespace PraxisFlow.Infrastructure;

public sealed class AesGcmSecretProtector(IConfiguration config) : ISecretProtector
{
    public string Protect(string plaintext) => Transform(plaintext, encrypt: true);
    public string Unprotect(string protectedValue) => Transform(protectedValue, encrypt: false);

    private string Transform(string value, bool encrypt)
    {
        var configured = config["Integration:EncryptionKey"] ?? Environment.GetEnvironmentVariable("INTEGRATION_ENCRYPTION_KEY");
        if (string.IsNullOrWhiteSpace(configured)) throw new InvalidOperationException("Integration encryption key is not configured.");
        byte[] key; try { key = Convert.FromBase64String(configured); } catch (FormatException ex) { throw new CryptographicException("Integration encryption key must be base64.", ex); }
        if (key.Length != 32) throw new CryptographicException("Integration encryption key must be 32 bytes.");
        if (encrypt)
        {
            var nonce = RandomNumberGenerator.GetBytes(12); var plain = Encoding.UTF8.GetBytes(value); var cipher = new byte[plain.Length]; var tag = new byte[16]; using var aes = new AesGcm(key, 16); aes.Encrypt(nonce, plain, cipher, tag); return Convert.ToBase64String([.. nonce, .. tag, .. cipher]);
        }
        var packed = Convert.FromBase64String(value); if (packed.Length < 28) throw new CryptographicException("Protected integration configuration is invalid."); var noncePart = packed[..12]; var tagPart = packed[12..28]; var cipherPart = packed[28..]; var output = new byte[cipherPart.Length]; using var decryptor = new AesGcm(key, 16); decryptor.Decrypt(noncePart, cipherPart, tagPart, output); return Encoding.UTF8.GetString(output);
    }
}

public sealed class MockIntegrationProvider : IIntegrationProvider
{
    public string ProviderType => "Mock";
    public Task<string> TestConnectionAsync(IReadOnlyDictionary<string, string> configuration, CancellationToken ct) => Task.FromResult("Mock-Verbindung erfolgreich");
    public bool VerifyWebhookSignature(IReadOnlyDictionary<string, string> configuration, string payload, string signature) => false;
}

public sealed class WebhookIntegrationProvider : IIntegrationProvider
{
    public string ProviderType => "Webhook";
    public Task<string> TestConnectionAsync(IReadOnlyDictionary<string, string> configuration, CancellationToken ct) => Task.FromResult("Webhook-Signaturprüfung bereit");
    public bool VerifyWebhookSignature(IReadOnlyDictionary<string, string> configuration, string payload, string signature)
    {
        if (!configuration.TryGetValue("secret", out var secret)) return false;
        var expected = Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        var supplied = signature.StartsWith("sha256=", StringComparison.OrdinalIgnoreCase) ? signature[7..] : signature;
        try { return CryptographicOperations.FixedTimeEquals(Convert.FromHexString(expected), Convert.FromHexString(supplied)); } catch (FormatException) { return false; }
    }
}

public sealed class IntegrationProviderResolver(IEnumerable<IIntegrationProvider> providers) : IIntegrationProviderResolver
{
    private readonly IReadOnlyDictionary<string, IIntegrationProvider> providers = providers.ToDictionary(x => x.ProviderType, StringComparer.OrdinalIgnoreCase);
    public IIntegrationProvider Resolve(string providerType) => providers.TryGetValue(providerType, out var provider) ? provider : throw new PraxisFlow.Domain.DomainException("Integration-Provider nicht gefunden.");
}
