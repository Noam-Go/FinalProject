using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
namespace Model
{
    public abstract class User : BaseEntity
    {
        public Role Role { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string Country { get; set; }
        public User(Role role, string username, string passwordHash, string email, string country)
        {
            Role = role;
            Username = username;
            PasswordHash = passwordHash;
            Email = email;
            Country = country;
        }
        public User() { }
    }
    public enum Role { Admin, Listener, Artist }
}
