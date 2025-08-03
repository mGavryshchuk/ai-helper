
import { CustomerProfile } from "@/components/CustomerProfile";
import { PreviousCallsRecommendations } from "@/components/PreviousCallsRecommendations";
import { MoodDetection } from "@/components/MoodDetection";
import { LiveTalkSuggestions } from "@/components/LiveTalkSuggestions";
import { QuestionAssistant } from "@/components/QuestionAssistant";

const Index = () => {
  return (
    <div className="min-h-screen bg-gray-50 flex">
      {/* Main content area (75% width) */}
      <div className="flex-1">
        <iframe 
          src="https://ai.haisynskaha.duckdns.org" 
          className="w-full h-full border-0"
          title="AI Assistant Interface"
          allow="microphone; camera"
          allowFullScreen
        />
      </div>

      {/* Assistant Panel (25% width) */}
      <div className="w-1/4 bg-white border-l border-gray-200 shadow-xl flex flex-col h-screen">
        {/* Section 1: Customer Profile - Fixed height */}
        <div className="h-40 border-b border-gray-200">
          <CustomerProfile />
        </div>

        {/* Section 2: Previous Calls Recommendations - Expandable */}
        <div className="border-b border-gray-200">
          <PreviousCallsRecommendations />
        </div>

        {/* Section 3: Real-time Mood Detection - Smaller height */}
        <div className="h-20 border-b border-gray-200">
          <MoodDetection />
        </div>

        {/* Section 4: Question Assistant - Expandable */}
        <div className="border-b border-gray-200">
          <QuestionAssistant />
        </div>

        {/* Section 5: Live Talk Suggestions - Remaining space */}
        <div className="flex-1 min-h-0">
          <LiveTalkSuggestions />
        </div>
      </div>
    </div>
  );
};

export default Index;
