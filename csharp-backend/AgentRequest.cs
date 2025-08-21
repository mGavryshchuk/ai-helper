using Amazon.TranscribeStreaming.Model;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace WebApplication10;

public class ResponseModel
{
    [JsonPropertyName("agent_name")]
    public string? AgentName { get; set; }

    [JsonPropertyName("response")]
    public Response? Response { get; set; }
}

public class Response
{
    [JsonPropertyName("stop_reason")]
    public string? StopReason { get; set; }

    [JsonPropertyName("message")]
    public Message? Message { get; set; }
}

public class Message
{
    [JsonPropertyName("role")]
    public string? Role { get; set; }

    [JsonPropertyName("content")]
    public List<Content>? Content { get; set; }
}

public class Content
{
    [JsonPropertyName("text")]
    public string? Text { get; set; }
}


public class AgentRequest
{

#if DEBUG
    private static readonly string FastApiUrl = "http://localhost:5000/invoke_agent";

#else
    private static readonly string FastApiUrl = "http://strands-container:5000/invoke_agent";
#endif

    public static async Task<ResponseModel> SendRequestAsync<T>(string agentName, string prompt, List<T> transcript, object? crm = null)
        where T : class
    {
        try
        {
            // Створюємо повний prompt
            string crmContext = crm != null ? $"\nCRM:\n{JsonSerializer.Serialize(crm)}" : "";
            string fullPrompt = $"{prompt}\n\nTranscripts:\n{JsonSerializer.Serialize(transcript)}{crmContext}";

            // Формуємо JSON-запит
            var data = new
            {
                agent_name = agentName,
                prompt = fullPrompt
            };

            // Сконвертуйте об'єкт у JSON
            string jsonPayload = JsonSerializer.Serialize(data); // System.Text.Json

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
                var result = JsonSerializer.Deserialize<ResponseModel>(responseString);

                return result!;
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Error communicating with agent: {ex.Message}");
            return new ResponseModel { Response = new Response { StopReason = ex.Message } };
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Error decoding JSON: {ex.Message}");
            return new ResponseModel { Response = new Response { StopReason = ex.Message } };
        }
    }

    public static JsonNode? ToJson(ResponseModel responseModel)
    {
        var jsonResponse = responseModel.Response?.Message?.Content?.FirstOrDefault()?.Text;
        if (!string.IsNullOrEmpty(jsonResponse))
        {
            try
            {
                jsonResponse = jsonResponse.Replace("```json", "");
                jsonResponse = jsonResponse.Replace("```", "");
                jsonResponse = jsonResponse.Trim();
                if (!string.IsNullOrEmpty(jsonResponse))
                {
                    JsonNode? jsonNode = JsonNode.Parse(jsonResponse);
                    return jsonNode;
                }
                return JsonSerializer.SerializeToNode(new { text = jsonResponse });
            }
            catch (Exception e)
            {
                Console.WriteLine($"Can't parase JSON: {e.Message}");
                return JsonSerializer.SerializeToNode(new { text = jsonResponse });
            }
        }

        return JsonSerializer.SerializeToNode(new { text = "ERROR" });

    }
}
