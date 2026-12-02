using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
namespace Model
{
    public class User : BaseEntity
    {
        public Role Role { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Country { get; set; }
        public User(Role role, string username, string password, string email, string country)
        {
            Role = role;
            Username = username;
            Password = password;
            Email = email;
            Country = country;
        }
    }
    
    public enum Role { Admin, Listener, Artist }
}
