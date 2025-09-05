using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
//using Microsoft.Data.SqlClient;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using iSoftScienceTech.Models;
//using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Reflection;
using System.Data;



namespace iSoftScienceTech.Data
{
    public class DatabaseContext
    {

        public DatabaseContext()
        {

        }

        private readonly string _connectionString;

        public DatabaseContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        //##############################SQL SPROC CRUD OPERATIONS##############################//

        public void FeedDataSPROC_SQLDB(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddRange(parameters);
                    command.ExecuteNonQuery();
                }
                catch (System.Exception)
                {
                    throw;
                }
                finally
                {
                    connection.Close();
                }
            }
        }


        public List<T> GetDataSPROC_SQLDB<T>(string query, params SqlParameter[] parameters)
        {
            List<T> data = new List<T>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddRange(parameters);
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        T item = Activator.CreateInstance<T>();
                        foreach (PropertyInfo property in typeof(T).GetProperties())
                        {
                            property.SetValue(item, reader[property.Name]);
                        }
                        data.Add(item);
                    }
                    return data;
                }
                catch (System.Exception)
                {
                    throw;
                }
                finally
                {
                    connection.Close();
                }

            }
        }

        //##########################################################################################        

    }
}

