using QuizGeneratorApi.Api.Models;

namespace QuizGeneratorApi.Api.MongoRepository
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(string id);
        Task<User> CreateAsync(User user);
        Task UpdateAsync(string id, User user);
    }
}
