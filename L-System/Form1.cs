using System.Diagnostics;
using System.Threading.Tasks;
using System.Drawing;
using System;
using System.Windows.Forms;

namespace L_System
{
    public partial class Form1 : Form
    {
        Turtle turtle = new Turtle();
        private MemoryStream? _gifMemoryStream;
        bool _isMove = false;
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            Stopwatch sw_all = new Stopwatch();
            Stopwatch sw_parse = new Stopwatch();
            Stopwatch sw_gen = new Stopwatch();
            Stopwatch sw_gif = new Stopwatch();
            Stopwatch sw_draw = new Stopwatch();
            sw_all.Start();

            float step = (float)numericUpDown1.Value;
            float stepDivider = (float)numericUpDown2.Value;
            float angle = (float)numericUpDown3.Value;
            string axiom = textBox1.Text;
            int generation = (int)numericUpDown4.Value;
            string rulesInput = textBox2.Text;
            Point begin = new Point((int)numericUpDown5.Value, (int)numericUpDown6.Value);
            int width = (int)numericUpDown9.Value;
            turtle.WidthLine = width;
            turtle.SetNewBitmap(new Size((int)numericUpDown8.Value, (int)numericUpDown7.Value));

            sw_parse.Start();
            var rules = RuleParser.ParseStohastic(rulesInput);
            sw_parse.Stop();

            sw_gen.Start();
            string path = PathGenerator.GenerateStochastic(axiom, rules, generation);
            //string path = PathGenerator.Generate(axiom, generation, rules);
            sw_gen.Stop();

            sw_gif.Start();
            //await GIFDrawler.DrawMemorySave(path, turtle, step, 0f, 359f, 1f, stepDivider / 100, begin);
            sw_gif.Stop();

            sw_draw.Start();
            FrameDrawler.Draw(path, turtle, step, angle, stepDivider / 100, begin);
            sw_draw.Stop();

            pictureBox1.Image = turtle.Image;
            pictureBox1.Image.Save("L-System.png");
            sw_all.Stop();
            label7.Text = $"Время выполнения: {(float)sw_parse.ElapsedMilliseconds / 1000.0}/{(float)sw_gen.ElapsedMilliseconds / 1000.0}/{(float)sw_gif.ElapsedMilliseconds / 1000.0}/{(float)sw_draw.ElapsedMilliseconds / 1000.0}/{(float)sw_all.ElapsedMilliseconds / 1000.0} секунд";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Save("l_system.png");
            }
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            Stopwatch sw_all = new Stopwatch();
            Stopwatch sw_parse = new Stopwatch();
            Stopwatch sw_gen = new Stopwatch();
            Stopwatch sw_gif = new Stopwatch();
            Stopwatch sw_draw = new Stopwatch();
            sw_all.Start();

            float step = (float)numericUpDown1.Value;
            float stepDivider = (float)numericUpDown2.Value;
            float angle = (float)numericUpDown3.Value;
            string axiom = textBox1.Text;
            int generation = (int)numericUpDown4.Value;
            string rulesInput = textBox2.Text;
            Point begin = new Point((int)numericUpDown5.Value, (int)numericUpDown6.Value);
            int width = (int)numericUpDown9.Value;
            turtle.WidthLine = width;
            turtle.SetNewBitmap(new Size((int)numericUpDown8.Value, (int)numericUpDown7.Value));

            sw_parse.Start();
            var rules = RuleParser.ParseStohastic(rulesInput);
            sw_parse.Stop();

            sw_gen.Start();
            string path = PathGenerator.GenerateStochastic(axiom, rules, generation);
            //string path = PathGenerator.Generate(axiom, generation, rules);
            sw_gen.Stop();

            sw_gif.Start();
            await GIFDrawler.DrawMemorySave(path, turtle, step, 0f, 359f, 1f, stepDivider / 100, begin);
            sw_gif.Stop();

            sw_draw.Start();
            sw_draw.Stop();
            try
            {
                if (pictureBox1.Image != null)
                {
                    pictureBox1.Image.Dispose();
                    pictureBox1.Image = null;
                }

                if (_gifMemoryStream != null)
                {
                    _gifMemoryStream.Dispose();
                    _gifMemoryStream = null;
                }

                byte[] bytes = File.ReadAllBytes("gif.gif");
                _gifMemoryStream = new MemoryStream(bytes);

                pictureBox1.Image = Image.FromStream(_gifMemoryStream);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки GIF:\n" + ex.ToString());
            }
            MessageBox.Show("Готово", "L-System", MessageBoxButtons.OK, MessageBoxIcon.Information);
            sw_all.Stop();
            label7.Text = $"Время выполнения: {(float)sw_parse.ElapsedMilliseconds / 1000.0}/{(float)sw_gen.ElapsedMilliseconds / 1000.0}/{(float)sw_gif.ElapsedMilliseconds / 1000.0}/{(float)sw_draw.ElapsedMilliseconds / 1000.0}/{(float)sw_all.ElapsedMilliseconds / 1000.0} секунд";
        }
    }
}
