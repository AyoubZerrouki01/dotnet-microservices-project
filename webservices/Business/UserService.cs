using webservices.Models;
using webservices.Repositories;

namespace webservices.Business
{
    public class UserService : IUserService
    {
        IUser userrepo;
        public UserService(IUser userrepo)
        {
            this.userrepo = userrepo;
        }
        public void AddUser(string name, string email, string password, string photo, string role)
        {
            userrepo.AddUser(name, email, password, photo, role);
        }

        public void AddUser2(User u)
        {
            userrepo.AddUser(u);
        }

        public User? Auth(string email, string password)
        {
            return userrepo.Auth(email, password);
        }

        public List<User> GetAllUsers()
        {
            return userrepo.GetAllUsers();
        }

        public User? GetUserById(long id)
        {
            return userrepo.GetUserById(id);
        }

        public void UpdateUser(User user, long id)
        {
            userrepo.UpdateUser(user, id);
        }
    }
}
