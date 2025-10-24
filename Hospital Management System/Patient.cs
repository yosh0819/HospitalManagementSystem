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
    public partial class Patient : Form
    {
        public Patient()
        {
            InitializeComponent();
            InitializeGenderComboBox();
        }

        private void InitializeGenderComboBox()
        {
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
           comboBox1.Items.Clear();
           comboBox1.Items.AddRange(new string[] { "Male", "Female" });
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void LoadPatientData()
        {
            string query = "SELECT * FROM patients";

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

        private void Patient_Load(object sender, EventArgs e)
        {
            LoadPatientData();
        }

        private void btnAdd_Click(object sender, EventArgs e)

        {

            if (string.IsNullOrWhiteSpace(txtPatientsId.Text) ||
                            string.IsNullOrWhiteSpace(txtPatientsName.Text) ||
                             comboBox1.SelectedItem == null)
                           

            {
                MessageBox.Show("Please Enter Patient ID, Name and Gender");
                return;
            }

            string query = "INSERT INTO patients (patientid, patientname, age, gender, address) VALUES (@id, @name, @age, @gender, @address)";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtPatientsId.Text);
                    cmd.Parameters.AddWithValue("@name", txtPatientsName.Text);
                    cmd.Parameters.AddWithValue("@age", txtPAge.Text);
                    cmd.Parameters.AddWithValue("@gender", comboBox1.SelectedItem?.ToString());
                    cmd.Parameters.AddWithValue("@address", txtPAddress.Text);
                   

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Patient added successfully!");
                    
                    else
                        MessageBox.Show("Failed to add patient.");

                    LoadPatientData();
                    ClearPatientForm();

                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtPatientsId.Text))
            {
                MessageBox.Show("Please enter Patient ID to update.");
                return;
            }

            string query = "update patients set patientname=@name,age=@age,gender=@gender,address=@address where patientid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtPatientsId.Text);
                    cmd.Parameters.AddWithValue("@name", txtPatientsName.Text);
                    cmd.Parameters.AddWithValue("@age", txtPAge.Text);
                    cmd.Parameters.AddWithValue("@gender", comboBox1.SelectedItem?.ToString());
                    cmd.Parameters.AddWithValue("@address", txtPAddress.Text);
                   

                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Updated Successfully");
           LoadPatientData();
            ClearPatientForm();


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtPatientsId.Text))
            {
                MessageBox.Show("Please enter Patient ID to delete.");
                return;
            }

            string query = "delete from patients where patientid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtPatientsId.Text);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Deleted Successfully");
            LoadPatientData();
            ClearPatientForm();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtPatientsId.Text = row.Cells["patientid"].Value.ToString();
                txtPatientsName.Text = row.Cells["patientname"].Value.ToString();
                txtPAge.Text = row.Cells["age"].Value.ToString();
                comboBox1.SelectedItem = row.Cells["gender"].Value.ToString();
                txtPAddress.Text = row.Cells["address"].Value.ToString();
                
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
           ClearPatientForm();
        }

        private void ClearPatientForm()
        {
            txtPatientsId.Clear();
            txtPatientsName.Clear();
            txtPAge.Clear();
            comboBox1.SelectedIndex = -1;
            txtPAddress.Clear();
           
        }

    }
}

    

