using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDT_FA1_SecB_Q1
{
    class UtilitiesManager
    {
        private List<ServiceRequest> requests = new List<ServiceRequest>();

        public void AddRequest(ServiceRequest request)
        {
            requests.Add(request);
        }

        public void GenerateReport(ServiceRequest request)
        {
            Console.WriteLine("\n==== Service Report ====");
            Console.WriteLine($"Resident: {request.Resident.Name}");
            Console.WriteLine($"Service Type: {request.RequestType}");
            Console.WriteLine($"Urgency Score: {request.UrgencyScore}");
            Console.WriteLine($"Adjusted Resolution: {request.AdjustedResolution} hours");
            Console.WriteLine($"Household Impact Score: {request.HouseholdImpactScore:N2}");
        }

        public void GenerateFinalSummary()
        {
            // Find the request with the highest urgency score
            ServiceRequest highest = requests[0];
            foreach (ServiceRequest r in requests)
            {
                if (r.UrgencyScore > highest.UrgencyScore)
                    highest = r;
            }

            Console.WriteLine("\n==== FINAL MUNICIPAL SUMMARY ====");
            Console.WriteLine("Highest priority issue:");
            Console.WriteLine($"Resident: {highest.Resident.Name}");
            Console.WriteLine($"Service Type: {highest.RequestType}");
            Console.WriteLine($"Urgency Score: {highest.UrgencyScore}");
            Console.WriteLine($"Adjusted Resolution: {highest.AdjustedResolution} hours");
            Console.WriteLine($"Household Impact Score: {highest.HouseholdImpactScore:N2}");
        }
    }
}
