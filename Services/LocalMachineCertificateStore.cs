using StressTestProject.Interfaces;
using System.Security.Cryptography.X509Certificates;

namespace StressTestProject.Services
{
    public class LocalMachineCertificateStore : ICertificatesStore
    {
        public async Task<X509Certificate2> GetCertificateAsync(string thumbprint)
        {
            X509Certificate2 cert;
            using (X509Store certstore = new X509Store(StoreLocation.LocalMachine))
            {
                certstore.Open(OpenFlags.ReadOnly);
                var certs = certstore.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, false);
                if (certs.Count == 0)
                {
                    throw new Exception("Cannot find certificate");
                }
                cert = certs[0];
            }
            return cert;
        }
    }
}
