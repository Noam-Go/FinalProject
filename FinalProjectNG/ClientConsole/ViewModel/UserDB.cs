using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class UserDB : BaseDB
    {
        protected override BaseEntity NewEntity() { return new User(); }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            User u = entity as User;
            u.Id = (int)reader["Id"];
            u.Role = (Role)Enum.Parse(typeof(Role), reader["Role"].ToString());
            u.Username = reader["Username"].ToString();
            u.PasswordHash = reader["PasswordHash"].ToString();
            u.Email = reader["Email"].ToString();
            u.Country = reader["Country"].ToString();
            return u;
        }
        public UserList SelectAll()
        {
            command.CommandText = "Select * from UsersTbl";
            return new UserList(base.Select());
        }
        public User SelectById(int id)
        {
            command.CommandText = $"Select * from UsersTbl where Id={id}";
            List<BaseEntity> l = base.Select();
            return l.Count == 1 ? l[0] as User : null;
        }
        public User SelectByUsername(string uname)
        {
            command.CommandText = $"Select * from UsersTbl where Username='{uname}'";
            List<BaseEntity> l = base.Select();
            return l.Count == 1 ? l[0] as User : null;
        }
        protected override string CreateInsertSQL(BaseEntity entity) { return ""; }
        protected override string CreateUpdateSQL(BaseEntity entity) { return ""; }
        protected override string CreateDeleteSQL(BaseEntity entity) { return ""; }
    }
}
