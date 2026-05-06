using PracticaTesis.DTO_s;
using PracticaTesis.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PracticaTesis.Repositories
{
    public class ProductRepository
    {

        private readonly string _connStr;
        SqlConnection conn;
        SqlCommand cmd;

        public ProductRepository(string command)
        {
             _connStr = ConfigurationManager.ConnectionStrings["DbContext"].ConnectionString;
            conn = new SqlConnection(_connStr);
            cmd = new SqlCommand(command, conn);
            cmd.CommandType = CommandType.StoredProcedure;
        }

        public ProductRepository(string command, IEnumerable<SqlParameter> parameters)
        {
            _connStr = ConfigurationManager.ConnectionStrings["DbContext"].ConnectionString;
            conn = new SqlConnection(_connStr);
            cmd = new SqlCommand(command, conn);
            foreach(SqlParameter parameter in parameters)
            {
                cmd.Parameters.Add(parameter);
            }
            cmd.CommandType = CommandType.StoredProcedure;
        }

        public IEnumerable<Products> GetProducts()
        {
            var products = new List<Products>();
            SqlDataReader reader = null;

            try
            {
                conn.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    products.Add(new Products
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        Price = (decimal)reader["Price"],
                        Estatus = (bool)reader["Estatus"]
                    });
                }
            }
            finally
            {
                if (reader != null) reader.Close();
                cmd.Dispose();
                conn.Close();
                conn.Dispose();
            }

            return products;
        }

        public Products GetProductById()
        {
            var producto = new Products();
            SqlDataReader reader = null;

            try
            {
                conn.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    producto.Id = (int)reader["Id"];
                    producto.Name = reader["Name"].ToString();
                    producto.Price = (decimal)reader["Price"];
                    producto.Estatus = (bool)reader["Estatus"];
                }
            }
            finally
            {
                if (reader != null) reader.Close();
                cmd.Dispose();
                conn.Close();
                conn.Dispose();
            }

            return producto;
        }

        public int AddProduct()
        {
            int id = -1;
            try
            {
                conn.Open();
                id = (int)cmd.ExecuteScalar();
            }
            catch
            {
                throw;
            }
            finally
            {
                cmd.Dispose();
                conn.Close();
                conn.Dispose();
            }
            return id;
            
        }

        public List<Products> GetActiveProducts()
        {
            var productos = new List<Products>();
            SqlDataReader reader = null;
            try
            {
                conn.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    productos.Add(new Products
                    {
                        Id = (int)reader["id"],
                        Name = reader["Name"].ToString(),
                        Price = (decimal)reader["Price"],
                        Estatus = (bool)reader["Estatus"]
                    });
                    
                }
            }
            finally
            {
                cmd.Dispose();
                conn.Close();
                conn.Dispose();
            }

            return productos;
        }
    }
}