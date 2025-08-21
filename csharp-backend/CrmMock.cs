namespace CallCentreApi;

public class CrmCallSummaryHistory
{
    public string Kind { get; set; } = string.Empty; // call // calendar // warning // done // car 
    public string Topic { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public DateTime Date { get; set; }
}


public class CrmClientInfo
{
    public string ClientName { get; set; } = string.Empty;
    public string ClientPhone { get; set; } = string.Empty;
    public string Membership { get; set; } = string.Empty;
    public List<string> CarsOwned { get; set; } = new List<string>();
}

public class CrmClient
{
    public string ClientId { get; set; } = string.Empty;
    public CrmClientInfo ClientInfo { get; set; } = default!;
    public List<CrmCallSummaryHistory> CallSummaryHistory { get; set; } = new List<CrmCallSummaryHistory>();
    public List<List<string>> CallsHistory { get; set; } = new List<List<string>>();
}

public static class CrmMock
{
    public static List<CrmClient> Clients { get; set; }

    static CrmMock()
    {
        var callSummary = new List<CrmCallSummaryHistory>
            {
                new CrmCallSummaryHistory
                {
                     Kind = "call",
                     Topic = "Oil Change Issue",
                     Action = "Called 3 times about delayed oil change service",
                     Date = DateTime.Today.AddDays(2)
                },

                new CrmCallSummaryHistory
                {
                     Kind = "schedule",
                     Topic = "Tire Appointment",
                     Action = "Requested tire rotation reschedule",
                     Date = DateTime.Today.AddDays(5)
                },

                new CrmCallSummaryHistory
                {
                     Kind = "warranty",
                     Topic = "Warranty Concern",
                     Action = "Asked about extended warranty coverage",
                     Date = DateTime.Today.AddDays(7)

                },

                new CrmCallSummaryHistory
                {
                     Kind = "success",
                     Topic = "Brake Service",
                     Action = "Satisfied with brake pad replacement",
                     Date = DateTime.Today.AddDays(12)

                },
                new CrmCallSummaryHistory
                {
                     Kind = "vehicle",
                     Topic = "Vehicle Recall",
                     Action = "Inquired about recall notifications",
                     Date = DateTime.Today.AddDays(15)
                },
            };


        Clients = new List<CrmClient>
        {
            new CrmClient
            {
                ClientId = "74829",
                ClientInfo = new CrmClientInfo
                {
                    ClientName = "Sara Holloway",
                    ClientPhone = "(555) 123-4567",
                    CarsOwned = new[] { "Toyota Camry 2021" }.ToList(),
                    Membership = "Gold",
                },
                CallSummaryHistory = callSummary,
                CallsHistory = new List<List<string>>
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
                }
            },

            new CrmClient
            {
                ClientId = "83872",
                ClientInfo = new CrmClientInfo
                {
                    ClientName = "Joseph Marin",
                    ClientPhone="(555) 123-76543",
                    CarsOwned = new[] { "BMW M5" }.ToList(),
                    Membership = "Bronze",
                },
                CallSummaryHistory = callSummary,
                CallsHistory = new List<List<string>>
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
                    }
                }
            },

            new CrmClient
            {
                ClientId = "28485",
                ClientInfo = new CrmClientInfo
                {
                    ClientPhone =" (555) 123-7890",
                    ClientName = "Terry Black",
                    CarsOwned = new[] { "Tesla Model X" }.ToList(),
                    Membership = "Silver",
                },
                CallSummaryHistory = callSummary,
                CallsHistory = new List<List<string>>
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
                }
            },
        };
    }
}
