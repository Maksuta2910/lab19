namespace Lab19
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
            txtInput = new TextBox();
            label1 = new Label();
            btnProcess = new Button();
            txtResult = new TextBox();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(24, 68);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(553, 27);
            txtInput.TabIndex = 0;
            txtInput.Text = "Сьогодні 15 травня, на вулиці +20 градусів.   А тут 3 пробіли.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 25);
            label1.Name = "label1";
            label1.Size = new Size(194, 20);
            label1.TabIndex = 1;
            label1.Text = "Введіть початковий рядок:";
            // 
            // btnProcess
            // 
            btnProcess.Location = new Point(256, 21);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(321, 29);
            btnProcess.TabIndex = 2;
            btnProcess.Text = "Обробити рядок";
            btnProcess.UseVisualStyleBackColor = true;
            btnProcess.Click += button1_Click;
            // 
            // txtResult
            // 
            txtResult.Font = new Font("Consolas", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtResult.Location = new Point(24, 158);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ScrollBars = ScrollBars.Vertical;
            txtResult.Size = new Size(553, 289);
            txtResult.TabIndex = 3;
            txtResult.TextChanged += txtResult_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 505);
            Controls.Add(txtResult);
            Controls.Add(btnProcess);
            Controls.Add(label1);
            Controls.Add(txtInput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInput;
        private Label label1;
        private Button btnProcess;
        private TextBox txtResult;
    }
}
