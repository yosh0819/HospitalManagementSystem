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
using System.Net;

namespace Hospital_Management_System
{
    public partial class Doctor : Form
    {
        public Doctor()
        {
            InitializeComponent();
        }
    

      private void LoadDoctorData()
        {
            string query = "SELECT * FROM doctors ORDER BY CASE WHEN availability = 'available' THEN 0 ELSE 1 END";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                    }
                }
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "availability" && e.Value != null)
            {
                string availability = e.Value.ToString().ToLower();
                if (availability == "available")
                {
                    e.CellStyle.ForeColor = Color.Green;
                    e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                }
            }
        }


        private void Doctor_Load(object sender, EventArgs e)
        {
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            LoadDoctorData();
        }

        private void btnAdd_Click(object sender, EventArgs e)

        {
            if (txtDoctorsId.Text == "" || txtDoctorsName.Text == "")
            {
                MessageBox.Show("Please Enter Doctor ID and Name");
                return;
            }

            string query = "INSERT INTO doctors (doctorid, doctorname, speciality, time, availability) VALUES (@id, @name, @speciality, @time, @availability)";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtDoctorsId.Text);
                    cmd.Parameters.AddWithValue("@name", txtDoctorsName.Text);
                    cmd.Parameters.AddWithValue("@speciality", txtDSpe.Text);
                    cmd.Parameters.AddWithValue("@time", txtTime.Text);
                    cmd.Parameters.AddWithValue("@availability", txtAvailabile.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Doctor added successfully!");

                    else
                        MessageBox.Show("Failed to add Doctor.");

                    LoadDoctorData();
                    ClearDoctorForm();

                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            string query = "update doctors set doctorname=@name,speciality=@speciality,time=@time,availability=@availability where doctorid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtDoctorsId.Text);
                    cmd.Parameters.AddWithValue("@name", txtDoctorsName.Text);
                    cmd.Parameters.AddWithValue("@speciality", txtDSpe.Text);
                    cmd.Parameters.AddWithValue("@time", txtTime.Text);
                    cmd.Parameters.AddWithValue("@availability", txtAvailabile.Text);

                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Updated Successfully");
            LoadDoctorData();
            ClearDoctorForm();


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string query = "delete from doctors where doctorid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtDoctorsId.Text);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Deleted Successfully");
            LoadDoctorData();
            ClearDoctorForm();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtDoctorsId.Text = row.Cells["doctorid"].Value.ToString();
                txtDoctorsName.Text = row.Cells["doctorname"].Value.ToString();
                txtDSpe.Text = row.Cells["speciality"].Value.ToString();
                txtTime.Text = row.Cells["time"].Value.ToString();
                txtAvailabile.Text = row.Cells["availability"].Value.ToString();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
           ClearDoctorForm(); 
        }

        private void ClearDoctorForm()
        {
            txtDoctorsId.Clear();
            txtDoctorsName.Clear();
            txtDSpe.Clear();
            txtTime.Clear();
            txtAvailabile.Clear();
        }

    }
}

    



