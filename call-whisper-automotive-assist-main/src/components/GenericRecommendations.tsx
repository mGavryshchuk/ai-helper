
import { ScrollArea } from "@/components/ui/scroll-area";
import { Card } from "@/components/ui/card";
import { Wrench, Calendar, AlertTriangle, CheckCircle, Car } from "lucide-react";

const recommendations = [
  {
    icon: Wrench,
    title: "Oil Change Due",
    description: "Customer's vehicle due for service in 500 miles",
    priority: "high"
  },
  {
    icon: Calendar,
    title: "Schedule Follow-up",
    description: "Tire rotation appointment needed",
    priority: "medium"
  },
  {
    icon: AlertTriangle,
    title: "Warranty Reminder",
    description: "Extended warranty expires in 2 months",
    priority: "high"
  },
  {
    icon: CheckCircle,
    title: "Service History",
    description: "Last brake service completed 6 months ago",
    priority: "low"
  },
  {
    icon: Car,
    title: "Vehicle Recall",
    description: "Check for any active recalls on 2020 Honda Civic",
    priority: "medium"
  }
];

export const GenericRecommendations = () => {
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
    <div className="p-4 h-full flex flex-col">
      <h3 className="text-lg font-semibold text-gray-900 mb-3 flex items-center">
        <CheckCircle className="w-5 h-5 mr-2 text-blue-600" />
        Recommendations
      </h3>
      
      <ScrollArea className="flex-1">
        <div className="space-y-3 pr-2">
          {recommendations.map((item, index) => (
            <Card key={index} className={`p-3 ${getPriorityColor(item.priority)} border transition-colors hover:shadow-sm`}>
              <div className="flex items-start space-x-2">
                <item.icon className="w-4 h-4 mt-0.5 text-gray-600 flex-shrink-0" />
                <div className="min-w-0 flex-1">
                  <p className="text-sm font-medium text-gray-900 mb-1">
                    {item.title}
                  </p>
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
  );
};
