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
    public partial class Rajshahi : Form
    {
        DataRow ruRow;
        public Rajshahi()
        {
            InitializeComponent();
            LoadRUData();
        }

        private void LoadRUData()
        {
            try
            {
                string cs = @"Data Source=SANJIBA\SQLEXPRESS; Database=master; Integrated Security=SSPI";

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();


                    string query = "SELECT * FROM dbo.Public_Uni WHERE [University Name] = 'Rajshahi University'";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("University data not found in database!");
                        return;
                    }


                    ruRow = dt.Rows[0];


                    label1.Text = ruRow["University Name"].ToString();
                    date.Text = "Application: " + Convert.ToDateTime(ruRow["Application Starting Date"]).ToString("dd MMM yyyy")
                                + " to " + Convert.ToDateTime(ruRow["Application Ending Date"]).ToString("dd MMM yyyy");
                    rssc.Text = "Required SSC GPA: " + ruRow["Required SSC GPA"].ToString();
                    rhsc.Text = "Required HSC GPA: " + ruRow["Required HSC GPA"].ToString();
                    fees.Text = "Fees: " + ruRow["Application Fees"].ToString();
                    units.Text = "Units: " + ruRow["Exam Units"].ToString();
                    format.Text = "Exam Format: " + ruRow["Exam Format"].ToString();
                    marks.Text = "Exam Marks: " + ruRow["Exam Marks"].ToString();
                    sub.Text = "Subjects: " + ruRow["Exam Subjects"].ToString();
                    seats.Text = "Total Seats: " + ruRow["Available Seats"].ToString();
                    dept.Text = "Departments: " + ruRow["Department Wise Seats"].ToString();
                    dist.Text = "District: " + ruRow["District"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading RU data: " + ex.Message);
            }
        }

        private void Rajshahi_Load(object sender, EventArgs e)
        {

        }

        private void checkbtn_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtssc.Text, out double ssc) || !double.TryParse(txthsc.Text, out double hsc))
            {
                result.Text = " Invalid GPA input";
                result.ForeColor = Color.Red;
                return;
            }

            if (ssc < 0 || ssc > 5 || hsc < 0 || hsc > 5)
            {
                result.Text = " GPA must be between 0 and 5";
                result.ForeColor = Color.Red;
                return;
            }


            string grp = comboGrp.Text;
            if (string.IsNullOrEmpty(grp))
            {
                result.Text = "Please select your group";
                result.ForeColor = Color.Red;
                return;
            }

            string sscGpaStr = ruRow["Required SSC GPA"].ToString(); 
            string hscGpaStr = ruRow["Required HSC GPA"].ToString();


            double reqSSC = 0;
            double reqHSC = 0;


            if (grp == "Science")
            {
                reqSSC = Convert.ToDouble(sscGpaStr.Split(',')[0].Replace("(C Unit)", "").Trim());
                reqHSC = Convert.ToDouble(hscGpaStr.Split(',')[0].Replace("(C Unit)", "").Trim());
            }
            else if (grp == "Business" || grp == "Humanities") 
            {
                reqSSC = Convert.ToDouble(sscGpaStr.Split(',')[1].Replace("(A&B Unit)", "").Trim());
                reqHSC = Convert.ToDouble(hscGpaStr.Split(',')[1].Replace("(A&B Unit)", "").Trim());
            }
            else
            {
                result.Text = "Please select a valid group";
                result.ForeColor = Color.Red;
                return;
            }


            if (ssc >= reqSSC && hsc >= reqHSC)
            {
                result.Text = "You are ELIGIBLE to apply for Rajshahi University";
                result.ForeColor = Color.Green;
            }
            else
            {
                result.Text = "Not Eligible (GPA requirements not met)";
                result.ForeColor = Color.Red;
            }
        }

        private void apply_Click(object sender, EventArgs e)
        {
            this.Hide();
            Apply apply = new Apply();
            apply.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            publicPrivate pp = new publicPrivate();
            pp.Show();
        }
    }
}
