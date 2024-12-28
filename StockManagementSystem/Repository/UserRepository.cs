using StockManagementSystem.DBConnect;
using StockManagementSystem.Models;
using System.Data;

namespace StockManagementSystem.Repository
{
    public class UserRepository: IUserRepository
    {
        private readonly ISQLConnect _sqlConnect;
        public UserRepository(ISQLConnect sqlConnect) {
        _sqlConnect = sqlConnect;
        }
        public List<User> GetAllUser()
        {
            try
            {
                // Execute the stored procedure to get all users
                string procedureName = "GetAllUsers";  // Stored procedure name
                DataTable result = _sqlConnect.ExecuteStoredProcedure(procedureName, null);  // No parameters for this stored procedure

                // Convert the DataTable to a List of User objects
                List<User> users = new List<User>();

                foreach (DataRow row in result.Rows)
                {
                    var user = new User
                    {
                        Id = Convert.ToInt32(row["Id"]),  // Assuming Id is the User's primary key
                        Name = row["Name"].ToString(),
                        MobileNumber = row["MobileNumber"].ToString(),
                        Email = row["Email"].ToString(),
                        Salary = Convert.ToDecimal(row["Salary"]),
                        UserTypeId = Convert.ToInt32(row["UserTypeId"]),
                        PreferenceId = Convert.ToInt32(row["PreferenceId"]),
                        AddressId = Convert.ToInt32(row["AddressId"]),
                        UpdatedBy = row["UpdatedBy"].ToString(),
                        UpdatedDate = Convert.ToDateTime(row["UpdatedDate"]),
                        Password = row["Password"].ToString(),
                        IsActive = Convert.ToBoolean(row["IsActive"])
                    };
                    users.Add(user);
                }

                return users;  // Return the list of users
            }
            catch (Exception ex)
            {
                // Handle any exceptions that occur
                throw new Exception("Error retrieving users", ex);
            }
        }

    }
}
