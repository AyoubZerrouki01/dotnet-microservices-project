using webservices.Infra;
using webservices.Models;

namespace webservices.Repositories
{
    public class UserDao : IUser
    {
        ApplicationContext _context;

        public UserDao(ApplicationContext context) {
            _context = context;
        }

        void IUser.AddUser(string name, string email, string password, string photo, string role)
        {
            _context.Users.Add(new User { Name = name, Email = email, Password = password, Photo=photo,Role=role });
            _context.SaveChanges();
        }

        void IUser.AddUser(User u)
        {
           _context.Users.Add(u);
            _context.SaveChanges();
        }

        User? IUser.Auth(string email, string password)
        {
           return  _context.Users.Where(u => u.Email == email && u.Password == password).FirstOrDefault();
        }

        List<User> IUser.GetAllUsers()
        {
           return _context.Users.ToList();
        }

        User? IUser.GetUserById(long id)
        {
           return  _context.Users.Find(id);
        }

        void IUser.UpdateUser(User user, long id)
        {
            User? u = _context.Users.Find(id);
            if (u == null) return;
            u.Name = user.Name;
            u.Email = user.Email;
            u.Password = user.Password;
            u.Photo = user.Photo;
            u.Role = user.Role;
            _context.Users.Update(u);
            _context.SaveChanges();
        }
    }
}
