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
    public partial class Nurse : Form
    {
        public Nurse()
        {
            InitializeComponent();
        }

        private void LoadNurseData()
        {
            string query = "SELECT * FROM nurses";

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

        private void Nurse_Load(object sender, EventArgs e)
        {
            LoadNurseData();
        }

        private void btnAdd_Click(object sender, EventArgs e)

        {
            if (txtNursesId.Text == "" || txtNursesName.Text == "")
            {
                MessageBox.Show("Please Enter Nurse ID and Name");
                return;
            }

            string query = "INSERT INTO nurses (nurseid, nursename, phone, department) VALUES (@id, @name, @phone, @department)";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtNursesId.Text);
                    cmd.Parameters.AddWithValue("@name", txtNursesName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtNPhone.Text);
                    cmd.Parameters.AddWithValue("@department", txtNDep.Text);
                    

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Nurse added successfully!");

                    else
                        MessageBox.Show("Failed to add nurse.");

                    LoadNurseData();
                    ClearNurseForm();

                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            string query = "update nurses set nursename=@name,phone=@phone,department=@department where nurseid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtNursesId.Text);
                    cmd.Parameters.AddWithValue("@name", txtNursesName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtNPhone.Text);
                    cmd.Parameters.AddWithValue("@department", txtNDep.Text);
                  

                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Updated Successfully");
            LoadNurseData();
            ClearNurseForm();


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string query = "delete from nurses where nurseid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtNursesId.Text);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Deleted Successfully");
            LoadNurseData();
            ClearNurseForm();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtNursesId.Text = row.Cells["nurseid"].Value.ToString();
                txtNursesName.Text = row.Cells["nursename"].Value.ToString();
                txtNPhone.Text = row.Cells["phone"].Value.ToString();
                txtNDep.Text = row.Cells["department"].Value.ToString();
                
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearNurseForm();
            
        }
         
        private void ClearNurseForm()
        {
            txtNursesId.Clear();
            txtNursesName.Clear();
            txtNPhone.Clear();
            txtNDep.Clear();
        }


    }
}

    


    
    
    
