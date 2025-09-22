using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Security.Cryptography;


namespace _03_Disconnected_Arch
{
    class Program
    {
        public static SqlConnection con;
        public static SqlCommand cmd;
        public static SqlDataAdapter da;
        public static DataSet ds;
        public static DataTable dt1;
        public static DataTable dt2;
        public static SqlCommandBuilder cb;
        static void Main1(string[] args)
        {
            string connectionString = "Data Source=YISC1100941LT\\SQLEXPRESS;Initial Catalog=ado_db;Integrated Security=true;trustservercertificate=true";
            string query = "select * from employee";



            con = new SqlConnection(connectionString);
            da = new SqlDataAdapter(query, con);
            ds = new DataSet();
            da.Fill(ds);

            //table
            dt1 = ds.Tables[0];

            foreach (DataRow dr in dt1.Rows)
            {
                Console.WriteLine($"{dr[0]} {dr[1]}");

            }

            cb = new SqlCommandBuilder();
            cb.DataAdapter = da;

            string fname, lname;
            decimal salary;

            Console.WriteLine($"To Add New employee e");
            Console.WriteLine($"Enter Name");
            fname = Console.ReadLine();
            lname = Console.ReadLine();
            salary = Convert.ToDecimal(Console.ReadLine());

            DataRow row = dt1.NewRow();
            row["First_Name"] = fname;
            row["Last_Name"] = lname;
            row["salary"] = salary;
            dt1.Rows.Add(row);





        }
    }
}
