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

namespace Рекрутинговое_агенство.MenAdmin
{
    enum RowState
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }

    enum RowState2
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }
    public partial class btn1 : Form
    {
        DataBase db = new DataBase();
        int selectedRow;
        public btn1()
        {
            InitializeComponent();
        }
        private void Dispetcher()
        {
            dataGridView1.Columns.Add("[ID_Пользователя]", "[ID_Пользователя]");
            dataGridView1.Columns.Add("[Фамилия]", "[Фамилия]");
            dataGridView1.Columns.Add("[Имя]", "[Имя]");
            dataGridView1.Columns.Add("[Отчество]", "[Отчество]");
            dataGridView1.Columns.Add("[Номер_телефона]", "[Номер_телефона]");
            dataGridView1.Columns.Add("[Логин]", "[Логин]");
            dataGridView1.Columns.Add("[Пароль]", "[Пароль]");
            dataGridView1.Columns.Add("IsNew", String.Empty);
        }
            private void ClearDispether()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox15.Text = "";
            textBox7.Text = "";
        }
        
        private void ReadSinglDispet(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetString(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4), record.GetString(5), record.GetString(6), RowState.ModifiedNew);
        }
        private void ReadSinglCars(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetString(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4), RowState2.ModifiedNew);
        }
        private void RefreshDisper(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string qS = $"select * from Users";
            SqlCommand cm = new SqlCommand(qS, db.GetCon());
            db.OpenCon();
            SqlDataReader reader = cm.ExecuteReader();
            while (reader.Read())
            {
                ReadSinglDispet(dgw, reader);
            }
            reader.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            if (e.ClipRectangle.Width == (sender as Control).Width && e.ClipRectangle.Height == (sender as Control).Height)
            {
                Pen p = new Pen(Brushes.Black, 10);
                e.Graphics.DrawRectangle(p, e.ClipRectangle);
            }
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {
            if (e.ClipRectangle.Width == (sender as Control).Width && e.ClipRectangle.Height == (sender as Control).Height)
            {
                Pen p = new Pen(Brushes.Black, 10);
                e.Graphics.DrawRectangle(p, e.ClipRectangle);
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            if (e.ClipRectangle.Width == (sender as Control).Width && e.ClipRectangle.Height == (sender as Control).Height)
            {
                Pen p = new Pen(Brushes.Black, 10);
                e.Graphics.DrawRectangle(p, e.ClipRectangle);
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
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

        private void panel7_Paint(object sender, PaintEventArgs e)
        {
            if (e.ClipRectangle.Width == (sender as Control).Width && e.ClipRectangle.Height == (sender as Control).Height)
            {
                Pen p = new Pen(Brushes.Black, 5);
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

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            ClearDispether();
        }
      
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            RefreshDisper(dataGridView1);
            ClearDispether();
        }       

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Пустой метод
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Пустой метод
        }
        private void SearchDispet(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string sS = $"select * from Users where concat ([ID_Пользователя],[Фамилия],[Имя],[Отчество],[Номер_телефона],[Логин],[Пароль]) like '%" + textBox7.Text + "%' ";
            SqlCommand cm = new SqlCommand(sS, db.GetCon());
            db.OpenCon();
            SqlDataReader read = cm.ExecuteReader();
            while (read.Read())
            {
                ReadSinglDispet(dgw, read);
            }
            read.Close();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            //Пустой метод
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            //Пустой метод
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            SearchDispet(dataGridView1);
        }

        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            //Пустой метод
        }

        private void btn1_Load(object sender, EventArgs e)
        {
            Dispetcher();           
            RefreshDisper(dataGridView1);
        }

        private void dataGridView1_CellClick_2(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;
            dataGridView1.Columns[6].Visible = false;
            if (e.RowIndex == 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedRow];
                textBox1.Text = row.Cells[0].Value.ToString();
                textBox2.Text = row.Cells[1].Value.ToString();
                textBox3.Text = row.Cells[2].Value.ToString();
                textBox4.Text = row.Cells[3].Value.ToString();
                textBox5.Text = row.Cells[4].Value.ToString();
                textBox6.Text = row.Cells[5].Value.ToString();
                textBox15.Text = row.Cells[6].Value.ToString();
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Add_btn1_Dispether frm3 = new Add_btn1_Dispether();
            //frm3.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add_btn1_Cars frm3 = new Add_btn1_Cars();
            frm3.ShowDialog();
        }
    }
}
