using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace db_perpustakaan_mya
{
    internal class koneksi
    {
        public static SqlConnection GetConnection()
        {
             SqlConnection conn = new SqlConnection(
             "Data Source=.\\SQLEXPRESS;" +
             "Initial Catalog=db_perpustakaan;" + // Nama Database
             "Integrated Security=True;" + // Mode Keamanan Windows
             "TrustServerCertificate=True;" // Validasi Sertifikat
              );

            return conn; 

        }
    }
}
