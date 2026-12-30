using Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public delegate void CreateSql(BaseEntity entity, SqlCommand cmd);
    public class ChangeEntity
    {
        public ChangeEntity(CreateSql createSql, BaseEntity entity)
        {
            CreateSql = createSql;
            Entity = entity;
            ReturnsIdentity = true;
        }
        public BaseEntity Entity { get; set; }
        public CreateSql CreateSql { get; set; }
        public bool ReturnsIdentity { get; set; }
    }
}
