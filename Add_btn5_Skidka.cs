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
    public partial class Add_btn5_Skidka : Form
    {
        DataBase db = new DataBase();
        public Add_btn5_Skidka()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        }

        private void Add_btn5_Skidka_Load(object sender, EventArgs e)
        {

        }
        private void Clear()
        {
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

            var id = textBox12.Text;
            var f = textBox11.Text;
            var i = textBox10.Text;
            int price;

            if (int.TryParse(textBox12.Text, out price))
            {
                var addQuery = $"insert into Отчёт_Скидка ([ID_Заказа], [Наличие_скидки], [Скидка_в_процентах]) values ('{id}', '{f}', '{i}')";

                var command = new SqlCommand(addQuery, db.GetCon());
                command.ExecuteNonQuery();
                MessageBox.Show("Отчёт был обновлён!", "Успешно!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Отчёт не был обновлён!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            db.CloseCon();
        }
    }
}
