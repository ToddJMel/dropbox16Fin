
using System.Diagnostics.Metrics;

namespace dropbox16
{
    partial class AddHoursForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            hoursTextBox = new TextBox();
            nameLabel = new Label();
            idLabel = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            nextButton = new Button();
            clearButton = new Button();
            closeAndSaveButton = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(hoursTextBox);
            groupBox1.Controls.Add(nameLabel);
            groupBox1.Controls.Add(idLabel);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(192, 92);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(416, 162);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Hours Data";
            // 
            // hoursTextBox
            // 
            hoursTextBox.Location = new Point(162, 114);
            hoursTextBox.Name = "hoursTextBox";
            hoursTextBox.Size = new Size(165, 23);
            hoursTextBox.TabIndex = 5;
            // 
            // nameLabel
            // 
            nameLabel.BorderStyle = BorderStyle.Fixed3D;
            nameLabel.Location = new Point(162, 74);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(165, 23);
            nameLabel.TabIndex = 4;
            // 
            // idLabel
            // 
            idLabel.BorderStyle = BorderStyle.Fixed3D;
            idLabel.Location = new Point(162, 31);
            idLabel.Name = "idLabel";
            idLabel.Size = new Size(165, 23);
            idLabel.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 117);
            label3.Name = "label3";
            label3.Size = new Size(86, 15);
            label3.TabIndex = 2;
            label3.Text = "Hours Worked:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 74);
            label2.Name = "label2";
            label2.Size = new Size(97, 15);
            label2.TabIndex = 1;
            label2.Text = "Employee Name:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 31);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 0;
            label1.Text = "Employee ID:";
            // 
            // nextButton
            // 
            nextButton.Location = new Point(192, 260);
            nextButton.Name = "nextButton";
            nextButton.Size = new Size(90, 23);
            nextButton.TabIndex = 1;
            nextButton.Text = "&Next";
            nextButton.UseVisualStyleBackColor = true;
            nextButton.Click += nextButton_Click;
            // 
            // clearButton
            // 
            clearButton.Location = new Point(354, 260);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(90, 23);
            clearButton.TabIndex = 2;
            clearButton.Text = "&Clear";
            clearButton.UseVisualStyleBackColor = true;
            clearButton.Click += clearButton_Click;
            // 
            // closeAndSaveButton
            // 
            closeAndSaveButton.Location = new Point(516, 260);
            closeAndSaveButton.Name = "closeAndSaveButton";
            closeAndSaveButton.Size = new Size(90, 23);
            closeAndSaveButton.TabIndex = 3;
            closeAndSaveButton.Text = "Cl&ose && Save";
            closeAndSaveButton.UseVisualStyleBackColor = true;
            closeAndSaveButton.Click += closeAndSaveButton_Click;
            // 
            // AddHoursForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(closeAndSaveButton);
            Controls.Add(clearButton);
            Controls.Add(nextButton);
            Controls.Add(groupBox1);
            Name = "AddHoursForm";
            Text = "Add Hours Form";
            Load += AddHoursForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button nextButton;
        private Button clearButton;
        private Button closeAndSaveButton;
        private Label nameLabel;
        private Label idLabel;
        private TextBox hoursTextBox;
    }
}