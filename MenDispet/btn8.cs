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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Рекрутинговое_агенство.MenAdmin;

namespace Рекрутинговое_агенство.MenDispet
{
    enum RowState11
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }
    public partial class btn8 : Form
    {
        DataBase db = new DataBase();
        int selectedRow;
        public btn8()
        {
            InitializeComponent();
        }
        private void Dispetcher()
        {
            dataGridView1.Columns.Add("[ID_Отзова]", "[ID_Отзова]");
            dataGridView1.Columns.Add("[ID_Заказа]", "[ID_Заказа]");
            dataGridView1.Columns.Add("[Отзов]", "[Отзов]");
            dataGridView1.Columns.Add("IsNew", String.Empty);
        }
        private void ClearDispether()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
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

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            ClearDispether();
        }

        private void ReadSinglDispet(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetString(0), record.GetString(1), record.GetString(2), RowState11.ModifiedNew);
        }
        private void RefreshDisper(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string qS = $"select * from Отзовы";
            SqlCommand cm = new SqlCommand(qS, db.GetCon());
            db.OpenCon();
            SqlDataReader reader = cm.ExecuteReader();
            while (reader.Read())
            {
                ReadSinglDispet(dgw, reader);
            }
            reader.Close();
        }

        private void btn8_Load(object sender, EventArgs e)
        {
            Dispetcher();
            RefreshDisper(dataGridView1);
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            RefreshDisper(dataGridView1 );
            ClearDispether();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;
            dataGridView1.Columns[2].Visible = false;
            if (e.RowIndex == 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedRow];
                textBox1.Text = row.Cells[0].Value.ToString();
                textBox2.Text = row.Cells[1].Value.ToString();
                textBox3.Text = row.Cells[2].Value.ToString();
            }
        }
    }
}
