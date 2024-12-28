using Microsoft.Data.SqlClient;
using System.Data;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace StockManagementSystem.DBConnect
{
    public class SQLConnect: ISQLConnect
    {
        private readonly string _connectionString;
        public readonly IConfiguration _configuration;
        public SQLConnect(IConfiguration configuration)
        {
            _configuration = configuration;
            // You can get the connection string from the config file
            _connectionString = _configuration["ConnectionString"];
        }

        // Private method to create and return an SQL connection
        private SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // Method to execute a SQL query (e.g., SELECT) and return a DataTable
        public DataTable ExecuteQuery(string query)
        {
            using (SqlConnection connection = CreateConnection())
            {
                // Create a DataTable to store the result of the query
                DataTable result = new DataTable();
                try
                {
                    connection.Open();
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection);
                    dataAdapter.Fill(result);
                }
                catch (Exception ex)
                {
                    // Handle any exceptions that occur during the query execution
                    throw new Exception("Error executing query", ex);
                }

                return result;
            }
        }

        // Method to execute a non-query SQL command (e.g., INSERT, UPDATE, DELETE)
        public int ExecuteNonQuery(string commandText, CommandType commandType, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = CreateConnection())
            {
                try
                {
                    SqlCommand command = new SqlCommand(commandText, connection)
                    {
                        CommandType = commandType
                    };

                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    return command.ExecuteNonQuery();  // Returns the number of affected rows
                }
                catch (Exception ex)
                {
                    // Handle any exceptions that occur during the command execution
                    throw new Exception("Error executing non-query command", ex);
                }
            }
        }

        // Method to execute a SQL command and retrieve a single value (e.g., scalar result from COUNT)
        public object ExecuteScalar(string commandText, CommandType commandType, SqlParameter[] parameters)
        {
            using (SqlConnection connection = CreateConnection())
            {
                try
                {
                    SqlCommand command = new SqlCommand(commandText, connection)
                    {
                        CommandType = commandType
                    };

                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    return command.ExecuteScalar();  // Returns the first column of the first row
                }
                catch (Exception ex)
                {
                    // Handle any exceptions that occur during scalar query execution
                    throw new Exception("Error executing scalar command", ex);
                }
            }
        }

        // Method to execute a stored procedure and retrieve data (e.g., SELECT stored procedure)
        public DataTable ExecuteStoredProcedure(string procedureName, SqlParameter[] parameters)
        {
            using (SqlConnection connection = CreateConnection())
            {
                DataTable result = new DataTable();
                try
                {
                    SqlCommand command = new SqlCommand(procedureName, connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                    dataAdapter.Fill(result);
                }
                catch (Exception ex)
                {
                    // Handle any exceptions that occur during stored procedure execution
                    throw new Exception("Error executing stored procedure", ex);
                }

                return result;
            }
        }

        // Method to execute a stored procedure for non-query commands (e.g., INSERT, UPDATE, DELETE)
        public int ExecuteStoredProcedureNonQuery(string procedureName, SqlParameter[] parameters)
        {
            using (SqlConnection connection = CreateConnection())
            {
                try
                {
                    SqlCommand command = new SqlCommand(procedureName, connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    return command.ExecuteNonQuery();  // Returns the number of affected rows
                }
                catch (Exception ex)
                {
                    // Handle any exceptions that occur during stored procedure execution
                    throw new Exception("Error executing stored procedure", ex);
                }
            }
        }
    }
}
