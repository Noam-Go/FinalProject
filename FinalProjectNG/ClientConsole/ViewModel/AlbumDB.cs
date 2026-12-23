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
        private Dictionary<int, int> artistIds = new Dictionary<int, int>();

        protected override BaseEntity NewEntity() { return new Album(); }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Album a = entity as Album;
            a.Id = (int)reader["Id"];
            a.Name = reader["Name"].ToString();
            a.ReleaseType = (ReleaseType)Enum.Parse(typeof(ReleaseType), reader["ReleaseType"].ToString());
            a.ReleaseDate = DateOnly.FromDateTime((DateTime)reader["ReleaseDate"]);
            artistIds[a.Id] = (int)reader["ArtistId"];
            return a;
        }

        public AlbumList SelectAll()
        {
            artistIds.Clear();
            command.CommandText = "Select * from AlbumsTbl";
            AlbumList list = new AlbumList(base.Select());

            ArtistDB artistDB = new ArtistDB();
            foreach (Album a in list)
            {
                if (artistIds.ContainsKey(a.Id))
                {
                    a.Artist = artistDB.SelectByIdBasic(artistIds[a.Id]);
                }
            }
            return list;
        }

        public Album SelectById(int id)
        {
            return SelectAll().Find(a => a.Id == id);
        }

        public Album SelectByIdBasic(int id)
        {
            artistIds.Clear();
            command.CommandText = $"Select * from AlbumsTbl where Id={id}";
            List<BaseEntity> l = base.Select();
            if (l.Count == 1)
            {
                Album a = l[0] as Album;
                ArtistDB artistDB = new ArtistDB();
                a.Artist = artistDB.SelectByIdBasic(artistIds[a.Id]);
                return a;
            }
            return null;
        }

        public Album SelectByTitle(string title)
        {
            artistIds.Clear();
            command.CommandText = $"Select * from AlbumsTbl where Name='{title}'";
            List<BaseEntity> l = base.Select();
            if (l.Count == 1)
            {
                Album a = l[0] as Album;
                ArtistDB artistDB = new ArtistDB();
                a.Artist = artistDB.SelectByIdBasic(artistIds[a.Id]);
                return a;
            }
            return null;
        }

        public AlbumList SelectByArtist(Artist artist)
        {
            artistIds.Clear();
            command.CommandText = $"Select * from AlbumsTbl where ArtistId={artist.Id}";
            AlbumList list = new AlbumList(base.Select());
            foreach (Album a in list)
            {
                a.Artist = artist;
            }
            return list;
        }
        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Album album = entity as Album;
            return $"INSERT INTO AlbumsTbl (Name, ReleaseType, ReleaseDate, ArtistId) " +
                   $"VALUES (N'{album.Name}', {(int)album.ReleaseType}, '{album.ReleaseDate:yyyy-MM-dd}', {album.Artist.Id})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Album album = entity as Album;
            return $"UPDATE AlbumsTbl SET Name = N'{album.Name}', ReleaseType = {(int)album.ReleaseType}, " +
                   $"ReleaseDate = '{album.ReleaseDate:yyyy-MM-dd}', ArtistId = {album.Artist.Id} WHERE Id = {album.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Album album = entity as Album;
            return $"DELETE FROM PlaylistSongsTbl WHERE SongId IN (SELECT Id FROM SongsTbl WHERE AlbumId = {album.Id}); " +
                   $"DELETE FROM SongsTbl WHERE AlbumId = {album.Id}; " +
                   $"DELETE FROM AlbumsTbl WHERE Id = {album.Id}";
        }
    }
}
