namespace Assignment4
{
    partial class Form1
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
            this.StudentNameTextBox = new System.Windows.Forms.TextBox();
            this.AddButton = new System.Windows.Forms.Button();
            this.RemoveButton = new System.Windows.Forms.Button();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.FindButton = new System.Windows.Forms.Button();
            this.PointsEarnedLabel = new System.Windows.Forms.Label();
            this.PointsPossibleLabel = new System.Windows.Forms.Label();
            this.Test1Label = new System.Windows.Forms.Label();
            this.Test2Label = new System.Windows.Forms.Label();
            this.Test3Label = new System.Windows.Forms.Label();
            this.StudentNameLabel = new System.Windows.Forms.Label();
            this.ClearButton = new System.Windows.Forms.Button();
            this.Test1PointsEarnedTextBox = new System.Windows.Forms.TextBox();
            this.Test3PointsPossibleTextBox = new System.Windows.Forms.TextBox();
            this.Test3PointsEarnedTextBox = new System.Windows.Forms.TextBox();
            this.Test2PointsPossibleTextBox = new System.Windows.Forms.TextBox();
            this.Test2PointsEarnedTextBox = new System.Windows.Forms.TextBox();
            this.Test1PointsPossibleTextBox = new System.Windows.Forms.TextBox();
            this.RecordNotFoundErrorLabel = new System.Windows.Forms.Label();
            this.RecordAlreadyExistsErrorLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // StudentNameTextBox
            // 
            this.StudentNameTextBox.Location = new System.Drawing.Point(99, 67);
            this.StudentNameTextBox.Name = "StudentNameTextBox";
            this.StudentNameTextBox.Size = new System.Drawing.Size(299, 20);
            this.StudentNameTextBox.TabIndex = 0;
            // 
            // AddButton
            // 
            this.AddButton.Location = new System.Drawing.Point(67, 304);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(75, 23);
            this.AddButton.TabIndex = 7;
            this.AddButton.Text = "Add";
            this.AddButton.UseVisualStyleBackColor = true;
            this.AddButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // RemoveButton
            // 
            this.RemoveButton.Location = new System.Drawing.Point(363, 304);
            this.RemoveButton.Name = "RemoveButton";
            this.RemoveButton.Size = new System.Drawing.Size(75, 23);
            this.RemoveButton.TabIndex = 8;
            this.RemoveButton.Text = "Remove";
            this.RemoveButton.UseVisualStyleBackColor = true;
            this.RemoveButton.Click += new System.EventHandler(this.RemoveButton_Click);
            // 
            // UpdateButton
            // 
            this.UpdateButton.Location = new System.Drawing.Point(272, 304);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(75, 23);
            this.UpdateButton.TabIndex = 9;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.UseVisualStyleBackColor = true;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // FindButton
            // 
            this.FindButton.Location = new System.Drawing.Point(167, 304);
            this.FindButton.Name = "FindButton";
            this.FindButton.Size = new System.Drawing.Size(75, 23);
            this.FindButton.TabIndex = 10;
            this.FindButton.Text = "Find";
            this.FindButton.UseVisualStyleBackColor = true;
            this.FindButton.Click += new System.EventHandler(this.FindButton_Click);
            // 
            // PointsEarnedLabel
            // 
            this.PointsEarnedLabel.AutoSize = true;
            this.PointsEarnedLabel.Location = new System.Drawing.Point(38, 177);
            this.PointsEarnedLabel.Name = "PointsEarnedLabel";
            this.PointsEarnedLabel.Size = new System.Drawing.Size(73, 13);
            this.PointsEarnedLabel.TabIndex = 11;
            this.PointsEarnedLabel.Text = "Points Earned";
            // 
            // PointsPossibleLabel
            // 
            this.PointsPossibleLabel.AutoSize = true;
            this.PointsPossibleLabel.Location = new System.Drawing.Point(38, 208);
            this.PointsPossibleLabel.Name = "PointsPossibleLabel";
            this.PointsPossibleLabel.Size = new System.Drawing.Size(78, 13);
            this.PointsPossibleLabel.TabIndex = 12;
            this.PointsPossibleLabel.Text = "Points Possible";
            // 
            // Test1Label
            // 
            this.Test1Label.AutoSize = true;
            this.Test1Label.Location = new System.Drawing.Point(147, 135);
            this.Test1Label.Name = "Test1Label";
            this.Test1Label.Size = new System.Drawing.Size(37, 13);
            this.Test1Label.TabIndex = 13;
            this.Test1Label.Text = "Test 1";
            // 
            // Test2Label
            // 
            this.Test2Label.AutoSize = true;
            this.Test2Label.Location = new System.Drawing.Point(231, 135);
            this.Test2Label.Name = "Test2Label";
            this.Test2Label.Size = new System.Drawing.Size(37, 13);
            this.Test2Label.TabIndex = 14;
            this.Test2Label.Text = "Test 2";
            // 
            // Test3Label
            // 
            this.Test3Label.AutoSize = true;
            this.Test3Label.Location = new System.Drawing.Point(312, 135);
            this.Test3Label.Name = "Test3Label";
            this.Test3Label.Size = new System.Drawing.Size(37, 13);
            this.Test3Label.TabIndex = 15;
            this.Test3Label.Text = "Test 3";
            // 
            // StudentNameLabel
            // 
            this.StudentNameLabel.AutoSize = true;
            this.StudentNameLabel.Location = new System.Drawing.Point(202, 27);
            this.StudentNameLabel.Name = "StudentNameLabel";
            this.StudentNameLabel.Size = new System.Drawing.Size(75, 13);
            this.StudentNameLabel.TabIndex = 17;
            this.StudentNameLabel.Text = "Student Name";
            // 
            // ClearButton
            // 
            this.ClearButton.Location = new System.Drawing.Point(212, 372);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(75, 23);
            this.ClearButton.TabIndex = 18;
            this.ClearButton.Text = "Clear";
            this.ClearButton.UseVisualStyleBackColor = true;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // Test1PointsEarnedTextBox
            // 
            this.Test1PointsEarnedTextBox.Location = new System.Drawing.Point(137, 174);
            this.Test1PointsEarnedTextBox.Name = "Test1PointsEarnedTextBox";
            this.Test1PointsEarnedTextBox.Size = new System.Drawing.Size(54, 20);
            this.Test1PointsEarnedTextBox.TabIndex = 19;
            // 
            // Test3PointsPossibleTextBox
            // 
            this.Test3PointsPossibleTextBox.Location = new System.Drawing.Point(305, 205);
            this.Test3PointsPossibleTextBox.Name = "Test3PointsPossibleTextBox";
            this.Test3PointsPossibleTextBox.Size = new System.Drawing.Size(54, 20);
            this.Test3PointsPossibleTextBox.TabIndex = 20;
            // 
            // Test3PointsEarnedTextBox
            // 
            this.Test3PointsEarnedTextBox.Location = new System.Drawing.Point(305, 170);
            this.Test3PointsEarnedTextBox.Name = "Test3PointsEarnedTextBox";
            this.Test3PointsEarnedTextBox.Size = new System.Drawing.Size(54, 20);
            this.Test3PointsEarnedTextBox.TabIndex = 21;
            // 
            // Test2PointsPossibleTextBox
            // 
            this.Test2PointsPossibleTextBox.Location = new System.Drawing.Point(223, 205);
            this.Test2PointsPossibleTextBox.Name = "Test2PointsPossibleTextBox";
            this.Test2PointsPossibleTextBox.Size = new System.Drawing.Size(54, 20);
            this.Test2PointsPossibleTextBox.TabIndex = 22;
            // 
            // Test2PointsEarnedTextBox
            // 
            this.Test2PointsEarnedTextBox.Location = new System.Drawing.Point(223, 170);
            this.Test2PointsEarnedTextBox.Name = "Test2PointsEarnedTextBox";
            this.Test2PointsEarnedTextBox.Size = new System.Drawing.Size(54, 20);
            this.Test2PointsEarnedTextBox.TabIndex = 23;
            // 
            // Test1PointsPossibleTextBox
            // 
            this.Test1PointsPossibleTextBox.Location = new System.Drawing.Point(137, 205);
            this.Test1PointsPossibleTextBox.Name = "Test1PointsPossibleTextBox";
            this.Test1PointsPossibleTextBox.Size = new System.Drawing.Size(54, 20);
            this.Test1PointsPossibleTextBox.TabIndex = 24;
            // 
            // RecordNotFoundErrorLabel
            // 
            this.RecordNotFoundErrorLabel.AutoSize = true;
            this.RecordNotFoundErrorLabel.ForeColor = System.Drawing.Color.Red;
            this.RecordNotFoundErrorLabel.Location = new System.Drawing.Point(180, 103);
            this.RecordNotFoundErrorLabel.Name = "RecordNotFoundErrorLabel";
            this.RecordNotFoundErrorLabel.Size = new System.Drawing.Size(124, 13);
            this.RecordNotFoundErrorLabel.TabIndex = 25;
            this.RecordNotFoundErrorLabel.Text = "Error: Record not Found.";
            this.RecordNotFoundErrorLabel.Visible = false;
            // 
            // RecordAlreadyExistsErrorLabel
            // 
            this.RecordAlreadyExistsErrorLabel.AutoSize = true;
            this.RecordAlreadyExistsErrorLabel.ForeColor = System.Drawing.Color.Red;
            this.RecordAlreadyExistsErrorLabel.Location = new System.Drawing.Point(180, 103);
            this.RecordAlreadyExistsErrorLabel.Name = "RecordAlreadyExistsErrorLabel";
            this.RecordAlreadyExistsErrorLabel.Size = new System.Drawing.Size(138, 13);
            this.RecordAlreadyExistsErrorLabel.TabIndex = 26;
            this.RecordAlreadyExistsErrorLabel.Text = "Error: Record Already Exists";
            this.RecordAlreadyExistsErrorLabel.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(509, 450);
            this.Controls.Add(this.RecordAlreadyExistsErrorLabel);
            this.Controls.Add(this.RecordNotFoundErrorLabel);
            this.Controls.Add(this.Test1PointsPossibleTextBox);
            this.Controls.Add(this.Test2PointsEarnedTextBox);
            this.Controls.Add(this.Test2PointsPossibleTextBox);
            this.Controls.Add(this.Test3PointsEarnedTextBox);
            this.Controls.Add(this.Test3PointsPossibleTextBox);
            this.Controls.Add(this.Test1PointsEarnedTextBox);
            this.Controls.Add(this.ClearButton);
            this.Controls.Add(this.StudentNameLabel);
            this.Controls.Add(this.Test3Label);
            this.Controls.Add(this.Test2Label);
            this.Controls.Add(this.Test1Label);
            this.Controls.Add(this.PointsPossibleLabel);
            this.Controls.Add(this.PointsEarnedLabel);
            this.Controls.Add(this.FindButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.RemoveButton);
            this.Controls.Add(this.AddButton);
            this.Controls.Add(this.StudentNameTextBox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox StudentNameTextBox;
        private System.Windows.Forms.Button AddButton;
        private System.Windows.Forms.Button RemoveButton;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.Button FindButton;
        private System.Windows.Forms.Label PointsEarnedLabel;
        private System.Windows.Forms.Label PointsPossibleLabel;
        private System.Windows.Forms.Label Test1Label;
        private System.Windows.Forms.Label Test2Label;
        private System.Windows.Forms.Label Test3Label;
        private System.Windows.Forms.Label StudentNameLabel;
        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.TextBox Test1PointsEarnedTextBox;
        private System.Windows.Forms.TextBox Test3PointsPossibleTextBox;
        private System.Windows.Forms.TextBox Test3PointsEarnedTextBox;
        private System.Windows.Forms.TextBox Test2PointsPossibleTextBox;
        private System.Windows.Forms.TextBox Test2PointsEarnedTextBox;
        private System.Windows.Forms.TextBox Test1PointsPossibleTextBox;
        private System.Windows.Forms.Label RecordNotFoundErrorLabel;
        private System.Windows.Forms.Label RecordAlreadyExistsErrorLabel;
    }
}

