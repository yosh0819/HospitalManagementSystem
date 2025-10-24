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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            DisplayCounts();
        }

        private void DisplayCounts()
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\source\repos\Hospital Management System\Hospital Management System\HMSDatabase.mdf;Integrated Security=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Patients count
                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM patients", con);
                int patientsCount = (int)cmd1.ExecuteScalar();
                lblcount1.Text = patientsCount.ToString();

                // Doctors count
                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM doctors", con);
                int doctorsCount = (int)cmd2.ExecuteScalar();
                lblcount2.Text = doctorsCount.ToString();

                // Nurses count
                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM nurses", con);
                int nursesCount = (int)cmd3.ExecuteScalar();
                lblcount3.Text = nursesCount.ToString();

                // Appointments count
                SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM appointments", con);
                int appointmentsCount = (int)cmd4.ExecuteScalar();
                lblcount4.Text = appointmentsCount.ToString();

                con.Close();
            }
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lblcount1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

