namespace SDT_FA1_SecB_Q2
{
    public partial class Form1 : Form
    {
        // This is the class-level function that stores the current
        // citizen profile after validation
        CitizenProfile profile;

        public Form1()
        {
            // Initialize all UI components on form load
            InitializeComponent();
        }

        private void btnValidateID_Click(object sender, EventArgs e)
        {
            // Get user input from form fields and remove extra spaces
            string name = textBox_Name.Text.Trim();
            string idNumber = textBox_ID_Number.Text.Trim();
            string citizenship = ComboBox_Citizen.Text;

            // Check inputs are not empty before processing
            if (name == "" || idNumber == "" || citizenship == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return; // Stop execution if validation fails
            }

            // Create a new citizen profile object and validate the ID
            profile = new CitizenProfile(name, idNumber, citizenship);

            // Display validation result on the label
            Lbl_Valid_ID.Text = profile.ValidateID();
        }

        private void btnGenerateID_Click(object sender, EventArgs e)
        {
            // Ensure user has validated ID before generating summary
            if (profile == null)
            {
                MessageBox.Show("Please validate an ID first.");
                return; // Prevent null reference errors
            }

            // Generate and display a formatted digital citizen summary
            textBox_Output.Text =
                $"==== DIGITAL CITIZEN SUMMARY ===={Environment.NewLine}" +
                $"Name: {profile.FullName}{Environment.NewLine}" +
                $"ID Number: {profile.ID_Number}{Environment.NewLine}" +
                $"Age: {profile.Age}{Environment.NewLine}" +
                $"Citizenship: {profile.CitizenshipStatus}{Environment.NewLine}" +
                $"Validation: {profile.ValidateID()}{Environment.NewLine}" +
                $"Processed at: Home Affairs Digital Desk{Environment.NewLine}" +
                $"Timestamp: {DateTime.Now:yyyy/MM/dd HH:mm:ss}"; // Current date & time of processing
        }
    }
}