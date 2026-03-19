using StressTestProject.Interfaces;
using System.Text;
using System.Text.Json;

namespace StressTestProject.Services
{
    public class HelperMethods : IHelperMethods
    {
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

    }
}
