using MongoDB.Driver;
using MongoDbMvc.Models;

namespace MongoDbMvc.MongoDBRepository.Repository
{
    public class AccountRepository
    {
        private readonly IMongoCollection<LoginModel> _collection;

        public AccountRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<LoginModel>("Login");
        }

        public async Task<LoginModel> GetByEmailAsync(string email) =>
            await _collection.Find(u => u.Email == email).FirstOrDefaultAsync();

        public async Task InsertAsync(LoginModel user) =>
            await _collection.InsertOneAsync(user);
    }
}
