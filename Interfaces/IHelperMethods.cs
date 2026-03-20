using System.Text.Json;

namespace StressTestProject.Interfaces
{
    public interface IHelperMethods
    {
        string ConvertToBase64(string text);
        Task<T> DeserializeResponse<T>(HttpResponseMessage response);
        Task<string> CreateSignature(object payload, JsonSerializerOptions options = null);
    }
}
