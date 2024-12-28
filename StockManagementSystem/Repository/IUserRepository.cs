using StockManagementSystem.Models;

namespace StockManagementSystem.Repository
{
    public interface IUserRepository
    {
        public List<User> GetAllUser();
    }
}
