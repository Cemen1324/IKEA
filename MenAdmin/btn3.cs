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

namespace Рекрутинговое_агенство.MenAdmin
{
    enum RowState5
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }
    public partial class btn3 : Form
    {
        DataBase db = new DataBase();
        int selectedRow;
        public btn3()
        {
            InitializeComponent();
        }
        private void smena()
        {
            dataGridView1.Columns.Add("[ID_Отчёта]", "[ID_Отчёта]");
            dataGridView1.Columns.Add("[ID_Сотрудника]", "[ID_Сотрудника]");
            dataGridView1.Columns.Add("[ID_Пользователя]", "[ID_Пользователя]");
            dataGridView1.Columns.Add("[Вид_пользователя]", "[Вид_пользователя]");
            dataGridView1.Columns.Add("[Смена]", "[Смена]");
            dataGridView1.Columns.Add("IsNew", String.Empty);
        }
        private void Clearsmena()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox7.Text = "";
        }
        private void ReadSinglsmena(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetString(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4), RowState5.ModifiedNew);
        }
        private void Refreshsmena(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string qS = $"select * from Смены";
            SqlCommand cm = new SqlCommand(qS, db.GetCon());
            db.OpenCon();
            SqlDataReader reader = cm.ExecuteReader();
            while (reader.Read())
            {
                ReadSinglsmena(dgw, reader);
            }
            reader.Close();
        }
        private void Searchsmena(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string sS = $"select * from Смены where concat ([ID_Отчёта],[ID_Диспетчера],[ID_Водителя],[Вид_пользователя],[Смена]) like '%" + textBox7.Text + "%' ";
            SqlCommand cm = new SqlCommand(sS, db.GetCon());
            db.OpenCon();
            SqlDataReader read = cm.ExecuteReader();
            while (read.Read())
            {
                ReadSinglsmena(dgw, read);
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Пустой метод.
        }

        private void btn3_Load(object sender, EventArgs e)
        {
            smena();
            Refreshsmena(dataGridView1);
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Clearsmena();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Refreshsmena(dataGridView1);
            Clearsmena();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            Searchsmena(dataGridView1);
        }
        private void deleteRowsmena()
        {
            int index = dataGridView1.CurrentCell.RowIndex;
            dataGridView1.Rows[index].Visible = false;

            if (dataGridView1.Rows[index].Cells[0].Value.ToString() == string.Empty)
            {
                dataGridView1.Rows[index].Cells[5].Value = RowState5.Deleted;
                return;
            }
            dataGridView1.Rows[index].Cells[5].Value = RowState5.Deleted;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            deleteRowsmena();
        }
        private void Updatesmena()
        {
            db.OpenCon();
            for (int index = 0; index < dataGridView1.Rows.Count; index++)
            {
                var rowState = (RowState5)dataGridView1.Rows[index].Cells[5].Value;
                if (rowState == RowState5.Existed)
                    continue;
                if (rowState == RowState5.Deleted)
                {
                    var id = Convert.ToInt32(dataGridView1.Rows[index].Cells[0].Value);
                    var deletQuery = $"delete from Смены where [ID_Отчёта] = {id}";
                    var command = new SqlCommand(deletQuery, db.GetCon());
                    command.ExecuteNonQuery();
                }
                if (rowState == RowState5.Modified)
                {
                    var id = dataGridView1.Rows[index].Cells[0].Value.ToString();
                    var gor = dataGridView1.Rows[index].Cells[1].Value.ToString();
                    var dol = dataGridView1.Rows[index].Cells[2].Value.ToString();
                    var ob = dataGridView1.Rows[index].Cells[3].Value.ToString();
                    var treb = dataGridView1.Rows[index].Cells[4].Value.ToString();

                    var changeQuery = $"update Смены set [ID_Диспетчера] = '{gor}', [ID_Водителя] = '{dol}', [Вид_пользователя] = '{ob}', [Смена] = '{treb}' where [ID_Отчёта] = '{id}'";

                    var command = new SqlCommand(changeQuery, db.GetCon());
                    command.ExecuteNonQuery();
                }
            }
            db.CloseCon();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Updatesmena();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add_btn3_Smena frm3 = new Add_btn3_Smena();
            frm3.ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
