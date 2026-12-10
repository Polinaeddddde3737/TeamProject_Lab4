using System;
using System.Drawing;
using System.Windows.Forms;

namespace TeamProject_Lab4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Версия Матзяновой: добавлена смена темы";
        }

        private void btnHello_Click(object sender, EventArgs e)
        {
            // Заглушка для напарника
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.LightSkyBlue;
            lblStatus.Text = "Тема изменена на голубую!";
        }
    }
}