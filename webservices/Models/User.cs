using System.Reflection.Metadata;

namespace webservices.Models
{
    public class User
    {
        long id;
        string name;
        string email;
        string password;
        string photo;
        string role;
        public User()
        {
        }

        public User( string name, string email, string password,string photo,string role)
        {
           
            this.Name = name;
            this.Email = email;
            this.Password = password;
            this.Photo = photo;
            this.Role = role;
        }

        public long Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Email { get => email; set => email = value; }
        public string Password { get => password; set => password = value; }
        public string Photo { get => photo; set => photo = value; }
        public string Role { get => role; set => role = value; }
    }
}
