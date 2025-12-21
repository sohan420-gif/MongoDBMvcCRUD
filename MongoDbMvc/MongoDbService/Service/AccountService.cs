using MongoDbMvc.Models;
using MongoDbMvc.MongoDBRepository.Repository;

namespace MongoDbMvc.MongoDbService.Service
{
    public class AccountService
    {
        private readonly AccountRepository _repository;

        public AccountService(AccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> RegisterAsync(LoginModel user)
        {
            var existing = await _repository.GetByEmailAsync(user.Email);
            if (existing != null)
                return false; // Email already exists

            // Hash password before saving (for real apps use BCrypt)
            await _repository.InsertAsync(user);
            return true;
        }

        public async Task<LoginModel> LoginAsync(string email, string password)
        {
            var user = await _repository.GetByEmailAsync(email);
            if (user != null && user.Password == password)
                return user;
            return null;
        }
    }
}
