using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace _03_SQL_DataReader
{
    class Program
    {
        static void Main(string[] args)
        {
            Program.connection();
        }

        static void connection()
        {
            string cs = "Data Source=YISC1100941LT\\SQLEXPRESS;Initial Catalog=yashdev;Integrated Security=true;";
            SqlConnection con = new SqlConnection(cs); 
            string query = "select * from employees; select * from departments";
            string secondquery = "select * from departments";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();

            // this requires an open connection 
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                // Console.WriteLine($"Field count : {dr.FieldCount}");
                // Console.WriteLine($"Has Rows : {dr.HasRows}");
                // Console.WriteLine($"Is  Closed : {dr.IsClosed}");
                //indexer item[string]
                // Console.WriteLine($"Column name : {dr.GetName(0)}");
                

                while(dr.Read())
                {
                     Console.WriteLine($"Id : {dr["employeeid"]} Name : {dr["employeename"]}");     
                }

                Console.WriteLine($"-----------------");
                if(dr.NextResult())
                {

                while(dr.Read())
                {
                    Console.WriteLine("{0} {1} ", dr[0], dr[1]);
                }
                }

            }
            con.Close();
        }
    }
}
