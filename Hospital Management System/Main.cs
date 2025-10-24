using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_Management_System
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            Patient obj = new Patient();
            obj.Show();
            

        }
        private void btnDoctor_Click(object sender, EventArgs e)
        {
            Doctor obj = new Doctor();
            obj.Show();
           

        }
        private void btnNurse_Click(object sender, EventArgs e)
        {
            Nurse obj = new Nurse();
            obj.Show();
            

        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            Appointment obj = new Appointment();
            obj.Show();


        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            Bill obj = new Bill();
            obj.Show();


        }

        private void btnMedicalRecord_Click(object sender, EventArgs e)
        {
            MedicalRecord obj = new MedicalRecord();
            obj.Show();


        }

        private void btnInvent_Click(object sender, EventArgs e)
        {
            Inventory obj = new Inventory();
            obj.Show();


        }


        private void btnDash_Click(object sender, EventArgs e)
        {
            Dashboard obj = new Dashboard();
            obj.Show();


        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Admin_Login obj = new Admin_Login();
            obj.Show();
            this.Hide();

        }



    }
}
