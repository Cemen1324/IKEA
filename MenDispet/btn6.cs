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
using System.IO;

namespace Рекрутинговое_агенство.MenDispet
{
    enum RowState10
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }
    public partial class btn6 : Form
    {
        DataBase db = new DataBase();
        int selectedRow;
        public btn6()
        {
            InitializeComponent();
        }
        private void CreateColums()
        {
            dataGridView2.Columns.Add("[ID_Покупки]", "[ID_Покупки]");
            dataGridView2.Columns.Add("[ID_Сотрудника]", "[ID_Сотрудника]");
            dataGridView2.Columns.Add("[ID_Покупателя]", "[ID_Покупателя]");
            dataGridView2.Columns.Add("[ID_Администратора]", "[ID_Администратора]");
            dataGridView2.Columns.Add("[Наименование_Товара]", "[Наименование_Товара]");
            dataGridView2.Columns.Add("[Вес_Товара]", "[Вес_Товара]");
            dataGridView2.Columns.Add("[Материал_Товара]", "[Материал_Товара]");
            dataGridView2.Columns.Add("[Дата_Покупки]", "[Дата_Покупки]");
            dataGridView2.Columns.Add("[Цена_Товара]", "[Цена_Товара]");
            dataGridView2.Columns.Add("IsNew", String.Empty);
        }
        private void ReadSinglColums(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetString(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4), record.GetString(5), record.GetString(6), record.GetString(7), record.GetString(8), RowState10.ModifiedNew);
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {
            if (e.ClipRectangle.Width == (sender as Control).Width && e.ClipRectangle.Height == (sender as Control).Height)
            {
                Pen p = new Pen(Brushes.Black, 10);
                e.Graphics.DrawRectangle(p, e.ClipRectangle);
            }
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {
            if (e.ClipRectangle.Width == (sender as Control).Width && e.ClipRectangle.Height == (sender as Control).Height)
            {
                Pen p = new Pen(Brushes.Black, 10);
                e.Graphics.DrawRectangle(p, e.ClipRectangle);
            }
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            if (e.ClipRectangle.Width == (sender as Control).Width && e.ClipRectangle.Height == (sender as Control).Height)
            {
                Pen p = new Pen(Brushes.Black, 10);
                e.Graphics.DrawRectangle(p, e.ClipRectangle);
            }
        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {
            if (e.ClipRectangle.Width == (sender as Control).Width && e.ClipRectangle.Height == (sender as Control).Height)
            {
                Pen p = new Pen(Brushes.Black, 5);
                e.Graphics.DrawRectangle(p, e.ClipRectangle);
            }
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            RefreshDisper(dataGridView2);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Звонок был отклонён.","Успешно!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вы успешно приняли вызов!", "Успешно!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Thelephon frm3 = new Thelephon();
            frm3.ShowDialog();          
        }

        private void Btn6_Load(object sender, EventArgs e)
        {
            CreateColums();
            RefreshDisper(dataGridView2);
        }
        private void RefreshDisper(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string qS = $"select * from Поездки";
            SqlCommand cm = new SqlCommand(qS, db.GetCon());
            db.OpenCon();
            SqlDataReader reader = cm.ExecuteReader();
            while (reader.Read())
            {
                ReadSinglColums(dgw, reader);
            }
            reader.Close();
        }

        private void DataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;
            dataGridView2.Columns[9].Visible = false;
            if (e.RowIndex == 0)
            {
                DataGridViewRow row = dataGridView2.Rows[selectedRow];
            }
                
              
        }
    }
}
