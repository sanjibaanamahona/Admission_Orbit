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

namespace Admission_Orbit
{
    public partial class SortByAdd : Form
    {
        DataTable uniTable;

        

        public SortByAdd()
        {
            InitializeComponent();
            dgvUniversities.AutoGenerateColumns = false;
            LoadUniversityData();
            dgvUniversities.CellContentClick += dgvUniversities_CellContentClick;

        }
        private void LoadUniversityData()
        {
            try
            {
                string cs = @"Data Source=SANJIBA\SQLEXPRESS; Database=master; Integrated Security=SSPI";

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string query = @"SELECT 
                    [University Name],
                    [Application Starting Date],
                    [Application Ending Date]
                    FROM dbo.Public_Uni";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    uniTable = new DataTable();
                    da.Fill(uniTable);

                    if (uniTable.Rows.Count == 0)
                    {
                        MessageBox.Show("No universities found in database!");
                        return;
                    }

                    // Sort by Admission Date ascending
                    DataView dv = uniTable.DefaultView;
                    dv.Sort = "[Application Starting Date] ASC";

                    dgvUniversities.DataSource = dv;

                    MakeUniversityColumnClickable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading university data: " + ex.Message);
            }
        }

        private void MakeUniversityColumnClickable()
        {
            dgvUniversities.Columns.Clear();

            DataGridViewLinkColumn nameCol = new DataGridViewLinkColumn();
            nameCol.Name = "UniversityName";
            nameCol.HeaderText = "University Name";
            nameCol.DataPropertyName = "University Name";
            nameCol.LinkBehavior = LinkBehavior.HoverUnderline;

            nameCol.LinkColor = Color.Black;
            nameCol.VisitedLinkColor = Color.Black;
            nameCol.ActiveLinkColor = Color.Gray;

            DataGridViewTextBoxColumn dateCol = new DataGridViewTextBoxColumn();
            dateCol.Name = "AdmissionDate";
            dateCol.HeaderText = "Admission Date";
            dateCol.DataPropertyName = "Application Starting Date";
            dateCol.DefaultCellStyle.Format = "dd MMM yyyy";

            DataGridViewTextBoxColumn deadlineCol = new DataGridViewTextBoxColumn();
            deadlineCol.Name = "Deadline";
            deadlineCol.HeaderText = "Deadline";
            deadlineCol.DataPropertyName = "Application Ending Date";
            deadlineCol.DefaultCellStyle.Format = "dd MMM yyyy";

            dgvUniversities.Columns.Add(nameCol);
            dgvUniversities.Columns.Add(dateCol);
            dgvUniversities.Columns.Add(deadlineCol);

            dgvUniversities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }



        private void dgvUniversities_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvUniversities.Columns[e.ColumnIndex].Name == "UniversityName")
            {
                string uniName = dgvUniversities.Rows[e.RowIndex].Cells["UniversityName"].Value.ToString();
                OpenUniversityForm(uniName);
            }
        }


        private void OpenUniversityForm(string uniName)
        {
            this.Hide();
            string name = uniName.Trim().ToLower(); // normalize

            if (name.Contains("buet"))
                new Buet().Show();
            else if (name.Contains("dhaka"))
                new DU().Show();
            else if (name.Contains("ckruet"))
                new CKRUET().Show();
            else if (name.Contains("bup"))
                new Bup().Show();
            else if (name.Contains("jahangirnagar"))
                new JU().Show();
            else if (name.Contains("chittagong"))
                new CU().Show();
            else if (name.Contains("mist"))
                new Mist().Show();
            else if (name.Contains("gst"))
                new Gst().Show();
            else if (name.Contains("rajshahi"))
                new Rajshahi().Show();
            else
                MessageBox.Show("Form for this university is not implemented yet!");
        }





        private void SortByAdd_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            publicPrivate publicPrivate = new publicPrivate();
            publicPrivate.Show();
        }
    }
}
