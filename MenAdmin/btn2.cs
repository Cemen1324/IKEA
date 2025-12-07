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
using System.Security.Cryptography;

namespace Рекрутинговое_агенство.MenAdmin
{
    enum RowState3
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }

    enum RowState4
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }
    public partial class btn2 : Form
    {
        DataBase db = new DataBase();
        int selectedRow;
        public btn2()
        {
            InitializeComponent();
        }
        private void Dispetcher()
        {
            dataGridView1.Columns.Add("[ID_Сотрудника]", "[ID_Сотрудника]");
            dataGridView1.Columns.Add("[Фамилия_сотрудника]", "[Фамилия_сотрудника]");
            dataGridView1.Columns.Add("[Имя_сотрудника]", "[Имя_сотрудника]");
            dataGridView1.Columns.Add("[Отчество_сотрудника]", "[Отчество_сотрудника]");
            dataGridView1.Columns.Add("[Номер_телефона]", "[Номер_телефона]");
            dataGridView1.Columns.Add("[Логин_сотрудника]", "[Логин_сотрудника]");
            dataGridView1.Columns.Add("[Пароль_сотрудника]", "[Пароль_сотрудника]");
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
            dgw.Rows.Add(record.GetString(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4), record.GetString(5), record.GetString(6), RowState3.ModifiedNew);
        }
        private void ReadSinglCars(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetString(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4), RowState4.ModifiedNew);
        }
        private void RefreshDisper(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string qS = $"select * from Dispetcher";
            SqlCommand cm = new SqlCommand(qS, db.GetCon());
            db.OpenCon();
            SqlDataReader reader = cm.ExecuteReader();
            while (reader.Read())
            {
                ReadSinglDispet(dgw, reader);
            }
            reader.Close();
        }
        private void RefreshCars(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string qS = $"select * from Машины";
            SqlCommand cm = new SqlCommand(qS, db.GetCon());
            db.OpenCon();
            SqlDataReader reader = cm.ExecuteReader();
            while (reader.Read())
            {
                ReadSinglCars(dgw, reader);
            }
            reader.Close();
        }

        private void SearchDispet(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string sS = $"select * from Dispetcher where concat ([ID_Сотрудника],[Фамилия_сотрудника],[Имя_сотрудника],[Отчество_сотрудника],[Номер_телефона],[Логин_сотрудника],[Пароль_сотрудника]) like '%" + textBox7.Text + "%' ";
            SqlCommand cm = new SqlCommand(sS, db.GetCon());
            db.OpenCon();
            SqlDataReader read = cm.ExecuteReader();
            while (read.Read())
            {
                ReadSinglDispet(dgw, read);
            }
            read.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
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

        private void panel12_Paint(object sender, PaintEventArgs e)
        {
            if (e.ClipRectangle.Width == (sender as Control).Width && e.ClipRectangle.Height == (sender as Control).Height)
            {
                Pen p = new Pen(Brushes.Black, 10);
                e.Graphics.DrawRectangle(p, e.ClipRectangle);
            }
        }

        private void panel11_Paint(object sender, PaintEventArgs e)
        {
            if (e.ClipRectangle.Width == (sender as Control).Width && e.ClipRectangle.Height == (sender as Control).Height)
            {
                Pen p = new Pen(Brushes.Black, 10);
                e.Graphics.DrawRectangle(p, e.ClipRectangle);
            }
        }

        private void panel9_Paint(object sender, PaintEventArgs e)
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

        private void panel10_Paint(object sender, PaintEventArgs e)
        {
            if (e.ClipRectangle.Width == (sender as Control).Width && e.ClipRectangle.Height == (sender as Control).Height)
            {
                Pen p = new Pen(Brushes.Black, 5);
                e.Graphics.DrawRectangle(p, e.ClipRectangle);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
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

        private void btn2_Load(object sender, EventArgs e)
        {
            Dispetcher();
            RefreshDisper(dataGridView1);
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            ClearDispether();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            RefreshDisper(dataGridView1 );
            ClearDispether();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            SearchDispet(dataGridView1);
        }

        private void deleteRowDispet()
        {
            int index = dataGridView1.CurrentCell.RowIndex;
            dataGridView1.Rows[index].Visible = false;

            if (dataGridView1.Rows[index].Cells[0].Value.ToString() == string.Empty)
            {
                dataGridView1.Rows[index].Cells[7].Value = RowState3.Deleted;
                return;
            }
            dataGridView1.Rows[index].Cells[7].Value = RowState3.Deleted;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            deleteRowDispet();
        }

        private void UpdateDispet()
        {
            db.OpenCon();
            for (int index = 0; index < dataGridView1.Rows.Count; index++)
            {
                var rowState = (RowState3)dataGridView1.Rows[index].Cells[7].Value;
                if (rowState == RowState3.Existed)
                    continue;
                if (rowState == RowState3.Deleted)
                {
                    var id = Convert.ToInt32(dataGridView1.Rows[index].Cells[0].Value);
                    var deletQuery = $"delete from Dispetcher where [ID_Сотрудника] = {id}";
                    var command = new SqlCommand(deletQuery, db.GetCon());
                    command.ExecuteNonQuery();
                }
                if (rowState == RowState3.Modified)
                {
                    var id = dataGridView1.Rows[index].Cells[0].Value.ToString();
                    var gor = dataGridView1.Rows[index].Cells[1].Value.ToString();
                    var dol = dataGridView1.Rows[index].Cells[2].Value.ToString();
                    var ob = dataGridView1.Rows[index].Cells[3].Value.ToString();
                    var treb = dataGridView1.Rows[index].Cells[4].Value.ToString();
                    var tre2 = dataGridView1.Rows[index].Cells[5].Value.ToString();
                    var tre3 = dataGridView1.Rows[index].Cells[6].Value.ToString();

                    var changeQuery = $"update Dispetcher set [Фамилия_сотрудника] = '{gor}', [Имя_сотрудника] = '{dol}', [Отчество_сотрудника] = '{ob}', [Номер_телефона] = '{treb}', [Логин_сотрудника] = '{treb}', [Пароль_сотрудника] = '{treb}' where [ID_Сотрудника] = '{id}'";

                    var command = new SqlCommand(changeQuery, db.GetCon());
                    command.ExecuteNonQuery();
                }
            }
            db.CloseCon();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            UpdateDispet();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Add_btn1_Dispether frm3 = new Add_btn1_Dispether();
            frm3.ShowDialog();
        }
    }
}
