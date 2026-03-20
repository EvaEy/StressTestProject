using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StressTestProject.DTOs;
using StressTestProject.Interfaces;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;

namespace StressTestProject.Services
{
    public class HelperMethods : IHelperMethods
    {
        private readonly ClientSettings _settings;
        private readonly SigningCertificate _settingsCert;
        private readonly ICertificatesStore _certificatesStore;

        public HelperMethods(IOptions<ClientSettings> settings, ICertificatesStore certificatesStore, IOptions<SigningCertificate> settingsCert)
        {
            _settings = settings.Value;
            _certificatesStore = certificatesStore;
            _settingsCert = settingsCert.Value;
        }

        public string ConvertToBase64(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;

            byte[] plainTextBytes = Encoding.UTF8.GetBytes(text);
            return Convert.ToBase64String(plainTextBytes);
            //var test = "{\r\n  \"Risk\": {},\r\n  \"ProductIdentifiers\": null\r\n}"
        }

        public async Task<T> DeserializeResponse<T>(HttpResponseMessage response)
        {
            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<T>(
                responseJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (result == null)
                throw new ApplicationException($"Failed to deserialize {typeof(T).Name}");

            return result;
        }

        public async Task<string> CreateSignature(object payload, JsonSerializerOptions options = null)
        {
            //using X509Certificate2 cert = new X509Certificate2(
            //    _settings.PfxPath,
            //    _settings.PfxPassword);
            var thumbprint = _settingsCert.Thumbprints.FirstOrDefault();
            using X509Certificate2 cert = await _certificatesStore.GetCertificateAsync(thumbprint);

            var header = new
            {
                alg = "RS256",
                typ = "JOSE",
                cty = "application/json",
                kid = thumbprint,
                iat = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };

            string headerJson = JsonSerializer.Serialize(header);
            string payloadJson = JsonSerializer.Serialize(payload, options);

            string headerBase64 = Base64UrlEncoder.Encode(headerJson);
            string payloadBase64 = Base64UrlEncoder.Encode(payloadJson);

            string signingInput = $"{headerBase64}.{payloadBase64}";
            byte[] dataToSign = Encoding.UTF8.GetBytes(signingInput);

            using RSA rsa = cert.GetRSAPrivateKey()
                ?? throw new Exception("No private key found!");

            byte[] signatureBytes = rsa.SignData(dataToSign, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            string signatureBase64 = Base64UrlEncoder.Encode(signatureBytes);

            return $"{headerBase64}..{signatureBase64}";
        }

    }
}
