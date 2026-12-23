using Model;
using System;
using System.Collections.Generic;
using System.Data;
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
        protected override string CreateInsertSQL(BaseEntity entity) { return ""; }
        protected override string CreateUpdateSQL(BaseEntity entity) { return ""; }
        protected override string CreateDeleteSQL(BaseEntity entity) { return ""; }
    }
}
