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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.IO;

namespace Рекрутинговое_агенство
{
    public partial class Add_btn3_Smena : Form
    {
        DataBase db = new DataBase();
        public Add_btn3_Smena()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        }

        private void Add_btn3_Smena_Load(object sender, EventArgs e)
        {

        }

        private void Clear()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            db.OpenCon();

            var id = textBox1.Text;
            var f = textBox2.Text;
            var i = textBox3.Text;
            var o = textBox4.Text;
            var number = textBox5.Text;
            int price;

            if (int.TryParse(textBox1.Text, out price))
            {
                var addQuery = $"insert into Смены ([ID_Отчёта], [ID_СОтрудника], [ID_Пользователя], [Вид_пользователя], [Смена]) values ('{id}', '{f}', '{i}', '{o}', '{number}')";

                var command = new SqlCommand(addQuery, db.GetCon());
                command.ExecuteNonQuery();
                MessageBox.Show("Смена была успешно добавлена!", "Успешно!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Смена не была добавлена!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            db.CloseCon();
        }
    }
}
