using Model;
using System;
using System.Collections.Generic;
using System.Data;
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
        AttachDbFilename={Path.Combine(Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..")), "App_Data", "DBOM.mdf")};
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
        protected List<BaseEntity> Select()
        {
            List<BaseEntity> list = new List<BaseEntity>();
            try
            {
                command.Connection = connection;
                connection.Open();
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    BaseEntity entity = NewEntity();
                    list.Add(CreateModel(entity));
                }
            }
            catch (Exception e) { System.Diagnostics.Debug.WriteLine(e.Message); }
            finally
            {
                if (reader != null) reader.Close();
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return list;
        }
        protected int SaveChanges(string command_text)
        {
            int records = 0;
            try { command.CommandText = command_text; connection.Open(); }
            catch (Exception e) { System.Diagnostics.Debug.WriteLine(e.Message + "\nSQL: " + command.CommandText); }
            finally { if (connection.State == ConnectionState.Open) connection.Close(); }
            return records;
        }
    }
}
