
import { Avatar, AvatarFallback, AvatarImage } from "@/components/ui/avatar";
import { Badge } from "@/components/ui/badge";
import { User, Phone, Clock } from "lucide-react";

export const CustomerProfile = () => {
  return (
    <div className="p-4 h-full">
      <div className="flex items-start space-x-3 mb-3">
        <Avatar className="w-12 h-12">
          <AvatarImage src="/placeholder.svg" alt="Customer" />
          <AvatarFallback className="bg-blue-100 text-blue-600">
            <User className="w-6 h-6" />
          </AvatarFallback>
        </Avatar>
        <div className="flex-1 min-w-0">
          <h3 className="text-lg font-semibold text-gray-900 truncate">
            Sarah Johnson
          </h3>
          <div className="flex items-center text-sm text-gray-500 mb-2">
            <Phone className="w-3 h-3 mr-1" />
            <span>(555) 123-4567</span>
          </div>
        </div>
      </div>
      
      <div className="space-y-2">
        <div className="flex flex-wrap gap-1">
          <Badge variant="secondary" className="text-xs">
            Impatient
          </Badge>
          <Badge variant="secondary" className="text-xs">
            Direct
          </Badge>
        </div>
        
        <div className="flex items-center text-xs text-gray-600">
          <Clock className="w-3 h-3 mr-1" />
          <span>3 recent calls - Oil change issues</span>
        </div>
      </div>
    </div>
  );
};
