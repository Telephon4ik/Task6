namespace Task6
{
    partial class Form3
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
            this.labelYXResult = new System.Windows.Forms.Label();
            this.labelYX2 = new System.Windows.Forms.Label();
            this.labelYX = new System.Windows.Forms.Label();
            this.buttonPoint = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelYXResult
            // 
            this.labelYXResult.AutoSize = true;
            this.labelYXResult.Font = new System.Drawing.Font("Mistral", 14.25F);
            this.labelYXResult.Location = new System.Drawing.Point(12, 53);
            this.labelYXResult.Name = "labelYXResult";
            this.labelYXResult.Size = new System.Drawing.Size(0, 22);
            this.labelYXResult.TabIndex = 17;
            // 
            // labelYX2
            // 
            this.labelYX2.AutoSize = true;
            this.labelYX2.Font = new System.Drawing.Font("Mistral", 14.25F);
            this.labelYX2.Location = new System.Drawing.Point(12, 31);
            this.labelYX2.Name = "labelYX2";
            this.labelYX2.Size = new System.Drawing.Size(0, 22);
            this.labelYX2.TabIndex = 16;
            // 
            // labelYX
            // 
            this.labelYX.AutoSize = true;
            this.labelYX.Font = new System.Drawing.Font("Mistral", 14.25F);
            this.labelYX.Location = new System.Drawing.Point(12, 9);
            this.labelYX.Name = "labelYX";
            this.labelYX.Size = new System.Drawing.Size(0, 22);
            this.labelYX.TabIndex = 15;
            // 
            // buttonPoint
            // 
            this.buttonPoint.Location = new System.Drawing.Point(12, 78);
            this.buttonPoint.Name = "buttonPoint";
            this.buttonPoint.Size = new System.Drawing.Size(390, 90);
            this.buttonPoint.TabIndex = 14;
            this.buttonPoint.Text = "Батон 1";
            this.buttonPoint.UseVisualStyleBackColor = true;
            this.buttonPoint.Click += new System.EventHandler(this.buttonPoint_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(416, 176);
            this.Controls.Add(this.labelYXResult);
            this.Controls.Add(this.labelYX2);
            this.Controls.Add(this.labelYX);
            this.Controls.Add(this.buttonPoint);
            this.Name = "Form3";
            this.Text = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelYXResult;
        private System.Windows.Forms.Label labelYX2;
        private System.Windows.Forms.Label labelYX;
        private System.Windows.Forms.Button buttonPoint;
    }
}