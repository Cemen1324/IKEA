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
    public partial class Add_btn1_Dispether : Form
    {
        DataBase db = new DataBase();
        public Add_btn1_Dispether()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        }

        private void Clear()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox15.Text = "";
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
            var log = textBox6.Text;
            var pass = textBox15.Text;          
            int price;

            if (int.TryParse(textBox1.Text, out price))
            {
                var addQuery = $"insert into Dispetcher ([ID_Сотрудника], [Фамилия_сотрудника], [Имя_сотрудника], [Отчество_сотрудника], [Номер_телефона], [Логин_сотрудника], [Пароль_сотрудника]) values ('{id}', '{f}', '{i}', '{o}', '{number}', '{log}', '{pass}')";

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
