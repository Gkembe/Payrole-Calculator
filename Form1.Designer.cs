namespace PayrollApp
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
            lblEmployee = new Label();
            lblNumberHours = new Label();
            lblPayRate = new Label();
            txtEmployeeName = new TextBox();
            txtNumberHours = new TextBox();
            txtPayRate = new TextBox();
            btnCalculate = new Button();
            txtCheck = new TextBox();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblEmployee
            // 
            lblEmployee.AutoSize = true;
            lblEmployee.Location = new Point(214, 58);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(97, 15);
            lblEmployee.TabIndex = 0;
            lblEmployee.Text = "Employee Name:";
            // 
            // lblNumberHours
            // 
            lblNumberHours.AutoSize = true;
            lblNumberHours.Location = new Point(225, 105);
            lblNumberHours.Name = "lblNumberHours";
            lblNumberHours.Size = new Size(86, 15);
            lblNumberHours.TabIndex = 1;
            lblNumberHours.Text = "Number Hours";
            // 
            // lblPayRate
            // 
            lblPayRate.AutoSize = true;
            lblPayRate.Location = new Point(262, 149);
            lblPayRate.Name = "lblPayRate";
            lblPayRate.Size = new Size(49, 15);
            lblPayRate.TabIndex = 2;
            lblPayRate.Text = "Payrate:";
            // 
            // txtEmployeeName
            // 
            txtEmployeeName.Location = new Point(363, 58);
            txtEmployeeName.Name = "txtEmployeeName";
            txtEmployeeName.Size = new Size(100, 23);
            txtEmployeeName.TabIndex = 3;
            // 
            // txtNumberHours
            // 
            txtNumberHours.Location = new Point(363, 105);
            txtNumberHours.Name = "txtNumberHours";
            txtNumberHours.Size = new Size(100, 23);
            txtNumberHours.TabIndex = 4;
            // 
            // txtPayRate
            // 
            txtPayRate.Location = new Point(365, 153);
            txtPayRate.Name = "txtPayRate";
            txtPayRate.Size = new Size(100, 23);
            txtPayRate.TabIndex = 5;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.DodgerBlue;
            btnCalculate.Location = new Point(365, 207);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 23);
            btnCalculate.TabIndex = 6;
            btnCalculate.Text = "Calculate Pay";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtCheck
            // 
            txtCheck.BackColor = Color.SandyBrown;
            txtCheck.Location = new Point(283, 259);
            txtCheck.Name = "txtCheck";
            txtCheck.ReadOnly = true;
            txtCheck.Size = new Size(241, 23);
            txtCheck.TabIndex = 7;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Red;
            btnExit.Location = new Point(693, 408);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 8;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(txtCheck);
            Controls.Add(btnCalculate);
            Controls.Add(txtPayRate);
            Controls.Add(txtNumberHours);
            Controls.Add(txtEmployeeName);
            Controls.Add(lblPayRate);
            Controls.Add(lblNumberHours);
            Controls.Add(lblEmployee);
            Name = "Form1";
            Text = "Pay Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmployee;
        private Label lblNumberHours;
        private Label lblPayRate;
        private TextBox txtEmployeeName;
        private TextBox txtNumberHours;
        private TextBox txtPayRate;
        private Button btnCalculate;
        private TextBox txtCheck;
        private Button btnExit;
    }
}
