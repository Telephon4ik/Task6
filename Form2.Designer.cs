namespace Task6
{
    partial class Form2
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
            this.labelWithdraw2 = new System.Windows.Forms.Label();
            this.labelWithdraw1 = new System.Windows.Forms.Label();
            this.labelDeposit = new System.Windows.Forms.Label();
            this.buttonBook = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelWithdraw2
            // 
            this.labelWithdraw2.AutoSize = true;
            this.labelWithdraw2.Font = new System.Drawing.Font("Mistral", 14.25F);
            this.labelWithdraw2.Location = new System.Drawing.Point(8, 53);
            this.labelWithdraw2.Name = "labelWithdraw2";
            this.labelWithdraw2.Size = new System.Drawing.Size(0, 22);
            this.labelWithdraw2.TabIndex = 17;
            // 
            // labelWithdraw1
            // 
            this.labelWithdraw1.AutoSize = true;
            this.labelWithdraw1.Font = new System.Drawing.Font("Mistral", 14.25F);
            this.labelWithdraw1.Location = new System.Drawing.Point(8, 31);
            this.labelWithdraw1.Name = "labelWithdraw1";
            this.labelWithdraw1.Size = new System.Drawing.Size(0, 22);
            this.labelWithdraw1.TabIndex = 16;
            // 
            // labelDeposit
            // 
            this.labelDeposit.AutoSize = true;
            this.labelDeposit.Font = new System.Drawing.Font("Mistral", 14.25F);
            this.labelDeposit.Location = new System.Drawing.Point(8, 9);
            this.labelDeposit.Name = "labelDeposit";
            this.labelDeposit.Size = new System.Drawing.Size(0, 22);
            this.labelDeposit.TabIndex = 15;
            // 
            // buttonBook
            // 
            this.buttonBook.Location = new System.Drawing.Point(12, 78);
            this.buttonBook.Name = "buttonBook";
            this.buttonBook.Size = new System.Drawing.Size(488, 90);
            this.buttonBook.TabIndex = 14;
            this.buttonBook.Text = "Батон 1";
            this.buttonBook.UseVisualStyleBackColor = true;
            this.buttonBook.Click += new System.EventHandler(this.buttonBook_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(512, 176);
            this.Controls.Add(this.labelWithdraw2);
            this.Controls.Add(this.labelWithdraw1);
            this.Controls.Add(this.labelDeposit);
            this.Controls.Add(this.buttonBook);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelWithdraw2;
        private System.Windows.Forms.Label labelWithdraw1;
        private System.Windows.Forms.Label labelDeposit;
        private System.Windows.Forms.Button buttonBook;
    }
}