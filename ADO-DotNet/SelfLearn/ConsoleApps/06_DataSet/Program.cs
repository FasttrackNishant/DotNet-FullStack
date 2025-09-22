using System;
using System.Data;
using System.Data.SqlClient;

namespace _06_DataSet
{
    class Program
    {
        static void Main(string[] args)
        {

            string cs = "Data Source=YISC1100941LT\\SQLEXPRESS;Initial Catalog=yashdev;Integrated Security=true;";
            SqlConnection con = new SqlConnection(cs);

            string query = "getBothData";

            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            sda.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            sda.Fill(ds);

            ds.Tables[0].TableName = "EmployeeTable";
            ds.Tables[1].TableName = "DeptTable";


            foreach (DataRow row in ds.Tables[0].Rows)
            {
                Console.WriteLine($"{row[0]}  {row[1]}");
            }

            Console.WriteLine($"------------------------");

            foreach (DataRow row in ds.Tables[1].Rows)
            {
                Console.WriteLine($"{row[0]}  {row[1]}");
            }

            string first = "select * from employees";
            string second = "select * from departments";
            SqlDataAdapter sda1 = new SqlDataAdapter(first,con);
            SqlDataAdapter sda2 = new SqlDataAdapter(second, con);

            DataTable newemp = new DataTable();
            DataTable newdept = new DataTable();
            sda1.Fill(newemp);
            sda2.Fill(newdept);

            DataSet ds1 = new DataSet();
            ds.Tables.Add(newemp);
            ds.Tables.Add(newdept);


        }
    }
}
