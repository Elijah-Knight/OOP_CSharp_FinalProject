namespace Sect2Exam_Knight_Project
{
    partial class frmBaseConverter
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
            this.lblInstructions1 = new System.Windows.Forms.Label();
            this.lblInstructions2 = new System.Windows.Forms.Label();
            this.txtbxConvertFrom = new System.Windows.Forms.TextBox();
            this.txtbxBase = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblInstructions3 = new System.Windows.Forms.Label();
            this.lblConvertedNum = new System.Windows.Forms.Label();
            this.btnProcess = new System.Windows.Forms.Button();
            this.btnBinary = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnHex = new System.Windows.Forms.Button();
            this.btnBase6 = new System.Windows.Forms.Button();
            this.btnBase9 = new System.Windows.Forms.Button();
            this.btnOctal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblInstructions1
            // 
            this.lblInstructions1.AutoSize = true;
            this.lblInstructions1.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions1.Location = new System.Drawing.Point(62, 46);
            this.lblInstructions1.Name = "lblInstructions1";
            this.lblInstructions1.Size = new System.Drawing.Size(446, 23);
            this.lblInstructions1.TabIndex = 0;
            this.lblInstructions1.Text = "Enter a base 10 (decimal) integer to convert:";
            // 
            // lblInstructions2
            // 
            this.lblInstructions2.AutoSize = true;
            this.lblInstructions2.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions2.Location = new System.Drawing.Point(62, 126);
            this.lblInstructions2.Name = "lblInstructions2";
            this.lblInstructions2.Size = new System.Drawing.Size(338, 23);
            this.lblInstructions2.TabIndex = 1;
            this.lblInstructions2.Text = "Enter a base (2-16) to convert to:";
            // 
            // txtbxConvertFrom
            // 
            this.txtbxConvertFrom.BackColor = System.Drawing.Color.Moccasin;
            this.txtbxConvertFrom.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbxConvertFrom.ForeColor = System.Drawing.SystemColors.InfoText;
            this.txtbxConvertFrom.Location = new System.Drawing.Point(65, 80);
            this.txtbxConvertFrom.Name = "txtbxConvertFrom";
            this.txtbxConvertFrom.Size = new System.Drawing.Size(574, 32);
            this.txtbxConvertFrom.TabIndex = 2;
            // 
            // txtbxBase
            // 
            this.txtbxBase.BackColor = System.Drawing.Color.Moccasin;
            this.txtbxBase.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbxBase.ForeColor = System.Drawing.SystemColors.InfoText;
            this.txtbxBase.Location = new System.Drawing.Point(65, 163);
            this.txtbxBase.Name = "txtbxBase";
            this.txtbxBase.Size = new System.Drawing.Size(285, 32);
            this.txtbxBase.TabIndex = 3;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnClear.Font = new System.Drawing.Font("Sylfaen", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(65, 388);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(285, 83);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "&Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblInstructions3
            // 
            this.lblInstructions3.AutoSize = true;
            this.lblInstructions3.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions3.Location = new System.Drawing.Point(62, 207);
            this.lblInstructions3.Name = "lblInstructions3";
            this.lblInstructions3.Size = new System.Drawing.Size(196, 23);
            this.lblInstructions3.TabIndex = 5;
            this.lblInstructions3.Text = "Converted number:";
            // 
            // lblConvertedNum
            // 
            this.lblConvertedNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblConvertedNum.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConvertedNum.Location = new System.Drawing.Point(65, 246);
            this.lblConvertedNum.Name = "lblConvertedNum";
            this.lblConvertedNum.Size = new System.Drawing.Size(574, 109);
            this.lblConvertedNum.TabIndex = 6;
            this.lblConvertedNum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnProcess
            // 
            this.btnProcess.BackColor = System.Drawing.Color.DarkBlue;
            this.btnProcess.Font = new System.Drawing.Font("Sylfaen", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProcess.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnProcess.Location = new System.Drawing.Point(406, 142);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(233, 73);
            this.btnProcess.TabIndex = 7;
            this.btnProcess.Text = "&Process";
            this.btnProcess.UseVisualStyleBackColor = false;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // btnBinary
            // 
            this.btnBinary.BackColor = System.Drawing.Color.Silver;
            this.btnBinary.Font = new System.Drawing.Font("Sylfaen", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBinary.Location = new System.Drawing.Point(379, 422);
            this.btnBinary.Name = "btnBinary";
            this.btnBinary.Size = new System.Drawing.Size(127, 48);
            this.btnBinary.TabIndex = 8;
            this.btnBinary.Text = "&Binary";
            this.btnBinary.UseVisualStyleBackColor = false;
            this.btnBinary.Click += new System.EventHandler(this.btnBinary_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(390, 379);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(249, 23);
            this.label1.TabIndex = 9;
            this.label1.Text = "Quick Conversion Bases:";
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Sylfaen", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnExit.Location = new System.Drawing.Point(65, 497);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(285, 83);
            this.btnExit.TabIndex = 10;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnHex
            // 
            this.btnHex.BackColor = System.Drawing.Color.Silver;
            this.btnHex.Font = new System.Drawing.Font("Sylfaen", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHex.Location = new System.Drawing.Point(379, 530);
            this.btnHex.Name = "btnHex";
            this.btnHex.Size = new System.Drawing.Size(127, 48);
            this.btnHex.TabIndex = 11;
            this.btnHex.Text = "&Hex";
            this.btnHex.UseVisualStyleBackColor = false;
            this.btnHex.Click += new System.EventHandler(this.btnHex_Click);
            // 
            // btnBase6
            // 
            this.btnBase6.BackColor = System.Drawing.Color.Silver;
            this.btnBase6.Font = new System.Drawing.Font("Sylfaen", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBase6.Location = new System.Drawing.Point(512, 443);
            this.btnBase6.Name = "btnBase6";
            this.btnBase6.Size = new System.Drawing.Size(127, 48);
            this.btnBase6.TabIndex = 12;
            this.btnBase6.Text = "Base &6";
            this.btnBase6.UseVisualStyleBackColor = false;
            this.btnBase6.Click += new System.EventHandler(this.btnBase6_Click);
            // 
            // btnBase9
            // 
            this.btnBase9.BackColor = System.Drawing.Color.Silver;
            this.btnBase9.Font = new System.Drawing.Font("Sylfaen", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBase9.Location = new System.Drawing.Point(512, 497);
            this.btnBase9.Name = "btnBase9";
            this.btnBase9.Size = new System.Drawing.Size(127, 48);
            this.btnBase9.TabIndex = 13;
            this.btnBase9.Text = "Base &9";
            this.btnBase9.UseVisualStyleBackColor = false;
            this.btnBase9.Click += new System.EventHandler(this.btnBase9_Click);
            // 
            // btnOctal
            // 
            this.btnOctal.BackColor = System.Drawing.Color.Silver;
            this.btnOctal.Font = new System.Drawing.Font("Sylfaen", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOctal.Location = new System.Drawing.Point(379, 476);
            this.btnOctal.Name = "btnOctal";
            this.btnOctal.Size = new System.Drawing.Size(127, 48);
            this.btnOctal.TabIndex = 14;
            this.btnOctal.Text = "&Octal";
            this.btnOctal.UseVisualStyleBackColor = false;
            this.btnOctal.Click += new System.EventHandler(this.btnOctal_Click);
            // 
            // frmBaseConverter
            // 
            this.AcceptButton = this.btnProcess;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSlateGray;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(729, 621);
            this.Controls.Add(this.btnOctal);
            this.Controls.Add(this.btnBase9);
            this.Controls.Add(this.btnBase6);
            this.Controls.Add(this.btnHex);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnBinary);
            this.Controls.Add(this.btnProcess);
            this.Controls.Add(this.lblConvertedNum);
            this.Controls.Add(this.lblInstructions3);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtbxBase);
            this.Controls.Add(this.txtbxConvertFrom);
            this.Controls.Add(this.lblInstructions2);
            this.Controls.Add(this.lblInstructions1);
            this.Name = "frmBaseConverter";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Base Converter";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInstructions1;
        private System.Windows.Forms.Label lblInstructions2;
        private System.Windows.Forms.TextBox txtbxConvertFrom;
        private System.Windows.Forms.TextBox txtbxBase;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblInstructions3;
        private System.Windows.Forms.Label lblConvertedNum;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Button btnBinary;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnHex;
        private System.Windows.Forms.Button btnBase6;
        private System.Windows.Forms.Button btnBase9;
        private System.Windows.Forms.Button btnOctal;
    }
}

