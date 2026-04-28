namespace SDT_FA1_Q3Form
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
            panel1 = new Panel();
            label_with_timestamp = new Label();
            btnRemoveLanguage = new Button();
            btnAddLanguage = new Button();
            textBox1 = new TextBox();
            HeaderLabel = new Label();
            LstBox_Languages = new ListBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label_with_timestamp);
            panel1.Controls.Add(btnRemoveLanguage);
            panel1.Controls.Add(btnAddLanguage);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(HeaderLabel);
            panel1.Controls.Add(LstBox_Languages);
            panel1.Location = new Point(79, 40);
            panel1.Name = "panel1";
            panel1.Size = new Size(631, 386);
            panel1.TabIndex = 0;
            // 
            // label_with_timestamp
            // 
            label_with_timestamp.AutoSize = true;
            label_with_timestamp.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label_with_timestamp.ForeColor = SystemColors.AppWorkspace;
            label_with_timestamp.Location = new Point(63, 335);
            label_with_timestamp.Name = "label_with_timestamp";
            label_with_timestamp.Size = new Size(265, 20);
            label_with_timestamp.TabIndex = 5;
            label_with_timestamp.Text = "Removed 'C++' at 09 Apr 2026 16:23:18";
            // 
            // btnRemoveLanguage
            // 
            btnRemoveLanguage.BackColor = Color.Red;
            btnRemoveLanguage.FlatAppearance.BorderSize = 0;
            btnRemoveLanguage.FlatStyle = FlatStyle.Flat;
            btnRemoveLanguage.ForeColor = SystemColors.ButtonFace;
            btnRemoveLanguage.Location = new Point(201, 285);
            btnRemoveLanguage.Name = "btnRemoveLanguage";
            btnRemoveLanguage.Size = new Size(108, 38);
            btnRemoveLanguage.TabIndex = 4;
            btnRemoveLanguage.Text = "Remove";
            btnRemoveLanguage.UseVisualStyleBackColor = false;
            btnRemoveLanguage.Click += btnRemoveLanguage_Click;
            // 
            // btnAddLanguage
            // 
            btnAddLanguage.BackColor = Color.RoyalBlue;
            btnAddLanguage.FlatAppearance.BorderSize = 0;
            btnAddLanguage.FlatStyle = FlatStyle.Flat;
            btnAddLanguage.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddLanguage.ForeColor = SystemColors.ButtonFace;
            btnAddLanguage.Location = new Point(63, 285);
            btnAddLanguage.Name = "btnAddLanguage";
            btnAddLanguage.Size = new Size(132, 38);
            btnAddLanguage.TabIndex = 3;
            btnAddLanguage.Text = "Add Language";
            btnAddLanguage.UseVisualStyleBackColor = false;
            btnAddLanguage.Click += btnAddLanguage_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ControlLightLight;
            textBox1.Location = new Point(63, 252);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Enter programming language";
            textBox1.Size = new Size(502, 27);
            textBox1.TabIndex = 2;
            // 
            // HeaderLabel
            // 
            HeaderLabel.AutoSize = true;
            HeaderLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            HeaderLabel.Location = new Point(107, 29);
            HeaderLabel.Name = "HeaderLabel";
            HeaderLabel.Size = new Size(429, 31);
            HeaderLabel.TabIndex = 1;
            HeaderLabel.Text = "My Favourite Programming Languages";
            // 
            // LstBox_Languages
            // 
            LstBox_Languages.FormattingEnabled = true;
            LstBox_Languages.Location = new Point(63, 82);
            LstBox_Languages.Name = "LstBox_Languages";
            LstBox_Languages.Size = new Size(502, 164);
            LstBox_Languages.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Favourite Programming Languages";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label HeaderLabel;
        private ListBox LstBox_Languages;
        private Button btnRemoveLanguage;
        private Button btnAddLanguage;
        private TextBox textBox1;
        private Label label_with_timestamp;
    }
}
