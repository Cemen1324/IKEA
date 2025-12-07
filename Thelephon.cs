using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Рекрутинговое_агенство
{
    public partial class Thelephon : Form
    {
        public int countClick = 0;
        DataBase db = new DataBase();
        public Thelephon()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            ToolTip t = new ToolTip();
            t.SetToolTip(label1, "Начать запись звонка");
        }
        DateTime date1 = new DateTime(0, 0);

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            label3.Visible = false;
            label2.Visible = true;
            date1 = date1.AddSeconds(1);
            label2.Text = date1.ToString("mm:ss");
        }

        async private void label3_Click(object sender, EventArgs e)
        {
           
        }

        private void Thelephon_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }
        Point lastPoint;

        private void Thelephon_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вы успешно завершили разговор.", "Успешно!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        async private void label1_Click(object sender, EventArgs e)
        {
            {
                int i = 10;
                do
                {
                    for (byte r = 64, g = 0, b = 0; r <= 192 & g <= 0 & b <= 0; r += 13, g += 0, b += 0, await Task.Delay(150))
                    {
                        label1.ForeColor = Color.FromArgb(r, g, b);
                    }
                    for (byte r = 192, g = 0, b = 0; r <= 64 & g <= 0 & b <= 0; r -= 13, g -= 0, b -= 0, await Task.Delay(150))
                    {
                        label1.ForeColor = Color.FromArgb(r, g, b);
                    }

                }
                while (i > 0);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        async private void Thelephon_Shown(object sender, EventArgs e)
        {
            label2.Visible = false;
            Timer t = new Timer();
            timer1.Interval = 5000;
            timer1.Start();
            timer1.Tick += new EventHandler(timer1_Tick);
            timer1.Stop();
            timer2.Enabled = false;
            await Task.Delay(5000);
            timer2.Enabled = true;
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            db.OpenCon();

            var id_p = textBox14.Text;
            var id_d = textBox13.Text;
            var id_v = textBox12.Text;
            var id_m = textBox11.Text;
            var id_a = textBox10.Text;
            var id_c = textBox5.Text;
            var time = textBox4.Text;
            var p_o = textBox3.Text;
            var p_n = textBox2.Text;
            var cena = textBox1.Text;
            int price;

            if (int.TryParse(textBox5.Text, out price))
            {
                var addQuery = $"insert into Поездки ([ID_Поездки], [ID_Диспетчера], [ID_Водителя], [ID_Машины], [ID_Администратора], [ID_Клиента], [Время_поездки], [Пункт_отправления], [Пункт_назначения], [Цена_поездки]) values ('{id_p}', '{id_d}', '{id_v}', '{id_m}', '{id_a}', '{id_c}', '{time}', '{p_o}', '{p_n}', '{cena}')";

                var command = new SqlCommand(addQuery, db.GetCon());
                command.ExecuteNonQuery();
                MessageBox.Show("Заказ успешно принят!", "Успешно!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Заказ не принят!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            db.CloseCon();
        }
    }
}
