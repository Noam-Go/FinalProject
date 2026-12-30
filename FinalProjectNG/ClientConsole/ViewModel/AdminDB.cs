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
        public AdminList SelectAll()
        {
            command.CommandText = "SELECT UsersTbl.* FROM UsersTbl INNER JOIN AdminsTbl ON UsersTbl.Id = AdminsTbl.Id";
            return new AdminList(base.Select());
        }
        public async Task<AdminList> SelectAllAsync()
        {
            command.CommandText = "SELECT *, UsersTbl.Id AS Id FROM (UsersTbl INNER JOIN AdminsTbl ON UsersTbl.Id = AdminsTbl.Id)";
            return new AdminList(await base.SelectAsync());
        }
        public Admin SelectById(int id)
        {
            command.CommandText = $"Select * from AdminsTbl where Id={id}";
            List<BaseEntity> l = base.Select();
            return l.Count == 1 ? l[0] as Admin : null;
        }
    }
}
