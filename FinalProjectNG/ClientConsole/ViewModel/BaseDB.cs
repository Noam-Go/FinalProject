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
        protected List<ChangeEntity> inserted = new List<ChangeEntity>();
        protected List<ChangeEntity> updated = new List<ChangeEntity>();
        protected List<ChangeEntity> deleted = new List<ChangeEntity>();
        protected abstract string CreateInsertSQL(BaseEntity entity);
        protected abstract string CreateUpdateSQL(BaseEntity entity);
        protected abstract string CreateDeleteSQL(BaseEntity entity);
        public virtual void Insert(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
                inserted.Add(new ChangeEntity(this.CreateInsertSQL, entity));
        }
        public virtual void Update(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
                updated.Add(new ChangeEntity(this.CreateUpdateSQL, entity));
        }
        public virtual void Delete(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
                deleted.Add(new ChangeEntity(this.CreateDeleteSQL, entity));
        }

        public int SaveChanges()
        {
            int records_affected = 0;
            try
            {
                connection.Open();
                foreach (ChangeEntity item in inserted)
                {
                    command.CommandText = item.CreateSql(item.Entity);
                    records_affected += command.ExecuteNonQuery();
                    command.CommandText = "SELECT SCOPE_IDENTITY()";
                    object scalar = command.ExecuteScalar();
                    if (scalar != null && scalar != DBNull.Value) item.Entity.Id = Convert.ToInt32(scalar);
                }
            }
            catch (Exception e)
            { System.Diagnostics.Debug.WriteLine(e.Message + "\nSQL: " + command.CommandText); }
            finally { if (connection.State == ConnectionState.Open) connection.Close(); }
            return records_affected;
        }
    }
}
