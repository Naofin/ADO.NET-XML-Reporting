using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Az
{
    public partial class frmMasterDetails : Form
    {
        List<CourseDetails> details = new List<CourseDetails>();
        string currentFile = "";
        public Form1 TheForm {  get; set; }
        public frmMasterDetails()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            details.Add(new CourseDetails
            {
                testName = txtCourseName.Text,
                testDate = dptStartDate.Value,
                deliveryDate = dptEndDate.Value,
                testFee=Convert.ToDecimal(txtCourseFee.Text)
            });
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = details;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                this.pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                currentFile = openFileDialog1.FileName;
            }
        }

        private void frmMasterDetails_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            LoadCityCombo();
        }
        private void LoadCityCombo()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                SqlDataAdapter sda = new SqlDataAdapter("SELECT id,cityName FROM cities", con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                cmbCity.DataSource = dt;
                cmbCity.ValueMember = "id";
                cmbCity.DisplayMember = "cityName";
            } 
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection con=new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                con.Open();
                using (SqlTransaction trx = con.BeginTransaction())
                {
                    using (SqlCommand cmd=new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.Transaction= trx;
                        string ext = Path.GetExtension(currentFile);
                        string f = Path.GetFileNameWithoutExtension(Guid.NewGuid().ToString()) + ext;

                        string savePath = @"..\..\Images\" + f;
                        MemoryStream ms = new MemoryStream(File.ReadAllBytes(currentFile));
                        byte[] bytes = ms.ToArray();
                        FileStream fs = new FileStream(savePath, FileMode.Create);
                        fs.Write(bytes, 0, bytes.Length);
                        fs.Close();

                        cmd.CommandText = "INSERT INTO students(patientName,appointDate,isAdult,picture,photo,cityId) VALUES(@patientName,@appointDate,@isAdult,@picture,@photo,@cityId); SELECT SCOPE_IDENTITY();";
                        cmd.Parameters.AddWithValue("@patientName", txtStudentName.Text);
                        cmd.Parameters.AddWithValue("@appointDate", dptDateOfBirth.Value);
                        cmd.Parameters.AddWithValue("@isAdult", chkInDhaka.Checked);
                        cmd.Parameters.AddWithValue("@picture", f);
                        //Image save to database
                        //MemoryStream ms2 = new MemoryStream();
                        //pictureBox1.Image.Save(ms2, pictureBox1.Image.RawFormat
                        using (MemoryStream ms2 = new MemoryStream())
                        {
                            pictureBox1.Image.Save(ms2, System.Drawing.Imaging.ImageFormat.Png);
                            cmd.Parameters.AddWithValue("@photo", ms2.ToArray());
                        }
                        //cmd.Parameters.AddWithValue("@photo",ms2.ToArray());
                        cmd.Parameters.AddWithValue("@cityId", cmbCity.SelectedValue);


                        //for Course Table
                        try
                        {
                            var sId = cmd.ExecuteScalar();
                            foreach (var s in details)
                            {
                                cmd.CommandText = "INSERT INTO courses(testName,testDate,deliveryDate,testFee,patientId) VALUES(@testName,@testDate,@deliveryDate,@testFee,@patientId)";
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@testName", s.testName);
                                cmd.Parameters.AddWithValue("@testDate", s.testDate);
                                cmd.Parameters.AddWithValue("@deliveryDate", s.deliveryDate);
                                cmd.Parameters.AddWithValue("@testFee", s.testFee);
                                cmd.Parameters.AddWithValue("@patientId", sId);
                                cmd.ExecuteNonQuery();

                            }
                            trx.Commit();
                            MessageBox.Show("Data inserted successfully!!!", "Success");


                        }
                        catch 
                        {
                            trx.Rollback();
                        }
                    }
                }
                con.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                details.RemoveAt(e.RowIndex);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = details;
            }
        }
    }
    public class CourseDetails
    {
        public string testName { get; set; }
        public DateTime testDate { get; set; }
        public DateTime deliveryDate { get; set; }
        public decimal testFee { get; set; }

    }
}
