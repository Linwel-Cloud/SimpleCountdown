using System.Threading;

namespace SimpleCountdown
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int x = Convert.ToInt32(textBox1.Text);

            while (x >= 0)
            {
                label1.Text = x.ToString();
                x--;
                label1.Refresh();
                Thread.Sleep(1300);
            }
            MessageBox.Show("Countdown finished!");
        }
    }
}
