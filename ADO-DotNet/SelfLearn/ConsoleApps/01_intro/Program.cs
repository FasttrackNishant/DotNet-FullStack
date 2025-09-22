using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace _01_intro
{
    class Program
    {
        static void Main(string[] args)
        {
            Program.Connection();
        }

        static void Connection()
        {
            string cs = "Data Source=YISC1100941LT\\SQLEXPRESS;Initial Catalog=yashdev;Integrated Security=true;";

            string cs1 = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
            Console.WriteLine($"Config cs {cs1}");
            Console.WriteLine($"Normal string : {cs}");


            //try catch with using

            SqlConnection con = null;

            try
            {
                using (con = new SqlConnection(cs1))
                {
                    con.Open();
                    if (con.State == ConnectionState.Open)
                    {
                        Console.WriteLine($"Connection has been success ");
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"{ex.Message} Exception Handeled");

            }
            finally
            {
                con.Close();
            }


            //with using block
            /*
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                if (con.State == ConnectionState.Open)
                {
                    Console.WriteLine($"Connection has been success ");
                }
            }
            */



            // SqlConnection con = new SqlConnection(cs);
            // try
            // {
            //     con.Open();
            //     if (con.State == ConnectionState.Open)
            //     {
            //         Console.WriteLine($"Connection has been success ");
            //     }
            // }
            // catch (SqlException ex)
            // {
            //     Console.WriteLine($"{ex} Exception Handeled");

            // }
            // finally
            // {
            //     con.Close();
            // }





        }
    }
}
