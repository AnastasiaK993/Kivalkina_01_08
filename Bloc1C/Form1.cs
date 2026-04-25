using Microsoft.VisualBasic.Logging;

namespace Bloc1C
{
    public partial class Form1 :Form
    {
        public Form1 ()
        {
            InitializeComponent( );
        }
        double sred = 0;
        private void button1_Click (object sender, EventArgs e)
        {
            //numericUpDown1.Value > -1 && numericUpDown2.Value > 10 && numericUpDown1.Value < 230 && (
            if (numericUpDown1.Value>0)
            {

                int lolx11 = (int) numericUpDown3.Value;
                //double lozzz = (double)textBox1.Text;
                int lolx = (int) numericUpDown1.Value;

                int lolx2 = (int) numericUpDown2.Value;
                Class2 lol = new Class2(listBox2.Text, lolx11, lolx, lolx2);
                sred += lol.Q;
                Class2.listclass1.Add(lol);
                listBox1.Items.Add(lol.vivod());

            }
            else
            { label5.Text = "неверный ввод"; }
        }

        private void button2_Click (object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {


                Class1.RemoveAt(listBox1.SelectedIndex);
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);
            }
            else
            {
                label5.Text = "не выбран элемент";
            }

        }

        private void button3_Click (object sender, EventArgs e)
        {
            label5.Text = $"{sred / listBox1.Items.Count}";

        }
    }
}
