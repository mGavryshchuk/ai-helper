using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace WebApplication10;

public class AgentRequest
{

#if DEBUG
    private static readonly string FastApiUrl = "http://localhost:5000/invoke_agent";

#else
    private static readonly string FastApiUrl = "http://strands-container:5000/invoke_agent";
#endif

    public static async Task<JObject> SendRequestAsync<T>(string agentName, string prompt, List<T> transcript, object? crm = null)
        where T : class
    {
        try
        {
            // Створюємо повний prompt
            string crmContext = crm != null ? $"\nCRM:\n{JsonConvert.SerializeObject(crm)}" : "";
            string fullPrompt = $"{prompt}\n\nTranscripts:\n{JsonConvert.SerializeObject(transcript)}{crmContext}";

            // Формуємо JSON-запит
            var data = new
            {
                agent_name = agentName,
                prompt = fullPrompt
            };

            // Сконвертуйте об'єкт у JSON
            string jsonPayload = JsonConvert.SerializeObject(data);

            // Налаштування HTTP-запиту
            using (HttpClient client = new HttpClient())
            {
                // Виконуємо POST-запит
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(FastApiUrl, content);

                // Перевіряємо статус-код
                response.EnsureSuccessStatusCode();

                // Читаємо відповідь
                string responseString = await response.Content.ReadAsStringAsync();

                // Конвертуємо відповідь із JSON
                return JObject.Parse(responseString);
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Error communicating with agent: {ex.Message}");
            return JObject.FromObject(new { error = ex.Message });
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Error decoding JSON: {ex.Message}");
            return JObject.FromObject(new { error = $"Invalid JSON in response: {ex.Message}" });
        }
    }
}
