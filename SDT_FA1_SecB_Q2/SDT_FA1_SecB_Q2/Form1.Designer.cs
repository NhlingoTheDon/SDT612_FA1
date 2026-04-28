namespace SDT_FA1_SecB_Q2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            PictureBox_CoatOfArms = new PictureBox();
            Lbl_HomeAffairs = new Label();
            Lbl_Name = new Label();
            textBox_Name = new TextBox();
            Lbl_ID = new Label();
            textBox_ID_Number = new TextBox();
            Lbl_Citizen = new Label();
            ComboBox_Citizen = new ComboBox();
            btnValidateID = new Button();
            Lbl_Valid_ID = new Label();
            textBox_Output = new TextBox();
            btnGenerateID = new Button();
            ((System.ComponentModel.ISupportInitialize)PictureBox_CoatOfArms).BeginInit();
            SuspendLayout();
            // 
            // PictureBox_CoatOfArms
            // 
            PictureBox_CoatOfArms.BackColor = Color.Transparent;
            PictureBox_CoatOfArms.Image = (Image)resources.GetObject("PictureBox_CoatOfArms.Image");
            PictureBox_CoatOfArms.Location = new Point(-100, -49);
            PictureBox_CoatOfArms.Name = "PictureBox_CoatOfArms";
            PictureBox_CoatOfArms.Size = new Size(529, 525);
            PictureBox_CoatOfArms.SizeMode = PictureBoxSizeMode.Zoom;
            PictureBox_CoatOfArms.TabIndex = 0;
            PictureBox_CoatOfArms.TabStop = false;
            // 
            // Lbl_HomeAffairs
            // 
            Lbl_HomeAffairs.AutoSize = true;
            Lbl_HomeAffairs.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_HomeAffairs.ForeColor = Color.Green;
            Lbl_HomeAffairs.Location = new Point(353, 20);
            Lbl_HomeAffairs.Name = "Lbl_HomeAffairs";
            Lbl_HomeAffairs.Size = new Size(385, 28);
            Lbl_HomeAffairs.TabIndex = 1;
            Lbl_HomeAffairs.Text = "Home Affairs Digital Identity Processor";
            // 
            // Lbl_Name
            // 
            Lbl_Name.AutoSize = true;
            Lbl_Name.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_Name.Location = new Point(338, 66);
            Lbl_Name.Name = "Lbl_Name";
            Lbl_Name.Size = new Size(116, 17);
            Lbl_Name.TabIndex = 2;
            Lbl_Name.Text = "Enter your Name:";
            // 
            // textBox_Name
            // 
            textBox_Name.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox_Name.Location = new Point(486, 63);
            textBox_Name.Name = "textBox_Name";
            textBox_Name.Size = new Size(235, 25);
            textBox_Name.TabIndex = 3;
            // 
            // Lbl_ID
            // 
            Lbl_ID.AutoSize = true;
            Lbl_ID.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_ID.Location = new Point(338, 117);
            Lbl_ID.Name = "Lbl_ID";
            Lbl_ID.Size = new Size(94, 17);
            Lbl_ID.TabIndex = 4;
            Lbl_ID.Text = "Enter your ID:";
            // 
            // textBox_ID_Number
            // 
            textBox_ID_Number.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox_ID_Number.Location = new Point(486, 109);
            textBox_ID_Number.Name = "textBox_ID_Number";
            textBox_ID_Number.Size = new Size(235, 25);
            textBox_ID_Number.TabIndex = 5;
            // 
            // Lbl_Citizen
            // 
            Lbl_Citizen.AutoSize = true;
            Lbl_Citizen.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_Citizen.Location = new Point(338, 161);
            Lbl_Citizen.Name = "Lbl_Citizen";
            Lbl_Citizen.Size = new Size(135, 17);
            Lbl_Citizen.TabIndex = 6;
            Lbl_Citizen.Text = "Choose your Citizen:";
            // 
            // ComboBox_Citizen
            // 
            ComboBox_Citizen.DropDownStyle = ComboBoxStyle.DropDownList;
            ComboBox_Citizen.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ComboBox_Citizen.FormattingEnabled = true;
            ComboBox_Citizen.Items.AddRange(new object[] { "South African", "Permanent Resident", "Foreign National" });
            ComboBox_Citizen.Location = new Point(486, 156);
            ComboBox_Citizen.Name = "ComboBox_Citizen";
            ComboBox_Citizen.Size = new Size(221, 25);
            ComboBox_Citizen.TabIndex = 7;
            // 
            // btnValidateID
            // 
            btnValidateID.BackColor = Color.Green;
            btnValidateID.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnValidateID.Location = new Point(556, 202);
            btnValidateID.Name = "btnValidateID";
            btnValidateID.Size = new Size(115, 28);
            btnValidateID.TabIndex = 8;
            btnValidateID.Text = "Validate ID";
            btnValidateID.UseVisualStyleBackColor = false;
            btnValidateID.Click += btnValidateID_Click;
            // 
            // Lbl_Valid_ID
            // 
            Lbl_Valid_ID.AutoSize = true;
            Lbl_Valid_ID.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Lbl_Valid_ID.Location = new Point(486, 247);
            Lbl_Valid_ID.Name = "Lbl_Valid_ID";
            Lbl_Valid_ID.Size = new Size(136, 12);
            Lbl_Valid_ID.TabIndex = 9;
            Lbl_Valid_ID.Text = "Valid ID: Citizen is 35 years old";
            // 
            // textBox_Output
            // 
            textBox_Output.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox_Output.Location = new Point(472, 262);
            textBox_Output.Multiline = true;
            textBox_Output.Name = "textBox_Output";
            textBox_Output.ReadOnly = true;
            textBox_Output.Size = new Size(249, 115);
            textBox_Output.TabIndex = 10;
            // 
            // btnGenerateID
            // 
            btnGenerateID.BackColor = Color.Green;
            btnGenerateID.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerateID.Location = new Point(542, 392);
            btnGenerateID.Name = "btnGenerateID";
            btnGenerateID.Size = new Size(129, 28);
            btnGenerateID.TabIndex = 11;
            btnGenerateID.Text = "Generate profile";
            btnGenerateID.UseVisualStyleBackColor = false;
            btnGenerateID.Click += btnGenerateID_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSalmon;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGenerateID);
            Controls.Add(textBox_Output);
            Controls.Add(Lbl_Valid_ID);
            Controls.Add(btnValidateID);
            Controls.Add(ComboBox_Citizen);
            Controls.Add(Lbl_Citizen);
            Controls.Add(textBox_ID_Number);
            Controls.Add(Lbl_ID);
            Controls.Add(textBox_Name);
            Controls.Add(Lbl_Name);
            Controls.Add(Lbl_HomeAffairs);
            Controls.Add(PictureBox_CoatOfArms);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)PictureBox_CoatOfArms).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox PictureBox_CoatOfArms;
        private Label Lbl_HomeAffairs;
        private Label Lbl_Name;
        private TextBox textBox_Name;
        private Label Lbl_ID;
        private TextBox textBox_ID_Number;
        private Label Lbl_Citizen;
        private ComboBox ComboBox_Citizen;
        private Button btnValidateID;
        private Label Lbl_Valid_ID;
        private TextBox textBox_Output;
        private Button btnGenerateID;
    }
}
