namespace TeamProject_Lab4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnHello = new System.Windows.Forms.Button();
            this.btnTheme = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(80, 35);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(230, 21);
            this.lblStatus.Text = "Командный проект запущен";
            // 
            // btnHello
            // 
            this.btnHello.Location = new System.Drawing.Point(80, 85);
            this.btnHello.Name = "btnHello";
            this.btnHello.Size = new System.Drawing.Size(230, 40);
            this.btnHello.Text = "Приветствие";
            this.btnHello.UseVisualStyleBackColor = true;
            this.btnHello.Click += new System.EventHandler(this.btnHello_Click);
            // 
            // btnTheme
            // 
            this.btnTheme.Location = new System.Drawing.Point(80, 145);
            this.btnTheme.Name = "btnTheme";
            this.btnTheme.Size = new System.Drawing.Size(230, 40);
            this.btnTheme.Text = "Смена темы";
            this.btnTheme.UseVisualStyleBackColor = true;
            this.btnTheme.Click += new System.EventHandler(this.btnTheme_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(400, 240);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnHello);
            this.Controls.Add(this.btnTheme);
            this.Name = "Form1";
            this.Text = "Командная работа GitHub";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnHello;
        private System.Windows.Forms.Button btnTheme;
        private System.Windows.Forms.Label lblStatus;
    }
}