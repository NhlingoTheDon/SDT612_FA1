namespace SDT_FA1_Q3Form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            label_with_timestamp.Visible = false;
        }

        private void btnAddLanguage_Click(object sender, EventArgs e)
        {
            string language = textBox1.Text.Trim();

            // Prevent empty input
            if (language == "")
            {
                MessageBox.Show("Please enter a programming language.");
                return;
            }

            // Prevent duplicates
            if (LstBox_Languages.Items.Contains(language))
            {
                MessageBox.Show("That language is already in the list.");
                return;
            }

            // Add to list and clear textbox
            LstBox_Languages.Items.Add(language);
            textBox1.Clear();
        }

        private void btnRemoveLanguage_Click(object sender, EventArgs e)
        {
            if (LstBox_Languages.SelectedItem == null)
            {
                MessageBox.Show("Please select a language to remove.");
                return;
            }

            string removed = LstBox_Languages.SelectedItem.ToString() ?? "";
            LstBox_Languages.Items.Remove(LstBox_Languages.SelectedItem);

            label_with_timestamp.Visible = true; // Show when language is removed
            label_with_timestamp.Text = $"Removed '{removed}' at {DateTime.Now:dd MMM yyyy HH:mm:ss}";

        }
    }
}
