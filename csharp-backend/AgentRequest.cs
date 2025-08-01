using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace WebApplication10;

public class AgentRequest
{    
    private static readonly string FastApiUrl = "http://localhost:8000/invoke_agent";

    public static async Task<JObject> SendRequestAsync(string agentName, string prompt, List<List<string>> transcripts, object? crm = null)
    {
        try
        {
            // Створюємо повний prompt
            string crmContext = crm != null ? $"\nCRM:\n{JsonConvert.SerializeObject(crm)}" : "";
            string fullPrompt = $"{prompt}\n\nTranscripts:\n{JsonConvert.SerializeObject(transcripts)}{crmContext}";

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
                // client.DefaultRequestHeaders.Add("Content-Type", "application/json");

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
