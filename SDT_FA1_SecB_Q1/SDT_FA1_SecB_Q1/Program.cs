using System;

namespace SDT_FA1_SecB_Q1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

            UtilitiesManager manager = new UtilitiesManager();

            // Step 1: Register residents
            Console.Write("How many residents do you want to register? ");
            int residentCount = int.Parse(Console.ReadLine() ?? "0");

            Resident[] residents = new Resident[residentCount];

            for (int i = 0; i < residentCount; i++)
            {
                Console.WriteLine($"\n--- Resident {i + 1} ---");

                Console.Write("Name: ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Address: ");
                string address = Console.ReadLine() ?? "";

                Console.Write("Account Number: ");
                string accountNumber = Console.ReadLine() ?? "";

                Console.Write("Monthly Utility Usage (kWh or litres): ");
                double usage = double.Parse(Console.ReadLine() ?? "0");

                residents[i] = new Resident(name, address, accountNumber, usage);
            }

            // Step 2: Log service requests
            Console.Write("\nHow many service requests do you want to log? ");
            int requestCount = int.Parse(Console.ReadLine() ?? "0");

            for (int i = 0; i < requestCount; i++)
            {
                Console.WriteLine($"\n--- Service Request {i + 1} ---");

                Console.Write($"Select resident by number (1 to {residentCount}): ");
                int residentIndex = int.Parse(Console.ReadLine() ?? "1") - 1;
                Resident selectedResident = residents[residentIndex];

                Console.Write("Request Type (e.g., Water Outage, Burst Pipe): ");
                string requestType = Console.ReadLine() ?? "";

                Console.Write("Priority Level (1-5): ");
                int priority = int.Parse(Console.ReadLine() ?? "1");

                Console.Write("Severity Level (1-10): ");
                int severity = int.Parse(Console.ReadLine() ?? "1");

                Console.Write("Estimated Resolution Hours: ");
                int hours = int.Parse(Console.ReadLine() ?? "0");

                ServiceRequest request = new ServiceRequest(selectedResident, requestType, priority, severity, hours);
                manager.AddRequest(request);
                manager.GenerateReport(request);
            }

            // Step 3: Final summary
            manager.GenerateFinalSummary();

            Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
        }
    }
}