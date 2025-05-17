using System;
using System.Drawing;
using System.Windows.Forms;

namespace GitNetUzdevums
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void DrawCircleButton_Click(object sender, EventArgs e)
        {
            Graphics g = this.CreateGraphics();
            Pen pen = new Pen(Color.Blue, 2);
            g.DrawEllipse(pen, 100, 150, 100, 100); // Zīmē apli
            pen.Dispose();
            g.Dispose();
        }

        private void myGroupBox_Enter(object sender, EventArgs e)
        {

        }
    }
}
