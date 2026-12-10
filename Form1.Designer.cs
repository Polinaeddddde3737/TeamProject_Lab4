namespace TeamProject_Lab4
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnHello = new System.Windows.Forms.Button();
            this.btnTheme = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(353, 9);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(190, 16);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Командный проект запущен";
            // 
            // btnHello
            // 
            this.btnHello.Location = new System.Drawing.Point(319, 109);
            this.btnHello.Name = "btnHello";
            this.btnHello.Size = new System.Drawing.Size(239, 23);
            this.btnHello.TabIndex = 1;
            this.btnHello.Text = "Приветствие";
            this.btnHello.UseVisualStyleBackColor = true;
            // 
            // btnTheme
            // 
            this.btnTheme.Location = new System.Drawing.Point(319, 173);
            this.btnTheme.Name = "btnTheme";
            this.btnTheme.Size = new System.Drawing.Size(239, 23);
            this.btnTheme.TabIndex = 2;
            this.btnTheme.Text = "Смена темы";
            this.btnTheme.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnTheme);
            this.Controls.Add(this.btnHello);
            this.Controls.Add(this.lblStatus);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnHello;
        private System.Windows.Forms.Button btnTheme;
    }
}

