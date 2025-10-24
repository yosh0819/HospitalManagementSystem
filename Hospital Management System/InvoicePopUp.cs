using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Hospital_Management_System
{
    public partial class InvoicePopUp : Form
    {
        public InvoicePopUp()
        {
            InitializeComponent();
        }

        private string billId, patientName, amount;

        public InvoicePopUp(string billId, string patientName, string amount)
        {
            InitializeComponent();

            this.billId = billId;
            this.patientName = patientName;
            this.amount = amount;


            lblBillId.Text = billId;
            lblPatientName.Text = patientName;
            lblAmount.Text = amount;

        }

    }
}
