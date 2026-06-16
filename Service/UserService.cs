using Interfaces;

namespace Services
{
    public class UserService
    {
        private readonly IUserRepository userRepository;
        public UserService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        public bool Login(int id, string password)
        {
            return userRepository.login(id, password);
        }
    }
}
