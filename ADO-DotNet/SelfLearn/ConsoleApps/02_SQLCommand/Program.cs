using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace _02_SQLCommand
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
            SqlConnection con = null;



            // try
            // {
            //     using (con = new SqlConnection(cs))
            //     {

            //         // Execute Reader 
            //         string query = "select * from departments;";
            //         SqlCommand cmd = new SqlCommand(query, con);

            //         // stored procedure
            //         /*
            //         string query = "spGetEmployees1";
            //         SqlCommand cmd = new SqlCommand(query, con);
            //         cmd.CommandType = CommandType.StoredProcedure;
            //         */

            //         //another method
            //         // SqlCommand cmd = new SqlCommand();
            //         // cmd.CommandText = query;
            //         // cmd.Connection = con;

            //         con.Open();
            //         SqlDataReader dr = cmd.ExecuteReader();  

            //         //looping on the data
            //         while(dr.Read())
            //         {
            //             Console.WriteLine($"Id : {dr["Id"]} , Name : {dr["Name"]}");
            //         }



            //     }
            // }


            // execute non query

            try
            {

                using (con = new SqlConnection(cs))
                {

                    Console.WriteLine($"Enter id ");
                    string id = Console.ReadLine(); 
                    // Console.WriteLine($"Enter Name");
                    // string name = Console.ReadLine();
                    // Console.WriteLine($"Employee Gender");
                    // string gender = Console.ReadLine();
                    // Console.WriteLine($"Enter Age");
                    // string age = Console.ReadLine();
                    // Console.WriteLine($"Enter salary");
                    // string salary = Console.ReadLine();
                    // Console.WriteLine($"Enter city");
                    // string city = Console.ReadLine();

                    string query = "insert into employee values(@id,@name,@gender,@age,@salary,@city) ";
                    string updateQuery = "update employee set name = @name, gender = @gender ,age =@age, city = @city where id =@id";
                    string deleteQuery = "delete from employee where id = @id";
                    string aggregateQuery = "  select max(salary) from employee "; 

                    SqlCommand cmd = new SqlCommand(aggregateQuery, con);
                    // cmd.Parameters.AddWithValue("@id", id);
                    // cmd.Parameters.AddWithValue("@name", name);
                    // cmd.Parameters.AddWithValue("@gender", gender);
                    // cmd.Parameters.AddWithValue("@age", age);a
                    // cmd.Parameters.AddWithValue("@salary", salary);
                    // cmd.Parameters.AddWithValue("@city", city);


                    con.Open();
                    // int a = cmd.ExecuteNonQuery();
                    int a = (int)cmd.ExecuteScalar();
                    Console.WriteLine($"Value is {a}");
                    
                    if (a > 0)
                    {
                        Console.WriteLine($"Data has been inserted successfully");
                    }
                    else
                    {
                        Console.WriteLine($"Failed Data Insertion");
                        
                    }


                }
            }


            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message} Exception Handeled");

            }
            finally
            {
                con.Close();
            }




        }
    }
}
