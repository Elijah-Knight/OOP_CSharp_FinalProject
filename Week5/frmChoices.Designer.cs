namespace Project5Knight
{
    partial class frmChoices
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChoices));
            this.lblInstructions = new System.Windows.Forms.Label();
            this.lblLeftNumber = new System.Windows.Forms.Label();
            this.lblRightNumber = new System.Windows.Forms.Label();
            this.txtboxLeftNum = new System.Windows.Forms.TextBox();
            this.txtboxRightNum = new System.Windows.Forms.TextBox();
            this.lblNumberChecked = new System.Windows.Forms.Label();
            this.txtboxNumChecked = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnCheck = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblUserMessage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblInstructions
            // 
            this.lblInstructions.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.Location = new System.Drawing.Point(155, 9);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(566, 77);
            this.lblInstructions.TabIndex = 0;
            this.lblInstructions.Text = resources.GetString("lblInstructions.Text");
            this.lblInstructions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLeftNumber
            // 
            this.lblLeftNumber.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLeftNumber.Location = new System.Drawing.Point(155, 104);
            this.lblLeftNumber.Name = "lblLeftNumber";
            this.lblLeftNumber.Size = new System.Drawing.Size(229, 53);
            this.lblLeftNumber.TabIndex = 1;
            this.lblLeftNumber.Text = "Left Number";
            this.lblLeftNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRightNumber
            // 
            this.lblRightNumber.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRightNumber.Location = new System.Drawing.Point(492, 104);
            this.lblRightNumber.Name = "lblRightNumber";
            this.lblRightNumber.Size = new System.Drawing.Size(229, 53);
            this.lblRightNumber.TabIndex = 2;
            this.lblRightNumber.Text = "Right Number";
            this.lblRightNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtboxLeftNum
            // 
            this.txtboxLeftNum.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtboxLeftNum.Location = new System.Drawing.Point(159, 160);
            this.txtboxLeftNum.Multiline = true;
            this.txtboxLeftNum.Name = "txtboxLeftNum";
            this.txtboxLeftNum.Size = new System.Drawing.Size(229, 53);
            this.txtboxLeftNum.TabIndex = 3;
            this.txtboxLeftNum.TabStop = false;
            // 
            // txtboxRightNum
            // 
            this.txtboxRightNum.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtboxRightNum.Location = new System.Drawing.Point(492, 160);
            this.txtboxRightNum.Multiline = true;
            this.txtboxRightNum.Name = "txtboxRightNum";
            this.txtboxRightNum.Size = new System.Drawing.Size(229, 53);
            this.txtboxRightNum.TabIndex = 4;
            this.txtboxRightNum.TabStop = false;
            // 
            // lblNumberChecked
            // 
            this.lblNumberChecked.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumberChecked.Location = new System.Drawing.Point(324, 243);
            this.lblNumberChecked.Name = "lblNumberChecked";
            this.lblNumberChecked.Size = new System.Drawing.Size(229, 53);
            this.lblNumberChecked.TabIndex = 5;
            this.lblNumberChecked.Text = "Number to be Checked";
            this.lblNumberChecked.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtboxNumChecked
            // 
            this.txtboxNumChecked.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtboxNumChecked.Location = new System.Drawing.Point(324, 299);
            this.txtboxNumChecked.Multiline = true;
            this.txtboxNumChecked.Name = "txtboxNumChecked";
            this.txtboxNumChecked.Size = new System.Drawing.Size(229, 53);
            this.txtboxNumChecked.TabIndex = 6;
            this.txtboxNumChecked.TabStop = false;
            this.txtboxNumChecked.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(159, 389);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(165, 51);
            this.btnClear.TabIndex = 0;
            this.btnClear.Text = "Clea&r";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheck.Location = new System.Drawing.Point(357, 389);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(165, 51);
            this.btnCheck.TabIndex = 1;
            this.btnCheck.Text = "&Check";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(555, 389);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(165, 51);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblUserMessage
            // 
            this.lblUserMessage.BackColor = System.Drawing.Color.PeachPuff;
            this.lblUserMessage.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserMessage.Location = new System.Drawing.Point(12, 460);
            this.lblUserMessage.MaximumSize = new System.Drawing.Size(852, 53);
            this.lblUserMessage.MinimumSize = new System.Drawing.Size(852, 53);
            this.lblUserMessage.Name = "lblUserMessage";
            this.lblUserMessage.Size = new System.Drawing.Size(852, 53);
            this.lblUserMessage.TabIndex = 10;
            this.lblUserMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmChoices
            // 
            this.AcceptButton = this.btnCheck;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.PowderBlue;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(876, 556);
            this.Controls.Add(this.lblUserMessage);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtboxNumChecked);
            this.Controls.Add(this.lblNumberChecked);
            this.Controls.Add(this.txtboxRightNum);
            this.Controls.Add(this.txtboxLeftNum);
            this.Controls.Add(this.lblRightNumber);
            this.Controls.Add(this.lblLeftNumber);
            this.Controls.Add(this.lblInstructions);
            this.Name = "frmChoices";
            this.Text = "Knight Choices";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.Label lblLeftNumber;
        private System.Windows.Forms.Label lblRightNumber;
        private System.Windows.Forms.TextBox txtboxLeftNum;
        private System.Windows.Forms.TextBox txtboxRightNum;
        private System.Windows.Forms.Label lblNumberChecked;
        private System.Windows.Forms.TextBox txtboxNumChecked;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblUserMessage;
    }
}

