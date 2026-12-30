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
        public static string ConnectionString { get; private set; }
        protected SqlConnection connection;
        protected SqlCommand command;
        protected SqlDataReader reader;
        public static List<ChangeEntity> inserted = new List<ChangeEntity>();
        public static List<ChangeEntity> updated = new List<ChangeEntity>();
        public BaseDB()
        {
            connection = new SqlConnection(connectionString);
            command = new SqlCommand();
            command.Connection = connection;
        }
        protected abstract void CreateInsertSQL(BaseEntity entity, SqlCommand cmd);
        protected abstract void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd);
        protected abstract void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd);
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
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine(e.Message + "\nSQL: " + command.CommandText);
            }
            finally
            {
                command.Parameters.Clear();
                if (reader != null) reader.Close();
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return list;
        }
        protected async Task<List<BaseEntity>> SelectAsync()
        {
            List<BaseEntity> list = new List<BaseEntity>();
            try
            {
                command.Connection = connection;
                await connection.OpenAsync();
                reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    BaseEntity entity = NewEntity();
                    list.Add(CreateModel(entity));
                }
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine(e.Message + "\nSQL: " + command.CommandText);
            }
            finally
            {
                if (reader != null) reader.Close();
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return list;
        }
        public virtual void Insert(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            { inserted.Add(new ChangeEntity(this.CreateInsertSQL, entity)); }
        }
        public virtual void Update(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            { updated.Add(new ChangeEntity(this.CreateUpdateSQL, entity)); }
        }
        public virtual void Delete(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            { updated.Add(new ChangeEntity(this.CreateDeleteSQL, entity)); }
        }
        public int SaveChanges()
        {
            int records_affected = 0;
            SqlTransaction trans = null;
            try
            {
                connection.Open();
                trans = connection.BeginTransaction();
                command.Transaction = trans;
                foreach (ChangeEntity item in inserted)
                {
                    command.Parameters.Clear();
                    item.CreateSql(item.Entity, command);
                    records_affected += command.ExecuteNonQuery();
                    command.CommandText = "SELECT SCOPE_IDENTITY()";
                    object scalar = command.ExecuteScalar();
                    if (scalar != null && scalar != DBNull.Value) item.Entity.Id = Convert.ToInt32(scalar);
                }
                foreach (ChangeEntity item in updated)
                {
                    command.Parameters.Clear();
                    item.CreateSql(item.Entity, command);
                    records_affected += command.ExecuteNonQuery();
                }
            }
            catch (Exception e) { System.Diagnostics.Debug.WriteLine(e.Message); }
            finally
            {
                if (trans != null)
                {
                    try { trans.Commit(); }
                    catch (Exception e)
                    { System.Diagnostics.Debug.WriteLine(e.Message); trans.Rollback(); }
                }
                if (connection.State == ConnectionState.Open) connection.Close();
                inserted.Clear();
                updated.Clear();
            }
            return records_affected;
        }
        public static async Task<int> SaveChangesAsync()
        {
            SqlConnection con = new SqlConnection(BaseDB.ConnectionString);
            SqlTransaction trans = null;
            SqlCommand cmd = new SqlCommand();
            int records_affected = 0;
            try
            {
                cmd.Connection = con;
                await con.OpenAsync();
                trans = con.BeginTransaction();
                cmd.Transaction = trans;
                foreach (ChangeEntity item in inserted)
                {
                    cmd.Parameters.Clear();
                    item.CreateSql(item.Entity, cmd);
                    records_affected += await cmd.ExecuteNonQueryAsync();
                    if (item.ReturnsIdentity)
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        object scalar = await cmd.ExecuteScalarAsync();
                        if (scalar != null && scalar != DBNull.Value)
                        {
                            item.Entity.Id = Convert.ToInt32(scalar);
                        }
                    }
                }
                foreach (ChangeEntity item in updated)
                {
                    cmd.Parameters.Clear();
                    item.CreateSql(item.Entity, cmd);
                    records_affected += await cmd.ExecuteNonQueryAsync();
                }

                trans.Commit();
            }
            catch (Exception e)
            {
                if (trans != null)
                    trans.Rollback();
                records_affected = 0;
                System.Diagnostics.Debug.WriteLine(e.Message + "\nSQL: " + cmd.CommandText);
            }
            finally
            {
                inserted.Clear();
                updated.Clear();
                if (con.State == ConnectionState.Open)
                    con.Close();
            }

            return records_affected;
        }
    }
}