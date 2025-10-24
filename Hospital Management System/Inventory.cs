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
using System.IdentityModel.Protocols.WSTrust;

namespace Hospital_Management_System
{
    public partial class Inventory : Form
    {
        public Inventory()
        {
            InitializeComponent();
        }

        private void LoadInventoryData()
        {
            string query = "SELECT * FROM inventory ORDER BY CASE WHEN status = 'no' THEN 0 ELSE 1 END";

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
            if (dataGridView1.Columns[e.ColumnIndex].Name == "status" && e.Value != null)
            {
                string status = e.Value.ToString().ToLower();
                if (status == "available")
                {
                    e.CellStyle.ForeColor = Color.Green;
                    e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                }
                else if (status == "no")
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                }
            }

            if (dataGridView1.Columns[e.ColumnIndex].Name == "expirydate" && e.Value != null)
            {
                DateTime expiryDate;
                if (DateTime.TryParse(e.Value.ToString(), out expiryDate))
                {
                    DateTime today = DateTime.Today;
                    DateTime oneMonthFromNow = today.AddMonths(1);

                    if (expiryDate <= oneMonthFromNow && expiryDate >= today)
                    {
                        e.CellStyle.ForeColor = Color.Red;
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                    }
                }
            }
        }


        private void Inventory_Load(object sender, EventArgs e)
        {
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            LoadInventoryData();
        }

        private void btnAdd_Click(object sender, EventArgs e)

        {
            if (txtInventoryId.Text == "" || txtItemName.Text == "")
            {
                MessageBox.Show("Please Enter inventory ID and Item Name");
                return;
            }

            string query = "INSERT INTO inventory (inventoryid, itemname, category, quantity, unitprice, suppliername, expirydate, addeddate, status) VALUES (@id, @iname, @category, @quantity, @unitprice, @sname, @edate, @adate, @status)";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtInventoryId.Text);
                    cmd.Parameters.AddWithValue("@iname", txtItemName.Text);
                    cmd.Parameters.AddWithValue("@category", txtCategory.Text);
                    cmd.Parameters.AddWithValue("@quantity", txtQuantity.Text);
                    cmd.Parameters.AddWithValue("@unitprice", txtUnitPrice.Text);
                    cmd.Parameters.AddWithValue("@sname", txtSupplierName.Text);
                    cmd.Parameters.AddWithValue("@edate", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@adate", dateTimePicker2.Value);
                    cmd.Parameters.AddWithValue("@status", txtStatus.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Inventory Details added successfully!");

                    else
                        MessageBox.Show("Failed to add inventory details.");

                    LoadInventoryData();
                    ClearInventoryForm();

                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            string query = "update inventory set itemname=@iname,category=@category,quantity=@quantity, unitprice=@unitprice, suppliername=@sname, expirydate=@edate, addeddate=@adate, status=@status where inventoryid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {

                    cmd.Parameters.AddWithValue("@id", txtInventoryId.Text);
                    cmd.Parameters.AddWithValue("@iname", txtItemName.Text);
                    cmd.Parameters.AddWithValue("@category", txtCategory.Text);
                    cmd.Parameters.AddWithValue("@quantity", txtQuantity.Text);
                    cmd.Parameters.AddWithValue("@unitprice", txtUnitPrice.Text);
                    cmd.Parameters.AddWithValue("@sname", txtSupplierName.Text);
                    cmd.Parameters.AddWithValue("@edate", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@adate", dateTimePicker2.Value);
                    cmd.Parameters.AddWithValue("@status", txtStatus.Text);


                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Updated Successfully");
            LoadInventoryData();
            ClearInventoryForm();


        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            string query = "delete from inventory where inventoryid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtInventoryId.Text);
                    cmd.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Record Deleted Successfully");
            LoadInventoryData();
            ClearInventoryForm();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtInventoryId.Text = row.Cells["inventoryid"].Value.ToString();
                txtItemName.Text = row.Cells["itemname"].Value.ToString();
                txtCategory.Text = row.Cells["category"].Value.ToString();
                txtQuantity.Text = row.Cells["quantity"].Value.ToString();
                txtUnitPrice.Text = row.Cells["unitprice"].Value.ToString();
                txtSupplierName.Text = row.Cells["suppliername"].Value.ToString();
                dateTimePicker1.Text = row.Cells["expirydate"].Value.ToString();
                dateTimePicker2.Text = row.Cells["addeddate"].Value.ToString();
                txtStatus.Text = row.Cells["status"].Value.ToString();
               


            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInventoryForm();

        }

        private void ClearInventoryForm()
        {
            txtInventoryId.Clear();
            txtItemName.Clear();
            txtCategory.Clear();
            txtQuantity.Clear();
            txtUnitPrice.Clear();
            txtSupplierName.Clear();
            txtStatus.Clear();
        }
    }
}

    


    
    
    

    
 