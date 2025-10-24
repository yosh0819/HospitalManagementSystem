using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;



namespace Hospital_Management_System
{
    public static class DatabaseHelper
    {
       
        public static string ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\source\repos\Hospital Management System\Hospital Management System\HMSDatabase.mdf;Integrated Security=True";

        // Method to get the connection
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
