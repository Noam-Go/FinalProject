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
        public int Insert(User user)
        {
            string sqlStr = $"INSERT INTO UsersTbl (Role, Username, PasswordHash, Email, Country) VALUES " +
                $"({(int)user.Role}, N'{user.Username}', N'{user.PasswordHash}', N'{user.Email}', N'{user.Country}')";
            return base.SaveChanges(sqlStr);
        }
        public int Update(User user)
        {
            string sqlStr = $"UPDATE UsersTbl SET Role = {(int)user.Role}, Username = N'{user.Username}', " +
                $"PasswordHash = N'{user.PasswordHash}', Email = N'{user.Email}', Country = N'{user.Country}' " +
                $"WHERE Id = {user.Id}";
            return base.SaveChanges(sqlStr);
        }
        public int Delete(User user)
        {
            string sqlStr = $"DELETE FROM UsersTbl WHERE Id = {user.Id}";
            switch (user.Role)
            {
                case Role.Admin:
                    throw new Exception("Cannot delete an Admin user.");
                case Role.Listener:
                    sqlStr += $"; DELETE FROM ListenersTbl WHERE Id = {user.Id}"; break;
                case Role.Artist:
                    sqlStr += $"; DELETE FROM ArtistsTbl WHERE Id = {user.Id}"; break;
                default: throw new Exception("Unknown role.");
            }
            return base.SaveChanges(sqlStr);
        }
    }
}
