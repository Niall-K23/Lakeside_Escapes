using System;
using System.IO;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LakesideEscapes_A2
{
    class dbConnections
    {
        public static SqlConnection dbConnect()
        {
            try
            {
                SqlConnection connection = new SqlConnection(Properties.Settings.Default.DBConnectionString);
                    return connection;
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error Connecting to the datbase: {ex.Message}");
                return null;
            }
        }
    }
}
