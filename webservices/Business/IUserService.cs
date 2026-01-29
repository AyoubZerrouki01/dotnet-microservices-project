using System.ServiceModel;
using webservices.Models;

namespace webservices.Business
{
    [ServiceContract]
    public interface IUserService
    {
        [OperationContract]
        public void AddUser(string name, string email, string password, string photo, string role);
        [OperationContract]
        public void AddUser2(User u);
        [OperationContract]
        public User? Auth(string email, string password);
        [OperationContract]
        public void UpdateUser(User user, long id);
        [OperationContract]
        public User? GetUserById(long id);
        [OperationContract]
        public List<User> GetAllUsers();
    }
}
