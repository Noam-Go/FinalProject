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
        private BaseEntity entity;
        private CreateSql createSql;
        public ChangeEntity(CreateSql createSql, BaseEntity entity)
        {
            this.createSql = createSql;
            this.entity = entity;
        }
        public BaseEntity Entity { get; set; }
        public CreateSql CreateSql { get; set; }
    }
}
