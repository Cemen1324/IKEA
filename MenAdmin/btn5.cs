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
    enum RowState7
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }
    enum RowState8
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }
    public partial class btn5 : Form
    {
        DataBase db = new DataBase();
        int selectedRow;
        public btn5()
        {
            InitializeComponent();
        }
        private void two()
        {
            dataGridView2.Columns.Add("[ID_Заказа]", "[ID_Заказа]");
            dataGridView2.Columns.Add("[Наличие_скидки]", "[Наличие_скидки]");
            dataGridView2.Columns.Add("[Скидка_в_процентах]", "[Скидка_в_процентах]");
            dataGridView2.Columns.Add("IsNew", String.Empty);
        }

        private void Clearskidka()
        {
            textBox12.Text = "";
            textBox11.Text = "";
            textBox10.Text = "";
            textBox6.Text = "";
        }
        private void ReadSinglone(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetString(0), record.GetString(1), record.GetString(2), record.GetString(3), RowState7.ModifiedNew);
        }
        private void ReadSingltwo(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetString(0), record.GetString(1), record.GetString(2), RowState8.ModifiedNew);
        }
        private void Refreshvznos(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string qS = $"select * from Отчёт_Взносы";
            SqlCommand cm = new SqlCommand(qS, db.GetCon());
            db.OpenCon();
            SqlDataReader reader = cm.ExecuteReader();
            while (reader.Read())
            {
                ReadSinglone(dgw, reader);
            }
            reader.Close();
        }
        private void Refreshskidka(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string qS = $"select * from Отчёт_Скидка";
            SqlCommand cm = new SqlCommand(qS, db.GetCon());
            db.OpenCon();
            SqlDataReader reader = cm.ExecuteReader();
            while (reader.Read())
            {
                ReadSingltwo(dgw, reader);
            }
            reader.Close();
        }

        private void Searchskidka(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string sS = $"select * from Отчёт_Скидка where concat ([ID_Заказа],[Наличие_скидки],[Скидка_в_процентах]) like '%" + textBox6.Text + "%' ";
            SqlCommand cm = new SqlCommand(sS, db.GetCon());
            db.OpenCon();
            SqlDataReader read = cm.ExecuteReader();
            while (read.Read())
            {
                ReadSingltwo(dgw, read);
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

        private void panel8_Paint(object sender, PaintEventArgs e)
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

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;
            dataGridView2.Columns[2].Visible = false;
            if (e.RowIndex == 0)
            {
                DataGridViewRow row = dataGridView2.Rows[selectedRow];
                textBox12.Text = row.Cells[0].Value.ToString();
                textBox11.Text = row.Cells[1].Value.ToString();
                textBox10.Text = row.Cells[2].Value.ToString();
            }
        }

        private void btn5_Load(object sender, EventArgs e)
        {
            two();
            Refreshskidka(dataGridView2);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Clearskidka();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Refreshskidka(dataGridView2);
            Clearskidka();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            Searchskidka(dataGridView2);
        }

        private void deleteRowtwo()
        {
            int index = dataGridView2.CurrentCell.RowIndex;
            dataGridView2.Rows[index].Visible = false;

            if (dataGridView2.Rows[index].Cells[0].Value.ToString() == string.Empty)
            {
                dataGridView2.Rows[index].Cells[3].Value = RowState8.Deleted;
                return;
            }
            dataGridView2.Rows[index].Cells[3].Value = RowState8.Deleted;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            deleteRowtwo();
        }
       
        private void Updatetwo()
        {
            db.OpenCon();
            for (int index = 0; index < dataGridView2.Rows.Count; index++)
            {
                var rowState = (RowState8)dataGridView2.Rows[index].Cells[3].Value;
                if (rowState == RowState8.Existed)
                    continue;
                if (rowState == RowState8.Deleted)
                {
                    var id = Convert.ToInt32(dataGridView2.Rows[index].Cells[0].Value);
                    var deletQuery = $"delete from Отчёт_Скидка where [ID_Заказа] = {id}";
                    var command = new SqlCommand(deletQuery, db.GetCon());
                    command.ExecuteNonQuery();
                }
                if (rowState == RowState8.Modified)
                {
                    var id = dataGridView2.Rows[index].Cells[0].Value.ToString();
                    var gor = dataGridView2.Rows[index].Cells[1].Value.ToString();
                    var dol = dataGridView2.Rows[index].Cells[2].Value.ToString();

                    var changeQuery = $"update Отчёт_Скидка set [Наличие_скидки] = '{gor}', [Скидка_в_процентах] = '{dol}', where [ID_Заказа] = '{id}'";

                    var command = new SqlCommand(changeQuery, db.GetCon());
                    command.ExecuteNonQuery();
                }
            }
            db.CloseCon();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Updatetwo();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add_btn5_Vznos frm3 = new Add_btn5_Vznos();
            frm3.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Add_btn5_Skidka frm3 = new Add_btn5_Skidka();
            frm3.ShowDialog();
        }
    }
}
