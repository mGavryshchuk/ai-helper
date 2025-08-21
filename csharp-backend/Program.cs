namespace WebApplication10;

using Amazon;
using Amazon.Comprehend;
using Amazon.Comprehend.Model;
using Amazon.Runtime.CredentialManagement;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.TranscribeService;
using Amazon.TranscribeService.Model;
using Amazon.TranscribeStreaming;
using Amazon.TranscribeStreaming.Model;
using CallCentreApi;
using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using System;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

// wintermute - саммарі попередніх дзвінків клієнта, перед дзвінком
// glados - оцінка оператора по транскриптам дзвінків
// jarvis - помічник в реальному часі

public class DialogLine
{
    public string StartTime { get; set; } = string.Empty;
    public string Speaker { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string Emotion { get; set; } = string.Empty;
}

public class Program
{
    private static readonly RegionEndpoint DefaultRegion = RegionEndpoint.EUCentral1;
    private static readonly string profileName = "631164543966_AdminUser";
    private static readonly string BucketName = "my-aws-bucket-sdf23412412";
    private const int AudioSampleRate = 44100; // AWS Transcribe requirement
    private const string LanguageCode = "en-US";
    private const string HostUrl = "http://0.0.0.0:4000";

    private static AmazonComprehendClient? comprehendClient;
   
    /// <summary>
    /// Uploads a file to S3.
    /// </summary>
    public static async Task UploadFileAsync(AmazonS3Client s3Client, string filePath, string keyName)
    {
        try
        {
            // Create a PutObject request
            var putRequest = new PutObjectRequest
            {
                BucketName = BucketName,
                Key = keyName,
                FilePath = filePath, // File to upload
                ContentType = "application/octet-stream" // Set the appropriate content type for your file
            };

            // Send the request
            PutObjectResponse response = await s3Client.PutObjectAsync(putRequest);
            Console.WriteLine($"File uploaded successfully to S3. HTTP Status: {response.HttpStatusCode}");
        }
        catch (AmazonS3Exception ex)
        {
            Console.WriteLine($"Error uploading the file to S3: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unknown error: {ex.Message}");
        }
    }

    /// <summary>
    /// Downloads a file from S3.
    /// </summary>
    public static async Task DownloadFileAsync(AmazonS3Client s3Client, string keyName, string downloadFilePath)
    {
        try
        {
            // Create a GetObject request
            var getRequest = new GetObjectRequest
            {
                BucketName = BucketName,
                Key = keyName // The key of the file you want to download
            };

            // Get the file from S3 and write it to the desired path
            using GetObjectResponse response = await s3Client.GetObjectAsync(getRequest);
            using Stream responseStream = response.ResponseStream;
            using FileStream fileStream = File.Create(downloadFilePath);
            await responseStream.CopyToAsync(fileStream);
            Console.WriteLine("File downloaded successfully from S3!");
        }
        catch (AmazonS3Exception ex)
        {
            Console.WriteLine($"Error downloading the file from S3: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unknown error: {ex.Message}");
        }
    }

