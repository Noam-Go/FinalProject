using Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public abstract class BaseDB
    {
        protected abstract BaseEntity NewEntity();
        protected abstract BaseEntity CreateModel(BaseEntity entity);
        private static readonly string connectionString =
        $@"Data Source=(LocalDB)\MSSQLLocalDB;
        AttachDbFilename={Path.Combine(Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..")), "App_Data", "Database.mdf")};
        Integrated Security=True;
        Connect Timeout=30";
        protected SqlConnection connection;
        protected SqlCommand command;
        protected SqlDataReader reader;
        public BaseDB()
        {
            connection = new SqlConnection(connectionString);
            command = new SqlCommand();
            command.Connection = connection;
        }
    }
}
