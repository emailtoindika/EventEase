using EventEase.Models;

namespace EventEase.Services
{
    public class UserService
    {
        private List<User> users;

        public UserService()
        {
            users = new List<User>();   
        }
        public void Register(User user)
        {
            user.Id = users.Count + 1;
            users.Add(user);
        }

        public User Login(string username, string password)
        {
            return users.FirstOrDefault(u => 
                u.Username == username && u.Password == password);
        }
    }
}
