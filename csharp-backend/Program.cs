namespace WebApplication10;

using Amazon;
using Amazon.Comprehend;
using Amazon.Comprehend.Model;
using Amazon.Runtime.CredentialManagement;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.SageMakerRuntime;
using Amazon.TranscribeService;
using Amazon.TranscribeService.Model;
using Amazon.TranscribeStreaming;
using Amazon.TranscribeStreaming.Model;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

public class OffLineAnalyze
{
    public JObject Glados { get; set; } = default!;
    public JObject Wintermute { get; set; } = default!;
}

public class DialogLine
{
    public double StartTime { get; set; }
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
    // private static AmazonSageMakerRuntimeClient? sageMakerClient;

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

    public enum CallEnum
    {
        Sara_Holloway,
        Joseph_Marin,
        Terry_Black,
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

        app.UseCors("AllowAll");
        app.UseAntiforgery();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Call centre agents API V1");
            });
        }

        // Enable WebSocket support
        app.UseWebSockets();

        var credentialChain = new CredentialProfileStoreChain();
        if (!credentialChain.TryGetAWSCredentials(profileName, out var awsCredentials))
        {
            Console.WriteLine($"{DateTime.UtcNow}: Unable to load credentials for profile '{profileName}'.");
            return;
        }

        comprehendClient = new AmazonComprehendClient(awsCredentials, DefaultRegion);
        // sageMakerClient = new AmazonSageMakerRuntimeClient(DefaultRegion);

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

        // app.MapPost("/api/uploadfile", async (HttpRequest request) =>
        app.MapPost("/api/uploadfile", async (IFormFile file) =>
        {
            // var file = request.Form.Files.FirstOrDefault();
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


        app.MapGet("/api/analyse", async () =>
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");
            var filePathAnalyse = Path.Combine(folderPath, "for_analyse.txt");
            var transcript = await File.ReadAllLinesAsync(filePathAnalyse);

            var redFlags = false;
            foreach (var item in transcript)
            {
                if (item.Contains("(NEGATIVE "))
                {
                    redFlags = true;
                    break;
                }
            }

            if (redFlags)
            {
                var crm = new
                {
                    client_id = "74829",
                    cars_owned = new[] { "Toyota Camry 2021" },
                    membership = "Gold"
                };

                var response = await AgentRequest.SendRequestAsync(
                    agentName: "jarvis",
                    prompt: "Generate CLIENT PROFILE & COMMUNICATION STYLE for client 74829.",
                    transcript: transcript.ToList(),
                    crm: crm
                );
                JsonNode jsonResponse = JsonNode.Parse(response.ToString(Newtonsoft.Json.Formatting.Indented))!;
                return Results.Ok(jsonResponse);
            }

            return Results.Ok(new { });
        });

        app.MapGet("/api/start-call/{id}", async (CallEnum id) =>
        {
            var call1 = new List<List<string>>
            {
                new List<string>
                {
                    "spk_0 (NEUTRAL [Neutral]): AutoSupport, David speaking. How can I help you today?",
                    "spk_1 (NEGATIVE [Panic]): Something’s BEEPING! I just got in the car and it started screaming at me! What is that!?",
                    "spk_0 (NEUTRAL [Calm]): I understand, ma’am. Let’s figure it out together. Is it a beeping sound and a lighton the dashboard?",
                    "spk_1 (NEGATIVE [Irritation]): YES. YES! It’s a red light and it’s LOUD. I swear this car hates me.",
                    "spk_0 (NEUTRAL [Empathy]): No worries. Can you tell me what the icon looks like? A seatbelt? A circle?",
                    "spk_1 (NEUTRAL [Confusion]): Uhhh... it’s like a little person with a belt? Is that... seatbelt?!",
                    "spk_0 (POSITIVE [Supportive]): Exactly! That’s the seatbelt alert. Once you buckle up, it’ll stop.",
                    "spk_1 (POSITIVE [Relief]): Oh my god. Are you kidding me. Okay... okay... it stopped.",
                    "spk_0 (POSITIVE [Professional]): All good. Happens to everyone. Anything else worrying you today?",
                    "spk_1 (NEUTRAL [Embarrassed]): No... that’s it. Thanks, I guess."
                },
                new List<string>
                {
                    "spk_0 (NEUTRAL [Neutral]): AutoSupport, Kelly speaking. How can I assist?",
                    "spk_1 (NEGATIVE [Frustration]): You people canceled my appointment and didn’t TELL me! I drove 40 minutes for nothing!",
                    "spk_0 (NEUTRAL [Clarifying]): I’m really sorry to hear that. Let me pull up your service history. What’s your plate number?",
                    "spk_1 (NEGATIVE [Irritated]): 8DHT290. I don’t even know why I bother booking online.",
                    "spk_0 (NEUTRAL [Explanation]): I see it here. The system flagged your car for recall and moved it to a special bay. An alert should’ve gone out.",
                    "spk_1 (NEGATIVE [Sarcasm]): Oh, an alert? That’s cute. I didn’t get one.",
                    "spk_0 (POSITIVE [Resolution]): I’ve just rescheduled you for tomorrow 10 AM, and I’ll add a note for a priority lane.",
                    "spk_1 (NEUTRAL [Mild Relief]): Well... okay. I guess that’s something.",
                    "spk_0 (POSITIVE [Polite]): Thank you for your patience, Sara. You’ll be in and out quickly tomorrow.",
                    "spk_1 (POSITIVE [Cool-Down]): Fine. Just make sure it’s actually on the calendar this time."
                },
                new List<string>
                {
                    "spk_1 (NEGATIVE [Frustration]): Why won’t this car start? It’s not even cold! What’s wrong with it NOW?",
                    "spk_0 (NEUTRAL [Diagnostic]): Let’s check together. Any dashboard lights on? What happens when you turn the key?",
                    "spk_1 (NEGATIVE [Impatient]): It clicks. Then nothing. Then clicks again. This is so typical.",
                    "spk_0 (NEUTRAL [Reasoning]): Sounds like the battery. When did you last have it checked?",
                    "spk_1 (NEUTRAL [Thinking]): I don’t know! I didn’t even know that’s a thing you do!",
                    "spk_0 (POSITIVE [Instructional]): I can dispatch roadside assistance to jump it. Want me to arrange that?",
                    "spk_1 (POSITIVE [Urgency]): Yes, PLEASE. I have to get to work.",
                    "spk_0 (POSITIVE [Action]): Done. You’ll get a text in 2 minutes with ETA.",
                    "spk_1 (NEUTRAL [Cooling Off]): Okay. Okay... thanks. Sorry I yelled earlier."
                }
            };

            var call2 = new List<List<string>>
            {
                new List<string>
                {
                    "spk_0 (NEUTRAL [Neutral]): AutoSupport, Maya speaking. How can I help you today?",
                    "spk_1 (POSITIVE [Polite]): Hi Maya, this is Joseph Marin. I have an appointment next week, just wanted to confirm the time and ,what's included.",
                    "spk_0 (POSITIVE [Helpful]): Sure thing, Joseph. Let me pull it up... Yes, you're scheduled for Tuesday at 9 AM. It’s a 15K mile ",
                    "spk_1 (POSITIVE [Curious]): Perfect. That includes tire rotation and oil change, right?",
                    "spk_0 (POSITIVE [Informative]): Exactly. Plus brake inspection and system check. Should take about 90 minutes.",
                    "spk_1 (POSITIVE [Reassured]): Great, that’s all I needed. Thanks so much for checking.",
                    "spk_0 (POSITIVE [Friendly]): Anytime! We’ll see you Tuesday.",
                    "spk_1 (POSITIVE [Friendly]): Looking forward to it. Bye for now."
                },
                new List<string>
                {
                    "spk_1 (NEUTRAL [Concerned]): Hi there. I'm noticing a vibration when I drive over 60 mph — not huge, but new. Thought I’d ask.",
                    "spk_0 (NEUTRAL [Diagnostic]): Thanks for calling, Joseph. Let’s look into that. Does it happen only on,highways or also on local roads?",
                    "spk_1 (NEUTRAL [Explaining]): Just highways, mostly straight roads. Steering doesn’t pull, just a hum and vibration.",
                    "spk_0 (NEUTRAL [Thinking]): That could be a tire balance issue. When was your last alignment or rotation?",
                    "spk_1 (NEUTRAL [Checking]): Hmm... maybe 6 months ago?",
                    "spk_0 (POSITIVE [Suggestive]): I recommend checking your front tire balance. We can book you for a quick inspection.",
                    "spk_1 (POSITIVE [Appreciative]): Sounds good. Let's do that. Thursday morning works?",
                    "spk_0 (POSITIVE [Action]): Booked. You’ll get a confirmation email.",
                    "spk_1 (POSITIVE [Thankful]): Thanks again. You always make this easy."
                },
                new List<string>
                {
                    "spk_1 (NEUTRAL [Polite]): Hey, I got a maintenance reminder in the app, but it doesn’t match what I expected. Just wanted to double-check.",
                    "spk_0 (NEUTRAL [Supportive]): No problem! Let’s look at your records. What does the app say?",
                    "spk_1 (NEUTRAL [Explaining]): It says brake fluid, but I thought that was done recently.",
                    "spk_0 (NEUTRAL [Verifying]): You're right — it was done 4 months ago. Let me reset that alert.",
                    "spk_1 (POSITIVE [Relieved]): Ah, okay. Just didn’t want to ignore something important.",
                    "spk_0 (POSITIVE [Professional]): Good catch either way. It’s updated now.",
                    "spk_1 (POSITIVE [Appreciative]): Thanks for confirming. Have a great day."
                },
                new List<string>
                {
                    "spk_1 (NEUTRAL [Informative]): Morning. I’m heading up north next week. Do you think I should switch to winter tires already?",
                    "spk_0 (NEUTRAL [Advising]): Depends on the forecast, but it's a good time to switch. Below 45°F, winter tires",
                    "are safer.",
                    "spk_1 (NEUTRAL [Considering]): Makes sense. Can I get that done Friday afternoon?",
                    "spk_0 (POSITIVE [Confirming]): Let me check... Yes, we have a 2 PM slot. Want me to reserve it?",
                    "spk_1 (POSITIVE [Yes]): Please do. That would be great.",
                    "spk_0 (POSITIVE [Done]): Done! You’re all set.",
                    "spk_1 (POSITIVE [Thankful]): You folks always take care of me. Thank you!"
                },
                new List<string>
                {
                    "spk_1 (NEUTRAL [Routine]): Hello! Just wondering if I can get my battery checked — no issues, just being cautious before a trip.",
                    "spk_0 (POSITIVE [Proactive]): Smart move! We can do a quick battery test in under 15 minutes. Want to swing by today?",
                    "spk_1 (POSITIVE [Flexible]): Sure, I’m in the area around 4 PM.",
                    "spk_0 (POSITIVE [Booking]): Noted — no appointment needed. Just pull into lane 2.",
                    "spk_1 (POSITIVE [Satisfied]): Great. See you then. Appreciate it as always."
                },
            };

            var call3 = new List<List<string>>
            {
                new List<string>
                {
                    "spk_0 (NEUTRAL [Neutral]): AutoSupport, this is Evan. How can I help?",
                    "spk_1 (NEUTRAL [Polite]): Hey, Terry Black here. I called for a tow about 50 minutes ago. It was supposed to be here by now.",
                    "spk_0 (NEUTRAL [Checking]): Let me check dispatch logs... okay, looks like a delay due to traffic congestion near your location.",
                    "spk_1 (NEGATIVE [Frustrated]): Would’ve been nice to know that. I’ve just been standing here.",
                    "spk_0 (NEUTRAL [Apologetic]): I agree, that’s not ideal. I’ll escalate for real-time updates and request a callback.",
                    "spk_1 (NEUTRAL [Firm]): Please do. I need to know if I should just call someone else.",
                    "spk_0 (POSITIVE [Resolution]): I’ve flagged this urgent. You’ll get a call in 5 minutes.",
                    "spk_1 (NEUTRAL [Tired]): Okay. Thanks, Evan."
                },
                new List<string>
                {
                    "spk_1 (NEGATIVE [Annoyed]): I booked a 9:30 AM appointment online. I show up, and the desk says I’m not in the system.",
                    "spk_0 (NEUTRAL [Investigating]): I’m sorry that happened. Let me look up your record — is this for oil",
                    "change and brake check?",
                    "spk_1 (NEUTRAL [Frustrated]): Yes. I even have the confirmation email. Want me to forward it?",
                    "spk_0 (NEUTRAL [Understanding]): Not necessary. I found it in the backend queue. Looks like it didn’t sync to the front desk.",
                    "spk_1 (NEUTRAL [Sharp]): So... am I just out of luck?",
                    "spk_0 (POSITIVE [Action]): No sir — I can slot you in at 10:15. Minimal delay.",
                    "spk_1 (NEUTRAL [Accepting]): Okay. Annoying, but I’ll wait."
                },
                new List<string>
                {
                    "spk_1 (NEUTRAL [Frustrated]): This is the third time this battery’s failed. And your service team said it was fine two weeks ago.",
                    "spk_0 (NEUTRAL [Acknowledging]): That’s definitely frustrating. Let’s do a deeper diagnostic this time.",
                    "spk_1 (NEGATIVE [Firm]): Yeah. Let’s actually fix it instead of testing it again.",
                    "spk_0 (NEUTRAL [Planning]): Understood. I’ll set you up for a full battery and alternator check. Tomorrow morning?",
                    "spk_1 (NEUTRAL [Direct]): Fine. But if it fails again, I expect replacement.",
                    "spk_0 (POSITIVE [Confirming]): Noted in the service notes. Covered under extended policy.",
                    "spk_1 (NEUTRAL [Final]): Good. Just want this handled."
                },
                new List<string>
                {
                    "spk_1 (NEGATIVE [Annoyed]): I was told someone would call me yesterday. Nobody did. What’s the point of logging requests if no one follows up?",
                    "spk_0 (NEUTRAL [Apologetic]): That shouldn’t have happened. Let me check the ticket... yes, it was marked for follow-up, but no outbound call was logged.",
                    "spk_1 (NEGATIVE [Irritated]): Great. So I just wasted a day waiting.",
                    "spk_0 (POSITIVE [Rectifying]): I’ll handle this personally. What time works for a call today?",
                    "spk_1 (NEUTRAL [Cooler]): Anytime after 2 PM.",
                    "spk_0 (POSITIVE [Confirming]): You’ll get that callback. I’ve scheduled it myself.",
                    "spk_1 (NEUTRAL [Dry]): Let’s hope it sticks this time."
                },
                new List<string>
                {
                    "spk_1 (NEUTRAL [Concerned]): Hi. I picked up the car this morning, and the invoice was $140 more than the estimate. Why?",
                    "spk_0 (NEUTRAL [Reviewing]): Let me check the breakdown... Looks like the extra charge was for brake fluid flush and belt adjustment.",
                    "spk_1 (NEGATIVE [Firm]): That was not approved. I would not have agreed to that.",
                    "spk_0 (NEUTRAL [Explaining]): I see a note — the tech added it due to safety concerns while inspecting. It",
                    "should’ve been called in.",
                    "spk_1 (NEGATIVE [Disappointed]): That’s not okay. Communication matters.",
                    "spk_0 (POSITIVE [Rectifying]): I’ll escalate this. We can likely adjust part of the bill under goodwill.",
                    "spk_1 (NEUTRAL [Accepting]): Fine. Let me know when it’s done."
                },
            };

            var calls = new List<List<List<string>>> { call1, call2, call3 };            

            var crm1 = new
            {
                client_id = "74829",
                cars_owned = new[] { "Toyota Camry 2021" },
                membership = "Gold"
            };

            var crm2 = new
            {
                client_id = "83872",
                cars_owned = new[] { "BMW M5" },
                membership = "Bronze"
            };

            var crm3 = new
            {
                client_id = "28485",
                cars_owned = new[] { "Tesla Model X" },
                membership = "Silver"
            };

            var crms = new[] { crm1, crm2, crm3 };

            var transcript = calls[(int)id];
            var crm = crms[(int)id];

            var result = await AgentRequest.SendRequestAsync(
                agentName: "wintermute",
                prompt: "Generate CLIENT PROFILE & COMMUNICATION STYLE for client 74829.",
                transcript: transcript,
                crm: crm
            );

            JsonNode response = JsonNode.Parse(result.ToString(Newtonsoft.Json.Formatting.Indented))!;
            return Results.Ok(new { text = call1, result = response });
        });

        app.MapGet("/api/end-call/", async () =>
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");
            var filePathAnalyse = Path.Combine(folderPath, "for_analyse.txt");
            var transcript = await File.ReadAllLinesAsync(filePathAnalyse);

            var crm = new
            {
                client_id = "74829",
                cars_owned = new[] { "Toyota Camry 2021" },
                membership = "Gold"
            };

            var result = await AgentRequest.SendRequestAsync(
                agentName: "glados",
                prompt: "Analyze customer transcript performance.",
                transcript: transcript.ToList(),
                crm: crm
            );

            JsonNode response = JsonNode.Parse(result.ToString(Newtonsoft.Json.Formatting.Indented))!;
            return Results.Ok(response);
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

    /// <summary>
    /// Parses audio segments and returns the dialogue in "Speaker Label: Transcription" format.
    /// </summary>
    /// <param name="audioSegments">The JToken representing audio_segments in the JSON.</param>
    /// <returns>A string representing the entire dialogue.</returns>
    public static List<DialogLine> ParseDialogueFromSegments(JToken audioSegments)
    {
        // Initialize a list to store the conversation
        var dialogue = new List<DialogLine>();

        foreach (var segment in audioSegments)
        {
            // Extract speaker label and transcript
            string? speaker = segment["speaker_label"]?.ToString();
            string? transcript = segment["transcript"]?.ToString();
            string? startTime = segment["start_time"]?.ToString();

            // If both speaker and transcript exist, format the dialogue line
            if (!string.IsNullOrEmpty(speaker) && !string.IsNullOrEmpty(transcript) && !string.IsNullOrEmpty(startTime))
            {
                dialogue.Add(new DialogLine { StartTime = double.Parse(startTime), Speaker = speaker, Text = transcript });
            }
        }

        return dialogue;
    }

    public static List<DialogLine> ParseTranscriptionFile(string jsonFilePath)
    {
        string transcriptionJson = File.ReadAllText(jsonFilePath);

        // Parse the JSON
        JObject transcriptionData = JObject.Parse(transcriptionJson);

        // Extract the audio segments (dialogue information)
        var audioSegments = transcriptionData["results"]?["audio_segments"];

        if (audioSegments == null)
        {
            Console.WriteLine("No audio segments found in the transcription JSON.");
            return [];
        }

        // Parse and format the dialogue
        var dialogue = ParseDialogueFromSegments(audioSegments);

        // Print the formatted dialogue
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

    //private static async Task<OffLineAnalyze> ForwardToAgent(List<string> inputText)
    //{
    //    var transcripts = ChunkBy(inputText, 10);

    //    // wintermute - саммарі попередніх дзвінків клієнта, перед дзвінком
    //    // glados - оцінка оператора по транскриптам дзвінків
    //    // Jarvis - помічник в реальному часі

    //    // CRM-дані
    //    var crm = new
    //    {
    //        client_id = "74829",
    //        cars_owned = new[] { "Toyota Camry 2021" },
    //        membership = "Gold"
    //    };

    //    //var response0 = await AgentRequest.SendRequestAsync(
    //    //    agentName: "Jarvis",
    //    //    prompt: "Generate CLIENT PROFILE & COMMUNICATION STYLE for client 74829.",
    //    //    transcripts: transcripts,
    //    //    crm: crm
    //    //);
    //    //Console.WriteLine(response0.ToString(Newtonsoft.Json.Formatting.Indented));


    //    var response1 = await AgentRequest.SendRequestAsync(
    //        agentName: "glados",
    //        prompt: "Analyze customer transcript performance.",
    //        transcripts: transcripts,
    //        crm: crm
    //    );

    //    var response2 = await AgentRequest.SendRequestAsync(
    //        agentName: "wintermute",
    //        prompt: "Generate CLIENT PROFILE & COMMUNICATION STYLE for client 74829.",
    //        transcripts: transcripts,
    //        crm: crm
    //    );

    //    return new OffLineAnalyze { Glados = response1, Wintermute = response2 };
    //}

    private static List<List<T>> ChunkBy<T>(List<T> source, int chunkSize)
    {
        return source
            .Select((x, i) => new { Index = i, Value = x })
            .GroupBy(x => x.Index / chunkSize)
            .Select(x => x.Select(v => v.Value).ToList())
            .ToList();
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