
import { useState } from "react";
import { ScrollArea } from "@/components/ui/scroll-area";
import { Card } from "@/components/ui/card";
import { Collapsible, CollapsibleContent, CollapsibleTrigger } from "@/components/ui/collapsible";
import { Phone, Calendar, AlertTriangle, CheckCircle, Car, ChevronDown } from "lucide-react";

const recommendations = [
  {
    icon: Phone,
    title: "Oil Change Issue",
    description: "Called 3 times about delayed oil change service",
    date: "2 days ago",
    priority: "high"
  },
  {
    icon: Calendar,
    title: "Tire Appointment",
    description: "Requested tire rotation reschedule",
    date: "1 week ago",
    priority: "medium"
  },
  {
    icon: AlertTriangle,
    title: "Warranty Concern",
    description: "Asked about extended warranty coverage",
    date: "3 days ago",
    priority: "high"
  },
  {
    icon: CheckCircle,
    title: "Brake Service",
    description: "Satisfied with brake pad replacement",
    date: "2 weeks ago",
    priority: "low"
  },
  {
    icon: Car,
    title: "Vehicle Recall",
    description: "Inquired about recall notifications",
    date: "1 week ago",
    priority: "medium"
  }
];

export const PreviousCallsRecommendations = () => {
  const [isOpen, setIsOpen] = useState(true);

  const getPriorityColor = (priority: string) => {
    switch (priority) {
      case "high":
        return "border-red-200 bg-red-50";
      case "medium":
        return "border-yellow-200 bg-yellow-50";
      default:
        return "border-gray-200 bg-gray-50";
    }
  };

  return (
    <Collapsible open={isOpen} onOpenChange={setIsOpen}>
      <CollapsibleTrigger className="w-full p-4 flex items-center justify-between hover:bg-gray-50 transition-colors">
        <h3 className="text-lg font-semibold text-gray-900 flex items-center">
          <Phone className="w-5 h-5 mr-2 text-blue-600" />
          From Previous Calls
        </h3>
        <ChevronDown className={`w-4 h-4 text-gray-500 transition-transform ${isOpen ? 'rotate-180' : ''}`} />
      </CollapsibleTrigger>
      
      <CollapsibleContent>
        <div className="px-4 pb-4">
          <ScrollArea className="h-48">
            <div className="space-y-3 pr-2">
              {recommendations.map((item, index) => (
                <Card key={index} className={`p-3 ${getPriorityColor(item.priority)} border transition-colors hover:shadow-sm`}>
                  <div className="flex items-start space-x-2">
                    <item.icon className="w-4 h-4 mt-0.5 text-gray-600 flex-shrink-0" />
                    <div className="min-w-0 flex-1">
                      <div className="flex items-center justify-between mb-1">
                        <p className="text-sm font-medium text-gray-900">
                          {item.title}
                        </p>
                        <span className="text-xs text-gray-500">{item.date}</span>
                      </div>
                      <p className="text-xs text-gray-600 leading-relaxed">
                        {item.description}
                      </p>
                    </div>
                  </div>
                </Card>
              ))}
            </div>
          </ScrollArea>
        </div>
      </CollapsibleContent>
    </Collapsible>
  );
};
