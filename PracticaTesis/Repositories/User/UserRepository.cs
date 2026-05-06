using PracticaTesis.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PracticaTesis.Repositories.User
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connStr;

        public UserRepository()
        {
            _connStr = ConfigurationManager.ConnectionStrings["DbContext"].ConnectionString;
        }

        public IEnumerable<Users> GetUsers()
        {
            var users = new List<Users>();
            var conn = new SqlConnection(_connStr);
            var cmd = new SqlCommand("sp_getUsers", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataReader reader = null;

            try {
                conn.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    users.Add(new Users
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Password = reader["Password"].ToString()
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

            return users;
        }

        public Users GetUserById(int id)
        {
            var user = new Users();
            var conn = new SqlConnection(_connStr);
            var cmd = new SqlCommand("sp_getUserById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataReader reader = null;

            try
            {
                conn.Open();
                cmd.Parameters.AddWithValue("UserId", id);
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    user.Id = (int)reader["Id"];
                    user.Name = reader["Name"].ToString();
                    user.Email = reader["Email"].ToString();
                    user.Password = reader["Password"].ToString();
                }
            }
            finally
            {
                if (reader != null) reader.Close();
                cmd.Dispose();
                conn.Dispose();
                conn.Close();
            }

            return user;
        }
    }
}