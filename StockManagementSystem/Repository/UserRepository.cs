using CommonUtility;
using Microsoft.Data.SqlClient;
using StockManagementSystem.DBConnect;
using StockManagementSystem.Models;
using System.Data;
using User = StockManagementSystem.Models.User;

namespace StockManagementSystem.Repository         
{
    public class UserRepository: IUserRepository
    {
        private readonly ISQLConnect _sqlConnect;
        public UserRepository(ISQLConnect sqlConnect) {
        _sqlConnect = sqlConnect;
        }
        public List<User> GetAllUser(string userType)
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
                        Id = Utility.NullToInt(row["Id"]),  // Assuming Id is the User's primary key
                        Name =Utility.NullToString(row["Name"]),
                        MobileNumber = Utility.NullToString(row["MobileNumber"]),
                        Email = Utility.NullToString(row["Email"]),
                        //Salary = Utility.NullToDecimal(row["Salary"]),
                        UserTypeId = Utility.NullToInt(row["UserTypeId"]),
                       // PreferenceId = Utility.NullToInt(row["PreferenceId"]),
                       // AddressId = Utility.NullToInt(row["AddressId"]),
                       // UpdatedBy = Utility.NullToString(row["UpdatedBy"]),
                        UpdatedDate = Utility.NullToDateTime(row["UpdatedDate"]),
                        //Password = Utility.NullToString(row["Password"]),
                        IsActive = Utility.NullToBool(row["IsActive"])
                    };
                    users.Add(user);
                }
    switch (userType.ToLower())
        {
            case "admin":
                return users.Where(u => u.UserTypeId == 1).ToList();
            case "employee":
                return users.Where(u => u.UserTypeId == 2).ToList();
            case "customer":
                return users.Where(u => u.UserTypeId == 3).ToList();
            default:
                return users;
        }
      // Return the list of users
            }
            catch (Exception ex)
            {
                // Handle any exceptions that occur
                throw new Exception("Error retrieving users", ex);
            }
        }
        public void SetUserStatus(int UserId)
        {
            SqlParameter[] parameters = [
                         new SqlParameter("@UserId", SqlDbType.VarChar) { Value = Utility.NullToInt(UserId) }
                     ];
            _sqlConnect.ExecuteStoredProcedureNonQuery("SetUserStatus", parameters);
        }
        public int AddUser(User user)
        {
            try
            {
                SqlParameter[] parameters =
                [
                    new SqlParameter("@Name", SqlDbType.VarChar) { Value = user.Name ?? (object)DBNull.Value },
                     new SqlParameter("@MobileNumber", SqlDbType.VarChar) { Value = user.MobileNumber ?? (object)DBNull.Value },
                       new SqlParameter("@Email", SqlDbType.VarChar) { Value = user.Email?? (object)DBNull.Value },
                      new SqlParameter("@UserTypeId", SqlDbType.Int) { Value = user.UserTypeId ?? (object)DBNull.Value },
                      
                ];
                return _sqlConnect.ExecuteStoredProcedureNonQuery("AddUser", parameters);
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public User GetUserById(int UserId)
        {
            try
            {
                // Define the stored procedure name
                string procedureName = "GetUserById";

                // Create a parameter for the stored procedure
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@UserId", SqlDbType.Int) { Value = UserId }
                };

                // Execute the stored procedure
                DataTable result = _sqlConnect.ExecuteStoredProcedure(procedureName, parameters);

                // Assuming there is only one result, as we're fetching a single claim
                if (result.Rows.Count == 1)
                {
                    DataRow row = result.Rows[0];
                    var user = new User
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        Name = row["Name"].ToString(),
                        MobileNumber = row["MobileNumber"].ToString(),
                        IsActive = Convert.ToBoolean(row["IsActive"]) // Add IsActive if needed
                    };
                    return user;  // Return the single claim
                }
                else
                {
                    return null;  // Return null if no claim is found with the given ID
                }
            }
            catch (Exception ex)
            {
                // Log or handle the error
                throw new Exception("Error retrieving User by ID", ex);
            }
        }
    }
}
