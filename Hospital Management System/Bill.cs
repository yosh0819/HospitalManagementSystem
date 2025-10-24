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
    public partial class Bill : Form
    {
        public Bill()
        {
            InitializeComponent();
        }


        private void LoadBillData()
        {
            string query = "SELECT * FROM bills";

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

        private void Bill_Load(object sender, EventArgs e)
        {
            LoadBillData();
        }

        private void btnAdd_Click(object sender, EventArgs e)

        {
            if (txtBillId.Text == "" || txtPatientName.Text == "")
            {
                MessageBox.Show("Please Enter Bill ID and Patient Name");
                return;
            }

            string query = "INSERT INTO bills (billid, patientname, amount, status) VALUES (@id, @pname, @amount, @status)";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtBillId.Text);
                    cmd.Parameters.AddWithValue("@pname", txtPatientName.Text);
                    cmd.Parameters.AddWithValue("@amount", txtBAmount.Text);
                    cmd.Parameters.AddWithValue("@status", txtBStatus.Text);


                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (txtBStatus.Text.ToLower() == "paid")
                    {

                        InvoicePopUp obj = new InvoicePopUp(txtBillId.Text, txtPatientName.Text, txtBAmount.Text);
                        obj.Show();

                    }

                    if (rowsAffected > 0)
                        MessageBox.Show("Bill added successfully!");

                    else
                        MessageBox.Show("Failed to add bill.");

                    LoadBillData();
                    ClearBillForm();

                  


                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            string query = "update bills set patientname=@pname,amount=@amount,status=@status where billid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtBillId.Text);
                    cmd.Parameters.AddWithValue("@pname", txtPatientName.Text);
                    cmd.Parameters.AddWithValue("@amount", txtBAmount.Text);
                    cmd.Parameters.AddWithValue("@status", txtBStatus.Text);


                    cmd.ExecuteNonQuery();

                    if (txtBStatus.Text.ToLower() == "paid")
                    {
                      
                        InvoicePopUp obj = new InvoicePopUp(txtBillId.Text, txtPatientName.Text, txtBAmount.Text);
                        obj.Show();

                    }

                }
            }
            MessageBox.Show("Record Updated Successfully");
            LoadBillData();
            ClearBillForm();


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string query = "delete from bills where billid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtBillId.Text);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Deleted Successfully");
            LoadBillData();
            ClearBillForm();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtBillId.Text = row.Cells["billid"].Value.ToString();
                txtPatientName.Text = row.Cells["patientname"].Value.ToString();
                txtBAmount.Text = row.Cells["amount"].Value.ToString();
                txtBStatus.Text = row.Cells["status"].Value.ToString();

                
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
           ClearBillForm();

        }

        private void ClearBillForm()
        {
            txtBillId.Clear();
            txtPatientName.Clear();
            txtBAmount.Clear();
            txtBStatus.Clear();
        }
    }
}

    


    
    
    

    
