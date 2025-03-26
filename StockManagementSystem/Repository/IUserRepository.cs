using StockManagementSystem.Models;

namespace StockManagementSystem.Repository
{
    public interface IUserRepository
    {
        public List<UserDetails> GetAllUser(string userType);
        public UserDetails GetUserByIdOrEmail(int userId = 0, string email = "");

        public void SetUserStatus(int UserId);
        public int AddUser(User User, string RoleIds);
        public User GetUserById(int UserId);
        List<KeyValuePair<int, string>> GetAllUserTypes();
        List<KeyValuePair<int, string>> GetCitiesByStateId(int stateId);
        List<KeyValuePair<int, string>> GetStatesByCountryId(int countryId);
        List<KeyValuePair<int, string>> GetAllCountries();
        int EditUser(User User, string RoleIds);
    }
}