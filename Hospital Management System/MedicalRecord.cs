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
    public partial class MedicalRecord : Form
    {
        public MedicalRecord()
        {
            InitializeComponent();
            LoadRecordsData();
        }

        // General Info Tab Load
        private void LoadRecordsData()
        {
            string query = "SELECT * FROM records";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dgvGeneralInfo.DataSource = dataTable;
            }
        }

       

        private void btnAddGeneral_Click(object sender, EventArgs e)
        {
            if (txtRecordsId.Text == "" || txtPatientsName.Text == "")
            {
                MessageBox.Show("Please fill record id and patient name.");
                return;
            }

            string query = "INSERT INTO records (recordsid, patientsname, doctorsname, visitdate, diagnosis) VALUES (@id, @pname, @dname, @vdate, @diagnosis)";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", txtRecordsId.Text);
                cmd.Parameters.AddWithValue("@pname", txtPatientsName.Text);
                cmd.Parameters.AddWithValue("@dname", txtDoctorsName.Text);
                cmd.Parameters.AddWithValue("@vdate", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@diagnosis", txtDiagnosis.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Record Added Successfully!");
                LoadRecordsData();
                ClearGeneralForm();
            }
        }

        private void btnUpdateGeneral_Click(object sender, EventArgs e)
        {
            string query = "UPDATE records SET patientsname=@pname, doctorsname=@dname, visitdate=@vdate, diagnosis=@diagnosis WHERE recordsid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", txtRecordsId.Text);
                cmd.Parameters.AddWithValue("@pname", txtPatientsName.Text);
                cmd.Parameters.AddWithValue("@dname", txtDoctorsName.Text);
                cmd.Parameters.AddWithValue("@vdate", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@diagnosis", txtDiagnosis.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Record Updated Successfully!");
                LoadRecordsData();
                ClearGeneralForm();
            }
        }

        private void btnDeleteGeneral_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM records WHERE recordsid=@id";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", txtRecordsId.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Record Deleted Successfully!");
                LoadRecordsData();
                ClearGeneralForm();
            }
        }

        private void dgvGeneralInfo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvGeneralInfo.Rows[e.RowIndex];
                txtRecordsId.Text = row.Cells["recordsid"].Value.ToString();
                txtPatientsName.Text = row.Cells["patientsname"].Value.ToString();
                txtDoctorsName.Text = row.Cells["doctorsname"].Value.ToString();
                dateTimePicker1.Text = row.Cells["visitdate"].Value.ToString();
                txtDiagnosis.Text = row.Cells["diagnosis"].Value.ToString();
            }
        }

        private void btnClearGeneral_Click(object sender, EventArgs e)
        {
            ClearGeneralForm();
        }

        private void ClearGeneralForm()
        {
            txtRecordsId.Clear();
            txtPatientsName.Clear();
            txtDoctorsName.Clear();
            
            txtDiagnosis.Clear();
        }

        // Medical Details Tab Load
        private void LoadDetailsData()
        {
            string query = "SELECT * FROM medicaldetails";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dgvDetails.DataSource = dataTable;
            }
        }

        private void btnAddDetails_Click(object sender, EventArgs e)
        {
            if (txtDetailsId.Text == "" || txtRecordID.Text == "" || txtSymptoms.Text == "")
            {
                MessageBox.Show("Please fill details id, record id and symptoms.");
                return;
            }

            string query = "INSERT INTO medicalDetails (detailsid, recordsid, symptoms, medicalhistory, treatments) VALUES (@did, @rid, @symptoms, @medicalhistory, @treatments)";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@did", txtDetailsId.Text);
                cmd.Parameters.AddWithValue("@rid", txtRecordID.Text);
                cmd.Parameters.AddWithValue("@symptoms", txtSymptoms.Text);
                cmd.Parameters.AddWithValue("@medicalhistory", txtPastMH.Text);
                cmd.Parameters.AddWithValue("@treatments", txtTreatments.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Details Added Successfully!");
                LoadDetailsData();
                ClearDetailsForm();
            }
        }

        private void btnUpdateDetails_Click(object sender, EventArgs e)
        {
            string query = "UPDATE medicaldetails SET recordsid=@rid, symptoms=@symptoms, medicalhistory=@medicalhistory, treatments=@treatments WHERE detailsid=@did";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@did", txtDetailsId.Text);
                cmd.Parameters.AddWithValue("@rid", txtRecordID.Text);
                cmd.Parameters.AddWithValue("@symptoms", txtSymptoms.Text);
                cmd.Parameters.AddWithValue("@medicalhistory", txtPastMH.Text);
                cmd.Parameters.AddWithValue("@treatments", txtTreatments.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Record Updated Successfully!");
                LoadDetailsData();
                ClearGeneralForm();
            }
        }

        private void btnDeleteDetailsl_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM medialdetails WHERE detailsid=@did";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@did", txtDetailsId.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Record Deleted Successfully!");
                LoadDetailsData();
                ClearGeneralForm();
            }
        }

        private void dgvDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDetails.Rows[e.RowIndex];
                txtDetailsId.Text = row.Cells["detailsid"].Value.ToString();
                txtRecordID.Text = row.Cells["recordsid"].Value.ToString();
                txtSymptoms.Text = row.Cells["symptoms"].Value.ToString();
                txtPastMH.Text = row.Cells["medicalhistory"].Value.ToString();
                txtTreatments.Text = row.Cells["treatments"].Value.ToString();
            }
        }

        private void btnClearDetails_Click(object sender, EventArgs e)
        {
            ClearDetailsForm();
        }

        private void ClearDetailsForm()
        {
            txtDetailsId.Clear();
            txtRecordID.Clear();
            txtSymptoms.Clear();
            txtPastMH.Clear();
            txtTreatments.Clear();
        }

        // Prescription Tab Load
        private void LoadPrescriptionData()
        {
            string query = "SELECT * FROM prescription";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dgvPrescription.DataSource = dataTable;
            }
        }

        private void btnAddPrescription_Click(object sender, EventArgs e)
        {
            if (txtPreId.Text == "" || txtMRecordID.Text == "" || txtMedicines.Text == "")
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            string query = "INSERT INTO prescription (presid, recordsid, medicines) VALUES (@pid, @rid, @medicines)";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@pid", txtPreId.Text);
                cmd.Parameters.AddWithValue("@rid", txtMRecordID.Text);
                cmd.Parameters.AddWithValue("@medicines", txtMedicines.Text);
                

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Prescription Added Successfully!");
                LoadPrescriptionData();
                ClearPrescriptionForm();
            }
        }

        private void btnUpdatePrsecription_Click(object sender, EventArgs e)
        {
            string query = "UPDATE prescription SET recordsid=@rid, medicines=@medicines WHERE presid=@pid";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@pid", txtPreId.Text);
                cmd.Parameters.AddWithValue("@rid", txtMRecordID.Text);
                cmd.Parameters.AddWithValue("@medicines", txtMedicines.Text);
                

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Record Updated Successfully!");
                LoadPrescriptionData();
                ClearPrescriptionForm();
            }
        }

        private void btnDeletePrescription_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM prescription WHERE presid=@pid";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@pid", txtPreId.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Record Deleted Successfully!");
                LoadPrescriptionData();
                ClearPrescriptionForm();
            }
        }

        private void dgvPrescription_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDetails.Rows[e.RowIndex];
                txtPreId.Text = row.Cells["presid"].Value.ToString();
                txtMRecordID.Text = row.Cells["recordsid"].Value.ToString();
                txtMedicines.Text = row.Cells["medicines"].Value.ToString();
              
            }
        }

        private void btnClearPrescription_Click(object sender, EventArgs e)
        {
            ClearPrescriptionForm();
        }

        private void ClearPrescriptionForm()
        {
            txtPreId.Clear();
            txtMRecordID.Clear();
            txtMedicines.Clear();
        }

        // Test Result Tab Load
        private void LoadTestData()
        {
            string query = "SELECT * FROM test";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dgvTest.DataSource = dataTable;
            }
        }

        private void btnAddTest_Click(object sender, EventArgs e)
        {
            if (txtTestID.Text == "" || txtMeRecordID.Text == "" || txtTestName.Text == "")
            {
                MessageBox.Show("Please fill test id, record id and test name.");
                return;
            }

            string query = "INSERT INTO test (testid, recordsid, testname, testresult, testdate) VALUES (@tid, @rid, @tname, @tresult, @tdate)";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tid", txtTestID.Text);
                cmd.Parameters.AddWithValue("@rid", txtMeRecordID.Text);
                cmd.Parameters.AddWithValue("@tname", txtTestName.Text);
                cmd.Parameters.AddWithValue("@tresult", txtTestResult.Text);
                cmd.Parameters.AddWithValue("@tdate", dateTimePicker2.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Test Details Added Successfully!");
                LoadTestData();
                ClearTestForm();
            }
        }

        private void btnUpdateTest_Click(object sender, EventArgs e)
        {
            string query = "UPDATE test SET recordsid=@rid, testname=@tname, testresult=@tresult, testdate=@tdate WHERE testid=@tid";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tid", txtTestID.Text);
                cmd.Parameters.AddWithValue("@rid", txtMeRecordID.Text);
                cmd.Parameters.AddWithValue("@tname", txtTestName.Text);
                cmd.Parameters.AddWithValue("@tresult", txtTestResult.Text);
                cmd.Parameters.AddWithValue("@tdate", dateTimePicker2.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Record Updated Successfully!");
                LoadTestData();
                ClearTestForm();
            }
        }

        private void btnDeleteTest_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM test WHERE testid=@tid";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tid", txtTestID.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Record Deleted Successfully!");
                LoadTestData();
                ClearTestForm();
            }
        }

        private void dgvTest_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTest.Rows[e.RowIndex];
                txtTestID.Text = row.Cells["testid"].Value.ToString();
                txtMeRecordID.Text = row.Cells["recordsid"].Value.ToString();
                txtTestName.Text = row.Cells["testname"].Value.ToString();
                txtTestResult.Text = row.Cells["testresult"].Value.ToString();
                dateTimePicker2.Text = row.Cells["testdate"].Value.ToString();
            }
        }

        private void btnClearTest_Click(object sender, EventArgs e)
        {
            ClearTestForm();
        }

        private void ClearTestForm()
        {
            txtTestID.Clear();
            txtMeRecordID.Clear();
            txtTestName.Clear();
            txtTestResult.Clear();
            
        }


        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            if (tabControl1.SelectedTab == tabPage1)
            {
                LoadRecordsData();
            }

            
            else if (tabControl1.SelectedTab == tabPage2)
            {
                LoadDetailsData();
            }

            else if (tabControl1.SelectedTab == tabPage3)
            {
                LoadPrescriptionData();
            }

            else if (tabControl1.SelectedTab == tabPage4)
            {
                LoadTestData();
            }

        }
    }
}




