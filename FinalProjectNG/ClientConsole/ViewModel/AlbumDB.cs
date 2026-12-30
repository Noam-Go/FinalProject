using Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
            command.CommandText = "Select * from AlbumsTbl where Name=@Name";
            command.Parameters.AddWithValue("@Name", title ?? string.Empty);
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
        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Album album = entity as Album;
            if (album == null) return;
            cmd.CommandText = "INSERT INTO AlbumsTbl (Name, ReleaseType, ReleaseDate, ArtistId) " +
                              "VALUES (@Name, @ReleaseType, @ReleaseDate, @ArtistId)";
            cmd.Parameters.AddWithValue("@Name", album.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@ReleaseType", (int)album.ReleaseType);
            cmd.Parameters.AddWithValue("@ReleaseDate", album.ReleaseDate.ToDateTime(TimeOnly.MinValue));
            cmd.Parameters.AddWithValue("@ArtistId", album.Artist.Id);
        }
        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Album album = entity as Album;
            if (album == null) return;
            cmd.CommandText = "UPDATE AlbumsTbl SET Name = @Name, ReleaseType = @ReleaseType, " +
                              "ReleaseDate = @ReleaseDate, ArtistId = @ArtistId WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Name", album.Name ?? string.Empty);
            cmd.Parameters.AddWithValue("@ReleaseType", (int)album.ReleaseType);
            cmd.Parameters.AddWithValue("@ReleaseDate", album.ReleaseDate.ToDateTime(TimeOnly.MinValue));
            cmd.Parameters.AddWithValue("@ArtistId", album.Artist.Id);
            cmd.Parameters.AddWithValue("@Id", album.Id);
        }
        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            Album album = entity as Album;
            if (album == null) return;
            cmd.CommandText =
                "DELETE FROM PlaylistSongsTbl WHERE SongId IN (SELECT Id FROM SongsTbl WHERE AlbumId = @Id); " +
                "DELETE FROM SongsTbl WHERE AlbumId = @Id; " +
                "DELETE FROM AlbumsTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", album.Id);
        }
    }
}
