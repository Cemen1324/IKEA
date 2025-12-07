using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Рекрутинговое_агенство
{
    public partial class Add_btn1_Cars : Form
    {
        DataBase db = new DataBase();
        public Add_btn1_Cars()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        }
        private void Clear()
        {
            textBox14.Text = "";
            textBox13.Text = "";
            textBox12.Text = "";
            textBox11.Text = "";
            textBox10.Text = "";
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            db.OpenCon();

            var id = textBox14.Text;
            var f = textBox13.Text;
            var i = textBox12.Text;
            var o = textBox11.Text;
            var number = textBox10.Text;
            int price;

            if (int.TryParse(textBox14.Text, out price))
            {
                var addQuery = $"insert into Машины ([ID_Автомобиля], [Гос_номер], [Марка_Автомобиля], [Цвет_Автомобиля], [Статус_Автомобиля]) values ('{id}', '{f}', '{i}', '{o}', '{number}')";

                var command = new SqlCommand(addQuery, db.GetCon());
                command.ExecuteNonQuery();
                MessageBox.Show("Сотрудник был успешно добавлен в систему!", "Успешно!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Сотрудник был не добавлен в систему!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            db.CloseCon();
        }
    }
}
