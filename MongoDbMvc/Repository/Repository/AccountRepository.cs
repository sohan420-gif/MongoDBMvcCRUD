using MongoDB.Driver;
using MongoDbMvc.Models;
using MongoDbMvc.MongoDbService;

namespace MongoDbMvc.MongoDBRepository.Repository
{
    public class AccountRepository
    {
        private readonly IMongoCollection<LoginModel> _collection;

        public AccountRepository(MongoDbContext context)
        {
            _collection = context.GetCollection<LoginModel>("Accounts");
        }

        public async Task<LoginModel> GetByEmailAsync(string email) =>
            await _collection.Find(u => u.Email == email).FirstOrDefaultAsync();

        public async Task InsertAsync(LoginModel user) =>
            await _collection.InsertOneAsync(user);
    }
}