    public static async Task SendRequestAsyncWithResponse<T>(
        IClientWebSocketManager webSocketManager,
        string agentName,
        string prompt,
        List<T> transcript,
        CrmClient client
        )
        where T : class
    {
        //var crm = new
        //{
        //    client_id = client.ClientId,
        //    cars_owned = client.ClientInfo.CarsOwned,
        //    membership = client.ClientInfo.Membership,
        //};
        //var result = await AgentRequest.SendRequestAsync(agentName, prompt, transcript, crm);
        //var response = AgentRequest.ToJson(result)!.ToString();

        string response = string.Empty;
        if (agentName == "jarvis")
        {
            response = """
            {
              "timestamp": "2025-07-30T12:44:02Z",
              "dialogue_chunk": "spk_1 (NEGATIVE [Anger]): This is ridiculous! I've called four times and no one helps me!",
              "recommendations": [
                {
                "type": "Red Flag",
                  "urgency": "🔴 Urgent",
                  "text": "⚠️ RED FLAG: Client shows verbal aggression — `This is ridiculous! I've called four times...`"
                },
                {
                "type": "Soft Skill Coaching",
                  "urgency": "🟠 Suggested",
                  "text": "Try de-escalating with a phrase like: `I hear you. Let's get this sorted.`"
                },
                {
                "type": "Troubleshooting Guidance",
                  "urgency": "⚪ Optional",
                  "text": "Check KB article TPMS-002 if tire pressure light mentioned."
                }
              ]
            }
            """;
        }
        else if (agentName == "wintermute")
        {
            response = """
            {
                "client_profile":{
                "communication_style_tags":[
                   "Anxious",
                     "Easily Frustrated",
                     "Quick to Alarm",
                     "Cools Down After Resolution"
                ],
                  "common_issues":[
                     "Unfamiliar with basic car features and maintenance",
                     "Difficulty with appointment scheduling system"
                  ],
                  "conflict_escalation_history":[
                     {
                    "date":"Not specified",
                        "topic":"Missed service appointment",
                        "resolution":"Rescheduled with priority lane"
                     }
                  ],
                  "tone_shift_emotional_trend":"Initially panicked or frustrated, but calms down once solutions are provided",
                  "membership_level":"Gold"
                }
            }
            """;
        }
        else if (agentName == "glados")
        {
            response = """
            {
              "evaluation_id": "eval_12345",
              "call_id": "call_67890",
              "timestamp_utc": "2023-10-12T10:15:30Z",
              "channel_type": "Call",
              "operator_id": "operator_01",
              "team_lead_id": "team_lead_01",
              "client_id": "client_123",
              "dialogue_summary": {
                "call_topic_tags": ["Billing Issue", "Account Setup"],
                "client_issue": "Customer unable to log into account after password reset.",
                "outcome": "Issue resolved and customer successfully logged in.",
                "client_journey_context": "Customer first contacted support about this issue yesterday."
              },
              "performance_rating": {
                "level": "Good",
                "final_score_normalized": 0.85
              },
              "critical_red_flags": [
                {
                  "flag_type": "Compliance",
                  "description": "Agent failed to confirm customer identity before accessing sensitive data.",
                  "quote": "Let me just check your account details without verification."
                }
              ],
              "coaching_opportunities": {
                "key_strength": {
                  "criterion": "Empathy",
                  "situation": "Customer was frustrated with login issues.",
                  "behavior": "Agent acknowledged frustration and provided reassurance.",
                  "impact": "Customer felt understood and became more cooperative."
                },
                "main_area_for_development": {
                  "criterion": "Compliance",
                  "situation": "Agent handled account-sensitive information.",
                  "behavior": "Failed to verify customer identity before accessing account.",
                  "impact": "Risk of data privacy violation.",
                  "suggested_coaching_method": "Provide training on compliance protocols and role-playing exercises."
                }
              },
              "detailed_scorecard": [
                {
                  "criterion_id": "1",
                  "criterion_name": "Greeting and Introduction",
                  "score": 10,
                  "max_score_for_criterion": 10,
                  "evaluation_type": "Auto-Scored",
                  "justification": "Agent greeted the customer politely and introduced themselves.",
                  "supporting_quote": "Hello, this is John from customer support. How can I assist you today?"
                },
                {
                  "criterion_id": "2",
                  "criterion_name": "Identity Verification",
                  "score": null,
                  "max_score_for_criterion": 10,
                  "evaluation_type": "AI-Flagged",
                  "justification": "Agent skipped identity verification steps.",
                  "supporting_quote": null
                }
              ],
              "recurring_operator_patterns": [
                {
                  "pattern_type": "strength",
                  "description": "Consistently demonstrates empathy in customer interactions.",
                  "occurrences": 25,
                  "root_cause_hypothesis": "Agent has strong interpersonal communication skills.",
                  "example_call_ids": ["call_54321", "call_98765"]
                },
                {
                  "pattern_type": "weakness",
                  "description": "Frequently skips required compliance steps.",
                  "occurrences": 8,
                  "root_cause_hypothesis": "Lack of understanding of compliance policies.",
                  "example_call_ids": ["call_24680", "call_13579"]
                }
              ],
              "metadata": {
                "recording_url": "https://recordings.example.com/call_67890",
                "evaluation_type": "AI_Automated",
                "qa_analyst_id": null,
                "ai_model_details": {
                  "model_version": "QA_Prompt_v3.1",
                  "evaluation_confidence_score": 0.94
                }
              }
            }
            """;
        }

        var webSocket = await webSocketManager.GetWebSocketAsync(client.ClientId); // Використовуємо ClientId як userId

        if (webSocket != null && webSocket.State == WebSocketState.Open)
        {
            // Перетворення відповіді у формат WebSocket повідомлення
            var encodedMessage = Encoding.UTF8.GetBytes(response);
            var buffer = new ArraySegment<byte>(encodedMessage);

            try
            {
                // Відправляємо результат через WebSocket
                await webSocket.SendAsync(buffer, WebSocketMessageType.Text, true, CancellationToken.None);
                Console.WriteLine($"Sent to client {client.ClientId}: {response}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending response to client {client.ClientId}: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine($"WebSocket for client {client.ClientId} is not open or available.");
        }
    }


    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.Configure<KestrelServerOptions>(options =>
        {
            options.Limits.MaxRequestBodySize = 1024 * 1024 * 1024; // 1024 MB
        });

        builder.Services.AddAntiforgery();

        builder.WebHost.UseUrls(HostUrl);

        builder.Services.AddCors(options =>
        {
            options.AddPolicy(
            "AllowAll",
            builder =>
            {
                builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        builder.Services.AddEndpointsApiExplorer();

        builder.Services.ConfigureHttpJsonOptions(options =>
        {
            // Example: Add a custom JSON converter for enums to be serialized as strings
            options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());

            // Example: Enable pretty printing for JSON output
            options.SerializerOptions.WriteIndented = true;

            // Add other JsonSerializerOptions as needed
        });

        builder.Services.AddSingleton<IClientWebSocketManager, ClientWebSocketManager>();

        builder.Services.AddHangfire(config => config.UseMemoryStorage()); // You can use SQL Server or other storage options
        builder.Services.AddHangfireServer();

        builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
        {
            // Example: Add the same custom JSON converter for enums as above
            options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());

            // Add other JsonSerializerOptions as needed
        });

        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Call centre agents API", Version = "v1" });
            c.EnableAnnotations();
        });

        var app = builder.Build();

        app.UseHangfireDashboard();

        app.UseCors("AllowAll");
        app.UseAntiforgery();

        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Call centre agents API V1");
        });

