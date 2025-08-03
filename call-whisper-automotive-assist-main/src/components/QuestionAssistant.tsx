
import { useState } from "react";
import { Textarea } from "@/components/ui/textarea";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Collapsible, CollapsibleContent, CollapsibleTrigger } from "@/components/ui/collapsible";
import { HelpCircle, ChevronDown, Send, Lightbulb } from "lucide-react";

export const QuestionAssistant = () => {
  const [isOpen, setIsOpen] = useState(false);
  const [question, setQuestion] = useState("");
  const [suggestion, setSuggestion] = useState("");
  const [isLoading, setIsLoading] = useState(false);

  const handleSubmit = async () => {
    if (!question.trim()) return;
    
    setIsLoading(true);
    // Simulate API call
    setTimeout(() => {
      const suggestions = [
        "I understand your concern about the service delay. Let me check the status of your vehicle right away and provide you with an updated timeline.",
        "Thank you for bringing this to my attention. I can see from your service history that you're a valued customer, and I want to make sure we resolve this properly.",
        "I apologize for any inconvenience this may have caused. Let me connect you with our service manager who can provide immediate assistance with your oil change appointment.",
        "I can help you with that. Based on your vehicle's maintenance schedule, I can schedule your next service appointment and send you a reminder."
      ];
      
      setSuggestion(suggestions[Math.floor(Math.random() * suggestions.length)]);
      setIsLoading(false);
    }, 1000);
  };

  return (
    <Collapsible open={isOpen} onOpenChange={setIsOpen}>
      <CollapsibleTrigger className="w-full p-4 flex items-center justify-between hover:bg-gray-50 transition-colors">
        <h3 className="text-lg font-semibold text-gray-900 flex items-center">
          <HelpCircle className="w-5 h-5 mr-2 text-green-600" />
          Ask Assistant
        </h3>
        <ChevronDown className={`w-4 h-4 text-gray-500 transition-transform ${isOpen ? 'rotate-180' : ''}`} />
      </CollapsibleTrigger>
      
      <CollapsibleContent>
        <div className="px-4 pb-4 space-y-3">
          <div className="space-y-2">
            <label className="text-sm font-medium text-gray-700">
              What's your question or situation?
            </label>
            <Textarea
              placeholder="e.g., Customer is angry about delayed oil change service..."
              value={question}
              onChange={(e) => setQuestion(e.target.value)}
              className="min-h-[80px] text-sm"
            />
          </div>
          
          <Button
            onClick={handleSubmit}
            disabled={!question.trim() || isLoading}
            className="w-full"
            size="sm"
          >
            {isLoading ? (
              <div className="flex items-center space-x-2">
                <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-white"></div>
                <span>Generating...</span>
              </div>
            ) : (
              <div className="flex items-center space-x-2">
                <Send className="w-4 h-4" />
                <span>Get Suggestion</span>
              </div>
            )}
          </Button>
          
          {suggestion && (
            <Card className="p-3 bg-green-50 border-green-200">
              <div className="flex items-start space-x-2">
                <Lightbulb className="w-4 h-4 mt-0.5 text-green-600 flex-shrink-0" />
                <div>
                  <p className="text-sm font-medium text-green-800 mb-1">Suggested Response:</p>
                  <p className="text-sm text-green-700 leading-relaxed">"{suggestion}"</p>
                </div>
              </div>
            </Card>
          )}
        </div>
      </CollapsibleContent>
    </Collapsible>
  );
};
