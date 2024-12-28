using System.Data;
using Microsoft.Data.SqlClient;

namespace StockManagementSystem.DBConnect
{
    public interface ISQLConnect
    {
        // Method to execute a SQL query (e.g., SELECT) and return a DataTable
        DataTable ExecuteQuery(string query);

        // Method to execute a non-query SQL command (e.g., INSERT, UPDATE, DELETE)
        int ExecuteNonQuery(string commandText, CommandType commandType, SqlParameter[] parameters);

        // Method to execute a SQL command and retrieve a single value (e.g., scalar result from COUNT)
        object ExecuteScalar(string commandText, CommandType commandType, SqlParameter[] parameters);

        // Method to execute a stored procedure and retrieve data (e.g., SELECT stored procedure)
        DataTable ExecuteStoredProcedure(string procedureName, SqlParameter[] parameters);

        // Method to execute a stored procedure for non-query commands (e.g., INSERT, UPDATE, DELETE)
        int ExecuteStoredProcedureNonQuery(string procedureName, SqlParameter[] parameters);
    }
}
