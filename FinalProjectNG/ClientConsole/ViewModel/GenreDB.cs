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
            g.Name = reader["Name"].ToString();
            if (reader["ParentGenreId"] != DBNull.Value) { parents[g.Id] = g.ParentGenre.Id; }
            return g;
        }
        private void LinkParents(GenreList list)
        {
            foreach (Genre g in list)
            {
                if (parents.ContainsKey(g.Id))
                {
                    int parentId = parents[g.Id];
                    Genre parent = list.Find(p => p.Id == parentId);
                    if (parent != null) { g.ParentGenre = parent; parent.SubGenres.Add(g); }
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
        public GenreList SelectByListener(int id)
        {
            parents.Clear();
            command.CommandText = $"Select * from GenresTbl where Id in (Select GenreId from ListenerFavGenresTbl where ListenerId={id})";
            GenreList list = new GenreList(base.Select()), all = SelectAll(), result = new GenreList();
            foreach (Genre g in list)
            {
                Genre f = all.Find(x => x.Id == g.Id);
                if (f != null) result.Add(f);
            }
            return result;
        }
        public GenreList SelectByParent(Genre g)
        {
            parents.Clear();
            command.CommandText = $"Select * from GenresTbl where ParentGenreId={g.Id}";
            GenreList list = new GenreList(base.Select());
            foreach (Genre s in list) s.ParentGenre = g;
            return list;
        }
        public Genre SelectById(int id) { return SelectAll().Find(g => g.Id == id); }
    }
}
