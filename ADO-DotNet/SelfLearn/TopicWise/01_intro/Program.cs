using System;
using System.Data;
using System.Data.SqlClient;

namespace _01_intro
{
    class Program
    {


        public static SqlConnection con;
        public static SqlCommand cmd;
        public static SqlDataReader dr;


        static void Main(string[] args)
        {
            string cs = "Data Source=YISC1100941LT\\SQLEXPRESS;Initial Catalog=ado_db;Integrated Security=true;trustservercertificate=true";

            //insert the record
            // try{

                


            // }

            //update the record
            try
            {

                using (con = new SqlConnection(cs))
                {
                    Console.WriteLine($"Enter the ID");
                    string id = Console.ReadLine();

                    Console.WriteLine($"Enter the name");
                    string name = Console.ReadLine();

              
                    string query = "update employee set name=@name where id = @id";

                    cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", name);


                    con.Open();

                    int a = cmd.ExecuteNonQuery();

                    if (a > 0)
                    {
                        Console.WriteLine($"Data Updated successfully");

                    }
                }
            }



            // to select the values
            // try
            // {
            //     using (con = new SqlConnection(cs))
            //     {

            //         string query = "select id , name , department from employee";

            //         cmd = new SqlCommand(query, con);
            //         con.Open();
            //         dr = cmd.ExecuteReader();


            //         while(dr.Read())
            //         {
            //             Console.WriteLine($"{dr[0]} - {dr[1]} - {dr[2]}");

            //         }


            //         if (con.State == ConnectionState.Open)
            //         {
            //             Console.WriteLine($"successfully Done");

            //         }

            //     }

            // }





            // try
            // {

            //     string query = "select * from employee;";
            //     con = new SqlConnection(cs);
            //     cmd = new SqlCommand(query,con);
            //     Console.WriteLine($"Connected successfully");

            //     con.Open();
            //     dr = cmd.ExecuteReader();

            //     while (dr.Read())
            //     {
            //         Console.WriteLine($"{dr[0]} - {dr[1]}");

            //     }

            // }
            catch (SqlException ex)
            {

                Console.WriteLine($"{ex.Message}");

            }
            finally
            {
                con.Close();
            }

        }

    }
}

