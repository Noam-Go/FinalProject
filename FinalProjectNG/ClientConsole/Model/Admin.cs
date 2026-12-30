using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Admin : User
    {
        public Admin(string username, string password, string email, string country)
            : base(Role.Admin, username, password, email, country) { }
        public Admin(Admin a) : base(Role.Admin, a.Username, a.PasswordHash, a.Email, a.Country) { Id = a.Id; }
        public Admin() { Role = Role.Admin; }
    }
}
