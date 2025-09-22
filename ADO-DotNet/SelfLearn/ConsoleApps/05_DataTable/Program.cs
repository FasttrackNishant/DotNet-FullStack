using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SqlServer.Server;

namespace _05_DataTable
{
    class Program
    {
        static void Main(string[] args)
        {
            // Program.TableMethods();
            Program.connection();


        }

        static void TableMethods()
        {
            try
            {
                DataTable employees = new DataTable("employees");

                //column id
                DataColumn id = new DataColumn("id");
                id.Caption = "Emp_Id";
                // id.DataType = typeof(int);
                id.DataType = System.Type.GetType("System.Int32");
                id.AllowDBNull = false;
                id.AutoIncrement = true;
                id.AutoIncrementStep = 1;
                id.AutoIncrementSeed = 10;
                employees.Columns.Add(id);

                DataColumn name = new DataColumn("name");
                name.Caption = "Emp_Name";
                name.DataType = typeof(string);
                name.AllowDBNull = false;
                name.MaxLength = 50; //max 50 chars
                name.DefaultValue = "Nahi Pata";
                name.Unique = true;
                employees.Columns.Add(name);


                DataColumn gender = new DataColumn("gender");
                gender.Caption = "Emp_Gender";
                gender.DataType = typeof(string);
                gender.AllowDBNull = false;
                gender.MaxLength = 20; //max 50 chars
                employees.Columns.Add(gender);


                //one more way 
                DataColumn newid = new DataColumn("newId")
                {
                    Caption = "Emp_Id",
                    DataType = System.Type.GetType("System.Int32"),
                    AllowDBNull = false,
                };
                employees.Columns.Add(newid);

                // insert rows

                DataRow row1 = employees.NewRow();
                // row1["id"] = 1;
                row1["name"] = "Jane";
                row1["gender"] = "Male";
                row1["newid"] = 101;

                employees.Rows.Add(row1);

                //another method
                employees.Rows.Add(null, "Raj", "Male", 102);
                employees.Rows.Add(null, null, "Male", 103);

                employees.PrimaryKey = new DataColumn[] { id };

                foreach (DataRow row in employees.Rows)
                {
                    Console.WriteLine("{0} - {1} - {2} - {3}", row["id"], row["name"], row["gender"], row["newid"]);

                }


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception : {ex.Message}");
            }

        }

        static void connection()
        {
            string cs = "Data Source=YISC1100941LT\\SQLEXPRESS;Initial Catalog=yashdev;Integrated Security=true;";
            SqlConnection con = new SqlConnection(cs);

            string query = "select * from employees";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable mainEmployees = new DataTable();
            sda.Fill(mainEmployees);


            Console.WriteLine($"Original Data Table");
            foreach (DataRow row in mainEmployees.Rows)
            {
                Console.WriteLine("{0} - {1} - {2}", row["employeeid"], row["employeename"], row["departmentid"]);

            }

            DataTable copyDataTable = mainEmployees.Copy();

            Console.WriteLine($"Copy Data Table");
            foreach (DataRow row in copyDataTable.Rows)
            {
                Console.WriteLine("{0} - {1} - {2}", row["employeeid"], row["employeename"], row["departmentid"]);

            }

            DataTable cloneTable = mainEmployees.Clone();
            Console.WriteLine($"Clone Table");
            if (cloneTable.Rows.Count > 0)
            {
                Console.WriteLine($"Rows are {cloneTable.Rows.Count}");
            }
            else
            {
                Console.WriteLine($"Rows not Found");
                // we can insert data here and fetch it
            }

        }
    }
}
