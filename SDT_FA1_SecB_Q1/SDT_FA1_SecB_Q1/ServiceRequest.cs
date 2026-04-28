using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDT_FA1_SecB_Q1
{
    class ServiceRequest
    {
        public Resident Resident;
        public string RequestType;
        public int PriorityLevel;
        public int SeverityLevel;
        public int EstimatedResolutionHours;

        // Calculated fields
        public int UrgencyScore;
        public int AdjustedResolution;
        public double HouseholdImpactScore;

        public ServiceRequest(Resident resident, string requestType, int priority, int severity, int estimatedHours)
        {
            Resident = resident;
            RequestType = requestType;
            PriorityLevel = priority;
            SeverityLevel = severity;
            EstimatedResolutionHours = estimatedHours;

            // Calculations
            UrgencyScore = priority * severity * 2;
            AdjustedResolution = estimatedHours + priority;
            HouseholdImpactScore = resident.MonthlyUtilityUsage * priority / 5.0;
        }

    }
}
