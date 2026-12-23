using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class AdminDB : UserDB
    {
        protected override BaseEntity NewEntity() { return new Admin(); }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Admin a = entity as Admin;
            base.CreateModel(a);
            return a;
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
    }
}
