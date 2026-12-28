using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class GenreDB : BaseDB
    {
        private Dictionary<int, int> parents = new Dictionary<int, int>();

        protected override BaseEntity NewEntity() { return new Genre(); }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Genre g = entity as Genre;
            g.Id = (int)reader["Id"];
            g.Name = reader["Name"].ToString();
            if (reader["ParentId"] != DBNull.Value)
            {
                parents[g.Id] = (int)reader["ParentId"];
            }
            return g;
        }

        private void LinkParents(GenreList list)
        {
            foreach (Genre g in list)
            {
                if (parents.ContainsKey(g.Id))
                {
                    Genre parent = list.Find(p => p.Id == parents[g.Id]);
                    if (parent != null)
                    {
                        g.ParentGenre = parent;
                        if (parent.SubGenres == null) parent.SubGenres = new GenreList();
                        if (!parent.SubGenres.Contains(g)) parent.SubGenres.Add(g);
                    }
                }
            }
        }

        public GenreList SelectAll()
        {
            parents.Clear();
            command.CommandText = "Select * from GenresTbl";
            GenreList list = new GenreList(base.Select());
            LinkParents(list);
            return list;
        }

        public Genre SelectById(int id)
        {
            return SelectAll().Find(g => g.Id == id);
        }

        public GenreList SelectByParent(Genre g)
        {
            parents.Clear();
            command.CommandText = $"Select * from GenresTbl where ParentId={g.Id}";
            GenreList list = new GenreList(base.Select());
            foreach (Genre sub in list)
            {
                sub.ParentGenre = g;
            }
            return list;
        }

        public GenreList SelectByListener(int id)
        {
            GenreList all = SelectAll();
            command.CommandText = $"Select * from GenresTbl where Id in (Select GenreId from ListenerFavGenresTbl where ListenerId={id})";
            GenreList favs = new GenreList(base.Select());

            GenreList result = new GenreList();
            foreach (Genre g in all)
            {
                if (favs.Any(f => f.Id == g.Id)) result.Add(g);
            }
            return result;
        }
        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Genre genre = entity as Genre;
            if (genre == null) return;
            cmd.CommandText = "INSERT INTO GenresTbl (Name, ParentId) VALUES (@Name, @ParentId)";
            cmd.Parameters.AddWithValue("@Name", genre.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@ParentId", (object)genre.ParentGenre?.Id ?? DBNull.Value);
        }
        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Genre genre = entity as Genre;
            if (genre == null) return;
            cmd.CommandText = "UPDATE GenresTbl SET Name = @Name, ParentId = @ParentId WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Name", genre.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@ParentId", (object)genre.ParentGenre?.Id ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Id", genre.Id);
        }
        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Genre genre = entity as Genre;
            if (genre == null) return;
            cmd.CommandText = "DELETE FROM ListenerFavGenresTbl WHERE GenreId = @Id; " +
                "UPDATE GenresTbl SET ParentId = NULL WHERE ParentId = @Id; " +
                "DELETE FROM GenresTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", genre.Id);
        }
    }
}
