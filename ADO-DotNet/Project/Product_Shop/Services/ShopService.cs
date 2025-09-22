using System;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Product_Shop.Models;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Product_Shop.Services
{
    public class ShopService
    {
        public readonly SqlConnection con;

        public ShopService(string connectionString)
        {
            con = new SqlConnection(connectionString);
        }


        //methods to get data
        public List<Product> GetProducts()
        {
            // Console.WriteLine($"Get Prdouct called");

            List<Product> productList = new List<Product>();
            try
            {
                string procedure = "spGetProducts";
                SqlCommand cmd = new SqlCommand(procedure, con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                // Console.WriteLine($"Connect open");

                SqlDataReader dr = cmd.ExecuteReader();


                while (dr.Read())
                {
                    Product product = new Product();
                    // product.id = Convert.ToInt32(dr.GetValue(0).ToString());
                    product.name = dr.GetValue(0).ToString();
                    product.price = Convert.ToDecimal(dr.GetValue(1).ToString());
                    product.stock = Convert.ToInt32(dr.GetValue(2).ToString());
                    product.expirydate = Convert.ToDateTime(dr.GetValue(3).ToString());


                    productList.Add(product);
                }

                return productList;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception {ex}");
                throw;

            }
            finally
            {
                con.Close();
            }
        }

        //insert data

        public bool addNewProduct(Product product)
        {
            try
            {
                string procedure = "spAddProducts";
                SqlCommand cmd = new SqlCommand(procedure, con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@name", product.name);
                cmd.Parameters.AddWithValue("@price", product.price);
                cmd.Parameters.AddWithValue("@stock", product.stock);
                cmd.Parameters.AddWithValue("@expirydate", product.expirydate);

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
            catch (Exception ex)
            {
                Console.WriteLine($" {ex.Message}");
                throw;
            }
            finally
            {
                con.Close();
            }
        }

        //delete data

        public bool DeleteProduct(int id)
        {
            try
            {

                string procedure = "spDeleteProductById";
                SqlCommand cmd = new SqlCommand(procedure, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message}");
                throw;


            }
            finally
            {
                con.Close();
            }
        }


        //get single product

        public Product GetProductById(int id)
        {
            try
            {
                string procedure = "spGetProductById";
                SqlCommand cmd = new SqlCommand(procedure, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                Product product = new Product();
                while (dr.Read())
                {
                    product.name = dr.GetValue(0).ToString();
                    product.price = Convert.ToDecimal(dr.GetValue(1).ToString());
                    product.stock = Convert.ToInt32(dr.GetValue(2).ToString());
                    product.expirydate = Convert.ToDateTime(dr.GetValue(3).ToString());

                }

                return product;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message}");
                throw;

            }
            finally
            {
                con.Close();
            }
        }


        public bool UpdateProduct(Product product)
        {
            try
            {
                string procedure = "spUpdateProduct";
                SqlCommand cmd = new SqlCommand(procedure, con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id", product.id);
                cmd.Parameters.AddWithValue("@name", product.name);
                cmd.Parameters.AddWithValue("@price", product.price);
                cmd.Parameters.AddWithValue("@stock", product.stock);
                cmd.Parameters.AddWithValue("@expirydate", product.expirydate);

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
            catch (Exception ex)
            {
                Console.WriteLine($" {ex.Message}");
                throw;
            }
            finally
            {
                con.Close();
            }
        }


        //get expired products

         public List<Product> GetExpiredProducts()
        {
            // Console.WriteLine($"Get Prdouct called");

            List<Product> expiredList = new List<Product>();
            try
            {
                string procedure = "spGetExpiredProducts";
                SqlCommand cmd = new SqlCommand(procedure, con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();


                while (dr.Read())
                {
                    Product product = new Product();
                    // product.id = Convert.ToInt32(dr.GetValue(0).ToString());
                    product.name = dr.GetValue(0).ToString();
                    product.price = Convert.ToDecimal(dr.GetValue(1).ToString());
                    product.stock = Convert.ToInt32(dr.GetValue(2).ToString());
                    product.expirydate = Convert.ToDateTime(dr.GetValue(3).ToString());


                    expiredList.Add(product);
                }

                return expiredList;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception {ex}");
                throw;

            }
            finally
            {
                con.Close();
            }
        }
    }
}