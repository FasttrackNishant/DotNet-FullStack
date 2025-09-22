using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace crud_mvc.Models
{
    public class EmployeeDBContext
    {
        string cs = "Data Source=YISC1100941LT\\SQLEXPRESS;Initial Catalog=crud_project;Integrated Security=true;trustservercertificate=true";

        public List<Employee> GetEmployees()
        {
            List<Employee> EmployeesList = new List<Employee>();

            //sql connection

            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("spGetEmployees", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Employee emp = new Employee();
                emp.id = Convert.ToInt32(dr.GetValue(0).ToString());
                emp.name = dr.GetValue(1).ToString();
                emp.salary = Convert.ToDecimal(dr.GetValue(2).ToString());
                emp.gender = dr.GetValue(3).ToString();
                emp.age = Convert.ToInt32(dr.GetValue(4).ToString());
                emp.city = dr.GetValue(5).ToString();
                EmployeesList.Add(emp);
            }


            con.Close();



            return EmployeesList;
        }

        public  bool AddEmployee(Employee emp)
        {
            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("spAddEmployee1",con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@name",emp.name);
            cmd.Parameters.AddWithValue("@gender",emp.gender);
            cmd.Parameters.AddWithValue("@age", emp.age);
            cmd.Parameters.AddWithValue("@salary",emp.salary);
            cmd.Parameters.AddWithValue("@city", emp.city); 
            con.Open();

            int result = cmd.ExecuteNonQuery();

            con.Close();
            if (result > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public  bool UpdateEmployee(Employee emp)
        {
            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("spUpdateEmployee",con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", emp.id);
            cmd.Parameters.AddWithValue("@name",emp.name);
            cmd.Parameters.AddWithValue("@gender",emp.gender);
            cmd.Parameters.AddWithValue("@age", emp.age);
            cmd.Parameters.AddWithValue("@salary",emp.salary);
            cmd.Parameters.AddWithValue("@city", emp.city); 
            con.Open();

            int result = cmd.ExecuteNonQuery();

            con.Close();
            if (result > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public  bool DeleteEmployee(int id)
        {
            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("spDeleteEmployee",con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", emp.id);
         
            con.Open();

            int result = cmd.ExecuteNonQuery();

            con.Close();
            if (result > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }



    }
}