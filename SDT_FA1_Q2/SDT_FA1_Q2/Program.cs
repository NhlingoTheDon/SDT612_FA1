using System;

class SimpleATM_System { 

    static void Main(string[] args) {

        Console.WriteLine("==== CTU SIMPLE ATM SYSTEM ====\n");

        // Get user's name
        Console.Write("HI , WHAT IS YOUR NAME?\n");
        string name = Console.ReadLine();

        Console.WriteLine($"\nWELCOME {name.ToUpper()}!");

        double balance = 0;
        while (true)
        {
            try {
            
                Console.Write("Enter account balance: ");
                string balanceInput = Console.ReadLine();   
                balance = Convert.ToDouble(balanceInput);
                break;
            } 
            catch (Exception) {
                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }
        double withdrawal = 0;
        while (true)
        {
            try {
                Console.Write("Enter withdrawal amount: ");
                string withdrawalInput = Console.ReadLine();   
                withdrawal = Convert.ToDouble(withdrawalInput);
                break;
            } 
            catch (Exception) {
                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }

        double updatedBalance = balance - withdrawal;

        Console.WriteLine("\nWithdrawal successful");
        Console.WriteLine($"Updated balance: {updatedBalance:N2}");
        Console.WriteLine($"Transaction Time: {DateTime.Now:dd MMM yyyy HH:mm:ss}");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}