using StockManagementSystem.Models;

namespace StockManagementSystem.Repository
{
    public interface IUserRepository
    {
        public List<User> GetAllUser(string userType);
        public void SetUserStatus(int UserId);
        public int AddUser(User User);
        public User GetUserById(int UserId);
    }
}
