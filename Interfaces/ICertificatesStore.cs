using System.Security.Cryptography.X509Certificates;

namespace StressTestProject.Interfaces
{
    public interface ICertificatesStore
    {
        Task<X509Certificate2> GetCertificateAsync(string key);
    }
}
