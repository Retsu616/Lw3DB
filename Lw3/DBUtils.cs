using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lw3
{
    class DBUtils
    {
        public static MySqlConnection GetDBConnection()
        {
            string host = "localhost";
            int port = 3306;
            string database = "phone_payments";
            string username = "telecom_admin";   
            string password = "1phoNe123";   

            return DBMySQLUtils.GetDBConnection(host, port, database, username, password);
        }
    }
}
