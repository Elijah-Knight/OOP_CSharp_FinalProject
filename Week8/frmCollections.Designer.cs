namespace module8_Knight_Project
{
    partial class frmCollections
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
            this.btnExit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnAddNumber = new System.Windows.Forms.Button();
            this.btnShowStats = new System.Windows.Forms.Button();
            this.txtNumberInput = new System.Windows.Forms.TextBox();
            this.lblEnterANumber = new System.Windows.Forms.Label();
            this.rtbStatsDisplay = new System.Windows.Forms.RichTextBox();
            this.rtbCollectionDisplay = new System.Windows.Forms.RichTextBox();
            this.lblStatsDisplay = new System.Windows.Forms.Label();
            this.lblCollectionContents = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(64, 352);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(122, 57);
            this.btnExit.TabIndex = 0;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnReset.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(228, 352);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(122, 57);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "&Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnAddNumber
            // 
            this.btnAddNumber.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNumber.Location = new System.Drawing.Point(64, 105);
            this.btnAddNumber.Name = "btnAddNumber";
            this.btnAddNumber.Size = new System.Drawing.Size(122, 40);
            this.btnAddNumber.TabIndex = 2;
            this.btnAddNumber.Text = "&Add Number";
            this.btnAddNumber.UseVisualStyleBackColor = true;
            this.btnAddNumber.Click += new System.EventHandler(this.btnAddNumber_Click);
            // 
            // btnShowStats
            // 
            this.btnShowStats.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowStats.Location = new System.Drawing.Point(64, 153);
            this.btnShowStats.Name = "btnShowStats";
            this.btnShowStats.Size = new System.Drawing.Size(122, 40);
            this.btnShowStats.TabIndex = 3;
            this.btnShowStats.Text = "&Show Statistics";
            this.btnShowStats.UseVisualStyleBackColor = true;
            this.btnShowStats.Click += new System.EventHandler(this.btnShowStats_Click);
            // 
            // txtNumberInput
            // 
            this.txtNumberInput.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumberInput.Location = new System.Drawing.Point(64, 69);
            this.txtNumberInput.Name = "txtNumberInput";
            this.txtNumberInput.Size = new System.Drawing.Size(122, 28);
            this.txtNumberInput.TabIndex = 4;
            // 
            // lblEnterANumber
            // 
            this.lblEnterANumber.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnterANumber.Location = new System.Drawing.Point(30, 41);
            this.lblEnterANumber.Name = "lblEnterANumber";
            this.lblEnterANumber.Size = new System.Drawing.Size(200, 25);
            this.lblEnterANumber.TabIndex = 5;
            this.lblEnterANumber.Text = "Enter a Number and Click Add:";
            // 
            // rtbStatsDisplay
            // 
            this.rtbStatsDisplay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.rtbStatsDisplay.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbStatsDisplay.Location = new System.Drawing.Point(44, 231);
            this.rtbStatsDisplay.Name = "rtbStatsDisplay";
            this.rtbStatsDisplay.ReadOnly = true;
            this.rtbStatsDisplay.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbStatsDisplay.Size = new System.Drawing.Size(350, 100);
            this.rtbStatsDisplay.TabIndex = 6;
            this.rtbStatsDisplay.Text = "";
            // 
            // rtbCollectionDisplay
            // 
            this.rtbCollectionDisplay.BackColor = System.Drawing.Color.Bisque;
            this.rtbCollectionDisplay.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbCollectionDisplay.Location = new System.Drawing.Point(256, 94);
            this.rtbCollectionDisplay.Name = "rtbCollectionDisplay";
            this.rtbCollectionDisplay.ReadOnly = true;
            this.rtbCollectionDisplay.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbCollectionDisplay.Size = new System.Drawing.Size(94, 119);
            this.rtbCollectionDisplay.TabIndex = 7;
            this.rtbCollectionDisplay.Text = "";
            // 
            // lblStatsDisplay
            // 
            this.lblStatsDisplay.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatsDisplay.Location = new System.Drawing.Point(41, 202);
            this.lblStatsDisplay.Name = "lblStatsDisplay";
            this.lblStatsDisplay.Size = new System.Drawing.Size(179, 26);
            this.lblStatsDisplay.TabIndex = 8;
            this.lblStatsDisplay.Text = "Statistics and Messages:";
            // 
            // lblCollectionContents
            // 
            this.lblCollectionContents.Font = new System.Drawing.Font("Yu Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCollectionContents.Location = new System.Drawing.Point(239, 72);
            this.lblCollectionContents.Name = "lblCollectionContents";
            this.lblCollectionContents.Size = new System.Drawing.Size(164, 19);
            this.lblCollectionContents.TabIndex = 9;
            this.lblCollectionContents.Text = "Collection Contents:";
            // 
            // frmCollections
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(432, 450);
            this.Controls.Add(this.lblCollectionContents);
            this.Controls.Add(this.lblStatsDisplay);
            this.Controls.Add(this.rtbCollectionDisplay);
            this.Controls.Add(this.rtbStatsDisplay);
            this.Controls.Add(this.lblEnterANumber);
            this.Controls.Add(this.txtNumberInput);
            this.Controls.Add(this.btnShowStats);
            this.Controls.Add(this.btnAddNumber);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnExit);
            this.Name = "frmCollections";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Collection Lab";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnAddNumber;
        private System.Windows.Forms.Button btnShowStats;
        private System.Windows.Forms.TextBox txtNumberInput;
        private System.Windows.Forms.Label lblEnterANumber;
        private System.Windows.Forms.RichTextBox rtbStatsDisplay;
        private System.Windows.Forms.RichTextBox rtbCollectionDisplay;
        private System.Windows.Forms.Label lblStatsDisplay;
        private System.Windows.Forms.Label lblCollectionContents;
    }
}

