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
    public partial class SortByDist : Form
    {
        DataTable uniTable;
        public SortByDist()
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

                    // Fetch all universities with district
                    string query = "SELECT [University Name], [District] FROM dbo.Public_Uni";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    uniTable = new DataTable();
                    da.Fill(uniTable);

                    if (uniTable.Rows.Count == 0)
                    {
                        MessageBox.Show("No universities found in database!");
                        return;
                    }

                    // Sort by District ascending
                    DataView dv = uniTable.DefaultView;
                    dv.Sort = "[District] ASC";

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
            nameCol.VisitedLinkColor = Color.Blue;
            nameCol.ActiveLinkColor = Color.Gray;


            DataGridViewTextBoxColumn districtCol = new DataGridViewTextBoxColumn();
            districtCol.Name = "District";
            districtCol.HeaderText = "District";
            districtCol.DataPropertyName = "District";

            dgvUniversities.Columns.Add(nameCol);
            dgvUniversities.Columns.Add(districtCol);

            dgvUniversities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void SortByDist_Load(object sender, EventArgs e)
        {

        }
        private void dgvUniversities_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvUniversities.Columns[e.ColumnIndex].Name == "UniversityName")
            {
                string uniName = dgvUniversities.Rows[e.RowIndex].Cells["UniversityName"].Value.ToString().Trim();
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


        private void button1_Click(object sender, EventArgs e)
            {
                this.Close();
                publicPrivate ps = new publicPrivate();
                ps.Show();
            }
         }
    }
