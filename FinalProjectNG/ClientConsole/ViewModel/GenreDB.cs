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
        protected override BaseEntity NewEntity() { return new Genre(); }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Genre g = entity as Genre;
            g.Name = reader["Name"].ToString();
            g.ParentGenre = SelectById((int)reader["ParentGenreId"]);
            return g;
        }
        public GenreList SelectAll()
        {
            command.CommandText = "Select * from GenresTbl";
            GenreList list = new GenreList(base.Select());
            return list;
        }
        public GenreList SelectByListener(int id)
        {
            command.CommandText = $"Select * from GenresTbl where Id in (Select GenreId from ListenerFavGenresTbl where ListenerId={id})";
            GenreList list = new GenreList(base.Select()), all = SelectAll(), result = new GenreList();
            foreach (Genre g in list) { if (all.Find(x => x.Id == g.Id) != null) result.Add(g); }
            return result;
        }
        public GenreList SelectByParent(Genre g)
        {
            command.CommandText = $"Select * from GenresTbl where ParentGenreId={g.Id}";
            GenreList list = new GenreList(base.Select());
            foreach (Genre s in list) s.ParentGenre = g;
            return list;
        }
        public Genre SelectById(int id)
        {
            command.CommandText = $"Select * from UsersTbl where Id={id}";
            List<BaseEntity> l = base.Select();
            return l.Count == 1 ? l[0] as Genre : null;
        }
        public int Insert(Genre genre)
        {
            string sqlStr = $"INSERT INTO GenresTbl (Name, ParentGenreId) VALUES (N'{genre.Name}', {genre.ParentGenre?.Id ?? 0})";
            return base.SaveChanges(sqlStr);
        }
        public int Update(Genre genre)
        {
            string sqlStr = $"UPDATE GenresTbl SET Name = N'{genre.Name}', ParentGenreId = {genre.ParentGenre?.Id ?? 0} WHERE Id = {genre.Id}";
            return base.SaveChanges(sqlStr);
        }
        public int Delete(Genre genre)
        {
            string sqlStr = $"DELETE FROM GenresTbl WHERE Id = {genre.Id}; DELETE FROM ListenerFavGenresTbl WHERE GenreId = {genre.Id}";
            return base.SaveChanges(sqlStr);
        }
    }
}
