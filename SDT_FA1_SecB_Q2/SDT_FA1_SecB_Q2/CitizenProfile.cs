using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDT_FA1_SecB_Q2
{
    class CitizenProfile
    {
        // Stores basic citizen details
        public string FullName;
        public string ID_Number;
        public int Age;
        public string CitizenshipStatus;

        public CitizenProfile(string fullName, string idNumber, string citizenshipStaus)
        {

            // Assign values from constructor to object fields
            FullName = fullName;
            ID_Number = idNumber;
            CitizenshipStatus = citizenshipStaus;

            // Automatically calculate age based on ID number
            Age = CalculateAge();
        }

        // Extracts date of birth from ID number and calculates age
        private int CalculateAge()
        {

            // Extract year, month, and day from SA ID format
            int yy = int.Parse(ID_Number.Substring(0, 2));
            int mm = int.Parse(ID_Number.Substring(2, 2));
            int dd = int.Parse(ID_Number.Substring(4, 2));

            // Determine full birth year (1900s or 2000s)
            int birthyear = yy > 26 ? 1900 + yy : 2000 + yy;

            // Create birthdate object
            DateTime birthdate = new DateTime(birthyear, mm, dd);

            // Calculate initial age based on current year
            int age = DateTime.Now.Year - birthdate.Year;

            // Adjust age if birthday hasn’t occurred yet this year
            if (DateTime.Now < birthdate.AddYears(age))
                age--;

            return age;
        }

        // Validates the ID number format and logical correctness
        public string ValidateID()
        {

            // Check ID length (must be 13 digits)
            if (ID_Number.Length != 13)
                return "Invalid ID Number: Must be 13 digits long.";

            // Ensure all characters are numeric
            foreach (char c in ID_Number)
            {
                if (!char.IsDigit(c))
                    return "Invalid ID: Must contain numbers only.";
            }

            // Check if calculated age is within a realistic range
            if (Age < 0 || Age > 120)
                return "Invalid ID: Age is not realistic.";

            // Return success message if all checks pass
            return $"Valid ID. Citizen is {Age} years old.";
        }
    }
}