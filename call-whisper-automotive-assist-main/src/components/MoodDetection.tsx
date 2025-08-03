
import { useState, useEffect } from "react";
import { Badge } from "@/components/ui/badge";
import { Smile, Meh, Frown } from "lucide-react";

const moods = [
  { name: "Frustrated", color: "bg-red-500", textColor: "text-red-600", icon: Frown, status: "🟥" },
  { name: "Neutral", color: "bg-yellow-500", textColor: "text-yellow-600", icon: Meh, status: "🟧" },
  { name: "Positive", color: "bg-green-500", textColor: "text-green-600", icon: Smile, status: "🟩" }
];

export const MoodDetection = () => {
  const [currentMood, setCurrentMood] = useState(0);

  // Simulate real-time mood changes
  useEffect(() => {
    const interval = setInterval(() => {
      setCurrentMood((prev) => Math.floor(Math.random() * 3));
    }, 5000);

    return () => clearInterval(interval);
  }, []);

  const mood = moods[currentMood];
  const MoodIcon = mood.icon;

  return (
    <div className="p-3 h-full flex items-center">
      <h3 className="text-sm font-semibold text-gray-900 mr-3 min-w-fit">
        Mood:
      </h3>
      
      <div className="flex items-center space-x-2 flex-1">
        <div className={`w-8 h-8 ${mood.color} rounded-full flex items-center justify-center flex-shrink-0`}>
          <MoodIcon className="w-4 h-4 text-white" />
        </div>
        
        <div className="flex items-center space-x-2 min-w-0">
          <span className="text-lg">{mood.status}</span>
          <Badge variant="outline" className={`${mood.textColor} border-current text-xs`}>
            {mood.name}
          </Badge>
        </div>
      </div>
    </div>
  );
};
