using System;
using System.Data;
using System.Data.SqlClient;

namespace _04_SQL_DataAdapter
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

            //normal way
            // SqlDataAdapter sda = new SqlDataAdapter("select * from employees", con);

            //for sp
            // SqlDataAdapter sda = new SqlDataAdapter("sp_get_employees", con);
            // sda.SelectCommand.CommandType = CommandType.StoredProcedure;

            //if want to keep constructor empty

            // SqlDataAdapter sda = new SqlDataAdapter();
            // sda.SelectCommand = new SqlCommand("sp_get_employees", con);
            // sda.SelectCommand.CommandType = CommandType.StoredProcedure;

            //call sp with input parameters
            SqlDataAdapter sda = new SqlDataAdapter();
            sda.SelectCommand = new SqlCommand("spGetEmployees",con);
            sda.SelectCommand.CommandType = CommandType.StoredProcedure;
            sda.SelectCommand.Parameters.AddWithValue("@id", 3); 


            DataSet ds = new DataSet();
            sda.Fill(ds);

            // all are handled by the fill 

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                Console.WriteLine("{0} {1} {2}", row[0], row[1], row[2]);

            }

            Console.WriteLine($"--------------");
            Console.WriteLine($"Using Data Table ");

            DataTable dt = new DataTable();
            sda.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine("{0} {1} {2}", row[0], row[1], row[2]);
            }



        }
    }
}
