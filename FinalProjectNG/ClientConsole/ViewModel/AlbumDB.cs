using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class AlbumDB : BaseDB
    {
        protected override BaseEntity NewEntity() { return new Album(); }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Album a = entity as Album;
            a.Id = (int)reader["Id"];
            a.Name = reader["Title"].ToString(); 
            ArtistDB artistDB = new ArtistDB();
            a.Artist = artistDB.SelectById((int)reader["ArtistId"]);
            a.ReleaseDate = DateOnly.FromDateTime((DateTime)reader["ReleaseDate"]);
            return a;
        }
        public AlbumList SelectAll()
        {
            command.CommandText = "Select * from AlbumsTbl";
            return new AlbumList(base.Select());
        }
        public Album SelectById(int id)
        {
            command.CommandText = $"Select * from UsersTbl where Id={id}";
            List<BaseEntity> l = base.Select();
            return l.Count == 1 ? l[0] as Album : null;
        }

        public Album SelectByTitle(string title)
        {
            command.CommandText = $"Select * from AlbumsTbl where Title='{title}'";
            List<BaseEntity> l = base.Select();
            return l.Count == 1 ? l[0] as Album : null;
        }
        public AlbumList SelectByArtist(Artist artist)
        {
            command.CommandText = $"Select * from AlbumsTbl where ArtistId={artist.Id}";
            return new AlbumList(base.Select());
        }
        public int Insert(Album album)
        {
            string sqlStr = $"INSERT INTO AlbumsTbl (Title, ArtistId, ReleaseDate) VALUES (N'{album.Name}', {album.Artist?.Id ?? 0}, '{album.ReleaseDate}')";
            return base.SaveChanges(sqlStr);
        }
        public int Update(Album album)
        {
            string sqlStr = $"UPDATE AlbumsTbl SET Title = N'{album.Name}', ArtistId = {album.Artist?.Id ?? 0}, ReleaseDate = '{album.ReleaseDate}' WHERE Id = {album.Id}";
            return base.SaveChanges(sqlStr);
        }
        public int Delete(Album album)
        {
            string sqlStr = $"DELETE FROM AlbumsTbl WHERE Id = {album.Id}";
            return base.SaveChanges(sqlStr);
        }
    }
}
