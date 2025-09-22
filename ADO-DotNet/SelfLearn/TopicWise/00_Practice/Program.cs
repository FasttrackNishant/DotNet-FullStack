using System;
using System.Data;
using System.Data.SqlClient;

namespace _00_Practice
{
    class Program
    {
        public static SqlConnection con;
        public static SqlCommand cmd;
        public static SqlDataReader dr;

        static void Main(string[] args)
        {
            Program.Connection();
        }

        static void Connection()
        {

            string cs = "Data Source=YISC1100941LT\\SQLEXPRESS;Initial Catalog=ado_db;Integrated Security=true;trustservercertificate=true";

            try{
                con = new SqlConnection(cs);
                string query = "update employee set name= @name where id =@id";

                int id = 6;
                string name = "Rahul";

                cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id",id);
                cmd.Parameters.AddWithValue("@name", name);
                
                con.Open();

                int result = cmd.ExecuteNonQuery();

                if(result>0)
                {
                    Console.WriteLine($"{result}");

                    Console.WriteLine($"Data Updated SuccessFully");

                }


            }

            catch (Exception ex)
            {
                Console.WriteLine($"Exception Aaya {ex.Message}");
            }
            finally
            {
                con.Close();
            }
        }
    }
}
 