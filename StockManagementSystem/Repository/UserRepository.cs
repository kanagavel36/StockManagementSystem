using CommonUtility;
using Microsoft.Data.SqlClient;
using StockManagementSystem.DBConnect;
using StockManagementSystem.Models;
using System.Data;
using User = StockManagementSystem.Models.User;

namespace StockManagementSystem.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ISQLConnect _sqlConnect;
        public UserRepository(ISQLConnect sqlConnect)
        {
            _sqlConnect = sqlConnect;
        }
        public List<UserDetails> GetAllUser(string userType)
        {
            try
            {
                // Execute the stored procedure to get all users
                string procedureName = "GetAllUsers";  // Stored procedure name
                DataTable result = _sqlConnect.ExecuteStoredProcedure(procedureName, null);  // No parameters for this stored procedure

                // Convert the DataTable to a List of User objects
                List<UserDetails> users = new List<UserDetails>();

                foreach (DataRow row in result.Rows)
                {
                    var user = new UserDetails
                    {
                        Id = Utility.NullToInt(row["UserId"]),
                        Name = Utility.NullToString(row["UserName"]),
                        Email = Utility.NullToString(row["UserEmail"]),
                        Salary = Utility.NullToDecimal(row["UserSalary"]), // Use the correct column name
                        MobileNumber = Utility.NullToString(row["Mobile"]), // Use the correct column name
                        Password = Utility.NullToString(row["Password"]), // Use the correct column name
                        Type = Utility.NullToString(row["Type"]),       // Use the correct column name
                        TypeId = Utility.NullToInt(row["TypeId"]),       // Use the correct column name
                        DateFormat = Utility.NullToString(row["DateFormat"]), // Use the correct column name
                        TimeZone = Utility.NullToString(row["TimeZone"]),    // Use the correct column name
                        UserAddress = Utility.NullToString(row["UserAddress"]),//Use the correct column name
                        RoleIds = Utility.NullToString(row["RoleIds"]),       //Use the correct column name
                        RoleNames = Utility.NullToString(row["RoleNames"]),   //Use the correct column name
                        ClaimIds = Utility.NullToString(row["ClaimIds"]),      //Use the correct column name
                        ClaimNames = Utility.NullToString(row["ClaimNames"]),
                        UpdatedDate = Utility.NullToDateTime(row["UpdatedDate"]),
                        UpdatedBy = Utility.NullToString(row["UpdatedBy"]),
                        Status = Utility.NullToBool(row["IsActive"]),
                        AddressContent = Utility.NullToString(row["AddressContent"]),       //Use the correct column name
                        Country = Utility.NullToString(row["Country"]),   //Use the correct column name
                        State = Utility.NullToString(row["State"]),
                        City = Utility.NullToString(row["City"]),
                        CityId = Utility.NullToInt(row["CityId"]),
                        StateId = Utility.NullToInt(row["StateId"]),
                        CountryId = Utility.NullToInt(row["CountryId"]),//Use the correct column name
                        Pincode = Utility.NullToString(row["Pincode"]),
                        AadharNumber = Utility.NullToString(row["AadharNumber"]),
                        ProfileImageUrl = Utility.NullToString(row["profileImageUrl"]),
                        PanNumber = Utility.NullToString(row["PanNumber"]),
                        BankAccountNumber = Utility.NullToString(row["BankAccountNumber"]),
                        SelectedRoles = Utility.NullToString(row["SelectedRoles"]),
                        SelectedClaims = Utility.NullToString(row["SelectedClaims"])
                    };

                    users.Add(user);
                }
                switch (userType.ToLower())
                {
                    case "admin":
                        return users.Where(u => u.Type.ToLower() == "admin").ToList();
                    case "employee":
                        return users.Where(u => u.Type.ToLower() == "employee").ToList();
                    case "customer":
                        return users.Where(u => u.Type.ToLower() == "customer").ToList();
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
        public void SetUserStatus(int UserId, string UpdatedBy)
        {
            SqlParameter[] parameters = [
                         new SqlParameter("@UserId", SqlDbType.VarChar) { Value = Utility.NullToInt(UserId) },
                          new SqlParameter("@LastUpdatedBy", SqlDbType.VarChar) { Value = UpdatedBy ?? (object)DBNull.Value },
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
                    new SqlParameter("@Email", SqlDbType.VarChar) { Value = user.Email ?? (object)DBNull.Value },
                    new SqlParameter("@AadhaarNumber", SqlDbType.VarChar) { Value = user.AadhaarNumber ?? (object)DBNull.Value },
                    new SqlParameter("@PanNumber", SqlDbType.VarChar) { Value = user.PanNumber ?? (object)DBNull.Value },
                    new SqlParameter("@BankAccountNumber", SqlDbType.VarChar) { Value = user.BankAccountNumber ?? (object)DBNull.Value },
                    new SqlParameter("@UserTypeId", SqlDbType.Int) { Value = user.UserTypeId ?? (object)DBNull.Value },
                    new SqlParameter("@CountryId", SqlDbType.Int) { Value = user.CountryId ?? (object)DBNull.Value },
                    new SqlParameter("@StateId", SqlDbType.Int) { Value = user.StateId ?? (object)DBNull.Value },
                    new SqlParameter("@CityId", SqlDbType.Int) { Value = user.CityId ?? (object)DBNull.Value },
                    new SqlParameter("@AddressContent", SqlDbType.VarChar) { Value = user.AddressContent ?? (object)DBNull.Value },
                    new SqlParameter("@Pincode", SqlDbType.VarChar) { Value =user.Pincode ?? (object)DBNull.Value },
                    new SqlParameter("@RoleIds", SqlDbType.VarChar) { Value = user.RoleIds ?? (object)DBNull.Value },
                    new SqlParameter("@ProfileImageUrl", SqlDbType.VarChar) { Size = -1,Value = user.ProfileImageUrl ?? (object)DBNull.Value },
                    new SqlParameter("@LastUpdatedBy", SqlDbType.VarChar) { Value = user.UpdatedBy ?? (object)DBNull.Value },
                     new SqlParameter("@Password", SqlDbType.VarChar) { Value = user.Password ?? (object)DBNull.Value }
                ];
                DataTable result = _sqlConnect.ExecuteStoredProcedure("AddUser", parameters);

                if (result != null && result.Rows.Count > 0)
                {
                    DataRow row = result.Rows[0];
                    return Utility.NullToInt(row["UserId"]);
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddClaim: {ex.Message}");
                return 0;
            }
        }
        public int EditUser(User user)
        {
            SqlParameter[] parameters =
            [
                new SqlParameter("@UserId", SqlDbType.Int) { Value = user.Id },
                new SqlParameter("@Name", SqlDbType.VarChar) { Value = user.Name ?? (object)DBNull.Value },
                new SqlParameter("@MobileNumber", SqlDbType.VarChar) { Value = user.MobileNumber ?? (object)DBNull.Value },
                new SqlParameter("@Email", SqlDbType.VarChar) { Value = user.Email ?? (object)DBNull.Value },
                new SqlParameter("@AadhaarNumber", SqlDbType.VarChar) { Value = user.AadhaarNumber ?? (object)DBNull.Value },
                new SqlParameter("@PanNumber", SqlDbType.VarChar) { Value = user.PanNumber ?? (object)DBNull.Value },
                new SqlParameter("@BankAccountNumber", SqlDbType.VarChar) { Value = user.BankAccountNumber ?? (object)DBNull.Value },
                new SqlParameter("@UserTypeId", SqlDbType.Int) { Value = user.UserTypeId ?? (object)DBNull.Value },
                new SqlParameter("@CountryId", SqlDbType.Int) { Value = user.CountryId ?? (object)DBNull.Value },
                new SqlParameter("@StateId", SqlDbType.Int) { Value = user.StateId ?? (object)DBNull.Value },
                new SqlParameter("@CityId", SqlDbType.Int) { Value = user.CityId ?? (object)DBNull.Value },
                new SqlParameter("@AddressContent", SqlDbType.VarChar) { Value = user.AddressContent ?? (object)DBNull.Value },
                new SqlParameter("@Pincode", SqlDbType.VarChar) { Value =user.Pincode ?? (object)DBNull.Value },
                new SqlParameter("@RoleIds", SqlDbType.VarChar) { Value = user.RoleIds ?? (object)DBNull.Value },
                new SqlParameter("@ProfileImageUrl", SqlDbType.VarChar) { Size = -1,Value = user.ProfileImageUrl ?? (object)DBNull.Value },
                new SqlParameter("@LastUpdatedBy", SqlDbType.VarChar) { Value = user.UpdatedBy ?? (object)DBNull.Value },
                new SqlParameter("@Password", SqlDbType.VarChar) { Value = user.Password ?? (object)DBNull.Value }

            ];
            DataTable result = _sqlConnect.ExecuteStoredProcedure("EditUser", parameters);

            if (result != null && result.Rows.Count > 0)
            {
                // Extract the RoleId from the DataTable
                DataRow row = result.Rows[0];
                return Utility.NullToInt(row["Result"]); //
            }
            else
            {
                return 0; // Or another appropriate error code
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
        public List<KeyValuePair<int, string>> GetAllCountries()
        {
            try
            {
                // Define the stored procedure name
                string procedureName = "GetAllCountries";

                // Execute the stored procedure with no parameters
                DataTable result = _sqlConnect.ExecuteStoredProcedure(procedureName, null);

                // Create a list to store the country IDs and names
                List<KeyValuePair<int, string>> countries = new List<KeyValuePair<int, string>>();

                // Iterate over the rows in the DataTable and add the country information to the list
                foreach (DataRow row in result.Rows)
                {
                    int id = Convert.ToInt32(row["Id"]);
                    string countryName = row["country"].ToString(); // Use "country" not "Name"

                    countries.Add(new KeyValuePair<int, string>(id, countryName));
                }

                return countries;
            }
            catch (Exception ex)
            {
                // Log or handle the error properly (using a logger framework like Serilog or NLog is recommended)
                Console.Error.WriteLine($"Error retrieving countries: {ex}"); // Basic logging - replace with proper logging.
                throw; // Re-throw the exception to let the caller handle it or re-throw a custom exception.
            }
        }

        public List<KeyValuePair<int, string>> GetStatesByCountryId(int countryId)
        {
            try
            {
                // Define the stored procedure name
                string procedureName = "GetStatesByCountryId";

                // Create a parameter for the stored procedure
                SqlParameter[] parameters = new SqlParameter[]
                {
                new SqlParameter("@CountryId", SqlDbType.Int) { Value = countryId }
                };

                // Execute the stored procedure
                DataTable result = _sqlConnect.ExecuteStoredProcedure(procedureName, parameters);

                // Create a list to store the state IDs and names
                List<KeyValuePair<int, string>> states = new List<KeyValuePair<int, string>>();

                // Iterate over the rows in the DataTable and add the state information to the list
                foreach (DataRow row in result.Rows)
                {
                    int id = Convert.ToInt32(row["Id"]);
                    string stateName = row["State"].ToString(); // Use "State" not "Name"

                    states.Add(new KeyValuePair<int, string>(id, stateName));
                }

                return states;
            }
            catch (Exception ex)
            {
                // Log or handle the error properly
                Console.Error.WriteLine($"Error retrieving states for country {countryId}: {ex}");
                throw;
            }
        }

        public List<KeyValuePair<int, string>> GetCitiesByStateId(int stateId)
        {
            try
            {
                // Define the stored procedure name
                string procedureName = "GetCitiesByStateId";

                // Create a parameter for the stored procedure
                SqlParameter[] parameters = new SqlParameter[]
                {
                new SqlParameter("@StateId", SqlDbType.Int) { Value = stateId }
                };

                // Execute the stored procedure
                DataTable result = _sqlConnect.ExecuteStoredProcedure(procedureName, parameters);

                // Create a list to store the city IDs and names
                List<KeyValuePair<int, string>> cities = new List<KeyValuePair<int, string>>();

                // Iterate over the rows in the DataTable and add the city information to the list
                foreach (DataRow row in result.Rows)
                {
                    int id = Convert.ToInt32(row["Id"]);
                    string cityName = row["City"].ToString(); // Use "City" not "Name"

                    cities.Add(new KeyValuePair<int, string>(id, cityName));
                }

                return cities;
            }
            catch (Exception ex)
            {
                // Log or handle the error properly
                Console.Error.WriteLine($"Error retrieving cities for state {stateId}: {ex}");
                throw;
            }
        }

        public List<KeyValuePair<int, string>> GetAllUserTypes()
        {
            try
            {
                string procedureName = "GetAllUserTypes";
                // No parameters needed for this stored procedure.
                DataTable result = _sqlConnect.ExecuteStoredProcedure(procedureName, null);

                List<KeyValuePair<int, string>> userTypes = new List<KeyValuePair<int, string>>();

                foreach (DataRow row in result.Rows)
                {
                    int id = Convert.ToInt32(row["Id"]);
                    string userType = row["UserType"].ToString();

                    userTypes.Add(new KeyValuePair<int, string>(id, userType));
                }

                return userTypes;
            }
            catch (Exception ex)
            {
                // Log the exception (use a proper logging framework like Serilog or NLog)
                Console.Error.WriteLine($"Error retrieving user types: {ex}");
                throw; // Re-throw to allow the controller to handle the error.
            }
        }

        public UserDetails GetUserByIdOrEmail(int userId = 0, string email = "")
        {
            try
            {
                // Define the stored procedure name
                string procedureName = "GetUserByIdOrEmail";

                // Create a parameter for the stored procedure
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@UserId", SqlDbType.Int) { Value = userId },
            new SqlParameter("@UserEmail", SqlDbType.VarChar) { Value =email }
                };

                // Execute the stored procedure
                DataTable result = _sqlConnect.ExecuteStoredProcedure(procedureName, parameters);

                // Assuming there is only one result, as we're fetching a single claim
                if (result.Rows.Count == 1)
                {
                    DataRow row = result.Rows[0];
                    var user = new UserDetails
                    {
                        Id = Utility.NullToInt(row["UserId"]),
                        Name = Utility.NullToString(row["UserName"]),
                        Email = Utility.NullToString(row["UserEmail"]),
                        Salary = Utility.NullToDecimal(row["UserSalary"]), // Use the correct column name
                        MobileNumber = Utility.NullToString(row["Mobile"]), // Use the correct column name
                        Password = Utility.NullToString(row["Password"]), // Use the correct column name
                        Type = Utility.NullToString(row["Type"]),       // Use the correct column name
                        DateFormat = Utility.NullToString(row["DateFormat"]), // Use the correct column name
                        TimeZone = Utility.NullToString(row["TimeZone"]),    // Use the correct column name
                        UserAddress = Utility.NullToString(row["UserAddress"]),//Use the correct column name
                        RoleIds = Utility.NullToString(row["RoleIds"]),       //Use the correct column name
                        RoleNames = Utility.NullToString(row["RoleNames"]),   //Use the correct column name
                        ClaimIds = Utility.NullToString(row["ClaimIds"]),      //Use the correct column name
                        ClaimNames = Utility.NullToString(row["ClaimNames"]),
                        UpdatedDate = Utility.NullToDateTime(row["UpdatedDate"]),
                        UpdatedBy = Utility.NullToString(row["UpdatedBy"]),
                        Status = Utility.NullToBool(row["IsActive"]),
                        ProfileImageUrl = Utility.NullToString(row["ProfileImageUrl"])

                        //Use the correct column name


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