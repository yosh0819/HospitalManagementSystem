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
    public partial class Appointment : Form
    {
        public Appointment()
        {
            InitializeComponent();
        }

        private void LoadAppointmentData()
        {
            string query = "SELECT * FROM appointments";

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

        private void Appointment_Load(object sender, EventArgs e)
        {
            LoadAppointmentData();
        }

        private void btnAdd_Click(object sender, EventArgs e)

        {
            if (txtAppointmentsId.Text == "" || txtPatientsName.Text == "")
            {
                MessageBox.Show("Please Enter appointment ID and patient Name");
                return;
            }

            string query = "INSERT INTO appointments (appointmentid, patientname, doctorname, date, status) VALUES (@id, @pname, @dname, @date, @status)";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtAppointmentsId.Text);
                    cmd.Parameters.AddWithValue("@pname", txtPatientsName.Text);
                    cmd.Parameters.AddWithValue("@dname", txtDoctorsName.Text);
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@status", txtAStatus.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Appointment added successfully!");

                    else
                        MessageBox.Show("Failed to add Appointment.");

                    LoadAppointmentData();
                    ClearAppointmentsForm();

                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            string query = "update appointments set patientname=@pname,doctorname=@dname,date=@date,status=@status where appointmentid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtAppointmentsId.Text);
                    cmd.Parameters.AddWithValue("@pname", txtPatientsName.Text);
                    cmd.Parameters.AddWithValue("@dname", txtDoctorsName.Text);
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@status", txtAStatus.Text);

                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Updated Successfully");
            LoadAppointmentData();
            ClearAppointmentsForm();


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string query = "delete from appointments where appointmentid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtAppointmentsId.Text);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Deleted Successfully");
            LoadAppointmentData();
            ClearAppointmentsForm();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtAppointmentsId.Text = row.Cells["appointmentid"].Value.ToString();
                txtPatientsName.Text = row.Cells["patientname"].Value.ToString();
                txtDoctorsName.Text = row.Cells["doctorname"].Value.ToString();
                dateTimePicker1.Text = row.Cells["date"].Value.ToString();
                txtAStatus.Text = row.Cells["status"].Value.ToString();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
           ClearAppointmentsForm();
        }
        private void ClearAppointmentsForm()
        {
            txtAppointmentsId.Clear();
            txtPatientsName.Clear();
            txtDoctorsName.Clear();

            txtAStatus.Clear();
        }


    }
}

    