        // Enable WebSocket support
        app.UseWebSockets();

        var activeWebSockets = new Dictionary<string, WebSocket>();

        var credentialChain = new CredentialProfileStoreChain();
        if (!credentialChain.TryGetAWSCredentials(profileName, out var awsCredentials))
        {
            Console.WriteLine($"{DateTime.UtcNow}: Unable to load credentials for profile '{profileName}'.");
            return;
        }

        comprehendClient = new AmazonComprehendClient(awsCredentials, DefaultRegion);

        // Define the WebSocket route for transcription
        app.Map("/transcribe", async context =>
        {
            if (context.WebSockets.IsWebSocketRequest)
            {
                var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                Console.WriteLine($"{DateTime.UtcNow}: WebSocket connection established.");

                try
                {
                    await HandleTranscriptionSessionAsync(webSocket);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{DateTime.UtcNow}: Error during transcription: {ex.Message}");
                }
            }
            else
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("WebSocket connection required");
            }
        });

        app.Map("/agents", async context =>
        {
            if (context.WebSockets.IsWebSocketRequest)
            {
                var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                Console.WriteLine($"{DateTime.UtcNow}: WebSocket connection established.");

                try
                {
                    // Використання DI для отримання сервісу WebSocketManager
                    var webSocketManager = app.Services.GetRequiredService<IClientWebSocketManager>();

                    // Отримуємо userId із query string
                    var userId = context.Request.Query["clientId"]; // наприклад: ws://server/agents?clientId=123
                    if (string.IsNullOrWhiteSpace(userId))
                    {
                        await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "User ID is required", CancellationToken.None);
                        return;
                    }

                    // Регістрація нового WebSocket-з'єднання
                    await webSocketManager.StoreWebSocketAsync(userId!, webSocket);

                    // Обробка з'єднання WebSocket поки клієнт не закриє
                    var buffer = new byte[1024 * 4];

                    while (!webSocket.CloseStatus.HasValue)
                    {
                        var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

                        if (result.MessageType == WebSocketMessageType.Text)
                        {
                            // Обробка текстових повідомлень від клієнта
                            var receivedMessage = Encoding.UTF8.GetString(buffer, 0, result.Count);
                            Console.WriteLine($"Received from user {userId}: {receivedMessage}");

                            // Наприклад, відповідаємо ехо-повідомленням:
                            var encodedMessage = Encoding.UTF8.GetBytes($"Echo: {receivedMessage}");
                            var responseBuffer = new ArraySegment<byte>(encodedMessage);
                            await webSocket.SendAsync(responseBuffer, WebSocketMessageType.Text, true, CancellationToken.None);
                        }
                    }

                    // Коли WebSocket-запит закритий, видаляємо з'єднання
                    await webSocketManager.RemoveWebSocketAsync(userId!);

                    // Закриваємо WebSocket з'єднання
                    await webSocket.CloseAsync(webSocket.CloseStatus.Value, webSocket.CloseStatusDescription, CancellationToken.None);
                    Console.WriteLine($"{DateTime.UtcNow}: WebSocket connection with user {userId} closed.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{DateTime.UtcNow}: WebSocket error: {ex.Message}");
                }
            }
            else
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("WebSocket connection required");
            }
        });

        app.MapPost("/api/crm", async (string clientId) =>
        {
            var client = CrmMock.Clients.FirstOrDefault(c => c.ClientId == clientId);
            return Results.Ok(await Task.FromResult(new { client = client!.ClientInfo, lastCalls = client!.CallSummaryHistory }));
        });

        app.MapPost("/api/uploadfile", async (IFormFile file) =>
        {

            if (file == null || file.Length == 0)
            {
                return Results.BadRequest("No file uploaded.");
            }

            if (file.Length > 0)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");

                // Ensure the directory exists
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var filePath = Path.Combine(folderPath, file.FileName);

                // Save the file to the server
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var transcript = await OfflineTranscription(filePath);

                var filePathAnalyse = Path.Combine(folderPath, "for_analyse.txt");
                await File.WriteAllLinesAsync(filePathAnalyse, transcript);

                return Results.Ok(transcript);
            }
            else
            {
                return Results.BadRequest("Received an empty file.");
            }
        }).DisableAntiforgery();


        app.MapGet("/api/analyse/{clientId}", (string clientId) =>
        {
            var webSocketManager = app.Services.GetRequiredService<IClientWebSocketManager>();
            var client = CrmMock.Clients.FirstOrDefault(c => c.ClientId == clientId)!;

            bool redFlags = client.CallsHistory.Any(innerList => innerList.Any(message => message.Contains("(NEGATIVE ")));
            if (redFlags)
            {
                BackgroundJob.Enqueue(() => SendRequestAsyncWithResponse(
                    webSocketManager,
                    "jarvis",
                    "Ask for suggestions for support agent.",
                    client.CallsHistory,
                    client
                ));

                return Results.Ok("red-flags");
            }

            return Results.Ok("ok");
        });

        app.MapGet("/api/start-call/{clientId}", (string clientId) =>
        {
            var webSocketManager = app.Services.GetRequiredService<IClientWebSocketManager>();
            var client = CrmMock.Clients.FirstOrDefault(c => c.ClientId == clientId)!;

            BackgroundJob.Enqueue(() => SendRequestAsyncWithResponse(
                webSocketManager,
                "wintermute",
                $"Generate CLIENT PROFILE & COMMUNICATION STYLE for client {client}.",
                client.CallsHistory,
                client
            ));

            return Results.Ok(client.CallsHistory);
        });

        app.MapGet("/api/end-call/{clientId}", (string clientId) =>
        {
            var webSocketManager = app.Services.GetRequiredService<IClientWebSocketManager>();
            var client = CrmMock.Clients.FirstOrDefault(c => c.ClientId == clientId)!;

            BackgroundJob.Enqueue(() => SendRequestAsyncWithResponse(
                webSocketManager,
                "glados",
                "Analyze customer transcript performance.",
                client.CallsHistory,
                client
            ));

            return Results.Ok();
        });

        await app.RunAsync();
    }

    public static async Task<string> DetectSentiment(AmazonComprehendClient comprehendClient, string text)
    {
        // Perform sentiment analysis
        var request = new DetectSentimentRequest
        {
            Text = text,
            LanguageCode = "en" // Specify the language code; English is "en".
        };

        var response = await comprehendClient.DetectSentimentAsync(request);
        // Map sentiment to mood/emotion
        string emotion = MapSentimentToMood(response.Sentiment);
        return $"{response.Sentiment} [{emotion}]";
    }

    public static async Task<string> RunTranscription(AmazonTranscribeServiceClient transcribeClient, string wavfileName)
    {
        string jobName = Guid.NewGuid().ToString();
        string s3Uri = $"s3://{BucketName}/{wavfileName}"; // Replace with your S3 bucket and file path
        string languageCode = "en-US"; // Replace with your desired language code

        var request = new StartTranscriptionJobRequest
        {
            TranscriptionJobName = jobName,
            Media = new Media { MediaFileUri = s3Uri },
            MediaFormat = "wav",
            LanguageCode = languageCode,
            OutputBucketName = BucketName,
            // IdentifyMultipleLanguages = true,
            Settings = new Settings
            {
                ShowSpeakerLabels = true, // Enable speaker identification
                MaxSpeakerLabels = 5      // Max number of speakers to identify (set based on your audio)
            }
        };

        try
        {
            var response = await transcribeClient.StartTranscriptionJobAsync(request);
            Console.WriteLine($"Transcription job started: {response.TranscriptionJob.TranscriptionJobName}");

            var getRequest = new GetTranscriptionJobRequest
            {
                TranscriptionJobName = jobName
            };

            TranscriptionJob? transcriptionJob = null;
            // Polling loop
            while (true)
            {
                var getResponse = await transcribeClient.GetTranscriptionJobAsync(getRequest);
                transcriptionJob = getResponse.TranscriptionJob;

                Console.WriteLine($"Job status: {transcriptionJob.TranscriptionJobStatus}");

                if (transcriptionJob.TranscriptionJobStatus == TranscriptionJobStatus.COMPLETED ||
                    transcriptionJob.TranscriptionJobStatus == TranscriptionJobStatus.FAILED)
                {
                    break;
                }

                Thread.Sleep(1000); // Wait 1 seconds before polling again (adjust as needed)
            }

            // Handle the result
            if (transcriptionJob.TranscriptionJobStatus == TranscriptionJobStatus.COMPLETED)
            {
                Console.WriteLine($"Transcription completed. Transcript URL: {transcriptionJob.Transcript.TranscriptFileUri}");
                return jobName;
            }
            else
            {
                Console.WriteLine($"Transcription failed. Reason: {transcriptionJob.FailureReason}");
                return string.Empty;
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error starting transcription job: {ex.Message}");
        }

        return string.Empty;
    }

    public static List<DialogLine> ParseTranscriptionFile(string jsonFilePath)
    {
        string transcriptionJson = File.ReadAllText(jsonFilePath);

        // Parse the JSON
        JsonNode transcriptionData = JsonNode.Parse(transcriptionJson)!;

        // Extract the audio segments
        var audioSegments = transcriptionData?["results"]?["audio_segments"]?.AsArray();

        if (audioSegments == null)
        {
            Console.WriteLine("No audio segments found in the transcription JSON.");
            return new List<DialogLine>();
        }

        // Parse and format the dialogue
        return ParseDialogueFromSegments(audioSegments);
    }

    private static List<DialogLine> ParseDialogueFromSegments(JsonArray audioSegments)
    {
        var dialogue = new List<DialogLine>();

        foreach (var segment in audioSegments)
        {
            // Пряма робота зі значеннями JSON
            string startTime = segment?["start_time"]?.ToString() ?? string.Empty;
            string speaker = segment?["speaker_label"]?.ToString() ?? string.Empty;
            string text = segment?["transcript"]?.ToString() ?? string.Empty;
            string emotion = segment?["emotion"]?.ToString() ?? string.Empty;

            // Створюємо об'єкт DialogLine і додаємо до списку
            dialogue.Add(new DialogLine
            {
                StartTime = startTime,
                Speaker = speaker,
                Text = text,
                Emotion = emotion
            });
        }

        return dialogue;
    }

    public static async Task<List<string>> OfflineTranscription(string uploadedFile)
    {
        var credentialChain = new CredentialProfileStoreChain();
        if (!credentialChain.TryGetAWSCredentials(profileName, out var awsCredentials))
        {
            Console.WriteLine($"Unable to load credentials for profile '{profileName}' from .aws/credentials.");
            return new List<string> { "ERROR_PROCESSING_FILE" };
        }

        var s3Client = new AmazonS3Client(awsCredentials, DefaultRegion);

        var fileName = Guid.NewGuid().ToString() + ".wav";

        UploadFileAsync(s3Client, uploadedFile, fileName).Wait();

        var transcribeClient = new AmazonTranscribeServiceClient(awsCredentials, DefaultRegion);
        var jobName = await RunTranscription(transcribeClient, fileName);
        if (!string.IsNullOrEmpty(jobName))
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");
            var filePath = Path.Combine(folderPath, "temp.json");
            await DownloadFileAsync(s3Client, $"{jobName}.json", filePath);

            var dialogs = ParseTranscriptionFile(filePath);

            var result = new List<string>();
            foreach (var dialogue in dialogs)
            {
                dialogue.Emotion = await DetectSentiment(comprehendClient!, dialogue.Text);
                var line = $"{dialogue.Speaker} ({dialogue.Emotion}): {dialogue.Text}";
                Console.WriteLine(line);
                result.Add(line);
            }

            return result;
        }

        return new List<string> { "ERROR_PROCESSING_FILE" };
    }

    static string MapSentimentToMood(string sentiment)
    {
        switch (sentiment.ToLower())
        {
            case "positive": return "Calm / Positive";
            case "negative": return "Anger / Frustration";
            case "neutral": return "Neutral";
            case "mixed": return "Uncertain / Conflict";
            default: return "Unknown";
        }
    }

    /// <summary>
    /// Handles the WebSocket transcription session and streams audio data to AWS Transcribe.
    /// </summary>
    private static async Task HandleTranscriptionSessionAsync(WebSocket webSocket)
    {
        // Step 1: Initialize AWS credentials
        var credentialChain = new CredentialProfileStoreChain();
        if (!credentialChain.TryGetAWSCredentials(profileName, out var awsCredentials))
        {
            Console.WriteLine($"{DateTime.UtcNow}: Unable to load credentials for profile '{profileName}'.");
            return;
        }

        using var transcribeClient = new AmazonTranscribeStreamingClient(awsCredentials, DefaultRegion);

        // Step 2: Configure the transcription request
        var transcriptionRequest = new StartStreamTranscriptionRequest
        {
            LanguageCode = LanguageCode,
            MediaEncoding = MediaEncoding.Pcm,
            MediaSampleRateHertz = AudioSampleRate,
            ShowSpeakerLabel = true,
        };

        // Step 3. Define the AudioStreamPublisher delegate (stream from WebSocket)
        var receiveBuffer = new byte[4 * 1024]; // 4 KB buffer for audio chunks
        transcriptionRequest.AudioStreamPublisher = async () =>
        {
            try
            {
                // Await WebSocket audio chunk
                var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(receiveBuffer), CancellationToken.None);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    Console.WriteLine($"{DateTime.UtcNow}: WebSocket connection closed by client.");
                    return null;
                }

                if (result.MessageType == WebSocketMessageType.Binary && result.Count > 0)
                {
                    return new AudioEvent
                    {
                        AudioChunk = new MemoryStream(receiveBuffer, 0, result.Count)
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateTime.UtcNow}: Error reading WebSocket audio: {ex.Message}");
            }

            return null;
        };

        try
        {
            using var response = await transcribeClient.StartStreamTranscriptionAsync(transcriptionRequest);

            Console.WriteLine($"{DateTime.UtcNow}: AWS Transcription session started successfully.");

            // Register event handlers
            response.TranscriptResultStream.TranscriptEventReceived += (sender, args) =>
            {
                foreach (var result in args.EventStreamEvent.Transcript.Results)
                {
                    if ((bool)!result.IsPartial!) // Only process finalized results
                    {
                        var transcript = result.Alternatives.FirstOrDefault()?.Transcript;
                        string speaker = result.Alternatives.FirstOrDefault()?.Items.FirstOrDefault()?.Speaker ?? "999";
                        if (!string.IsNullOrEmpty(transcript))
                        {
                            Console.WriteLine($"{DateTime.UtcNow}: Finalized Transcript: {transcript}");

                            // Optional: Send the transcriptions back to the WebSocket client
                            if (webSocket.State == WebSocketState.Open)
                            {
                                var sentiment = DetectSentiment(comprehendClient!, transcript).Result;
                                transcript = $"speaker_{speaker}: {transcript} {sentiment})";
                                var json = $"{{\"transcript\": \"{transcript}\"}}";
                                var jsonBytes = Encoding.UTF8.GetBytes(json);
                                webSocket.SendAsync(new ArraySegment<byte>(jsonBytes), WebSocketMessageType.Text, true, CancellationToken.None).Wait();
                            }
                        }
                    }
                }
            };

            response.TranscriptResultStream.ExceptionReceived += (sender, args) =>
            {
                Console.WriteLine($"{DateTime.UtcNow}: AWS Transcription error: {args.EventStreamException.Message}");
            };

            await response.TranscriptResultStream.StartProcessingAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{DateTime.UtcNow}: Error in transcription session: {ex.Message}");
        }

        // Ensure the transcription session shuts down gracefully
        await CloseWebSocketAsync(webSocket);
    }

    /// <summary>
    /// Closes the WebSocket connection safely.
    /// </summary>
    private static async Task CloseWebSocketAsync(WebSocket webSocket)
    {
        Console.WriteLine($"{DateTime.UtcNow}: Closing WebSocket connection...");
        if (webSocket.State == WebSocketState.Open)
        {
            await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Session ended", CancellationToken.None);
        }
        Console.WriteLine($"{DateTime.UtcNow}: WebSocket connection closed successfully.");
    }
}