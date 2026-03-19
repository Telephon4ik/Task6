namespace Task6
{
    partial class Main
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
        private System.Windows.Forms.Button btnTask1;
        private System.Windows.Forms.Button btnTask2;
        private System.Windows.Forms.Button btnTask3;

        private void InitializeComponent()
        {
            this.btnTask1 = new System.Windows.Forms.Button();
            this.btnTask2 = new System.Windows.Forms.Button();
            this.btnTask3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnTask1
            // 
            this.btnTask1.Location = new System.Drawing.Point(12, 12);
            this.btnTask1.Name = "btnTask1";
            this.btnTask1.Size = new System.Drawing.Size(200, 40);
            this.btnTask1.TabIndex = 0;
            this.btnTask1.Text = "Задача 1";
            this.btnTask1.Click += new System.EventHandler(this.btnTask1_Click);
            // 
            // btnTask2
            // 
            this.btnTask2.Location = new System.Drawing.Point(12, 58);
            this.btnTask2.Name = "btnTask2";
            this.btnTask2.Size = new System.Drawing.Size(200, 40);
            this.btnTask2.TabIndex = 1;
            this.btnTask2.Text = "Задача 2";
            this.btnTask2.Click += new System.EventHandler(this.btnTask2_Click);
            // 
            // btnTask3
            // 
            this.btnTask3.Location = new System.Drawing.Point(12, 104);
            this.btnTask3.Name = "btnTask3";
            this.btnTask3.Size = new System.Drawing.Size(200, 40);
            this.btnTask3.TabIndex = 2;
            this.btnTask3.Text = "Задача 3";
            this.btnTask3.Click += new System.EventHandler(this.btnTask3_Click);
            // 
            // Main
            // 
            this.ClientSize = new System.Drawing.Size(220, 152);
            this.Controls.Add(this.btnTask1);
            this.Controls.Add(this.btnTask2);
            this.Controls.Add(this.btnTask3);
            this.Name = "Main";
            this.Text = "Главное меню";
            this.ResumeLayout(false);

        }

        #endregion
    }
}