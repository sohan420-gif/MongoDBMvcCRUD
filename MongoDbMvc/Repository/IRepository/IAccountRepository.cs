using MongoDbMvc.Models;

namespace MongoDbMvc.MongoDBRepository.IRepository
{
    public interface IAccountRepository
    {
        Task<LoginModel> GetByEmailAsync(string email);
        Task InsertAsync(LoginModel user);
    }
}
