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
            this.Text = "Версия напарника: добавлено приветствие";
        }

        private void btnHello_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Привет от первого разработчика!";
            MessageBox.Show("Модуль приветствия успешно работает!", "Сообщение");
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            
        }
    }
}