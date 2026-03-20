namespace Dependency_Injection.Repositories
{
    using Dependency_Injection.Interfaces;

    public class UserRepository : IUserRepository
    {
        public string GetUserEmail(int userId)
        {
            return "user@gmail.com";
        }
    }
}
