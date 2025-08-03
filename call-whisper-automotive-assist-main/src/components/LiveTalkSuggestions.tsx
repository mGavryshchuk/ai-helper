
import { useState } from "react";
import { ScrollArea } from "@/components/ui/scroll-area";
import { Card } from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";
import { Collapsible, CollapsibleContent, CollapsibleTrigger } from "@/components/ui/collapsible";
import { Target, Heart, MessageSquare, ChevronDown } from "lucide-react";

const whatToSay = [
  "I understand your concern about the oil change",
  "Let me check that information for you right away",
  "I can see you're a valued customer with us",
  "That's a valid point you're making",
  "I'll make sure we resolve this today"
];

const howToSayIt = [
  "Use a calm, steady tone",
  "Pause briefly before responding",
  "Mirror their speaking pace",
  "Keep sentences short and clear",
  "Acknowledge their feelings first"
];

export const LiveTalkSuggestions = () => {
  const [isOpen, setIsOpen] = useState(true);

  return (
    <Collapsible open={isOpen} onOpenChange={setIsOpen} className="h-full flex flex-col">
      <CollapsibleTrigger className="p-4 flex items-center justify-between hover:bg-gray-50 transition-colors flex-shrink-0">
        <h3 className="text-lg font-semibold text-gray-900 flex items-center">
          <MessageSquare className="w-5 h-5 mr-2 text-purple-600" />
          Live Suggestions
        </h3>
        <ChevronDown className={`w-4 h-4 text-gray-500 transition-transform ${isOpen ? 'rotate-180' : ''}`} />
      </CollapsibleTrigger>
      
      <CollapsibleContent className="flex-1 min-h-0">
        <div className="px-4 pb-4 h-full">
          <ScrollArea className="h-full">
            <div className="space-y-4 pr-2">
              {/* What to Say Section */}
              <div>
                <div className="flex items-center space-x-2 mb-3">
                  <Target className="w-4 h-4 text-blue-600" />
                  <h4 className="font-medium text-gray-900">What to Say</h4>
                </div>
                <div className="space-y-2">
                  {whatToSay.map((suggestion, index) => (
                    <Card key={index} className="p-3 bg-blue-50 border-blue-200 hover:bg-blue-100 transition-colors cursor-pointer">
                      <p className="text-sm text-gray-800">"{suggestion}"</p>
                    </Card>
                  ))}
                </div>
              </div>

              <Separator />

              {/* How to Say It Section */}
              <div>
                <div className="flex items-center space-x-2 mb-3">
                  <Heart className="w-4 h-4 text-purple-600" />
                  <h4 className="font-medium text-gray-900">How to Say It</h4>
                </div>
                <div className="space-y-2">
                  {howToSayIt.map((tip, index) => (
                    <Card key={index} className="p-3 bg-purple-50 border-purple-200 hover:bg-purple-100 transition-colors">
                      <p className="text-sm text-gray-800">{tip}</p>
                    </Card>
                  ))}
                </div>
              </div>
            </div>
          </ScrollArea>
        </div>
      </CollapsibleContent>
    </Collapsible>
  );
};
