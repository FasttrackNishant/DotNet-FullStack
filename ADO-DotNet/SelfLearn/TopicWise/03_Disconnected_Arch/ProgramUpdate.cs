using System;
using System.Data;
using System.Data.SqlClient;

namespace _03_Disconnected_Arch
{
    public class ProgramUpdate
    {


        public static SqlConnection con;
        public static SqlCommand cmd;
        public static SqlDataAdapter da;
        public static DataSet ds;
        public static DataTable dt1;
        public static DataTable dt2;
        public static SqlCommandBuilder cb;
        public static void Main(string[] args)
        {

            try
            {
                string connectionString = "Data Source=YISC1100941LT\\SQLEXPRESS;Initial Catalog=ado_db;Integrated Security=true;trustservercertificate=true";

                con = new SqlConnection(connectionString);

                da = new SqlDataAdapter("Select * from employee;", con);
                ds = new DataSet();
                da.Fill(ds);
                dt1 = ds.Tables[0];

                Console.WriteLine($"{dt1}");
                
                // cb = new SqlCommandBuilder();
                // cb.DataAdapter = da;

                // //insert code
                // int id;
                // string name;
                // int age;
                // System.Console.WriteLine("Add new student : \n enter id ");
                // id = int.Parse(System.Console.ReadLine());
                // System.Console.WriteLine("Add new student : \n enter name ");
                // name = System.Console.ReadLine();
                // System.Console.WriteLine("Add new student : \n enter age ");
                // age = int.Parse(System.Console.ReadLine());

                // DataRow row = dt1.NewRow();
                // row["id"] = id;
                // row["name"] = name;
                // row["age"] = age;
                // dt1.Rows.Add(row);
                // da.Update(dt1);


                // for update
                // foreach(DataRow row in ds.Tables[0].Rows)
                // {
                //     row["id"]= 12;
                    
                // }


            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}

