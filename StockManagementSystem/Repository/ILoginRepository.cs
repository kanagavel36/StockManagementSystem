using StockManagementSystem.Models;

namespace StockManagementSystem.Repository
{
    public interface ILoginRepository
    {
        public int LoginUser(UserLogin user);
    }
}
