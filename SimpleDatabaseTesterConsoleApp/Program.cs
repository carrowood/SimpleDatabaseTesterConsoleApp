using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;

namespace SimpleDatabaseTesterConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {

            string str = ConfigurationManager.ConnectionStrings["ConnectionString1"].ConnectionString;
            SqlConnection myConnection = new SqlConnection(str);

            Console.WriteLine("Attempting to connect to " + myConnection.DataSource);
            try
            {
                myConnection.Open();
                SqlCommand myCommand = new SqlCommand("SELECT 'CONNECTED TO ' +  @@SERVERNAME + ' Details: ' + @@VERSION", myConnection);
                myCommand.CommandTimeout = 5;
                myCommand.CommandType = System.Data.CommandType.Text;
                object result = myCommand.ExecuteScalar();
                Console.WriteLine("\n\nResult: " + result.ToString());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            finally
            {
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
    }
}
