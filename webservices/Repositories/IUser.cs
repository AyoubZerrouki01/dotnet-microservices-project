using webservices.Models;

namespace webservices.Repositories
{
    public interface IUser
    {
        public void AddUser(string name, string email, string password, string photo,string role);
        public void AddUser(User u);
        public User? Auth(string email, string password);
        public void UpdateUser(User user, long id);
        public User? GetUserById(long id);
        public List<User> GetAllUsers();
    }
}
